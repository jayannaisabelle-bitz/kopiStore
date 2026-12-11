using System;
using System.Windows.Forms;

namespace kopiStore
{
    public partial class ForgotPassword : Form
    {
        public ForgotPassword()
        {
            InitializeComponent();
        }

        private void ForgotPassword_Load(object sender, EventArgs e)
        {
            txtNewPassword.UseSystemPasswordChar = true;
            txtConfirmPassword.UseSystemPasswordChar = true;

            txtUsername.Focus();
        }

        private void btnResetPassword_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string newPassword = txtNewPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            // ==========================================
            // CHECK USERNAME / EMAIL
            // ==========================================

            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show(
                    "Please enter your username or email.",
                    "KopiStore",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtUsername.Focus();
                return;
            }

            // ==========================================
            // CHECK NEW PASSWORD
            // ==========================================

            if (string.IsNullOrWhiteSpace(newPassword))
            {
                MessageBox.Show(
                    "Please enter your new password.",
                    "KopiStore",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtNewPassword.Focus();
                return;
            }

            // ==========================================
            // CHECK CONFIRM PASSWORD
            // ==========================================

            if (string.IsNullOrWhiteSpace(confirmPassword))
            {
                MessageBox.Show(
                    "Please confirm your new password.",
                    "KopiStore",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtConfirmPassword.Focus();
                return;
            }

            // ==========================================
            // PASSWORD LENGTH
            // ==========================================

            if (newPassword.Length < 6)
            {
                MessageBox.Show(
                    "Password must be at least 6 characters long.",
                    "KopiStore",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtNewPassword.Focus();
                return;
            }

            // ==========================================
            // CHECK PASSWORD MATCH
            // ==========================================

            if (newPassword != confirmPassword)
            {
                MessageBox.Show(
                    "Passwords do not match.",
                    "KopiStore",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtConfirmPassword.Clear();
                txtConfirmPassword.Focus();

                return;
            }

            // ==========================================
            // DATABASE PASSWORD RESET WILL GO HERE
            // ==========================================

            MessageBox.Show(
                "Password reset successfully!",
                "KopiStore",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            // ==========================================
            // RETURN TO LOGIN
            // ==========================================

            Login login = new Login();

            login.Show();

            this.Hide();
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