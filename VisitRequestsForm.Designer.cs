namespace RealEstateRental
{
    partial class VisitRequestsForm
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
            lblTitle = new Label();
            lblFilter = new Label();
            cboFilter = new ComboBox();
            dgvRequests = new DataGridView();
            btnAccept = new Button();
            btnDecline = new Button();
            btnClose = new Button();
            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRequests).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(0, 82, 147);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(800, 55);
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(15, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(330, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Visit Requests for My Properties";
            // 
            // lblFilter
            // 
            lblFilter.AutoSize = true;
            lblFilter.Font = new Font("Segoe UI", 10F);
            lblFilter.Location = new Point(15, 72);
            lblFilter.Name = "lblFilter";
            lblFilter.Size = new Size(50, 23);
            lblFilter.TabIndex = 1;
            lblFilter.Text = "Show:";
            // 
            // cboFilter
            // 
            cboFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFilter.Font = new Font("Segoe UI", 10F);
            cboFilter.Location = new Point(70, 69);
            cboFilter.Name = "cboFilter";
            cboFilter.Size = new Size(150, 31);
            cboFilter.TabIndex = 2;
            // 
            // dgvRequests
            // 
            dgvRequests.AllowUserToAddRows = false;
            dgvRequests.AllowUserToDeleteRows = false;
            dgvRequests.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRequests.BackgroundColor = Color.White;
            dgvRequests.Location = new Point(15, 108);
            dgvRequests.MultiSelect = false;
            dgvRequests.Name = "dgvRequests";
            dgvRequests.ReadOnly = true;
            dgvRequests.RowHeadersVisible = false;
            dgvRequests.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRequests.Size = new Size(770, 330);
            dgvRequests.TabIndex = 3;
            // 
            // btnAccept
            // 
            btnAccept.BackColor = Color.FromArgb(40, 167, 69);
            btnAccept.FlatStyle = FlatStyle.Flat;
            btnAccept.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAccept.ForeColor = Color.White;
            btnAccept.Location = new Point(15, 450);
            btnAccept.Name = "btnAccept";
            btnAccept.Size = new Size(150, 36);
            btnAccept.TabIndex = 4;
            btnAccept.Text = "Accept";
            btnAccept.UseVisualStyleBackColor = false;
            // 
            // btnDecline
            // 
            btnDecline.BackColor = Color.FromArgb(220, 53, 69);
            btnDecline.FlatStyle = FlatStyle.Flat;
            btnDecline.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDecline.ForeColor = Color.White;
            btnDecline.Location = new Point(175, 450);
            btnDecline.Name = "btnDecline";
            btnDecline.Size = new Size(150, 36);
            btnDecline.TabIndex = 5;
            btnDecline.Text = "Decline";
            btnDecline.UseVisualStyleBackColor = false;
            // 
            // btnClose
            // 
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 10F);
            btnClose.Location = new Point(635, 450);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(150, 36);
            btnClose.TabIndex = 6;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            // 
            // VisitRequestsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(800, 500);
            Controls.Add(btnClose);
            Controls.Add(btnDecline);
            Controls.Add(btnAccept);
            Controls.Add(dgvRequests);
            Controls.Add(cboFilter);
            Controls.Add(lblFilter);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "VisitRequestsForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Visit Requests";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRequests).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblFilter;
        private ComboBox cboFilter;
        private DataGridView dgvRequests;
        private Button btnAccept;
        private Button btnDecline;
        private Button btnClose;
    }
}