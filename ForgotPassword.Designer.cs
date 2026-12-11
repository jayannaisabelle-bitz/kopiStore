namespace kopiStore
{
    partial class ForgotPassword
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        // Main panel
        private Panel pnlForgotPassword;

        // Header
        private Label lblLogo;
        private Label lblTitle;
        private Label lblSubtitle;

        // Username / Email
        private Label lblUsername;
        private TextBox txtUsername;

        // New Password
        private Label lblNewPassword;
        private TextBox txtNewPassword;

        // Confirm Password
        private Label lblConfirmPassword;
        private TextBox txtConfirmPassword;

        // Reset button
        private Button btnResetPassword;

        // Back to login
        private Label lblRemember;
        private LinkLabel linkLogin;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">
        /// true if managed resources should be disposed;
        /// otherwise, false.
        /// </param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support -
        /// do not modify the contents of this method
        /// with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            pnlForgotPassword = new Panel();

            lblLogo = new Label();
            lblTitle = new Label();
            lblSubtitle = new Label();

            lblUsername = new Label();
            txtUsername = new TextBox();

            lblNewPassword = new Label();
            txtNewPassword = new TextBox();

            lblConfirmPassword = new Label();
            txtConfirmPassword = new TextBox();

            btnResetPassword = new Button();

            lblRemember = new Label();
            linkLogin = new LinkLabel();

            pnlForgotPassword.SuspendLayout();
            SuspendLayout();

            // =====================================================
            // pnlForgotPassword
            // =====================================================

            pnlForgotPassword.BackColor =
                Color.FromArgb(255, 248, 231);

            pnlForgotPassword.Location =
                new Point(215, 50);

            pnlForgotPassword.Name =
                "pnlForgotPassword";

            pnlForgotPassword.Size =
                new Size(370, 350);

            pnlForgotPassword.TabIndex = 0;

            // =====================================================
            // lblLogo
            // =====================================================

            lblLogo.Font = new Font(
                "Segoe UI",
                21F,
                FontStyle.Bold,
                GraphicsUnit.Point);

            lblLogo.ForeColor =
                Color.FromArgb(62, 39, 35);

            lblLogo.Location =
                new Point(20, 15);

            lblLogo.Name =
                "lblLogo";

            lblLogo.Size =
                new Size(330, 40);

            lblLogo.TabIndex = 0;

            lblLogo.Text =
                "☕ KOPISTORE";

            lblLogo.TextAlign =
                ContentAlignment.MiddleCenter;

            // =====================================================
            // lblTitle
            // =====================================================

            lblTitle.Font = new Font(
                "Segoe UI",
                16F,
                FontStyle.Bold,
                GraphicsUnit.Point);

            lblTitle.ForeColor =
                Color.FromArgb(111, 78, 55);

            lblTitle.Location =
                new Point(20, 55);

            lblTitle.Name =
                "lblTitle";

            lblTitle.Size =
                new Size(330, 35);

            lblTitle.TabIndex = 1;

            lblTitle.Text =
                "Forgot Password?";

            lblTitle.TextAlign =
                ContentAlignment.MiddleCenter;

            // =====================================================
            // lblSubtitle
            // =====================================================

            lblSubtitle.Font = new Font(
                "Segoe UI",
                8.5F,
                FontStyle.Regular,
                GraphicsUnit.Point);

            lblSubtitle.ForeColor =
                Color.FromArgb(120, 100, 90);

            lblSubtitle.Location =
                new Point(25, 90);

            lblSubtitle.Name =
                "lblSubtitle";

            lblSubtitle.Size =
                new Size(320, 35);

            lblSubtitle.TabIndex = 2;

            lblSubtitle.Text =
                "Enter your account details to reset your password.";

            lblSubtitle.TextAlign =
                ContentAlignment.MiddleCenter;

            // =====================================================
            // lblUsername
            // =====================================================

            lblUsername.AutoSize = true;

            lblUsername.Font = new Font(
                "Segoe UI",
                8.5F,
                FontStyle.Bold,
                GraphicsUnit.Point);

            lblUsername.ForeColor =
                Color.FromArgb(62, 39, 35);

            lblUsername.Location =
                new Point(25, 130);

            lblUsername.Name =
                "lblUsername";

            lblUsername.Size =
                new Size(91, 15);

            lblUsername.TabIndex = 3;

            lblUsername.Text =
                "Username / Email";

            // =====================================================
            // txtUsername
            // =====================================================

            txtUsername.BackColor =
                Color.White;

            txtUsername.BorderStyle =
                BorderStyle.FixedSingle;

            txtUsername.Font = new Font(
                "Segoe UI",
                9.5F,
                FontStyle.Regular,
                GraphicsUnit.Point);

            txtUsername.ForeColor =
                Color.FromArgb(62, 39, 35);

            txtUsername.Location =
                new Point(25, 149);

            txtUsername.Name =
                "txtUsername";

            txtUsername.Size =
                new Size(320, 24);

            txtUsername.TabIndex = 4;

            // =====================================================
            // lblNewPassword
            // =====================================================

            lblNewPassword.AutoSize = true;

            lblNewPassword.Font = new Font(
                "Segoe UI",
                8.5F,
                FontStyle.Bold,
                GraphicsUnit.Point);

            lblNewPassword.ForeColor =
                Color.FromArgb(62, 39, 35);

            lblNewPassword.Location =
                new Point(25, 182);

            lblNewPassword.Name =
                "lblNewPassword";

            lblNewPassword.Size =
                new Size(85, 15);

            lblNewPassword.TabIndex = 5;

            lblNewPassword.Text =
                "New Password";

            // =====================================================
            // txtNewPassword
            // =====================================================

            txtNewPassword.BackColor =
                Color.White;

            txtNewPassword.BorderStyle =
                BorderStyle.FixedSingle;

            txtNewPassword.Font = new Font(
                "Segoe UI",
                9.5F,
                FontStyle.Regular,
                GraphicsUnit.Point);

            txtNewPassword.ForeColor =
                Color.FromArgb(62, 39, 35);

            txtNewPassword.Location =
                new Point(25, 201);

            txtNewPassword.Name =
                "txtNewPassword";

            txtNewPassword.Size =
                new Size(320, 24);

            txtNewPassword.TabIndex = 6;

            txtNewPassword.UseSystemPasswordChar =
                true;

            // =====================================================
            // lblConfirmPassword
            // =====================================================

            lblConfirmPassword.AutoSize = true;

            lblConfirmPassword.Font = new Font(
                "Segoe UI",
                8.5F,
                FontStyle.Bold,
                GraphicsUnit.Point);

            lblConfirmPassword.ForeColor =
                Color.FromArgb(62, 39, 35);

            lblConfirmPassword.Location =
                new Point(25, 234);

            lblConfirmPassword.Name =
                "lblConfirmPassword";

            lblConfirmPassword.Size =
                new Size(105, 15);

            lblConfirmPassword.TabIndex = 7;

            lblConfirmPassword.Text =
                "Confirm Password";

            // =====================================================
            // txtConfirmPassword
            // =====================================================

            txtConfirmPassword.BackColor =
                Color.White;

            txtConfirmPassword.BorderStyle =
                BorderStyle.FixedSingle;

            txtConfirmPassword.Font = new Font(
                "Segoe UI",
                9.5F,
                FontStyle.Regular,
                GraphicsUnit.Point);

            txtConfirmPassword.ForeColor =
                Color.FromArgb(62, 39, 35);

            txtConfirmPassword.Location =
                new Point(25, 253);

            txtConfirmPassword.Name =
                "txtConfirmPassword";

            txtConfirmPassword.Size =
                new Size(320, 24);

            txtConfirmPassword.TabIndex = 8;

            txtConfirmPassword.UseSystemPasswordChar =
                true;

            // =====================================================
            // btnResetPassword
            // =====================================================

            btnResetPassword.BackColor =
                Color.FromArgb(111, 78, 55);

            btnResetPassword.Cursor =
                Cursors.Hand;

            btnResetPassword.FlatAppearance.BorderSize =
                0;

            btnResetPassword.FlatStyle =
                FlatStyle.Flat;

            btnResetPassword.Font = new Font(
                "Segoe UI",
                10F,
                FontStyle.Bold,
                GraphicsUnit.Point);

            btnResetPassword.ForeColor =
                Color.White;

            btnResetPassword.Location =
                new Point(25, 290);

            btnResetPassword.Name =
                "btnResetPassword";

            btnResetPassword.Size =
                new Size(320, 38);

            btnResetPassword.TabIndex = 9;

            btnResetPassword.Text =
                "RESET PASSWORD  ☕";

            btnResetPassword.UseVisualStyleBackColor =
                false;

            btnResetPassword.Click +=
                btnResetPassword_Click;

            // =====================================================
            // lblRemember
            // =====================================================

            lblRemember.Font = new Font(
                "Segoe UI",
                8.5F,
                FontStyle.Regular,
                GraphicsUnit.Point);

            lblRemember.ForeColor =
                Color.FromArgb(120, 100, 90);

            lblRemember.Location =
                new Point(65, 330);

            lblRemember.Name =
                "lblRemember";

            lblRemember.Size =
                new Size(165, 20);

            lblRemember.TabIndex = 10;

            lblRemember.Text =
                "Remember your password?";

            lblRemember.TextAlign =
                ContentAlignment.MiddleRight;

            // =====================================================
            // linkLogin
            // =====================================================

            linkLogin.Font = new Font(
                "Segoe UI",
                8.5F,
                FontStyle.Bold,
                GraphicsUnit.Point);

            linkLogin.LinkColor =
                Color.FromArgb(111, 78, 55);

            linkLogin.ActiveLinkColor =
                Color.FromArgb(62, 39, 35);

            linkLogin.Location =
                new Point(235, 330);

            linkLogin.Name =
                "linkLogin";

            linkLogin.Size =
                new Size(55, 20);

            linkLogin.TabIndex = 11;

            linkLogin.TabStop = true;

            linkLogin.Text =
                "Login";

            linkLogin.TextAlign =
                ContentAlignment.MiddleLeft;

            linkLogin.LinkClicked +=
                linkLogin_LinkClicked;

            // =====================================================
            // Add controls to panel
            // =====================================================

            pnlForgotPassword.Controls.Add(lblLogo);
            pnlForgotPassword.Controls.Add(lblTitle);
            pnlForgotPassword.Controls.Add(lblSubtitle);

            pnlForgotPassword.Controls.Add(lblUsername);
            pnlForgotPassword.Controls.Add(txtUsername);

            pnlForgotPassword.Controls.Add(lblNewPassword);
            pnlForgotPassword.Controls.Add(txtNewPassword);

            pnlForgotPassword.Controls.Add(lblConfirmPassword);
            pnlForgotPassword.Controls.Add(txtConfirmPassword);

            pnlForgotPassword.Controls.Add(btnResetPassword);

            pnlForgotPassword.Controls.Add(lblRemember);
            pnlForgotPassword.Controls.Add(linkLogin);

            // =====================================================
            // ForgotPassword Form
            // =====================================================

            AutoScaleDimensions =
                new SizeF(7F, 15F);

            AutoScaleMode =
                AutoScaleMode.Font;

            BackColor =
                Color.FromArgb(62, 39, 35);

            ClientSize =
                new Size(800, 450);

            Controls.Add(pnlForgotPassword);

            FormBorderStyle =
                FormBorderStyle.FixedSingle;

            MaximizeBox =
                false;

            MinimizeBox =
                true;

            Name =
                "ForgotPassword";

            StartPosition =
                FormStartPosition.CenterScreen;

            Text =
                "KopiStore - Forgot Password";

            Load +=
                ForgotPassword_Load;

            pnlForgotPassword.ResumeLayout(false);
            pnlForgotPassword.PerformLayout();

            ResumeLayout(false);
        }

        #endregion
    }
}