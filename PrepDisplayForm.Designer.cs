using System.Drawing;
using System.Windows.Forms;

namespace kopiStore
{
    partial class PrepDisplayForm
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
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle headerStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle cellStyle = new DataGridViewCellStyle();

            panelHeader = new Panel();
            lblBrand = new Label();
            flowHeaderRight = new FlowLayoutPanel();
            lblWelcome = new Label();
            btnLogout = new Button();
            panelMain = new Panel();
            panelCard = new Panel();
            dgvOrders = new DataGridView();
            panelActions = new Panel();
            btnPreparing = new Button();
            btnReady = new Button();
            btnCompleted = new Button();
            btnRefresh = new Button();
            panelCardTop = new Panel();
            lblTitle = new Label();
            lblInfo = new Label();
            timerRefresh = new System.Windows.Forms.Timer(components);

            panelHeader.SuspendLayout();
            flowHeaderRight.SuspendLayout();
            panelMain.SuspendLayout();
            panelCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrders).BeginInit();
            panelActions.SuspendLayout();
            panelCardTop.SuspendLayout();
            SuspendLayout();

            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(111, 78, 55);
            panelHeader.Controls.Add(lblBrand);
            panelHeader.Controls.Add(flowHeaderRight);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1100, 100);
            panelHeader.TabIndex = 1;
            // 
            // lblBrand
            // 
            lblBrand.AutoSize = true;
            lblBrand.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblBrand.ForeColor = Color.White;
            lblBrand.Location = new Point(40, 26);
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new Size(210, 45);
            lblBrand.TabIndex = 0;
            lblBrand.Text = "KOPISTORE";
            // 
            // flowHeaderRight
            // 
            flowHeaderRight.AutoSize = true;
            flowHeaderRight.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flowHeaderRight.Controls.Add(lblWelcome);
            flowHeaderRight.Controls.Add(btnLogout);
            flowHeaderRight.Dock = DockStyle.Right;
            flowHeaderRight.FlowDirection = FlowDirection.LeftToRight;
            flowHeaderRight.Location = new Point(700, 0);
            flowHeaderRight.Name = "flowHeaderRight";
            flowHeaderRight.Padding = new Padding(0, 25, 24, 0);
            flowHeaderRight.WrapContents = false;
            flowHeaderRight.TabIndex = 1;
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 12F);
            lblWelcome.ForeColor = Color.FromArgb(255, 248, 231);
            lblWelcome.Margin = new Padding(0, 14, 24, 0);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Welcome";
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.FromArgb(160, 82, 74);
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLogout.ForeColor = Color.White;
            btnLogout.Margin = new Padding(0);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(110, 50);
            btnLogout.TabIndex = 1;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // panelMain
            // 
            panelMain.BackColor = Color.FromArgb(62, 39, 35);
            panelMain.Controls.Add(panelCard);
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(0, 100);
            panelMain.Name = "panelMain";
            panelMain.Padding = new Padding(24);
            panelMain.Size = new Size(1100, 600);
            panelMain.TabIndex = 0;
            // 
            // panelCard
            // 
            panelCard.BackColor = Color.FromArgb(255, 248, 231);
            panelCard.Controls.Add(dgvOrders);
            panelCard.Controls.Add(panelActions);
            panelCard.Controls.Add(panelCardTop);
            panelCard.Dock = DockStyle.Fill;
            panelCard.Location = new Point(24, 24);
            panelCard.Name = "panelCard";
            panelCard.Padding = new Padding(24, 0, 24, 0);
            panelCard.Size = new Size(1052, 552);
            panelCard.TabIndex = 0;
            // 
            // dgvOrders
            // 
            dgvOrders.AllowUserToAddRows = false;
            dgvOrders.AllowUserToDeleteRows = false;
            dgvOrders.AllowUserToResizeRows = false;
            dgvOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrders.BackgroundColor = Color.White;
            dgvOrders.BorderStyle = BorderStyle.FixedSingle;
            dgvOrders.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvOrders.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            headerStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = Color.FromArgb(111, 78, 55);
            headerStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            headerStyle.ForeColor = Color.White;
            headerStyle.SelectionBackColor = Color.FromArgb(111, 78, 55);
            headerStyle.SelectionForeColor = Color.White;
            dgvOrders.ColumnHeadersDefaultCellStyle = headerStyle;
            dgvOrders.ColumnHeadersHeight = 40;
            dgvOrders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            cellStyle.Font = new Font("Segoe UI", 11F);
            cellStyle.ForeColor = Color.FromArgb(62, 39, 35);
            cellStyle.SelectionBackColor = Color.FromArgb(111, 78, 55);
            cellStyle.SelectionForeColor = Color.White;
            dgvOrders.DefaultCellStyle = cellStyle;
            dgvOrders.Dock = DockStyle.Fill;
            dgvOrders.EnableHeadersVisualStyles = false;
            dgvOrders.GridColor = Color.FromArgb(230, 220, 200);
            dgvOrders.Location = new Point(24, 90);
            dgvOrders.MultiSelect = false;
            dgvOrders.Name = "dgvOrders";
            dgvOrders.ReadOnly = true;
            dgvOrders.RowHeadersVisible = false;
            dgvOrders.RowTemplate.Height = 44;
            dgvOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrders.TabIndex = 0;
            dgvOrders.DataBindingComplete += dgvOrders_DataBindingComplete;
            dgvOrders.SelectionChanged += dgvOrders_SelectionChanged;
            // 
            // panelActions
            // 
            panelActions.Controls.Add(btnPreparing);
            panelActions.Controls.Add(btnReady);
            panelActions.Controls.Add(btnCompleted);
            panelActions.Controls.Add(btnRefresh);
            panelActions.Dock = DockStyle.Bottom;
            panelActions.Location = new Point(24, 462);
            panelActions.Name = "panelActions";
            panelActions.Size = new Size(1004, 90);
            panelActions.TabIndex = 1;
            // 
            // btnPreparing
            // 
            btnPreparing.BackColor = Color.FromArgb(111, 78, 55);
            btnPreparing.Cursor = Cursors.Hand;
            btnPreparing.FlatAppearance.BorderSize = 0;
            btnPreparing.FlatStyle = FlatStyle.Flat;
            btnPreparing.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnPreparing.ForeColor = Color.White;
            btnPreparing.Location = new Point(0, 20);
            btnPreparing.Name = "btnPreparing";
            btnPreparing.Size = new Size(170, 52);
            btnPreparing.TabIndex = 0;
            btnPreparing.Text = "PREPARING";
            btnPreparing.UseVisualStyleBackColor = false;
            btnPreparing.Click += btnPreparing_Click;
            // 
            // btnReady
            // 
            btnReady.BackColor = Color.FromArgb(78, 125, 91);
            btnReady.Cursor = Cursors.Hand;
            btnReady.FlatAppearance.BorderSize = 0;
            btnReady.FlatStyle = FlatStyle.Flat;
            btnReady.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnReady.ForeColor = Color.White;
            btnReady.Location = new Point(185, 20);
            btnReady.Name = "btnReady";
            btnReady.Size = new Size(170, 52);
            btnReady.TabIndex = 1;
            btnReady.Text = "READY";
            btnReady.UseVisualStyleBackColor = false;
            btnReady.Click += btnReady_Click;
            // 
            // btnCompleted
            // 
            btnCompleted.BackColor = Color.FromArgb(123, 101, 89);
            btnCompleted.Cursor = Cursors.Hand;
            btnCompleted.FlatAppearance.BorderSize = 0;
            btnCompleted.FlatStyle = FlatStyle.Flat;
            btnCompleted.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnCompleted.ForeColor = Color.White;
            btnCompleted.Location = new Point(370, 20);
            btnCompleted.Name = "btnCompleted";
            btnCompleted.Size = new Size(170, 52);
            btnCompleted.TabIndex = 2;
            btnCompleted.Text = "COMPLETED";
            btnCompleted.UseVisualStyleBackColor = false;
            btnCompleted.Click += btnCompleted_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRefresh.BackColor = Color.FromArgb(160, 82, 74);
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(834, 20);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(170, 52);
            btnRefresh.TabIndex = 3;
            btnRefresh.Text = "REFRESH";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // panelCardTop
            // 
            panelCardTop.Controls.Add(lblTitle);
            panelCardTop.Controls.Add(lblInfo);
            panelCardTop.Dock = DockStyle.Top;
            panelCardTop.Location = new Point(24, 0);
            panelCardTop.Name = "panelCardTop";
            panelCardTop.Size = new Size(1004, 90);
            panelCardTop.TabIndex = 2;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(62, 39, 35);
            lblTitle.Location = new Point(0, 16);
            lblTitle.Name = "lblTitle";
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Order Queue";
            // 
            // lblInfo
            // 
            lblInfo.AutoSize = true;
            lblInfo.Font = new Font("Segoe UI", 10F);
            lblInfo.ForeColor = Color.DimGray;
            lblInfo.Location = new Point(3, 60);
            lblInfo.Name = "lblInfo";
            lblInfo.TabIndex = 1;
            lblInfo.Text = "";
            // 
            // timerRefresh
            // 
            timerRefresh.Interval = 5000;
            timerRefresh.Tick += timerRefresh_Tick;
            // 
            // PrepDisplayForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(62, 39, 35);
            ClientSize = new Size(1100, 700);
            Controls.Add(panelMain);
            Controls.Add(panelHeader);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(900, 560);
            Name = "PrepDisplayForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "KopiStore - Prep Display";
            FormClosing += PrepDisplayForm_FormClosing;
            Load += PrepDisplayForm_Load;

            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            flowHeaderRight.ResumeLayout(false);
            flowHeaderRight.PerformLayout();
            panelMain.ResumeLayout(false);
            panelCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvOrders).EndInit();
            panelActions.ResumeLayout(false);
            panelCardTop.ResumeLayout(false);
            panelCardTop.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Label lblBrand;
        private FlowLayoutPanel flowHeaderRight;
        private Label lblWelcome;
        private Button btnLogout;
        private Panel panelMain;
        private Panel panelCard;
        private Panel panelCardTop;
        private Label lblTitle;
        private Label lblInfo;
        private DataGridView dgvOrders;
        private Panel panelActions;
        private Button btnPreparing;
        private Button btnReady;
        private Button btnCompleted;
        private Button btnRefresh;
        private System.Windows.Forms.Timer timerRefresh;
    }
}