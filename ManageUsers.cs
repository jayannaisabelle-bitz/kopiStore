using kopiStore.Service;
using System.Data;

namespace kopiStore
{
    public partial class ManageUsers : Form
    {
        private bool _loading;   // blocks SelectionChanged while the grid is being rebound

        public ManageUsers()
        {
            InitializeComponent();
        }

        private void ManageUsers_Load(object sender, EventArgs e)
        {
            // Only Admins may open this screen
            if (!Session.IsInRole("Admin"))
            {
                MessageBox.Show("Only admins can manage users.", "KopiStore",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                BeginInvoke(new Action(Close));   // safer than Close() inside Load
                return;
            }

            dgvUsers.AutoGenerateColumns = true;
            dgvUsers.ReadOnly = true;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.MultiSelect = false;
            dgvUsers.AllowUserToAddRows = false;

            cboRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRole.DataSource = UserRoleService.GetRoles();
            cboRole.DisplayMember = "RoleName";
            cboRole.ValueMember = "RoleID";

            LoadUsers();
        }

        // ------------------------------------------------------------------
        //  Grid + selection
        // ------------------------------------------------------------------

        private void LoadUsers()
        {
            _loading = true;
            try
            {
                dgvUsers.DataSource = UserRoleService.GetUsers(txtSearch.Text.Trim());

                foreach (var col in new[] { "RoleID", "UserID" })
                    if (dgvUsers.Columns.Contains(col)) dgvUsers.Columns[col].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
            finally
            {
                _loading = false;
            }

            UpdateSelectionUi();
        }

        /// <summary>Syncs label, role combo and buttons with the highlighted row.</summary>
        private void UpdateSelectionUi()
        {
            var row = dgvUsers.CurrentRow;
            bool hasRow = row != null
                          && dgvUsers.Columns.Contains("UserID")
                          && row.Cells["UserID"].Value != null
                          && row.Cells["UserID"].Value != DBNull.Value;

            btnSaveRole.Enabled = hasRow;
            btnToggleActive.Enabled = hasRow;

            if (!hasRow)
            {
                lblSelected.Text = "Select a user";
                btnToggleActive.Text = "Deactivate";
                return;
            }

            lblSelected.Text = row!.Cells["Username"].Value?.ToString() ?? "";

            var roleVal = row.Cells["RoleID"].Value;
            if (roleVal != null && roleVal != DBNull.Value)
                cboRole.SelectedValue = Convert.ToInt32(roleVal);

            bool isActive = false;
            if (dgvUsers.Columns.Contains("IsActive"))
            {
                var a = row.Cells["IsActive"].Value;
                isActive = a != null && a != DBNull.Value && Convert.ToBoolean(a);
            }
            btnToggleActive.Text = isActive ? "Deactivate" : "Reactivate";
        }

        private int? SelectedUserId()
        {
            var v = dgvUsers.CurrentRow?.Cells["UserID"].Value;
            return v == null || v == DBNull.Value ? null : Convert.ToInt32(v);
        }

        private void txtSearch_TextChanged(object sender, EventArgs e) => LoadUsers();

        private void dgvUsers_SelectionChanged(object sender, EventArgs e)
        {
            if (_loading) return;
            UpdateSelectionUi();
        }

        /// <summary>Grays out deactivated users.</summary>
        private void dgvUsers_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || !dgvUsers.Columns.Contains("IsActive")) return;

            var v = dgvUsers.Rows[e.RowIndex].Cells["IsActive"].Value;
            if (v != null && v != DBNull.Value && !Convert.ToBoolean(v))
                e.CellStyle.ForeColor = Color.Gray;
        }

        // ------------------------------------------------------------------
        //  Actions
        // ------------------------------------------------------------------

        private void btnSaveRole_Click(object sender, EventArgs e)
        {
            if (SelectedUserId() is not int userId || cboRole.SelectedValue == null) return;
            int roleId = Convert.ToInt32(cboRole.SelectedValue);

            try
            {
                string? error = UserRoleService.UpdateRole(userId, roleId, Session.CurrentUser!.UserID);
                if (error != null)
                {
                    MessageBox.Show(error, "KopiStore", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show("Role updated.", "KopiStore", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        private void btnToggleActive_Click(object sender, EventArgs e)
        {
            if (SelectedUserId() is not int userId) return;

            bool makeActive = btnToggleActive.Text == "Reactivate";
            string action = makeActive ? "reactivate" : "deactivate";

            if (MessageBox.Show($"Are you sure you want to {action} '{lblSelected.Text}'?",
                    "KopiStore", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                string? error = UserRoleService.SetActive(userId, makeActive, Session.CurrentUser!.UserID);
                if (error != null)
                {
                    MessageBox.Show(error, "KopiStore", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                LoadUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        private void btnClose_Click(object sender, EventArgs e) => Close();
    }
}

/* ===== After a successful login, add this to your Login form's button click =====

   var user = UserRoleService.GetUserByUsername(txtUsername.Text.Trim());
   if (user == null)
   {
       MessageBox.Show("Account not found or deactivated.");
       return;
   }
   Session.CurrentUser = user;

   Form next = user.RoleName switch
   {
       "Admin" => new ManageUsers(),      // or your admin dashboard
       "Staff" => new YourStaffForm(),    // replace with your real form names
       _       => new YourCustomerForm()
   };
   Hide();
   next.ShowDialog();
   Show();

   ===== To hide features by role anywhere in the app =====

   btnManageUsers.Visible = Session.IsInRole("Admin");
   btnEditMenu.Visible    = Session.IsInRole("Admin", "Staff");
*/