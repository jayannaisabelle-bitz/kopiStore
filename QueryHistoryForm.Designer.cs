using System.Drawing;
using System.Windows.Forms;

namespace kopiStore
{
    partial class QueryHistoryForm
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

        private void InitializeComponent()
        {
            lblHeading = new Label();
            lstQueries = new ListBox();
            btnPrevious = new Button();
            btnNext = new Button();
            btnClear = new Button();
            SuspendLayout();

            // lblHeading
            lblHeading.AutoSize = true;
            lblHeading.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblHeading.ForeColor = Color.FromArgb(62, 39, 35);
            lblHeading.Location = new Point(20, 18);
            lblHeading.Name = "lblHeading";
            lblHeading.Text = "Admin Query History";

            // lstQueries
            lstQueries.Font = new Font("Segoe UI", 10F);
            lstQueries.Location = new Point(20, 55);
            lstQueries.Name = "lstQueries";
            lstQueries.Size = new Size(400, 180);

            // btnPrevious
            btnPrevious.BackColor = Color.FromArgb(111, 78, 55);
            btnPrevious.FlatAppearance.BorderSize = 0;
            btnPrevious.FlatStyle = FlatStyle.Flat;
            btnPrevious.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnPrevious.ForeColor = Color.White;
            btnPrevious.Location = new Point(20, 252);
            btnPrevious.Name = "btnPrevious";
            btnPrevious.Size = new Size(115, 38);
            btnPrevious.Text = "Previous";
            btnPrevious.UseVisualStyleBackColor = false;
            btnPrevious.Click += btnPrevious_Click;

            // btnNext
            btnNext.BackColor = Color.FromArgb(111, 78, 55);
            btnNext.FlatAppearance.BorderSize = 0;
            btnNext.FlatStyle = FlatStyle.Flat;
            btnNext.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnNext.ForeColor = Color.White;
            btnNext.Location = new Point(145, 252);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(115, 38);
            btnNext.Text = "Next";
            btnNext.UseVisualStyleBackColor = false;
            btnNext.Click += btnNext_Click;

            // btnClear
            btnClear.BackColor = Color.FromArgb(160, 82, 70);
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(305, 252);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(115, 38);
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;

            // QueryHistoryForm
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 248, 231);
            ClientSize = new Size(440, 310);
            Controls.Add(btnClear);
            Controls.Add(btnNext);
            Controls.Add(btnPrevious);
            Controls.Add(lstQueries);
            Controls.Add(lblHeading);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "QueryHistoryForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "KopiStore - Query History";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblHeading;
        private ListBox lstQueries;
        private Button btnPrevious;
        private Button btnNext;
        private Button btnClear;
    }
}