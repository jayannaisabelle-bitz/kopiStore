namespace kopiStore
{
    partial class MenuForm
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
            pnlHeader = new Panel();
            btnManageUsers = new Button();
            btnLogout = new Button();
            lblWelcome = new Label();
            lblLogo = new Label();
            pnlCategories = new Panel();
            btnPastries = new Button();
            btnNonCoffee = new Button();
            btnBlended = new Button();
            btnEspresso = new Button();
            lblCategoryTitle = new Label();
            pnlMenu = new Panel();
            btnVanillaLatte = new Button();
            btnCaramelMacchiato = new Button();
            btnMocha = new Button();
            btnCafeLatte = new Button();
            btnCappuccino = new Button();
            btnAmericano = new Button();
            lblMenuTitle = new Label();
            pnlOrder = new Panel();
            btnPlaceOrder = new Button();
            lblTotal = new Label();
            lblTotalText = new Label();
            lblSubtotal = new Label();
            lblSubtotalText = new Label();
            btnClear = new Button();
            btnRemove = new Button();
            dgvOrder = new DataGridView();
            lblOrderTitle = new Label();
            pnlHeader.SuspendLayout();
            pnlCategories.SuspendLayout();
            pnlMenu.SuspendLayout();
            pnlOrder.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrder).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(111, 78, 55);
            pnlHeader.Controls.Add(btnManageUsers);
            pnlHeader.Controls.Add(btnLogout);
            pnlHeader.Controls.Add(lblWelcome);
            pnlHeader.Controls.Add(lblLogo);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1100, 75);
            pnlHeader.TabIndex = 3;
            // 
            // btnManageUsers
            // 
            btnManageUsers.BackColor = Color.FromArgb(255, 248, 231);
            btnManageUsers.Cursor = Cursors.Hand;
            btnManageUsers.FlatAppearance.BorderSize = 0;
            btnManageUsers.FlatStyle = FlatStyle.Flat;
            btnManageUsers.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnManageUsers.ForeColor = Color.FromArgb(111, 78, 55);
            btnManageUsers.Location = new Point(560, 20);
            btnManageUsers.Name = "btnManageUsers";
            btnManageUsers.Size = new Size(130, 35);
            btnManageUsers.TabIndex = 2;
            btnManageUsers.Text = "Manage Users";
            btnManageUsers.UseVisualStyleBackColor = false;
            btnManageUsers.Visible = false;
            btnManageUsers.Click += btnManageUsers_Click;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.FromArgb(160, 82, 70);
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(980, 20);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(95, 35);
            btnLogout.TabIndex = 0;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 10F);
            lblWelcome.ForeColor = Color.FromArgb(255, 248, 231);
            lblWelcome.Location = new Point(850, 29);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(68, 19);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Welcome!";
            // 
            // lblLogo
            // 
            lblLogo.AutoSize = true;
            lblLogo.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblLogo.ForeColor = Color.FromArgb(255, 248, 231);
            lblLogo.Location = new Point(25, 18);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(207, 37);
            lblLogo.TabIndex = 1;
            lblLogo.Text = "☕ KOPISTORE";
            // 
            // pnlCategories
            // 
            pnlCategories.BackColor = Color.FromArgb(255, 248, 231);
            pnlCategories.Controls.Add(btnPastries);
            pnlCategories.Controls.Add(btnNonCoffee);
            pnlCategories.Controls.Add(btnBlended);
            pnlCategories.Controls.Add(btnEspresso);
            pnlCategories.Controls.Add(lblCategoryTitle);
            pnlCategories.Location = new Point(20, 95);
            pnlCategories.Name = "pnlCategories";
            pnlCategories.Size = new Size(220, 535);
            pnlCategories.TabIndex = 2;
            // 
            // btnPastries
            // 
            btnPastries.BackColor = Color.FromArgb(111, 78, 55);
            btnPastries.FlatAppearance.BorderSize = 0;
            btnPastries.FlatStyle = FlatStyle.Flat;
            btnPastries.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnPastries.ForeColor = Color.White;
            btnPastries.Location = new Point(20, 260);
            btnPastries.Name = "btnPastries";
            btnPastries.Size = new Size(180, 55);
            btnPastries.TabIndex = 0;
            btnPastries.Text = "\U0001f950 Pastries";
            btnPastries.UseVisualStyleBackColor = false;
            btnPastries.Click += btnPastries_Click;
            // 
            // btnNonCoffee
            // 
            btnNonCoffee.BackColor = Color.FromArgb(111, 78, 55);
            btnNonCoffee.FlatAppearance.BorderSize = 0;
            btnNonCoffee.FlatStyle = FlatStyle.Flat;
            btnNonCoffee.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnNonCoffee.ForeColor = Color.White;
            btnNonCoffee.Location = new Point(20, 195);
            btnNonCoffee.Name = "btnNonCoffee";
            btnNonCoffee.Size = new Size(180, 55);
            btnNonCoffee.TabIndex = 1;
            btnNonCoffee.Text = "\U0001f95b Non-Coffee";
            btnNonCoffee.UseVisualStyleBackColor = false;
            btnNonCoffee.Click += btnNonCoffee_Click;
            // 
            // btnBlended
            // 
            btnBlended.BackColor = Color.FromArgb(111, 78, 55);
            btnBlended.FlatAppearance.BorderSize = 0;
            btnBlended.FlatStyle = FlatStyle.Flat;
            btnBlended.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnBlended.ForeColor = Color.White;
            btnBlended.Location = new Point(20, 130);
            btnBlended.Name = "btnBlended";
            btnBlended.Size = new Size(180, 55);
            btnBlended.TabIndex = 2;
            btnBlended.Text = "\U0001f964 Blended";
            btnBlended.UseVisualStyleBackColor = false;
            btnBlended.Click += btnBlended_Click;
            // 
            // btnEspresso
            // 
            btnEspresso.BackColor = Color.FromArgb(111, 78, 55);
            btnEspresso.FlatAppearance.BorderSize = 0;
            btnEspresso.FlatStyle = FlatStyle.Flat;
            btnEspresso.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnEspresso.ForeColor = Color.White;
            btnEspresso.Location = new Point(20, 65);
            btnEspresso.Name = "btnEspresso";
            btnEspresso.Size = new Size(180, 55);
            btnEspresso.TabIndex = 3;
            btnEspresso.Text = "☕ Espresso";
            btnEspresso.UseVisualStyleBackColor = false;
            btnEspresso.Click += btnEspresso_Click;
            // 
            // lblCategoryTitle
            // 
            lblCategoryTitle.AutoSize = true;
            lblCategoryTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblCategoryTitle.ForeColor = Color.FromArgb(62, 39, 35);
            lblCategoryTitle.Location = new Point(20, 20);
            lblCategoryTitle.Name = "lblCategoryTitle";
            lblCategoryTitle.Size = new Size(106, 25);
            lblCategoryTitle.TabIndex = 4;
            lblCategoryTitle.Text = "Categories";
            // 
            // pnlMenu
            // 
            pnlMenu.BackColor = Color.FromArgb(255, 248, 231);
            pnlMenu.Controls.Add(btnVanillaLatte);
            pnlMenu.Controls.Add(btnCaramelMacchiato);
            pnlMenu.Controls.Add(btnMocha);
            pnlMenu.Controls.Add(btnCafeLatte);
            pnlMenu.Controls.Add(btnCappuccino);
            pnlMenu.Controls.Add(btnAmericano);
            pnlMenu.Controls.Add(lblMenuTitle);
            pnlMenu.Location = new Point(255, 95);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(500, 535);
            pnlMenu.TabIndex = 1;
            pnlMenu.Paint += pnlMenu_Paint;
            // 
            // btnVanillaLatte
            // 
            btnVanillaLatte.BackColor = Color.White;
            btnVanillaLatte.FlatAppearance.BorderColor = Color.FromArgb(111, 78, 55);
            btnVanillaLatte.FlatStyle = FlatStyle.Flat;
            btnVanillaLatte.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnVanillaLatte.ForeColor = Color.FromArgb(62, 39, 35);
            btnVanillaLatte.Location = new Point(260, 280);
            btnVanillaLatte.Name = "btnVanillaLatte";
            btnVanillaLatte.Size = new Size(210, 90);
            btnVanillaLatte.TabIndex = 0;
            btnVanillaLatte.Text = "Vanilla Latte\r\n₱155";
            btnVanillaLatte.UseVisualStyleBackColor = false;
            btnVanillaLatte.Click += btnVanillaLatte_Click;
            // 
            // btnCaramelMacchiato
            // 
            btnCaramelMacchiato.BackColor = Color.White;
            btnCaramelMacchiato.FlatAppearance.BorderColor = Color.FromArgb(111, 78, 55);
            btnCaramelMacchiato.FlatStyle = FlatStyle.Flat;
            btnCaramelMacchiato.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCaramelMacchiato.ForeColor = Color.FromArgb(62, 39, 35);
            btnCaramelMacchiato.Location = new Point(25, 280);
            btnCaramelMacchiato.Name = "btnCaramelMacchiato";
            btnCaramelMacchiato.Size = new Size(210, 90);
            btnCaramelMacchiato.TabIndex = 1;
            btnCaramelMacchiato.Text = "Caramel Macchiato\r\n₱160";
            btnCaramelMacchiato.UseVisualStyleBackColor = false;
            btnCaramelMacchiato.Click += btnCaramelMacchiato_Click;
            // 
            // btnMocha
            // 
            btnMocha.BackColor = Color.White;
            btnMocha.FlatAppearance.BorderColor = Color.FromArgb(111, 78, 55);
            btnMocha.FlatStyle = FlatStyle.Flat;
            btnMocha.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnMocha.ForeColor = Color.FromArgb(62, 39, 35);
            btnMocha.Location = new Point(260, 175);
            btnMocha.Name = "btnMocha";
            btnMocha.Size = new Size(210, 90);
            btnMocha.TabIndex = 2;
            btnMocha.Text = "Mocha\r\n₱150";
            btnMocha.UseVisualStyleBackColor = false;
            btnMocha.Click += btnMocha_Click;
            // 
            // btnCafeLatte
            // 
            btnCafeLatte.BackColor = Color.White;
            btnCafeLatte.FlatAppearance.BorderColor = Color.FromArgb(111, 78, 55);
            btnCafeLatte.FlatStyle = FlatStyle.Flat;
            btnCafeLatte.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCafeLatte.ForeColor = Color.FromArgb(62, 39, 35);
            btnCafeLatte.Location = new Point(25, 175);
            btnCafeLatte.Name = "btnCafeLatte";
            btnCafeLatte.Size = new Size(210, 90);
            btnCafeLatte.TabIndex = 3;
            btnCafeLatte.Text = "Cafe Latte\r\n₱145";
            btnCafeLatte.UseVisualStyleBackColor = false;
            btnCafeLatte.Click += btnCafeLatte_Click;
            // 
            // btnCappuccino
            // 
            btnCappuccino.BackColor = Color.White;
            btnCappuccino.FlatAppearance.BorderColor = Color.FromArgb(111, 78, 55);
            btnCappuccino.FlatStyle = FlatStyle.Flat;
            btnCappuccino.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCappuccino.ForeColor = Color.FromArgb(62, 39, 35);
            btnCappuccino.Location = new Point(260, 70);
            btnCappuccino.Name = "btnCappuccino";
            btnCappuccino.Size = new Size(210, 90);
            btnCappuccino.TabIndex = 4;
            btnCappuccino.Text = "Cappuccino\r\n₱140";
            btnCappuccino.UseVisualStyleBackColor = false;
            btnCappuccino.Click += btnCappuccino_Click;
            // 
            // btnAmericano
            // 
            btnAmericano.BackColor = Color.White;
            btnAmericano.FlatAppearance.BorderColor = Color.FromArgb(111, 78, 55);
            btnAmericano.FlatStyle = FlatStyle.Flat;
            btnAmericano.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAmericano.ForeColor = Color.FromArgb(62, 39, 35);
            btnAmericano.Location = new Point(25, 70);
            btnAmericano.Name = "btnAmericano";
            btnAmericano.Size = new Size(210, 90);
            btnAmericano.TabIndex = 5;
            btnAmericano.Text = "Americano\r\n₱120";
            btnAmericano.UseVisualStyleBackColor = false;
            btnAmericano.Click += btnAmericano_Click;
            // 
            // lblMenuTitle
            // 
            lblMenuTitle.AutoSize = true;
            lblMenuTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblMenuTitle.ForeColor = Color.FromArgb(62, 39, 35);
            lblMenuTitle.Location = new Point(25, 20);
            lblMenuTitle.Name = "lblMenuTitle";
            lblMenuTitle.Size = new Size(168, 30);
            lblMenuTitle.TabIndex = 6;
            lblMenuTitle.Text = "Espresso Menu";
            // 
            // pnlOrder
            // 
            pnlOrder.BackColor = Color.FromArgb(255, 248, 231);
            pnlOrder.Controls.Add(btnPlaceOrder);
            pnlOrder.Controls.Add(lblTotal);
            pnlOrder.Controls.Add(lblTotalText);
            pnlOrder.Controls.Add(lblSubtotal);
            pnlOrder.Controls.Add(lblSubtotalText);
            pnlOrder.Controls.Add(btnClear);
            pnlOrder.Controls.Add(btnRemove);
            pnlOrder.Controls.Add(dgvOrder);
            pnlOrder.Controls.Add(lblOrderTitle);
            pnlOrder.Location = new Point(770, 95);
            pnlOrder.Name = "pnlOrder";
            pnlOrder.Size = new Size(310, 535);
            pnlOrder.TabIndex = 0;
            // 
            // btnPlaceOrder
            // 
            btnPlaceOrder.BackColor = Color.FromArgb(111, 78, 55);
            btnPlaceOrder.FlatAppearance.BorderSize = 0;
            btnPlaceOrder.FlatStyle = FlatStyle.Flat;
            btnPlaceOrder.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnPlaceOrder.ForeColor = Color.White;
            btnPlaceOrder.Location = new Point(15, 450);
            btnPlaceOrder.Name = "btnPlaceOrder";
            btnPlaceOrder.Size = new Size(280, 55);
            btnPlaceOrder.TabIndex = 0;
            btnPlaceOrder.Text = "PLACE ORDER  ☕";
            btnPlaceOrder.UseVisualStyleBackColor = false;
            btnPlaceOrder.Click += btnPlaceOrder_Click;
            // 
            // lblTotal
            // 
            lblTotal.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTotal.ForeColor = Color.FromArgb(111, 78, 55);
            lblTotal.Location = new Point(175, 402);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(115, 30);
            lblTotal.TabIndex = 1;
            lblTotal.Text = "₱0.00";
            lblTotal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblTotalText
            // 
            lblTotalText.AutoSize = true;
            lblTotalText.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTotalText.ForeColor = Color.FromArgb(62, 39, 35);
            lblTotalText.Location = new Point(20, 405);
            lblTotalText.Name = "lblTotalText";
            lblTotalText.Size = new Size(72, 25);
            lblTotalText.TabIndex = 2;
            lblTotalText.Text = "TOTAL:";
            // 
            // lblSubtotal
            // 
            lblSubtotal.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSubtotal.ForeColor = Color.FromArgb(62, 39, 35);
            lblSubtotal.Location = new Point(190, 375);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(100, 25);
            lblSubtotal.TabIndex = 3;
            lblSubtotal.Text = "₱0.00";
            lblSubtotal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblSubtotalText
            // 
            lblSubtotalText.AutoSize = true;
            lblSubtotalText.Font = new Font("Segoe UI", 10F);
            lblSubtotalText.ForeColor = Color.FromArgb(62, 39, 35);
            lblSubtotalText.Location = new Point(20, 375);
            lblSubtotalText.Name = "lblSubtotalText";
            lblSubtotalText.Size = new Size(63, 19);
            lblSubtotalText.TabIndex = 4;
            lblSubtotalText.Text = "Subtotal:";
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(120, 100, 90);
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(165, 320);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(130, 35);
            btnClear.TabIndex = 5;
            btnClear.Text = "Clear Order";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnRemove
            // 
            btnRemove.BackColor = Color.FromArgb(160, 82, 70);
            btnRemove.FlatAppearance.BorderSize = 0;
            btnRemove.FlatStyle = FlatStyle.Flat;
            btnRemove.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRemove.ForeColor = Color.White;
            btnRemove.Location = new Point(15, 320);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(130, 35);
            btnRemove.TabIndex = 6;
            btnRemove.Text = "Remove";
            btnRemove.UseVisualStyleBackColor = false;
            btnRemove.Click += btnRemove_Click;
            // 
            // dgvOrder
            // 
            dgvOrder.AllowUserToAddRows = false;
            dgvOrder.AllowUserToDeleteRows = false;
            dgvOrder.AllowUserToResizeRows = false;
            dgvOrder.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrder.BackgroundColor = Color.White;
            dgvOrder.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrder.Location = new Point(15, 60);
            dgvOrder.MultiSelect = false;
            dgvOrder.Name = "dgvOrder";
            dgvOrder.ReadOnly = true;
            dgvOrder.RowHeadersVisible = false;
            dgvOrder.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrder.Size = new Size(280, 250);
            dgvOrder.TabIndex = 7;
            dgvOrder.CellContentClick += dgvOrder_CellContentClick;
            // 
            // lblOrderTitle
            // 
            lblOrderTitle.AutoSize = true;
            lblOrderTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblOrderTitle.ForeColor = Color.FromArgb(62, 39, 35);
            lblOrderTitle.Location = new Point(20, 20);
            lblOrderTitle.Name = "lblOrderTitle";
            lblOrderTitle.Size = new Size(196, 30);
            lblOrderTitle.TabIndex = 8;
            lblOrderTitle.Text = "\U0001f6d2 Current Order";
            // 
            // MenuForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(62, 39, 35);
            ClientSize = new Size(1100, 650);
            Controls.Add(pnlOrder);
            Controls.Add(pnlMenu);
            Controls.Add(pnlCategories);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MenuForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "KopiStore - Menu";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlCategories.ResumeLayout(false);
            pnlCategories.PerformLayout();
            pnlMenu.ResumeLayout(false);
            pnlMenu.PerformLayout();
            pnlOrder.ResumeLayout(false);
            pnlOrder.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrder).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblLogo;
        private Label lblWelcome;
        private Button btnLogout;
        private Button btnManageUsers;

        private Panel pnlCategories;
        private Label lblCategoryTitle;
        private Button btnEspresso;
        private Button btnBlended;
        private Button btnNonCoffee;
        private Button btnPastries;

        private Panel pnlMenu;
        private Label lblMenuTitle;
        private Button btnAmericano;
        private Button btnCappuccino;
        private Button btnCafeLatte;
        private Button btnMocha;
        private Button btnCaramelMacchiato;
        private Button btnVanillaLatte;

        private Panel pnlOrder;
        private Label lblOrderTitle;
        private DataGridView dgvOrder;
        private Button btnRemove;
        private Button btnClear;

        private Label lblSubtotalText;
        private Label lblSubtotal;
        private Label lblTotalText;
        private Label lblTotal;

        private Button btnPlaceOrder;
    }
}