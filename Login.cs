using kopiStore.Service;
using Microsoft.Data.SqlClient;
using System;
using System.Windows.Forms;

namespace kopiStore
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        // ==========================================
        // FORM LOAD
        // ==========================================
        private void Login_Load(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = true;
            txtUsername.Focus();
        }

        // ==========================================
        // LOGIN BUTTON
        // ==========================================
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            // CHECK USERNAME
            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("Please enter your username.", "KopiStore",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            // CHECK PASSWORD
            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter your password.", "KopiStore",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            try
            {
                string firstName;
                int userId;                                  // NEW

                // ---- Look up the account and check the password ----
                using (SqlConnection conn = DatabaseService.GetConnection())
                {
                    conn.Open();

                    string query = @"
                        SELECT UserID, Username, FirstName, LastName, Email,
                               PasswordHash, IsActive
                        FROM dbo.Users
                        WHERE Username = @Username";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Username", username);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            // ACCOUNT DOES NOT EXIST
                            if (!reader.Read())
                            {
                                MessageBox.Show("Invalid username or password.", "KopiStore",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                txtPassword.Clear();
                                txtUsername.Focus();
                                return;
                            }

                            firstName = reader["FirstName"].ToString() ?? "";
                            userId = Convert.ToInt32(reader["UserID"]);   // NEW
                            string passwordHash = reader["PasswordHash"].ToString() ?? "";
                            bool isActive = Convert.ToBoolean(reader["IsActive"]);

                            // CHECK ACCOUNT STATUS
                            if (!isActive)
                            {
                                MessageBox.Show(
                                    "Your account is currently inactive. Please contact the administrator.",
                                    "KopiStore", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }

                            // VERIFY PASSWORD
                            bool isPasswordValid =
                                PasswordHasher.VerifyPassword(password, passwordHash);

                            if (!isPasswordValid)
                            {
                                MessageBox.Show("Invalid username or password.", "KopiStore",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                txtPassword.Clear();
                                txtPassword.Focus();
                                return;
                            }
                        }
                    }
                }
                // Connection is closed here, before any other form opens.

                // ---- LOGIN SUCCESSFUL: load the user's role ----
                Session.CurrentUser = UserRoleService.GetUserByUsername(username);

                MessageBox.Show(
                    "Welcome, " + firstName + "!  (" + Session.CurrentUser?.RoleName + ")",
                    "KopiStore", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Barista goes to the order/prep display.
                // Everyone else goes to the menu. Admin-only features are shown
                // inside MenuForm based on Session.IsInRole("Admin").
                Form nextForm;
                if (Session.IsInRole("Barista"))             // NEW
                    nextForm = new PrepDisplayForm(userId, firstName);
                else
                    nextForm = new MenuForm();

                this.Hide();
                nextForm.ShowDialog();

                // Back to the login screen after logout / closing the form
                Session.Logout();
                txtUsername.Clear();
                txtPassword.Clear();
                this.Show();
                txtUsername.Focus();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Unable to connect to the database.\n\n" + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An unexpected error occurred.\n\n" + ex.Message,
                    "KopiStore", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==========================================
        // FORGOT PASSWORD
        // ==========================================
        private void linkForgotPassword_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ForgotPassword forgotPassword = new ForgotPassword();
            this.Hide();
            forgotPassword.ShowDialog();
            this.Show();
        }

        // ==========================================
        // SIGN UP
        // ==========================================
        private void linkSignUp_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            CreateAccount createAccount = new CreateAccount();
            this.Hide();
            createAccount.ShowDialog();
            this.Show();
        }

        // ==========================================
        // PRESS ENTER TO LOGIN
        // ==========================================
        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnLogin.PerformClick();
                e.SuppressKeyPress = true;
            }
        }
    }
}