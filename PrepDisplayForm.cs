using kopiStore.Service;
using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace kopiStore
{
    /// <summary>
    /// Order / prep display for viewing queue status and managing order preparation.
    /// </summary>
    public partial class PrepDisplayForm : Form
    {
        private const string OrdersQuery = @"
            SELECT  o.OrderID,
                    o.OrderDate,
                    o.Status,
                    STUFF((
                        SELECT ', ' + CAST(oi.Quantity AS NVARCHAR(10)) + 'x ' + m.ItemName
                        FROM dbo.OrderItems oi
                        JOIN dbo.MenuItems  m ON m.MenuItemID = oi.MenuItemID
                        WHERE oi.OrderID = o.OrderID
                        FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS Items
            FROM dbo.Orders o
            WHERE o.Status IN ('Pending', 'Preparing', 'Ready')
            ORDER BY o.OrderDate ASC;";

        private readonly int _userId;
        private readonly string _displayName;
        private readonly string _roleName;
        private readonly int? _customerQueueNumber;
        private Label? _lblCurrentQueue;

        public PrepDisplayForm(int? queueNumber = null)
            : this(
                Session.CurrentUser?.UserID ?? 0,
                Session.CurrentUser?.FullName ?? "",
                Session.CurrentUser?.RoleName ?? "",
                queueNumber)
        {
        }

        public PrepDisplayForm(int userId, string displayName = "", string roleName = "", int? queueNumber = null)
        {
            InitializeComponent();
            _userId = userId;
            _displayName = displayName;
            _customerQueueNumber = queueNumber;
            _roleName = string.IsNullOrWhiteSpace(roleName)
                ? (string.IsNullOrWhiteSpace(Session.CurrentUser?.RoleName) ? "Customer" : Session.CurrentUser!.RoleName)
                : roleName;

            lblWelcome.Text = string.IsNullOrWhiteSpace(displayName)
                ? _roleName
                : $"Welcome, {displayName} ({_roleName})";

            bool isBarista = string.Equals(_roleName, "Barista", StringComparison.OrdinalIgnoreCase);
            btnPreparing.Visible = isBarista;
            btnReady.Visible = isBarista;
            btnCompleted.Visible = isBarista;

            SetupCurrentQueueLabel();
        }

        private bool IsBarista => string.Equals(_roleName, "Barista", StringComparison.OrdinalIgnoreCase);

        private void SetupCurrentQueueLabel()
        {
            if (panelCardTop == null)
                return;

            string initialText = _customerQueueNumber.HasValue && _customerQueueNumber.Value > 0
                ? $"Queue #: #{_customerQueueNumber.Value:D3}"
                : "Queue #: None";

            _lblCurrentQueue = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(111, 78, 55),
                Location = new Point(Math.Max(220, lblTitle.Right + 24), lblTitle.Top + 4),
                Name = "lblCurrentQueue",
                Text = initialText
            };

            panelCardTop.Controls.Add(_lblCurrentQueue);
            _lblCurrentQueue.BringToFront();
        }

        // ============================ FORM EVENTS ============================
        private void PrepDisplayForm_Load(object sender, EventArgs e)
        {
            LoadOrders();
            timerRefresh.Start();
        }

        private void PrepDisplayForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            timerRefresh.Stop();
        }

        private void timerRefresh_Tick(object sender, EventArgs e) => LoadOrders();

        private void btnRefresh_Click(object sender, EventArgs e) => LoadOrders();

        private void btnLogout_Click(object sender, EventArgs e) => Close();

        private void btnPreparing_Click(object sender, EventArgs e) => UpdateStatus("Preparing");

        private void btnReady_Click(object sender, EventArgs e) => UpdateStatus("Ready");

        private void btnCompleted_Click(object sender, EventArgs e) => UpdateStatus("Completed");

        private void dgvOrders_SelectionChanged(object sender, EventArgs e) => UpdateButtons();

        private void dgvOrders_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
            => FormatGrid();

        // ============================ DATA ============================
        private void LoadOrders()
        {
            int selectedId = GetSelectedOrderId();

            try
            {
                var dt = new DataTable();
                using (var conn = DatabaseService.GetConnection())
                using (var da = new SqlDataAdapter(OrdersQuery, conn))
                {
                    da.Fill(dt);
                }

                dgvOrders.DataSource = dt;
                RestoreSelection(selectedId);
                UpdateCurrentQueueLabel(dt);

                lblInfo.ForeColor = Color.DimGray;
                lblInfo.Text = dt.Rows.Count + " active order(s)   |   last updated "
                               + DateTime.Now.ToString("hh:mm:ss tt");
            }
            catch (Exception ex)
            {
                lblInfo.ForeColor = Color.Firebrick;
                lblInfo.Text = "Could not load orders: " + ex.Message;
            }

            UpdateButtons();
        }

        private void UpdateCurrentQueueLabel(DataTable dt)
        {
            if (_lblCurrentQueue == null)
                return;

            // Prioritize the queue number just placed by the customer if available
            if (!IsBarista && _customerQueueNumber.HasValue && _customerQueueNumber.Value > 0)
            {
                _lblCurrentQueue.Text = $"Queue #: #{_customerQueueNumber.Value:D3}";
                return;
            }

            if (dt.Rows.Count == 0 || !dt.Columns.Contains("OrderID"))
            {
                _lblCurrentQueue.Text = _customerQueueNumber.HasValue && _customerQueueNumber.Value > 0
                    ? $"Queue #: #{_customerQueueNumber.Value:D3}"
                    : "Queue #: None";
                return;
            }

            object rawId = dt.Rows[0]["OrderID"];
            if (rawId == null || rawId == DBNull.Value)
            {
                _lblCurrentQueue.Text = "Queue #: None";
                return;
            }

            int nextQueueNumber = Convert.ToInt32(rawId);
            _lblCurrentQueue.Text = "Queue #: #" + nextQueueNumber.ToString("D3");
        }

        private void UpdateStatus(string newStatus)
        {
            if (!IsBarista)
            {
                MessageBox.Show("Only baristas can update order statuses.", "KopiStore",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int orderId = GetSelectedOrderId();
            if (orderId < 0)
            {
                MessageBox.Show("Select an order first.", "KopiStore",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                int changed;
                using (var conn = DatabaseService.GetConnection())
                using (var cmd = new SqlCommand("dbo.usp_UpdateOrderStatus", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@OrderID", orderId);
                    cmd.Parameters.AddWithValue("@NewStatus", newStatus);
                    cmd.Parameters.AddWithValue("@UserID", _userId);
                    conn.Open();
                    changed = Convert.ToInt32(cmd.ExecuteScalar());
                }

                if (changed == 0)
                {
                    MessageBox.Show(
                        "That order can't be changed to \"" + newStatus + "\" right now.\n" +
                        "It may have been updated by someone else. The list will refresh.",
                        "KopiStore", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not update the order:\n" + ex.Message, "KopiStore",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            LoadOrders();
        }

        // ============================ HELPERS ============================
        private int GetSelectedOrderId()
        {
            if (dgvOrders.CurrentRow == null || !dgvOrders.Columns.Contains("OrderID")
                || dgvOrders.CurrentRow.Cells["OrderID"].Value == null
                || dgvOrders.CurrentRow.Cells["OrderID"].Value == DBNull.Value)
                return -1;
            return Convert.ToInt32(dgvOrders.CurrentRow.Cells["OrderID"].Value);
        }

        private string? GetSelectedStatus()
        {
            if (dgvOrders.CurrentRow == null || !dgvOrders.Columns.Contains("Status")
                || dgvOrders.CurrentRow.Cells["Status"].Value == null
                || dgvOrders.CurrentRow.Cells["Status"].Value == DBNull.Value)
                return null;
            return Convert.ToString(dgvOrders.CurrentRow.Cells["Status"].Value);
        }

        private void RestoreSelection(int orderId)
        {
            if (orderId < 0 || dgvOrders.Rows.Count == 0) return;

            foreach (DataGridViewRow row in dgvOrders.Rows)
            {
                if (row.Cells["OrderID"].Value != null
                    && row.Cells["OrderID"].Value != DBNull.Value
                    && Convert.ToInt32(row.Cells["OrderID"].Value) == orderId)
                {
                    dgvOrders.CurrentCell = row.Cells[0];
                    row.Selected = true;
                    return;
                }
            }
        }

        private void UpdateButtons()
        {
            if (!IsBarista)
            {
                btnPreparing.Enabled = false;
                btnReady.Enabled = false;
                btnCompleted.Enabled = false;
                return;
            }

            string? status = GetSelectedStatus();
            btnPreparing.Enabled = status == "Pending";
            btnReady.Enabled = status == "Preparing";
            btnCompleted.Enabled = status == "Ready";
        }

        private void FormatGrid()
        {
            if (dgvOrders.Columns.Count == 0) return;

            if (dgvOrders.Columns.Contains("OrderID"))
            {
                dgvOrders.Columns["OrderID"].HeaderText = "Queue #";
                dgvOrders.Columns["OrderID"].FillWeight = 12;
                dgvOrders.Columns["OrderID"].DefaultCellStyle.Format = "\\#000";
            }

            if (dgvOrders.Columns.Contains("OrderDate"))
            {
                dgvOrders.Columns["OrderDate"].HeaderText = "Time";
                dgvOrders.Columns["OrderDate"].FillWeight = 18;
                dgvOrders.Columns["OrderDate"].DefaultCellStyle.Format = "hh:mm tt";
            }

            if (dgvOrders.Columns.Contains("Items"))
            {
                dgvOrders.Columns["Items"].HeaderText = "Items";
                dgvOrders.Columns["Items"].FillWeight = 55;
            }

            if (dgvOrders.Columns.Contains("Status"))
            {
                dgvOrders.Columns["Status"].HeaderText = "Status";
                dgvOrders.Columns["Status"].FillWeight = 18;
            }

            foreach (DataGridViewRow row in dgvOrders.Rows)
            {
                switch (Convert.ToString(row.Cells["Status"].Value))
                {
                    case "Pending": row.DefaultCellStyle.BackColor = Color.FromArgb(255, 243, 205); break;
                    case "Preparing": row.DefaultCellStyle.BackColor = Color.FromArgb(214, 234, 248); break;
                    case "Ready": row.DefaultCellStyle.BackColor = Color.FromArgb(212, 237, 218); break;
                }
            }
        }
    }
}