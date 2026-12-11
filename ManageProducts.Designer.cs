namespace kopiStore
{
    partial class ManageProducts
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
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
            dgvProducts = new DataGridView();
            lblNameCaption = new Label();
            txtName = new TextBox();
            lblCategoryCaption = new Label();
            cboCategory = new ComboBox();
            lblPriceCaption = new Label();
            nudPrice = new NumericUpDown();
            btnNew = new Button();
            btnSave = new Button();
            btnToggleAvailable = new Button();
            btnClose = new Button();
            pnlCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPrice).BeginInit();
            SuspendLayout();

            // Colors (same as Manage Users): dark brown (61,40,35), cream (255,248,231), brown (111,78,55)

            // pnlCard
            pnlCard.BackColor = Color.FromArgb(255, 248, 231);
            pnlCard.Controls.Add(lblBrand);
            pnlCard.Controls.Add(lblTitle);
            pnlCard.Controls.Add(lblSubtitle);
            pnlCard.Controls.Add(lblSearch);
            pnlCard.Controls.Add(txtSearch);
            pnlCard.Controls.Add(dgvProducts);
            pnlCard.Controls.Add(lblNameCaption);
            pnlCard.Controls.Add(txtName);
            pnlCard.Controls.Add(lblCategoryCaption);
            pnlCard.Controls.Add(cboCategory);
            pnlCard.Controls.Add(lblPriceCaption);
            pnlCard.Controls.Add(nudPrice);
            pnlCard.Controls.Add(btnNew);
            pnlCard.Controls.Add(btnSave);
            pnlCard.Controls.Add(btnToggleAvailable);
            pnlCard.Controls.Add(btnClose);
            pnlCard.Location = new Point(60, 30);
            pnlCard.Name = "pnlCard";
            pnlCard.Size = new Size(760, 590);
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
            lblTitle.Text = "Manage Products";

            // lblSubtitle
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 10F);
            lblSubtitle.ForeColor = Color.FromArgb(111, 78, 55);
            lblSubtitle.Location = new Point(32, 94);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Text = "Choose an item to edit its name, category or price, or add a new one";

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
            txtSearch.PlaceholderText = "Item name or category";
            txtSearch.Size = new Size(696, 27);
            txtSearch.TabIndex = 1;
            txtSearch.TextChanged += txtSearch_TextChanged;

            // dgvProducts
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AllowUserToDeleteRows = false;
            dgvProducts.AllowUserToResizeRows = false;
            dgvProducts.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(250, 242, 225)
            };
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.BackgroundColor = Color.White;
            dgvProducts.BorderStyle = BorderStyle.FixedSingle;
            dgvProducts.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvProducts.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvProducts.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(111, 78, 55),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                SelectionBackColor = Color.FromArgb(111, 78, 55),
                SelectionForeColor = Color.White,
                Padding = new Padding(4, 0, 0, 0)
            };
            dgvProducts.ColumnHeadersHeight = 36;
            dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvProducts.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.White,
                ForeColor = Color.FromArgb(61, 40, 35),
                Font = new Font("Segoe UI", 10F),
                SelectionBackColor = Color.FromArgb(232, 213, 183),
                SelectionForeColor = Color.FromArgb(61, 40, 35),
                Padding = new Padding(4, 0, 0, 0)
            };
            dgvProducts.EnableHeadersVisualStyles = false;
            dgvProducts.GridColor = Color.FromArgb(222, 205, 180);
            dgvProducts.Location = new Point(32, 196);
            dgvProducts.MultiSelect = false;
            dgvProducts.Name = "dgvProducts";
            dgvProducts.ReadOnly = true;
            dgvProducts.RowHeadersVisible = false;
            dgvProducts.RowTemplate.Height = 30;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.Size = new Size(696, 214);
            dgvProducts.TabIndex = 2;
            dgvProducts.SelectionChanged += dgvProducts_SelectionChanged;

            // lblNameCaption
            lblNameCaption.AutoSize = true;
            lblNameCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblNameCaption.ForeColor = Color.FromArgb(61, 40, 35);
            lblNameCaption.Location = new Point(32, 428);
            lblNameCaption.Name = "lblNameCaption";
            lblNameCaption.Text = "Item name";

            // txtName
            txtName.BorderStyle = BorderStyle.FixedSingle;
            txtName.Font = new Font("Segoe UI", 11F);
            txtName.Location = new Point(32, 452);
            txtName.MaxLength = 100;
            txtName.Name = "txtName";
            txtName.Size = new Size(250, 27);
            txtName.TabIndex = 3;

            // lblCategoryCaption
            lblCategoryCaption.AutoSize = true;
            lblCategoryCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCategoryCaption.ForeColor = Color.FromArgb(61, 40, 35);
            lblCategoryCaption.Location = new Point(300, 428);
            lblCategoryCaption.Name = "lblCategoryCaption";
            lblCategoryCaption.Text = "Category";

            // cboCategory
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategory.FlatStyle = FlatStyle.Flat;
            cboCategory.Font = new Font("Segoe UI", 11F);
            cboCategory.Location = new Point(300, 452);
            cboCategory.Name = "cboCategory";
            cboCategory.Size = new Size(200, 28);
            cboCategory.TabIndex = 4;

            // lblPriceCaption
            lblPriceCaption.AutoSize = true;
            lblPriceCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPriceCaption.ForeColor = Color.FromArgb(61, 40, 35);
            lblPriceCaption.Location = new Point(518, 428);
            lblPriceCaption.Name = "lblPriceCaption";
            lblPriceCaption.Text = "Price (₱)";

            // nudPrice
            nudPrice.DecimalPlaces = 2;
            nudPrice.Font = new Font("Segoe UI", 11F);
            nudPrice.Location = new Point(518, 452);
            nudPrice.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudPrice.Name = "nudPrice";
            nudPrice.Size = new Size(210, 27);
            nudPrice.TabIndex = 5;
            nudPrice.TextAlign = HorizontalAlignment.Right;
            nudPrice.ThousandsSeparator = true;

            // btnNew
            btnNew.BackColor = Color.FromArgb(255, 248, 231);
            btnNew.Cursor = Cursors.Hand;
            btnNew.FlatAppearance.BorderColor = Color.FromArgb(111, 78, 55);
            btnNew.FlatAppearance.BorderSize = 1;
            btnNew.FlatStyle = FlatStyle.Flat;
            btnNew.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnNew.ForeColor = Color.FromArgb(111, 78, 55);
            btnNew.Location = new Point(300, 500);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(200, 40);
            btnNew.TabIndex = 6;
            btnNew.Text = "NEW ITEM";
            btnNew.UseVisualStyleBackColor = false;
            btnNew.Click += btnNew_Click;

            // btnSave
            btnSave.BackColor = Color.FromArgb(111, 78, 55);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(518, 500);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(210, 40);
            btnSave.TabIndex = 7;
            btnSave.Text = "SAVE";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;

            // btnToggleAvailable
            btnToggleAvailable.BackColor = Color.FromArgb(255, 248, 231);
            btnToggleAvailable.Cursor = Cursors.Hand;
            btnToggleAvailable.Enabled = false;
            btnToggleAvailable.FlatAppearance.BorderColor = Color.FromArgb(111, 78, 55);
            btnToggleAvailable.FlatAppearance.BorderSize = 1;
            btnToggleAvailable.FlatStyle = FlatStyle.Flat;
            btnToggleAvailable.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnToggleAvailable.ForeColor = Color.FromArgb(111, 78, 55);
            btnToggleAvailable.Location = new Point(518, 546);
            btnToggleAvailable.Name = "btnToggleAvailable";
            btnToggleAvailable.Size = new Size(210, 30);
            btnToggleAvailable.TabIndex = 8;
            btnToggleAvailable.Text = "Mark Unavailable";
            btnToggleAvailable.UseVisualStyleBackColor = false;
            btnToggleAvailable.Click += btnToggleAvailable_Click;

            // btnClose
            btnClose.BackColor = Color.FromArgb(255, 248, 231);
            btnClose.Cursor = Cursors.Hand;
            btnClose.FlatAppearance.BorderColor = Color.FromArgb(111, 78, 55);
            btnClose.FlatAppearance.BorderSize = 1;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnClose.ForeColor = Color.FromArgb(111, 78, 55);
            btnClose.Location = new Point(32, 546);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(110, 30);
            btnClose.TabIndex = 9;
            btnClose.Text = "CLOSE";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;

            // ManageProducts (the form)
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(61, 40, 35);
            ClientSize = new Size(880, 650);
            Controls.Add(pnlCard);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "ManageProducts";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "KopiStore - Manage Products";
            Load += ManageProducts_Load;
            pnlCard.ResumeLayout(false);
            pnlCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPrice).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlCard;
        private Label lblBrand;
        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblSearch;
        private TextBox txtSearch;
        private DataGridView dgvProducts;
        private Label lblNameCaption;
        private TextBox txtName;
        private Label lblCategoryCaption;
        private ComboBox cboCategory;
        private Label lblPriceCaption;
        private NumericUpDown nudPrice;
        private Button btnNew;
        private Button btnSave;
        private Button btnToggleAvailable;
        private Button btnClose;
    }
}