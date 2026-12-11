namespace kopiStore
{
    partial class Login
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlLogin;
        private Label lblLogo;
        private Label lblWelcome;
        private Label lblSubtitle;

        private Label lblUsername;
        private TextBox txtUsername;

        private Label lblPassword;
        private TextBox txtPassword;

        private LinkLabel linkForgotPassword;
        private Button btnLogin;

        private Label lblNoAccount;
        private LinkLabel linkSignUp;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            this.pnlLogin = new Panel();
            this.lblLogo = new Label();
            this.lblWelcome = new Label();
            this.lblSubtitle = new Label();

            this.lblUsername = new Label();
            this.txtUsername = new TextBox();

            this.lblPassword = new Label();
            this.txtPassword = new TextBox();

            this.linkForgotPassword = new LinkLabel();
            this.btnLogin = new Button();

            this.lblNoAccount = new Label();
            this.linkSignUp = new LinkLabel();

            this.pnlLogin.SuspendLayout();
            this.SuspendLayout();

            // =========================================================
            // LOGIN FORM
            // =========================================================

            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;

            this.BackColor = Color.FromArgb(62, 39, 35);

            this.ClientSize = new Size(900, 600);

            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = true;

            this.Name = "Login";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "KopiStore - Login";

            this.Load += new System.EventHandler(this.Login_Load);

            // =========================================================
            // LOGIN PANEL
            // =========================================================

            this.pnlLogin.BackColor = Color.FromArgb(255, 248, 231);

            this.pnlLogin.Location = new Point(265, 55);
            this.pnlLogin.Name = "pnlLogin";
            this.pnlLogin.Size = new Size(370, 490);

            this.pnlLogin.TabIndex = 0;

            // =========================================================
            // LOGO
            // =========================================================

            this.lblLogo.AutoSize = false;

            this.lblLogo.Font = new Font(
                "Segoe UI",
                24F,
                FontStyle.Bold,
                GraphicsUnit.Point);

            this.lblLogo.ForeColor = Color.FromArgb(62, 39, 35);

            this.lblLogo.Location = new Point(20, 25);
            this.lblLogo.Name = "lblLogo";

            this.lblLogo.Size = new Size(330, 55);

            this.lblLogo.TabIndex = 0;
            this.lblLogo.Text = "☕ KOPISTORE";
            this.lblLogo.TextAlign = ContentAlignment.MiddleCenter;

            // =========================================================
            // WELCOME
            // =========================================================

            this.lblWelcome.AutoSize = false;

            this.lblWelcome.Font = new Font(
                "Segoe UI",
                18F,
                FontStyle.Bold,
                GraphicsUnit.Point);

            this.lblWelcome.ForeColor = Color.FromArgb(111, 78, 55);

            this.lblWelcome.Location = new Point(20, 85);
            this.lblWelcome.Name = "lblWelcome";

            this.lblWelcome.Size = new Size(330, 40);

            this.lblWelcome.TabIndex = 1;
            this.lblWelcome.Text = "Welcome Back!";
            this.lblWelcome.TextAlign = ContentAlignment.MiddleCenter;

            // =========================================================
            // SUBTITLE
            // =========================================================

            this.lblSubtitle.AutoSize = false;

            this.lblSubtitle.Font = new Font(
                "Segoe UI",
                9.5F,
                FontStyle.Regular,
                GraphicsUnit.Point);

            this.lblSubtitle.ForeColor = Color.FromArgb(120, 100, 90);

            this.lblSubtitle.Location = new Point(20, 123);
            this.lblSubtitle.Name = "lblSubtitle";

            this.lblSubtitle.Size = new Size(330, 35);

            this.lblSubtitle.TabIndex = 2;
            this.lblSubtitle.Text = "Sign in to continue to your KopiStore account";
            this.lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;

            // =========================================================
            // USERNAME LABEL
            // =========================================================

            this.lblUsername.AutoSize = true;

            this.lblUsername.Font = new Font(
                "Segoe UI",
                9.5F,
                FontStyle.Bold,
                GraphicsUnit.Point);

            this.lblUsername.ForeColor = Color.FromArgb(62, 39, 35);

            this.lblUsername.Location = new Point(35, 175);
            this.lblUsername.Name = "lblUsername";

            this.lblUsername.Size = new Size(78, 21);

            this.lblUsername.TabIndex = 3;
            this.lblUsername.Text = "Username";

            // =========================================================
            // USERNAME TEXTBOX
            // =========================================================

            this.txtUsername.BackColor = Color.White;

            this.txtUsername.BorderStyle = BorderStyle.FixedSingle;

            this.txtUsername.Font = new Font(
                "Segoe UI",
                11F,
                FontStyle.Regular,
                GraphicsUnit.Point);

            this.txtUsername.ForeColor = Color.FromArgb(62, 39, 35);

            this.txtUsername.Location = new Point(35, 201);
            this.txtUsername.Name = "txtUsername";

            this.txtUsername.Size = new Size(300, 32);

            this.txtUsername.TabIndex = 4;

            // =========================================================
            // PASSWORD LABEL
            // =========================================================

            this.lblPassword.AutoSize = true;

            this.lblPassword.Font = new Font(
                "Segoe UI",
                9.5F,
                FontStyle.Bold,
                GraphicsUnit.Point);

            this.lblPassword.ForeColor = Color.FromArgb(62, 39, 35);

            this.lblPassword.Location = new Point(35, 247);
            this.lblPassword.Name = "lblPassword";

            this.lblPassword.Size = new Size(74, 21);

            this.lblPassword.TabIndex = 5;
            this.lblPassword.Text = "Password";

            // =========================================================
            // PASSWORD TEXTBOX
            // =========================================================

            this.txtPassword.BackColor = Color.White;

            this.txtPassword.BorderStyle = BorderStyle.FixedSingle;

            this.txtPassword.Font = new Font(
                "Segoe UI",
                11F,
                FontStyle.Regular,
                GraphicsUnit.Point);

            this.txtPassword.ForeColor = Color.FromArgb(62, 39, 35);

            this.txtPassword.Location = new Point(35, 273);
            this.txtPassword.Name = "txtPassword";

            this.txtPassword.Size = new Size(300, 32);

            this.txtPassword.TabIndex = 6;

            this.txtPassword.UseSystemPasswordChar = true;

            this.txtPassword.KeyDown += new KeyEventHandler(
                this.txtPassword_KeyDown);

            // =========================================================
            // FORGOT PASSWORD
            // =========================================================

            this.linkForgotPassword.ActiveLinkColor =
                Color.FromArgb(111, 78, 55);

            this.linkForgotPassword.AutoSize = true;

            this.linkForgotPassword.Font = new Font(
                "Segoe UI",
                9F,
                FontStyle.Regular,
                GraphicsUnit.Point);

            this.linkForgotPassword.LinkColor =
                Color.FromArgb(111, 78, 55);

            this.linkForgotPassword.Location = new Point(214, 315);

            this.linkForgotPassword.Name =
                "linkForgotPassword";

            this.linkForgotPassword.Size =
                new Size(121, 20);

            this.linkForgotPassword.TabIndex = 7;

            this.linkForgotPassword.TabStop = true;

            this.linkForgotPassword.Text =
                "Forgot Password?";

            this.linkForgotPassword.TextAlign =
                ContentAlignment.MiddleRight;

            this.linkForgotPassword.VisitedLinkColor =
                Color.FromArgb(111, 78, 55);

            this.linkForgotPassword.LinkClicked +=
                new LinkLabelLinkClickedEventHandler(
                    this.linkForgotPassword_LinkClicked);

            // =========================================================
            // LOGIN BUTTON
            // =========================================================

            this.btnLogin.BackColor =
                Color.FromArgb(111, 78, 55);

            this.btnLogin.Cursor =
                Cursors.Hand;

            this.btnLogin.FlatAppearance.BorderSize = 0;

            this.btnLogin.FlatStyle =
                FlatStyle.Flat;

            this.btnLogin.Font = new Font(
                "Segoe UI",
                11F,
                FontStyle.Bold,
                GraphicsUnit.Point);

            this.btnLogin.ForeColor = Color.White;

            this.btnLogin.Location =
                new Point(35, 350);

            this.btnLogin.Name =
                "btnLogin";

            this.btnLogin.Size =
                new Size(300, 45);

            this.btnLogin.TabIndex = 8;

            this.btnLogin.Text =
                "LOGIN  ☕";

            this.btnLogin.UseVisualStyleBackColor =
                false;

            this.btnLogin.Click +=
                new EventHandler(this.btnLogin_Click);

            // =========================================================
            // NO ACCOUNT LABEL
            // =========================================================

            this.lblNoAccount.AutoSize = false;

            this.lblNoAccount.Font = new Font(
                "Segoe UI",
                9F,
                FontStyle.Regular,
                GraphicsUnit.Point);

            this.lblNoAccount.ForeColor =
                Color.FromArgb(120, 100, 90);

            this.lblNoAccount.Location =
                new Point(55, 416);

            this.lblNoAccount.Name =
                "lblNoAccount";

            this.lblNoAccount.Size =
                new Size(180, 25);

            this.lblNoAccount.TabIndex = 9;

            this.lblNoAccount.Text =
                "Don't have an account?";

            this.lblNoAccount.TextAlign =
                ContentAlignment.MiddleRight;

            // =========================================================
            // SIGN UP LINK
            // =========================================================

            this.linkSignUp.ActiveLinkColor =
                Color.FromArgb(62, 39, 35);

            this.linkSignUp.AutoSize = false;

            this.linkSignUp.Font = new Font(
                "Segoe UI",
                9F,
                FontStyle.Bold,
                GraphicsUnit.Point);

            this.linkSignUp.LinkColor =
                Color.FromArgb(111, 78, 55);

            this.linkSignUp.Location =
                new Point(235, 416);

            this.linkSignUp.Name =
                "linkSignUp";

            this.linkSignUp.Size =
                new Size(70, 25);

            this.linkSignUp.TabIndex = 10;

            this.linkSignUp.TabStop = true;

            this.linkSignUp.Text =
                "Sign Up";

            this.linkSignUp.TextAlign =
                ContentAlignment.MiddleLeft;

            this.linkSignUp.VisitedLinkColor =
                Color.FromArgb(111, 78, 55);

            this.linkSignUp.LinkClicked +=
                new LinkLabelLinkClickedEventHandler(
                    this.linkSignUp_LinkClicked);

            // =========================================================
            // ADD CONTROLS TO PANEL
            // =========================================================

            this.pnlLogin.Controls.Add(this.lblLogo);
            this.pnlLogin.Controls.Add(this.lblWelcome);
            this.pnlLogin.Controls.Add(this.lblSubtitle);

            this.pnlLogin.Controls.Add(this.lblUsername);
            this.pnlLogin.Controls.Add(this.txtUsername);

            this.pnlLogin.Controls.Add(this.lblPassword);
            this.pnlLogin.Controls.Add(this.txtPassword);

            this.pnlLogin.Controls.Add(this.linkForgotPassword);
            this.pnlLogin.Controls.Add(this.btnLogin);

            this.pnlLogin.Controls.Add(this.lblNoAccount);
            this.pnlLogin.Controls.Add(this.linkSignUp);

            // =========================================================
            // ADD PANEL TO FORM
            // =========================================================

            this.Controls.Add(this.pnlLogin);

            this.pnlLogin.ResumeLayout(false);
            this.pnlLogin.PerformLayout();

            this.ResumeLayout(false);
        }
    }
}