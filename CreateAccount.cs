
using kopiStore.Service;
using Microsoft.Data.SqlClient;
using System;
using System.Windows.Forms;

namespace kopiStore
{
    public partial class CreateAccount : Form
    {
        public CreateAccount()
        {
            InitializeComponent();
        }

        private void CreateAccount_Load(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = true;
            txtRepeatPass.UseSystemPasswordChar = true;

            txtUserName.Focus();
        }

        private void btnSignUp_Click(object sender, EventArgs e)
        {
            string username = txtUserName.Text.Trim();
            string firstName = txtFName.Text.Trim();
            string lastName = txtLName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;
            string repeatPassword = txtRepeatPass.Text;

            // CHECK REQUIRED FIELDS
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(firstName) ||
                string.IsNullOrWhiteSpace(lastName) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(repeatPassword))
            {
                MessageBox.Show(
                    "Please fill in all required fields.",
                    "KopiStore",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // CHECK EMAIL
            if (!System.Text.RegularExpressions.Regex.IsMatch(
                email,
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show(
                    "Please enter a valid email address.",
                    "KopiStore",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtEmail.Focus();
                return;
            }

            // CHECK PASSWORD MATCH
            if (password != repeatPassword)
            {
                MessageBox.Show(
                    "Passwords do not match.",
                    "KopiStore",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtRepeatPass.Clear();
                txtRepeatPass.Focus();
                return;
            }

            // CHECK PASSWORD LENGTH
            if (password.Length < 6)
            {
                MessageBox.Show(
                    "Password must be at least 6 characters long.",
                    "KopiStore",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtPassword.Focus();
                return;
            }

            try
            {
                using (SqlConnection conn = DatabaseService.GetConnection())
                {
                    conn.Open();

                    // CHECK EXISTING USERNAME OR EMAIL
                    string checkQuery = @"
                        SELECT COUNT(*)
                        FROM dbo.Users
                        WHERE Username = @Username
                           OR Email = @Email";

                    using (SqlCommand checkCmd =
                        new SqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue(
                            "@Username", username);

                        checkCmd.Parameters.AddWithValue(
                            "@Email", email);

                        int existingUser = (int)checkCmd.ExecuteScalar();

                        if (existingUser > 0)
                        {
                            MessageBox.Show(
                                "Username or email is already registered.",
                                "KopiStore",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                            return;
                        }
                    }

                    // HASH PASSWORD
                    string passwordHash =
                        PasswordHasher.HashPassword(password);

                    // INSERT ACCOUNT
                    string insertQuery = @"
                        INSERT INTO dbo.Users
                        (
                            Username,
                            FirstName,
                            LastName,
                            Email,
                            PasswordHash,
                            CreatedAt,
                            IsActive
                        )
                        VALUES
                        (
                            @Username,
                            @FirstName,
                            @LastName,
                            @Email,
                            @PasswordHash,
                            GETDATE(),
                            1
                        )";

                    using (SqlCommand cmd =
                        new SqlCommand(insertQuery, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@Username", username);

                        cmd.Parameters.AddWithValue(
                            "@FirstName", firstName);

                        cmd.Parameters.AddWithValue(
                            "@LastName", lastName);

                        cmd.Parameters.AddWithValue(
                            "@Email", email);

                        cmd.Parameters.AddWithValue(
                            "@PasswordHash", passwordHash);

                        int result = cmd.ExecuteNonQuery();

                        if (result > 0)
                        {
                            MessageBox.Show(
                                "Account created successfully!",
                                "KopiStore",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                            ClearFields();

                            Login login = new Login();
                            login.Show();

                            this.Hide();
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    "Database error: " + ex.Message,
                    "KopiStore",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Something went wrong: " + ex.Message,
                    "KopiStore",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void ClearFields()
        {
            txtUserName.Clear();
            txtFName.Clear();
            txtLName.Clear();
            txtEmail.Clear();
            txtPassword.Clear();
            txtRepeatPass.Clear();
        }

        private void linkLogin_LinkClicked(
            object sender,
            LinkLabelLinkClickedEventArgs e)
        {
            Login login = new Login();
            login.Show();

            this.Hide();
        }
    }
}
