using System.Data;
using Microsoft.Data.SqlClient;   // if you use System.Data.SqlClient, change this line

namespace kopiStore
{
    public partial class ManageProducts : Form
    {
        // TODO: use the SAME connection string your other forms use
        private const string ConnStr =
            "Server=.;Database=CoffeeStoreDB;Trusted_Connection=True;TrustServerCertificate=True;";

        private readonly int _currentUserId;   // the logged-in admin (AuditLogs.UserID)
        private DataTable _table = new();
        private int? _selectedId;              // null = adding a new item
        private bool _isAvailable;
        private bool _loading;

        public ManageProducts(int currentUserId)
        {
            InitializeComponent();
            _currentUserId = currentUserId;
        }

        private void ManageProducts_Load(object? sender, EventArgs e)
        {
            LoadCategories();
            LoadProducts();
        }

        // ---------- load ----------
        private void LoadCategories()
        {
            var dt = new DataTable();
            using var conn = new SqlConnection(ConnStr);
            using var da = new SqlDataAdapter(
                "SELECT CategoryID, CategoryName FROM dbo.Categories WHERE IsActive = 1 ORDER BY CategoryName", conn);
            da.Fill(dt);
            cboCategory.DisplayMember = "CategoryName";
            cboCategory.ValueMember = "CategoryID";
            cboCategory.DataSource = dt;
            cboCategory.SelectedIndex = -1;
        }

        private void LoadProducts(int? reselectId = null)
        {
            _loading = true;
            _table = new DataTable();
            using (var conn = new SqlConnection(ConnStr))
            using (var da = new SqlDataAdapter(
                @"SELECT m.MenuItemID, m.ItemName, c.CategoryName, m.CategoryID, m.Price, m.IsAvailable
                  FROM dbo.MenuItems m
                  JOIN dbo.Categories c ON c.CategoryID = m.CategoryID
                  WHERE m.IsActive = 1
                  ORDER BY c.CategoryName, m.ItemName", conn))
            {
                da.Fill(_table);
            }

            dgvProducts.DataSource = _table.DefaultView;
            dgvProducts.Columns["MenuItemID"]!.Visible = false;
            dgvProducts.Columns["CategoryID"]!.Visible = false;
            dgvProducts.Columns["ItemName"]!.HeaderText = "Item";
            dgvProducts.Columns["CategoryName"]!.HeaderText = "Category";
            dgvProducts.Columns["Price"]!.DefaultCellStyle.Format = "₱#,##0.00";
            dgvProducts.Columns["IsAvailable"]!.HeaderText = "Available";
            ApplySearch();
            dgvProducts.ClearSelection();
            _loading = false;

            if (reselectId.HasValue)
            {
                foreach (DataGridViewRow row in dgvProducts.Rows)
                {
                    if ((int)((DataRowView)row.DataBoundItem!)["MenuItemID"] == reselectId.Value)
                    {
                        row.Selected = true;
                        dgvProducts.CurrentCell = row.Cells["ItemName"];
                        break;
                    }
                }
            }
            ShowSelected();
        }

        private void ApplySearch()
        {
            string t = txtSearch.Text.Trim()
                .Replace("[", "[[]").Replace("%", "[%]").Replace("*", "[*]").Replace("'", "''");
            _table.DefaultView.RowFilter = t.Length == 0
                ? ""
                : $"ItemName LIKE '%{t}%' OR CategoryName LIKE '%{t}%'";
        }

        private void txtSearch_TextChanged(object? sender, EventArgs e)
        {
            if (_table.Columns.Count == 0) return;
            ApplySearch();
        }

        // ---------- selection ----------
        private void dgvProducts_SelectionChanged(object? sender, EventArgs e)
        {
            if (_loading) return;
            ShowSelected();
        }

        private void ShowSelected()
        {
            if (dgvProducts.SelectedRows.Count == 0)
            {
                ClearForm();
                return;
            }

            var row = (DataRowView)dgvProducts.SelectedRows[0].DataBoundItem!;
            _selectedId = (int)row["MenuItemID"];
            _isAvailable = (bool)row["IsAvailable"];
            txtName.Text = (string)row["ItemName"];
            cboCategory.SelectedValue = (int)row["CategoryID"];
            nudPrice.Value = (decimal)row["Price"];
            btnSave.Text = "SAVE CHANGES";
            btnToggleAvailable.Enabled = true;
            btnToggleAvailable.Text = _isAvailable ? "Mark Unavailable" : "Mark Available";
        }

        private void ClearForm()
        {
            _selectedId = null;
            txtName.Clear();
            cboCategory.SelectedIndex = -1;
            nudPrice.Value = 0;
            btnSave.Text = "ADD ITEM";
            btnToggleAvailable.Enabled = false;
            btnToggleAvailable.Text = "Mark Unavailable";
        }

        private void btnNew_Click(object? sender, EventArgs e)
        {
            dgvProducts.ClearSelection();
            ClearForm();
            txtName.Focus();
        }

        // ---------- save (update, or insert a new item) ----------
        private void btnSave_Click(object? sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            if (name.Length == 0)
            {
                MessageBox.Show("Please enter the item name.", "KopiStore");
                return;
            }
            if (cboCategory.SelectedValue is not int categoryId)
            {
                MessageBox.Show("Please choose a category.", "KopiStore");
                return;
            }
            decimal price = nudPrice.Value;
            if (price <= 0)
            {
                MessageBox.Show("Price must be greater than 0.", "KopiStore");
                return;
            }

            try
            {
                int savedId;
                using var conn = new SqlConnection(ConnStr);
                conn.Open();
                using var tx = conn.BeginTransaction();

                if (_selectedId.HasValue)
                {
                    savedId = _selectedId.Value;

                    decimal oldPrice;
                    using (var get = new SqlCommand(
                        "SELECT Price FROM dbo.MenuItems WHERE MenuItemID = @id", conn, tx))
                    {
                        get.Parameters.AddWithValue("@id", savedId);
                        oldPrice = (decimal)get.ExecuteScalar()!;
                    }

                    using (var cmd = new SqlCommand(
                        @"UPDATE dbo.MenuItems
                          SET ItemName = @n, CategoryID = @c, Price = @p, UpdatedAt = SYSUTCDATETIME()
                          WHERE MenuItemID = @id", conn, tx))
                    {
                        cmd.Parameters.AddWithValue("@n", name);
                        cmd.Parameters.AddWithValue("@c", categoryId);
                        cmd.Parameters.Add("@p", SqlDbType.Decimal).Value = price;
                        cmd.Parameters.AddWithValue("@id", savedId);
                        cmd.ExecuteNonQuery();
                    }

                    if (oldPrice != price)
                        WriteAudit(conn, tx, "UPDATE_PRICE", savedId,
                                   oldPrice.ToString("0.00"), price.ToString("0.00"));
                }
                else
                {
                    using var cmd = new SqlCommand(
                        @"INSERT dbo.MenuItems (ItemName, CategoryID, Price)
                          OUTPUT INSERTED.MenuItemID
                          VALUES (@n, @c, @p)", conn, tx);
                    cmd.Parameters.AddWithValue("@n", name);
                    cmd.Parameters.AddWithValue("@c", categoryId);
                    cmd.Parameters.Add("@p", SqlDbType.Decimal).Value = price;
                    savedId = (int)cmd.ExecuteScalar()!;

                    WriteAudit(conn, tx, "ADD_ITEM", savedId, null, $"{name} @ {price:0.00}");
                }

                tx.Commit();
                LoadProducts(savedId);
                MessageBox.Show("Saved.", "KopiStore");
            }
            catch (SqlException ex) when (ex.Number is 2627 or 2601)
            {
                MessageBox.Show("That category already has an item with this name.", "KopiStore");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not save: " + ex.Message, "KopiStore");
            }
        }

        // ---------- hide / show an item on the menu ----------
        private void btnToggleAvailable_Click(object? sender, EventArgs e)
        {
            if (!_selectedId.HasValue) return;
            try
            {
                using var conn = new SqlConnection(ConnStr);
                conn.Open();
                using var tx = conn.BeginTransaction();

                using (var cmd = new SqlCommand(
                    @"UPDATE dbo.MenuItems SET IsAvailable = @a, UpdatedAt = SYSUTCDATETIME()
                      WHERE MenuItemID = @id", conn, tx))
                {
                    cmd.Parameters.AddWithValue("@a", !_isAvailable);
                    cmd.Parameters.AddWithValue("@id", _selectedId.Value);
                    cmd.ExecuteNonQuery();
                }
                WriteAudit(conn, tx, "SET_AVAILABLE", _selectedId.Value,
                           _isAvailable.ToString(), (!_isAvailable).ToString());

                tx.Commit();
                LoadProducts(_selectedId);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not update: " + ex.Message, "KopiStore");
            }
        }

        // ---------- audit trail (uses your AuditLogs table) ----------
        private void WriteAudit(SqlConnection conn, SqlTransaction tx,
                                string action, int menuItemId, string? oldValue, string? newValue)
        {
            using var cmd = new SqlCommand(
                @"INSERT dbo.AuditLogs (UserID, Action, EntityName, EntityID, OldValue, NewValue)
                  VALUES (@u, @a, N'MenuItems', @e, @o, @n)", conn, tx);
            cmd.Parameters.AddWithValue("@u", _currentUserId);
            cmd.Parameters.AddWithValue("@a", action);
            cmd.Parameters.AddWithValue("@e", menuItemId.ToString());
            cmd.Parameters.AddWithValue("@o", (object?)oldValue ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@n", (object?)newValue ?? DBNull.Value);
            cmd.ExecuteNonQuery();
        }

        private void btnClose_Click(object? sender, EventArgs e) => Close();
    }
}