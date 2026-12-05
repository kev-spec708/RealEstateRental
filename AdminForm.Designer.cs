namespace RealEstateRental
{
    partial class AdminForm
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
            lblWelcome = new Label();
            btnLogout = new Button();
            lblTotalProps = new Label();
            lblAvailable = new Label();
            lblRented = new Label();
            lblUsersCount = new Label();
            lblIncome = new Label();
            lblReport = new Label();
            dgvReport = new DataGridView();
            lblUsers = new Label();
            cboRole = new ComboBox();
            dgvUsers = new DataGridView();
            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReport).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(0, 82, 147);
            pnlHeader.Controls.Add(lblWelcome);
            pnlHeader.Controls.Add(btnLogout);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1000, 60);
            pnlHeader.TabIndex = 0;
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblWelcome.ForeColor = Color.White;
            lblWelcome.Location = new Point(20, 14);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(120, 32);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Welcome";
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.White;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.ForeColor = Color.FromArgb(0, 82, 147);
            btnLogout.Location = new Point(880, 15);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(100, 30);
            btnLogout.TabIndex = 1;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            // 
            // lblTotalProps
            // 
            lblTotalProps.BackColor = Color.White;
            lblTotalProps.BorderStyle = BorderStyle.FixedSingle;
            lblTotalProps.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTotalProps.ForeColor = Color.FromArgb(0, 82, 147);
            lblTotalProps.Location = new Point(15, 75);
            lblTotalProps.Name = "lblTotalProps";
            lblTotalProps.Size = new Size(190, 60);
            lblTotalProps.TabIndex = 1;
            lblTotalProps.Text = "Properties";
            lblTotalProps.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblAvailable
            // 
            lblAvailable.BackColor = Color.White;
            lblAvailable.BorderStyle = BorderStyle.FixedSingle;
            lblAvailable.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblAvailable.ForeColor = Color.FromArgb(40, 167, 69);
            lblAvailable.Location = new Point(210, 75);
            lblAvailable.Name = "lblAvailable";
            lblAvailable.Size = new Size(190, 60);
            lblAvailable.TabIndex = 2;
            lblAvailable.Text = "Available";
            lblAvailable.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblRented
            // 
            lblRented.BackColor = Color.White;
            lblRented.BorderStyle = BorderStyle.FixedSingle;
            lblRented.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblRented.ForeColor = Color.FromArgb(220, 53, 69);
            lblRented.Location = new Point(405, 75);
            lblRented.Name = "lblRented";
            lblRented.Size = new Size(190, 60);
            lblRented.TabIndex = 3;
            lblRented.Text = "Rented";
            lblRented.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblUsersCount
            // 
            lblUsersCount.BackColor = Color.White;
            lblUsersCount.BorderStyle = BorderStyle.FixedSingle;
            lblUsersCount.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblUsersCount.ForeColor = Color.FromArgb(0, 82, 147);
            lblUsersCount.Location = new Point(600, 75);
            lblUsersCount.Name = "lblUsersCount";
            lblUsersCount.Size = new Size(190, 60);
            lblUsersCount.TabIndex = 4;
            lblUsersCount.Text = "Users";
            lblUsersCount.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblIncome
            // 
            lblIncome.BackColor = Color.White;
            lblIncome.BorderStyle = BorderStyle.FixedSingle;
            lblIncome.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblIncome.ForeColor = Color.FromArgb(0, 82, 147);
            lblIncome.Location = new Point(795, 75);
            lblIncome.Name = "lblIncome";
            lblIncome.Size = new Size(190, 60);
            lblIncome.TabIndex = 5;
            lblIncome.Text = "Rent collected";
            lblIncome.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblReport
            // 
            lblReport.AutoSize = true;
            lblReport.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblReport.Location = new Point(15, 150);
            lblReport.Name = "lblReport";
            lblReport.Size = new Size(180, 25);
            lblReport.TabIndex = 6;
            lblReport.Text = "Properties by Area";
            // 
            // dgvReport
            // 
            dgvReport.AllowUserToAddRows = false;
            dgvReport.AllowUserToDeleteRows = false;
            dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReport.BackgroundColor = Color.White;
            dgvReport.Location = new Point(15, 180);
            dgvReport.Name = "dgvReport";
            dgvReport.ReadOnly = true;
            dgvReport.RowHeadersVisible = false;
            dgvReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReport.Size = new Size(480, 420);
            dgvReport.TabIndex = 7;
            // 
            // lblUsers
            // 
            lblUsers.AutoSize = true;
            lblUsers.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblUsers.Location = new Point(510, 150);
            lblUsers.Name = "lblUsers";
            lblUsers.Size = new Size(60, 25);
            lblUsers.TabIndex = 8;
            lblUsers.Text = "Users";
            // 
            // cboRole
            // 
            cboRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRole.Font = new Font("Segoe UI", 10F);
            cboRole.Location = new Point(835, 145);
            cboRole.Name = "cboRole";
            cboRole.Size = new Size(150, 31);
            cboRole.TabIndex = 9;
            // 
            // dgvUsers
            // 
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.AllowUserToDeleteRows = false;
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsers.BackgroundColor = Color.White;
            dgvUsers.Location = new Point(510, 180);
            dgvUsers.Name = "dgvUsers";
            dgvUsers.ReadOnly = true;
            dgvUsers.RowHeadersVisible = false;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.Size = new Size(475, 420);
            dgvUsers.TabIndex = 10;
            // 
            // AdminForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1000, 615);
            Controls.Add(dgvUsers);
            Controls.Add(cboRole);
            Controls.Add(lblUsers);
            Controls.Add(dgvReport);
            Controls.Add(lblReport);
            Controls.Add(lblIncome);
            Controls.Add(lblUsersCount);
            Controls.Add(lblRented);
            Controls.Add(lblAvailable);
            Controls.Add(lblTotalProps);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "AdminForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Admin Panel";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReport).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlHeader;
        private Label lblWelcome;
        private Button btnLogout;
        private Label lblTotalProps;
        private Label lblAvailable;
        private Label lblRented;
        private Label lblUsersCount;
        private Label lblIncome;
        private Label lblReport;
        private DataGridView dgvReport;
        private Label lblUsers;
        private ComboBox cboRole;
        private DataGridView dgvUsers;
    }
}