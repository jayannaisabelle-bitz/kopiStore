namespace kopiStore
{
    partial class ManageUsers
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlCard = new Panel();
            lblBrand = new Label();
            lblTitle = new Label();
            lblSubtitle = new Label();
            lblSearch = new Label();
            txtSearch = new TextBox();
            dgvUsers = new DataGridView();
            lblUserCaption = new Label();
            lblSelected = new Label();
            lblRoleCaption = new Label();
            cboRole = new ComboBox();
            btnSaveRole = new Button();
            btnToggleActive = new Button();
            btnClose = new Button();
            pnlCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            SuspendLayout();

            // ---------- Colors used (same as the login form) ----------
            //  Background  dark brown  (61, 40, 35)
            //  Card        cream       (255, 248, 231)
            //  Accent      brown       (111, 78, 55)

            // pnlCard
            pnlCard.BackColor = Color.FromArgb(255, 248, 231);
            pnlCard.Controls.Add(lblBrand);
            pnlCard.Controls.Add(lblTitle);
            pnlCard.Controls.Add(lblSubtitle);
            pnlCard.Controls.Add(lblSearch);
            pnlCard.Controls.Add(txtSearch);
            pnlCard.Controls.Add(dgvUsers);
            pnlCard.Controls.Add(lblUserCaption);
            pnlCard.Controls.Add(lblSelected);
            pnlCard.Controls.Add(lblRoleCaption);
            pnlCard.Controls.Add(cboRole);
            pnlCard.Controls.Add(btnSaveRole);
            pnlCard.Controls.Add(btnToggleActive);
            pnlCard.Controls.Add(btnClose);
            pnlCard.Location = new Point(60, 30);
            pnlCard.Name = "pnlCard";
            pnlCard.Size = new Size(760, 540);
            pnlCard.TabIndex = 0;

            // lblBrand
            lblBrand.AutoSize = true;
            lblBrand.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblBrand.ForeColor = Color.FromArgb(61, 40, 35);
            lblBrand.Location = new Point(28, 14);
            lblBrand.Name = "lblBrand";
            lblBrand.Text = "KOPISTORE";

            // lblTitle
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(111, 78, 55);
            lblTitle.Location = new Point(30, 58);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Manage Users";

            // lblSubtitle
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 10F);
            lblSubtitle.ForeColor = Color.FromArgb(111, 78, 55);
            lblSubtitle.Location = new Point(32, 94);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Text = "Choose a user, then change their role or active status";

            // lblSearch
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSearch.ForeColor = Color.FromArgb(61, 40, 35);
            lblSearch.Location = new Point(32, 128);
            lblSearch.Name = "lblSearch";
            lblSearch.Text = "Search";

            // txtSearch
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 11F);
            txtSearch.Location = new Point(32, 152);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Username, name or email";
            txtSearch.Size = new Size(696, 27);
            txtSearch.TabIndex = 1;
            txtSearch.TextChanged += txtSearch_TextChanged;

            // dgvUsers
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.AllowUserToDeleteRows = false;
            dgvUsers.AllowUserToResizeRows = false;
            dgvUsers.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(250, 242, 225)
            };
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsers.BackgroundColor = Color.White;
            dgvUsers.BorderStyle = BorderStyle.FixedSingle;
            dgvUsers.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvUsers.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvUsers.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(111, 78, 55),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                SelectionBackColor = Color.FromArgb(111, 78, 55),
                SelectionForeColor = Color.White,
                Padding = new Padding(4, 0, 0, 0)
            };
            dgvUsers.ColumnHeadersHeight = 36;
            dgvUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvUsers.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.White,
                ForeColor = Color.FromArgb(61, 40, 35),
                Font = new Font("Segoe UI", 10F),
                SelectionBackColor = Color.FromArgb(232, 213, 183),
                SelectionForeColor = Color.FromArgb(61, 40, 35),
                Padding = new Padding(4, 0, 0, 0)
            };
            dgvUsers.EnableHeadersVisualStyles = false;
            dgvUsers.GridColor = Color.FromArgb(222, 205, 180);
            dgvUsers.Location = new Point(32, 196);
            dgvUsers.Name = "dgvUsers";
            dgvUsers.ReadOnly = true;
            dgvUsers.RowHeadersVisible = false;
            dgvUsers.RowTemplate.Height = 30;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.Size = new Size(696, 226);
            dgvUsers.TabIndex = 2;
            dgvUsers.CellFormatting += dgvUsers_CellFormatting;
            dgvUsers.SelectionChanged += dgvUsers_SelectionChanged;

            // lblUserCaption
            lblUserCaption.AutoSize = true;
            lblUserCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblUserCaption.ForeColor = Color.FromArgb(61, 40, 35);
            lblUserCaption.Location = new Point(32, 440);
            lblUserCaption.Name = "lblUserCaption";
            lblUserCaption.Text = "Selected user";

            // lblSelected
            lblSelected.AutoSize = true;
            lblSelected.Font = new Font("Segoe UI", 11F);
            lblSelected.ForeColor = Color.FromArgb(111, 78, 55);
            lblSelected.Location = new Point(32, 466);
            lblSelected.Name = "lblSelected";
            lblSelected.Text = "Select a user";

            // lblRoleCaption
            lblRoleCaption.AutoSize = true;
            lblRoleCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblRoleCaption.ForeColor = Color.FromArgb(61, 40, 35);
            lblRoleCaption.Location = new Point(300, 440);
            lblRoleCaption.Name = "lblRoleCaption";
            lblRoleCaption.Text = "Role";

            // cboRole
            cboRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRole.FlatStyle = FlatStyle.Flat;
            cboRole.Font = new Font("Segoe UI", 11F);
            cboRole.Location = new Point(300, 462);
            cboRole.Name = "cboRole";
            cboRole.Size = new Size(210, 28);
            cboRole.TabIndex = 3;

            // btnSaveRole
            btnSaveRole.BackColor = Color.FromArgb(111, 78, 55);
            btnSaveRole.Cursor = Cursors.Hand;
            btnSaveRole.Enabled = false;
            btnSaveRole.FlatAppearance.BorderSize = 0;
            btnSaveRole.FlatStyle = FlatStyle.Flat;
            btnSaveRole.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnSaveRole.ForeColor = Color.White;
            btnSaveRole.Location = new Point(528, 456);
            btnSaveRole.Name = "btnSaveRole";
            btnSaveRole.Size = new Size(200, 40);
            btnSaveRole.TabIndex = 4;
            btnSaveRole.Text = "SAVE ROLE";
            btnSaveRole.UseVisualStyleBackColor = false;
            btnSaveRole.Click += btnSaveRole_Click;

            // btnToggleActive
            btnToggleActive.BackColor = Color.FromArgb(255, 248, 231);
            btnToggleActive.Cursor = Cursors.Hand;
            btnToggleActive.Enabled = false;
            btnToggleActive.FlatAppearance.BorderColor = Color.FromArgb(111, 78, 55);
            btnToggleActive.FlatAppearance.BorderSize = 1;
            btnToggleActive.FlatStyle = FlatStyle.Flat;
            btnToggleActive.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnToggleActive.ForeColor = Color.FromArgb(111, 78, 55);
            btnToggleActive.Location = new Point(528, 500);
            btnToggleActive.Name = "btnToggleActive";
            btnToggleActive.Size = new Size(200, 30);
            btnToggleActive.TabIndex = 5;
            btnToggleActive.Text = "Deactivate";
            btnToggleActive.UseVisualStyleBackColor = false;
            btnToggleActive.Click += btnToggleActive_Click;

            // btnClose
            btnClose.BackColor = Color.FromArgb(255, 248, 231);
            btnClose.Cursor = Cursors.Hand;
            btnClose.FlatAppearance.BorderColor = Color.FromArgb(111, 78, 55);
            btnClose.FlatAppearance.BorderSize = 1;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnClose.ForeColor = Color.FromArgb(111, 78, 55);
            btnClose.Location = new Point(32, 496);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(110, 30);
            btnClose.TabIndex = 6;
            btnClose.Text = "CLOSE";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;

            // ManageUsers (the form)
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(61, 40, 35);
            ClientSize = new Size(880, 600);
            Controls.Add(pnlCard);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "ManageUsers";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "KopiStore - Manage Users";
            Load += ManageUsers_Load;
            pnlCard.ResumeLayout(false);
            pnlCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlCard;
        private Label lblBrand;
        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblSearch;
        private TextBox txtSearch;
        private DataGridView dgvUsers;
        private Label lblUserCaption;
        private Label lblSelected;
        private Label lblRoleCaption;
        private ComboBox cboRole;
        private Button btnSaveRole;
        private Button btnToggleActive;
        private Button btnClose;
    }
}