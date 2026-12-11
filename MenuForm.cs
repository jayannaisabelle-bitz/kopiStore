using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using kopiStore.Service;
using Microsoft.Data.SqlClient;

namespace kopiStore
{
    public partial class MenuForm : Form
    {
        private static int _lastQueueNumber = 0;

        private List<OrderItem> orderItems = new List<OrderItem>();

        // The six fixed menu buttons, in display order
        private readonly Button[] _slots;
        private readonly ContextMenuStrip _priceMenu = new ContextMenuStrip();

        private Label? _lblQueueNumber;
        private System.Windows.Forms.Timer? _queueStatusTimer;
        private string _currentCategory = "Espresso";
        private string _currentTitle = "Espresso Menu";

        // Query history state & dialog opener
        private readonly List<QueryHistoryForm.QueryEntry> _queryHistory = new List<QueryHistoryForm.QueryEntry>();
        private int _queryIndex = -1;
        private string _activeSearchTerm = "";

        public MenuForm()
        {
            InitializeComponent();

            _slots = new[]
            {
                btnAmericano, btnCappuccino, btnCafeLatte,
                btnMocha, btnCaramelMacchiato, btnVanillaLatte
            };

            SetupOrderTable();
            SetupQueueNumberLabel();
            SetupQueueStatusTimer();
            ApplyRoleFeatures();
            ShowEspressoMenu();
            RefreshQueueStatusLabel();
        }

        // =========================
        // QUEUE NUMBER & STATUS (CUSTOMER PAGE)
        // =========================

        private void SetupQueueNumberLabel()
        {
            int topY = btnRemove.Bottom + Math.Max(2, (lblSubtotalText.Top - btnRemove.Bottom - 20) / 2);

            _lblQueueNumber = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(111, 78, 55),
                BackColor = Color.Transparent,
                Text = _lastQueueNumber > 0
                    ? "Queue #: #" + _lastQueueNumber.ToString("D3")
                    : "Queue #: None",
                Location = new Point(btnRemove.Left, topY)
            };

            pnlOrder.Controls.Add(_lblQueueNumber);
            _lblQueueNumber.BringToFront();
        }

        private void SetupQueueStatusTimer()
        {
            _queueStatusTimer = new System.Windows.Forms.Timer
            {
                Interval = 3000
            };
            _queueStatusTimer.Tick += (_, _) => RefreshQueueStatusLabel();
            _queueStatusTimer.Start();
            FormClosed += (_, _) =>
            {
                _queueStatusTimer?.Stop();
                _queueStatusTimer?.Dispose();
            };
        }

        private string GetOrderStatus(int orderId)
        {
            if (orderId <= 0)
                return "None";

            try
            {
                using (var conn = DatabaseService.GetConnection())
                using (var cmd = new SqlCommand("SELECT Status FROM dbo.Orders WHERE OrderID = @OrderID;", conn))
                {
                    cmd.Parameters.AddWithValue("@OrderID", orderId);
                    conn.Open();
                    object? val = cmd.ExecuteScalar();
                    return val == null || val == DBNull.Value ? "Pending" : Convert.ToString(val)!;
                }
            }
            catch
            {
                return "Pending";
            }
        }

        private void RefreshQueueStatusLabel()
        {
            if (_lblQueueNumber == null)
                return;

            if (_lastQueueNumber <= 0)
            {
                _lblQueueNumber.ForeColor = Color.FromArgb(111, 78, 55);
                _lblQueueNumber.Text = "Queue #: None";
                return;
            }

            string formattedQueue = "#" + _lastQueueNumber.ToString("D3");
            string status = GetOrderStatus(_lastQueueNumber);

            _lblQueueNumber.Text = $"Queue #: {formattedQueue} ({status})";
            _lblQueueNumber.ForeColor = string.Equals(status, "Ready", StringComparison.OrdinalIgnoreCase)
                ? Color.FromArgb(46, 125, 50)
                : Color.FromArgb(111, 78, 55);
        }

        // =========================
        // ROLE FEATURES
        // =========================

        private void ApplyRoleFeatures()
        {
            // Manage Users button is only for Admins
            btnManageUsers.Visible = Session.IsInRole("Admin");

            // Show the user's name and role in the header
            if (Session.CurrentUser != null)
            {
                lblWelcome.AutoSize = true;
                lblWelcome.Text = "Welcome, " + Session.CurrentUser.FullName
                                  + " (" + Session.CurrentUser.RoleName + ")";
            }

            // Keep the header tidy: Welcome sits left of Logout,
            // and Manage Users sits left of Welcome.
            lblWelcome.Left = btnLogout.Left - 15 - lblWelcome.GetPreferredSize(Size.Empty).Width;
            btnManageUsers.Left = lblWelcome.Left - 15 - btnManageUsers.Width;

            // Admins can right-click a menu button to change its price
            if (Session.IsInRole("Admin"))
            {
                _priceMenu.Items.Add("Change price…", null, ChangePrice_Click);
                foreach (Button b in _slots)
                    b.ContextMenuStrip = _priceMenu;
            }
        }

        // =========================
        // MANAGE USERS (ADMIN ONLY)
        // =========================

        private void btnManageUsers_Click(object sender, EventArgs e)
        {
            if (!Session.IsInRole("Admin"))
            {
                MessageBox.Show(
                    "Only admins can manage users.",
                    "KopiStore",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            using (var f = new ManageUsers())
            {
                f.ShowDialog();
            }
        }

        // =========================
        // LOGOUT
        // =========================

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to log out?",
                "KopiStore",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Session.Logout();
                Close();
            }
        }

        // =========================
        // ORDER ITEM CLASS
        // =========================

        private class OrderItem
        {
            public string Name { get; set; } = "";
            public decimal Price { get; set; }
            public int Quantity { get; set; }

            public decimal Subtotal
            {
                get { return Price * Quantity; }
            }
        }

        // =========================
        // ORDER TABLE
        // =========================

        private void SetupOrderTable()
        {
            dgvOrder.Columns.Clear();

            dgvOrder.Columns.Add("Item", "Item");
            dgvOrder.Columns.Add("Qty", "Qty");
            dgvOrder.Columns.Add("Price", "Price");
            dgvOrder.Columns.Add("Subtotal", "Subtotal");

            dgvOrder.Columns["Item"].FillWeight = 40;
            dgvOrder.Columns["Qty"].FillWeight = 15;
            dgvOrder.Columns["Price"].FillWeight = 25;
            dgvOrder.Columns["Subtotal"].FillWeight = 30;
        }

        // =========================
        // ADD ITEM TO ORDER
        // =========================

        private void AddToOrder(string name, decimal price)
        {
            OrderItem? existingItem = orderItems
                .FirstOrDefault(item => item.Name == name);

            if (existingItem != null)
            {
                existingItem.Quantity++;
            }
            else
            {
                orderItems.Add(new OrderItem
                {
                    Name = name,
                    Price = price,
                    Quantity = 1
                });
            }

            UpdateOrderDisplay();
        }

        // =========================
        // UPDATE ORDER DISPLAY
        // =========================

        private void UpdateOrderDisplay()
        {
            dgvOrder.Rows.Clear();

            decimal total = 0;

            foreach (OrderItem item in orderItems)
            {
                dgvOrder.Rows.Add(
                    item.Name,
                    item.Quantity,
                    "₱" + item.Price.ToString("0.00"),
                    "₱" + item.Subtotal.ToString("0.00")
                );

                total += item.Subtotal;
            }

            lblSubtotal.Text = "₱" + total.ToString("0.00");
            lblTotal.Text = "₱" + total.ToString("0.00");
        }

        // =========================
        // CATEGORY BUTTONS
        // =========================

        private void btnEspresso_Click(object sender, EventArgs e)
        {
            ShowEspressoMenu();
        }

        private void btnBlended_Click(object sender, EventArgs e)
        {
            ShowCategory("Blended", "Blended Menu");
        }

        private void btnNonCoffee_Click(object sender, EventArgs e)
        {
            ShowCategory("Non-Coffee", "Non-Coffee Menu");
        }

        private void btnPastries_Click(object sender, EventArgs e)
        {
            ShowCategory("Pastries", "Pastries");
        }

        private void ShowEspressoMenu()
        {
            ShowCategory("Espresso", "Espresso Menu");
        }

        /// <summary>Loads a category from the database into the six menu buttons.</summary>
        private void ShowCategory(string categoryName, string title, bool recordHistory = true)
        {
            _currentCategory = categoryName;
            _currentTitle = title;
            lblMenuTitle.Text = title;

            if (recordHistory)
            {
                var entry = new QueryHistoryForm.QueryEntry
                {
                    Category = categoryName,
                    Title = title,
                    SearchTerm = _activeSearchTerm
                };

                if (_queryIndex < 0 ||
                    _queryHistory[_queryIndex].Category != entry.Category ||
                    _queryHistory[_queryIndex].SearchTerm != entry.SearchTerm)
                {
                    if (_queryIndex < _queryHistory.Count - 1)
                        _queryHistory.RemoveRange(_queryIndex + 1, _queryHistory.Count - _queryIndex - 1);

                    _queryHistory.Add(entry);
                    _queryIndex = _queryHistory.Count - 1;
                }
            }

            List<MenuItemRow> items;
            try
            {
                items = MenuService.GetItems(categoryName);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
                items = new List<MenuItemRow>();
            }

            if (!string.IsNullOrWhiteSpace(_activeSearchTerm))
            {
                items = items
                    .Where(x => x.ItemName.IndexOf(_activeSearchTerm, StringComparison.OrdinalIgnoreCase) >= 0)
                    .ToList();
            }

            for (int i = 0; i < _slots.Length; i++)
            {
                Button b = _slots[i];

                if (i < items.Count)
                {
                    MenuItemRow item = items[i];
                    b.Tag = item;
                    b.Text = item.ItemName + "\r\n₱" + item.Price.ToString("0.00")
                             + (item.IsAvailable ? "" : "  (sold out)");
                    b.Visible = true;
                }
                else
                {
                    b.Tag = null;
                    b.Visible = false;
                }
            }
        }

        private void OpenQueryHistoryForm()
        {
            if (!Session.IsInRole("Admin"))
                return;

            using (var dlg = new QueryHistoryForm(_queryHistory, _queryIndex))
            {
                dlg.QuerySelected += entry =>
                {
                    _currentCategory = entry.Category;
                    _currentTitle = entry.Title;
                    _activeSearchTerm = entry.SearchTerm;

                    int foundIndex = _queryHistory.IndexOf(entry);
                    _queryIndex = foundIndex;

                    ShowCategory(_currentCategory, _currentTitle, recordHistory: false);
                };

                dlg.ShowDialog(this);
            }
        }

        // =========================
        // MENU BUTTON EVENTS
        // =========================

        private void btnAmericano_Click(object sender, EventArgs e)
        {
            AddFromButton(sender);
        }

        private void btnCappuccino_Click(object sender, EventArgs e)
        {
            AddFromButton(sender);
        }

        private void btnCafeLatte_Click(object sender, EventArgs e)
        {
            AddFromButton(sender);
        }

        private void btnMocha_Click(object sender, EventArgs e)
        {
            AddFromButton(sender);
        }

        private void btnCaramelMacchiato_Click(object sender, EventArgs e)
        {
            AddFromButton(sender);
        }

        private void btnVanillaLatte_Click(object sender, EventArgs e)
        {
            AddFromButton(sender);
        }

        private void AddFromButton(object sender)
        {
            MenuItemRow? row = (sender as Button)?.Tag as MenuItemRow;

            if (row == null)
                return;

            if (!row.IsAvailable)
            {
                MessageBox.Show(
                    row.ItemName + " is sold out.",
                    "KopiStore",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            AddToOrder(row.ItemName, row.Price);
        }

        // =========================
        // ADMIN: CHANGE PRICE
        // =========================

        private void ChangePrice_Click(object? sender, EventArgs e)
        {
            Button? btn = ((sender as ToolStripItem)?.Owner as ContextMenuStrip)?.SourceControl as Button;
            MenuItemRow? row = btn?.Tag as MenuItemRow;

            if (row == null)
                return;

            decimal? newPrice = AskPrice(row.ItemName, row.Price);

            if (newPrice == null || newPrice.Value == row.Price)
                return;

            try
            {
                string? error = MenuService.UpdatePrice(
                    row.MenuItemID, newPrice.Value, Session.CurrentUser!.UserID);

                if (error != null)
                {
                    MessageBox.Show(error, "KopiStore",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                ShowCategory(_currentCategory, _currentTitle, recordHistory: false);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        private decimal? AskPrice(string itemName, decimal current)
        {
            using (var f = new Form())
            {
                f.Text = "Change price";
                f.FormBorderStyle = FormBorderStyle.FixedDialog;
                f.StartPosition = FormStartPosition.CenterParent;
                f.MaximizeBox = false;
                f.MinimizeBox = false;
                f.ClientSize = new Size(300, 130);

                var lbl = new Label
                {
                    Text = "New price for " + itemName + ":",
                    AutoSize = true,
                    Left = 15,
                    Top = 15
                };

                var num = new NumericUpDown
                {
                    Left = 15,
                    Top = 45,
                    Width = 270,
                    DecimalPlaces = 2,
                    Minimum = 0,
                    Maximum = 100000,
                    Value = current
                };

                var ok = new Button
                {
                    Text = "Save",
                    DialogResult = DialogResult.OK,
                    Left = 120,
                    Top = 85,
                    Width = 80
                };

                var cancel = new Button
                {
                    Text = "Cancel",
                    DialogResult = DialogResult.Cancel,
                    Left = 205,
                    Top = 85,
                    Width = 80
                };

                f.Controls.AddRange(new Control[] { lbl, num, ok, cancel });
                f.AcceptButton = ok;
                f.CancelButton = cancel;

                if (f.ShowDialog(this) == DialogResult.OK)
                    return num.Value;

                return null;
            }
        }

        // =========================
        // REMOVE ITEM
        // =========================

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (dgvOrder.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Please select an item to remove.",
                    "KopiStore",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            int selectedIndex = dgvOrder.SelectedRows[0].Index;

            if (selectedIndex >= 0 && selectedIndex < orderItems.Count)
            {
                orderItems.RemoveAt(selectedIndex);
                UpdateOrderDisplay();
            }
        }

        // =========================
        // CLEAR ORDER
        // =========================

        private void btnClear_Click(object sender, EventArgs e)
        {
            if (orderItems.Count == 0)
                return;

            DialogResult result = MessageBox.Show(
                "Are you sure you want to clear the order?",
                "KopiStore",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                orderItems.Clear();
                UpdateOrderDisplay();
            }
        }

        // =========================
        // PLACE ORDER
        // =========================

        private void btnPlaceOrder_Click(object sender, EventArgs e)
        {
            if (orderItems.Count == 0)
            {
                MessageBox.Show(
                    "Please add at least one item to the order.",
                    "KopiStore",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            decimal total = orderItems.Sum(item => item.Subtotal);

            DialogResult result = MessageBox.Show(
                "Order Total: ₱" + total.ToString("0.00") +
                "\n\nWould you like to place this order?",
                "Confirm Order",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    int orderNumber = SaveOrderToDatabase(orderItems, total);
                    _lastQueueNumber = orderNumber;
                    string formattedQueue = "#" + orderNumber.ToString("D3");

                    RefreshQueueStatusLabel();

                    MessageBox.Show(
                        "Order placed successfully!\n\nQueue Number: " + formattedQueue +
                        "\nTotal: ₱" + total.ToString("0.00"),
                        "KopiStore",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    orderItems.Clear();
                    UpdateOrderDisplay();

                    var prepForm = new PrepDisplayForm(orderNumber);
                    prepForm.Show();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Could not save order to database:\n" + ex.Message,
                        "KopiStore",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private int SaveOrderToDatabase(List<OrderItem> items, decimal total)
        {
            using (var conn = DatabaseService.GetConnection())
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        int cashierUserId = Session.CurrentUser?.UserID > 0
                            ? Session.CurrentUser.UserID
                            : GetFallbackUserId(conn, tx);

                        int newOrderId;
                        const string insertOrderSql = @"
                            INSERT INTO dbo.Orders (OrderDate, CashierUserID, PromotionID, Subtotal, Discount, Total, Status)
                            VALUES (SYSUTCDATETIME(), @CashierUserID, NULL, @Subtotal, 0.00, @Total, N'Pending');
                            SELECT CAST(SCOPE_IDENTITY() AS INT);";

                        using (var cmdOrder = new SqlCommand(insertOrderSql, conn, tx))
                        {
                            cmdOrder.Parameters.AddWithValue("@CashierUserID", cashierUserId);
                            cmdOrder.Parameters.AddWithValue("@Subtotal", total);
                            cmdOrder.Parameters.AddWithValue("@Total", total);
                            newOrderId = Convert.ToInt32(cmdOrder.ExecuteScalar());
                        }

                        const string insertItemSql = @"
                            INSERT INTO dbo.OrderItems (OrderID, MenuItemID, Quantity, UnitPrice)
                            SELECT TOP (1) @OrderID, MenuItemID, @Quantity, @UnitPrice
                            FROM dbo.MenuItems
                            WHERE ItemName = @ItemName AND IsActive = 1;";

                        foreach (OrderItem item in items)
                        {
                            using (var cmdItem = new SqlCommand(insertItemSql, conn, tx))
                            {
                                cmdItem.Parameters.AddWithValue("@OrderID", newOrderId);
                                cmdItem.Parameters.AddWithValue("@ItemName", item.Name);
                                cmdItem.Parameters.AddWithValue("@Quantity", item.Quantity);
                                cmdItem.Parameters.AddWithValue("@UnitPrice", item.Price);
                                cmdItem.ExecuteNonQuery();
                            }
                        }

                        tx.Commit();
                        return newOrderId;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        private static int GetFallbackUserId(SqlConnection conn, SqlTransaction tx)
        {
            const string sql = "SELECT TOP (1) UserID FROM dbo.Users WHERE IsActive = 1 ORDER BY UserID ASC;";
            using (var cmd = new SqlCommand(sql, conn, tx))
            {
                object? result = cmd.ExecuteScalar();
                if (result == null || result == DBNull.Value)
                    throw new InvalidOperationException("No active user found in dbo.Users for CashierUserID.");
                return Convert.ToInt32(result);
            }
        }

        // =========================
        // DESIGNER-WIRED STUBS (keep these, the designer references them)
        // =========================

        private void dgvOrder_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void pnlMenu_Paint(object sender, PaintEventArgs e)
        {
        }
    }
}