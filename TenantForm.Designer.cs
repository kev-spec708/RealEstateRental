namespace RealEstateRental
{
    partial class TenantForm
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
            grpFilter = new GroupBox();
            lblArea = new Label();
            cboArea = new ComboBox();
            lblMin = new Label();
            numMin = new NumericUpDown();
            lblMax = new Label();
            numMax = new NumericUpDown();
            lblRooms = new Label();
            numRooms = new NumericUpDown();
            btnSearch = new Button();
            btnReset = new Button();
            lblAvailable = new Label();
            dgvProperties = new DataGridView();
            picPhoto = new PictureBox();
            lblVisitDate = new Label();
            dtpVisitDate = new DateTimePicker();
            btnRequestVisit = new Button();
            lblMyRequests = new Label();
            dgvRequests = new DataGridView();
            pnlHeader.SuspendLayout();
            grpFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numMin).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numMax).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numRooms).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvProperties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picPhoto).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvRequests).BeginInit();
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
            // grpFilter
            // 
            grpFilter.Controls.Add(lblArea);
            grpFilter.Controls.Add(cboArea);
            grpFilter.Controls.Add(lblMin);
            grpFilter.Controls.Add(numMin);
            grpFilter.Controls.Add(lblMax);
            grpFilter.Controls.Add(numMax);
            grpFilter.Controls.Add(lblRooms);
            grpFilter.Controls.Add(numRooms);
            grpFilter.Controls.Add(btnSearch);
            grpFilter.Controls.Add(btnReset);
            grpFilter.Font = new Font("Segoe UI", 10F);
            grpFilter.Location = new Point(15, 70);
            grpFilter.Name = "grpFilter";
            grpFilter.Size = new Size(970, 80);
            grpFilter.TabIndex = 1;
            grpFilter.TabStop = false;
            grpFilter.Text = "Search Properties";
            // 
            // lblArea
            // 
            lblArea.AutoSize = true;
            lblArea.Location = new Point(15, 35);
            lblArea.Name = "lblArea";
            lblArea.Size = new Size(47, 23);
            lblArea.TabIndex = 0;
            lblArea.Text = "Area:";
            // 
            // cboArea
            // 
            cboArea.DropDownStyle = ComboBoxStyle.DropDownList;
            cboArea.Location = new Point(68, 32);
            cboArea.Name = "cboArea";
            cboArea.Size = new Size(150, 31);
            cboArea.TabIndex = 1;
            // 
            // lblMin
            // 
            lblMin.AutoSize = true;
            lblMin.Location = new Point(232, 35);
            lblMin.Name = "lblMin";
            lblMin.Size = new Size(52, 23);
            lblMin.TabIndex = 2;
            lblMin.Text = "Min $";
            // 
            // numMin
            // 
            numMin.Increment = new decimal(new int[] { 50, 0, 0, 0 });
            numMin.Location = new Point(288, 32);
            numMin.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numMin.Name = "numMin";
            numMin.Size = new Size(100, 30);
            numMin.TabIndex = 3;
            // 
            // lblMax
            // 
            lblMax.AutoSize = true;
            lblMax.Location = new Point(400, 35);
            lblMax.Name = "lblMax";
            lblMax.Size = new Size(55, 23);
            lblMax.TabIndex = 4;
            lblMax.Text = "Max $";
            // 
            // numMax
            // 
            numMax.Increment = new decimal(new int[] { 50, 0, 0, 0 });
            numMax.Location = new Point(458, 32);
            numMax.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numMax.Name = "numMax";
            numMax.Size = new Size(100, 30);
            numMax.TabIndex = 5;
            numMax.Value = new decimal(new int[] { 100000, 0, 0, 0 });
            // 
            // lblRooms
            // 
            lblRooms.AutoSize = true;
            lblRooms.Location = new Point(572, 35);
            lblRooms.Name = "lblRooms";
            lblRooms.Size = new Size(91, 23);
            lblRooms.TabIndex = 6;
            lblRooms.Text = "Min rooms";
            // 
            // numRooms
            // 
            numRooms.Location = new Point(666, 32);
            numRooms.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            numRooms.Name = "numRooms";
            numRooms.Size = new Size(60, 30);
            numRooms.TabIndex = 7;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.FromArgb(0, 82, 147);
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(745, 30);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(100, 34);
            btnSearch.TabIndex = 8;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            // 
            // btnReset
            // 
            btnReset.FlatStyle = FlatStyle.Flat;
            btnReset.Location = new Point(855, 30);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(100, 34);
            btnReset.TabIndex = 9;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = true;
            // 
            // lblAvailable
            // 
            lblAvailable.AutoSize = true;
            lblAvailable.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblAvailable.Location = new Point(15, 160);
            lblAvailable.Name = "lblAvailable";
            lblAvailable.Size = new Size(180, 25);
            lblAvailable.TabIndex = 2;
            lblAvailable.Text = "Available Properties";
            // 
            // dgvProperties
            // 
            dgvProperties.AllowUserToAddRows = false;
            dgvProperties.AllowUserToDeleteRows = false;
            dgvProperties.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProperties.BackgroundColor = Color.White;
            dgvProperties.Location = new Point(15, 188);
            dgvProperties.MultiSelect = false;
            dgvProperties.Name = "dgvProperties";
            dgvProperties.ReadOnly = true;
            dgvProperties.RowHeadersVisible = false;
            dgvProperties.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProperties.Size = new Size(650, 270);
            dgvProperties.TabIndex = 3;
            // 
            // picPhoto
            // 
            picPhoto.BackColor = Color.White;
            picPhoto.BorderStyle = BorderStyle.FixedSingle;
            picPhoto.Location = new Point(680, 188);
            picPhoto.Name = "picPhoto";
            picPhoto.Size = new Size(305, 170);
            picPhoto.SizeMode = PictureBoxSizeMode.Zoom;
            picPhoto.TabIndex = 4;
            picPhoto.TabStop = false;
            // 
            // lblVisitDate
            // 
            lblVisitDate.AutoSize = true;
            lblVisitDate.Font = new Font("Segoe UI", 10F);
            lblVisitDate.Location = new Point(680, 366);
            lblVisitDate.Name = "lblVisitDate";
            lblVisitDate.Size = new Size(80, 23);
            lblVisitDate.TabIndex = 5;
            lblVisitDate.Text = "Visit date:";
            // 
            // dtpVisitDate
            // 
            dtpVisitDate.Font = new Font("Segoe UI", 10F);
            dtpVisitDate.Format = DateTimePickerFormat.Short;
            dtpVisitDate.Location = new Point(680, 390);
            dtpVisitDate.Name = "dtpVisitDate";
            dtpVisitDate.Size = new Size(305, 30);
            dtpVisitDate.TabIndex = 6;
            // 
            // btnRequestVisit
            // 
            btnRequestVisit.BackColor = Color.FromArgb(40, 167, 69);
            btnRequestVisit.FlatStyle = FlatStyle.Flat;
            btnRequestVisit.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRequestVisit.ForeColor = Color.White;
            btnRequestVisit.Location = new Point(680, 424);
            btnRequestVisit.Name = "btnRequestVisit";
            btnRequestVisit.Size = new Size(305, 36);
            btnRequestVisit.TabIndex = 7;
            btnRequestVisit.Text = "Request a Visit";
            btnRequestVisit.UseVisualStyleBackColor = false;
            // 
            // lblMyRequests
            // 
            lblMyRequests.AutoSize = true;
            lblMyRequests.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblMyRequests.Location = new Point(15, 470);
            lblMyRequests.Name = "lblMyRequests";
            lblMyRequests.Size = new Size(170, 25);
            lblMyRequests.TabIndex = 8;
            lblMyRequests.Text = "My Visit Requests";
            // 
            // dgvRequests
            // 
            dgvRequests.AllowUserToAddRows = false;
            dgvRequests.AllowUserToDeleteRows = false;
            dgvRequests.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRequests.BackgroundColor = Color.White;
            dgvRequests.Location = new Point(15, 498);
            dgvRequests.Name = "dgvRequests";
            dgvRequests.ReadOnly = true;
            dgvRequests.RowHeadersVisible = false;
            dgvRequests.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRequests.Size = new Size(970, 140);
            dgvRequests.TabIndex = 9;
            // 
            // TenantForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1000, 650);
            Controls.Add(dgvRequests);
            Controls.Add(lblMyRequests);
            Controls.Add(btnRequestVisit);
            Controls.Add(dtpVisitDate);
            Controls.Add(lblVisitDate);
            Controls.Add(picPhoto);
            Controls.Add(dgvProperties);
            Controls.Add(lblAvailable);
            Controls.Add(grpFilter);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "TenantForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Tenant Panel";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            grpFilter.ResumeLayout(false);
            grpFilter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numMin).EndInit();
            ((System.ComponentModel.ISupportInitialize)numMax).EndInit();
            ((System.ComponentModel.ISupportInitialize)numRooms).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvProperties).EndInit();
            ((System.ComponentModel.ISupportInitialize)picPhoto).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvRequests).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlHeader;
        private Label lblWelcome;
        private Button btnLogout;
        private GroupBox grpFilter;
        private Label lblArea;
        private ComboBox cboArea;
        private Label lblMin;
        private NumericUpDown numMin;
        private Label lblMax;
        private NumericUpDown numMax;
        private Label lblRooms;
        private NumericUpDown numRooms;
        private Button btnSearch;
        private Button btnReset;
        private Label lblAvailable;
        private DataGridView dgvProperties;
        private PictureBox picPhoto;
        private Label lblVisitDate;
        private DateTimePicker dtpVisitDate;
        private Button btnRequestVisit;
        private Label lblMyRequests;
        private DataGridView dgvRequests;
    }
}