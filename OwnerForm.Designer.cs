namespace RealEstateRental
{
    partial class OwnerForm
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
            grpDetails = new GroupBox();
            lblType = new Label();
            cboType = new ComboBox();
            lblArea = new Label();
            cboArea = new ComboBox();
            lblRooms = new Label();
            numRooms = new NumericUpDown();
            lblRent = new Label();
            numRent = new NumericUpDown();
            chkRented = new CheckBox();
            picPhoto = new PictureBox();
            btnBrowse = new Button();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            lblSearch = new Label();
            txtSearch = new TextBox();
            dgvProperties = new DataGridView();
            pnlHeader.SuspendLayout();
            grpDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numRooms).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numRent).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picPhoto).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvProperties).BeginInit();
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
            btnLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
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
            // grpDetails
            // 
            grpDetails.Controls.Add(lblType);
            grpDetails.Controls.Add(cboType);
            grpDetails.Controls.Add(lblArea);
            grpDetails.Controls.Add(cboArea);
            grpDetails.Controls.Add(lblRooms);
            grpDetails.Controls.Add(numRooms);
            grpDetails.Controls.Add(lblRent);
            grpDetails.Controls.Add(numRent);
            grpDetails.Controls.Add(chkRented);
            grpDetails.Controls.Add(picPhoto);
            grpDetails.Controls.Add(btnBrowse);
            grpDetails.Controls.Add(btnAdd);
            grpDetails.Controls.Add(btnUpdate);
            grpDetails.Controls.Add(btnDelete);
            grpDetails.Controls.Add(btnClear);
            grpDetails.Font = new Font("Segoe UI", 10F);
            grpDetails.Location = new Point(15, 75);
            grpDetails.Name = "grpDetails";
            grpDetails.Size = new Size(320, 515);
            grpDetails.TabIndex = 1;
            grpDetails.TabStop = false;
            grpDetails.Text = "Property Details";
            // 
            // lblType
            // 
            lblType.AutoSize = true;
            lblType.Location = new Point(15, 30);
            lblType.Name = "lblType";
            lblType.Size = new Size(40, 23);
            lblType.TabIndex = 0;
            lblType.Text = "Type";
            // 
            // cboType
            // 
            cboType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboType.Location = new Point(15, 52);
            cboType.Name = "cboType";
            cboType.Size = new Size(290, 31);
            cboType.TabIndex = 1;
            // 
            // lblArea
            // 
            lblArea.AutoSize = true;
            lblArea.Location = new Point(15, 90);
            lblArea.Name = "lblArea";
            lblArea.Size = new Size(42, 23);
            lblArea.TabIndex = 2;
            lblArea.Text = "Area";
            // 
            // cboArea
            // 
            cboArea.Location = new Point(15, 112);
            cboArea.Name = "cboArea";
            cboArea.Size = new Size(290, 31);
            cboArea.TabIndex = 3;
            // 
            // lblRooms
            // 
            lblRooms.AutoSize = true;
            lblRooms.Location = new Point(15, 150);
            lblRooms.Name = "lblRooms";
            lblRooms.Size = new Size(59, 23);
            lblRooms.TabIndex = 4;
            lblRooms.Text = "Rooms";
            // 
            // numRooms
            // 
            numRooms.Location = new Point(15, 172);
            numRooms.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            numRooms.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numRooms.Name = "numRooms";
            numRooms.Size = new Size(130, 30);
            numRooms.TabIndex = 5;
            numRooms.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblRent
            // 
            lblRent.AutoSize = true;
            lblRent.Location = new Point(160, 150);
            lblRent.Name = "lblRent";
            lblRent.Size = new Size(135, 23);
            lblRent.TabIndex = 6;
            lblRent.Text = "Monthly Rent ($)";
            // 
            // numRent
            // 
            numRent.Increment = new decimal(new int[] { 50, 0, 0, 0 });
            numRent.Location = new Point(160, 172);
            numRent.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numRent.Name = "numRent";
            numRent.Size = new Size(145, 30);
            numRent.TabIndex = 7;
            // 
            // chkRented
            // 
            chkRented.AutoSize = true;
            chkRented.Location = new Point(15, 212);
            chkRented.Name = "chkRented";
            chkRented.Size = new Size(85, 27);
            chkRented.TabIndex = 8;
            chkRented.Text = "Rented";
            chkRented.UseVisualStyleBackColor = true;
            // 
            // picPhoto
            // 
            picPhoto.BorderStyle = BorderStyle.FixedSingle;
            picPhoto.Location = new Point(15, 245);
            picPhoto.Name = "picPhoto";
            picPhoto.Size = new Size(290, 140);
            picPhoto.SizeMode = PictureBoxSizeMode.Zoom;
            picPhoto.TabIndex = 9;
            picPhoto.TabStop = false;
            // 
            // btnBrowse
            // 
            btnBrowse.Location = new Point(15, 392);
            btnBrowse.Name = "btnBrowse";
            btnBrowse.Size = new Size(290, 32);
            btnBrowse.TabIndex = 10;
            btnBrowse.Text = "Choose Photo...";
            btnBrowse.UseVisualStyleBackColor = true;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(40, 167, 69);
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(15, 432);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(140, 32);
            btnAdd.TabIndex = 11;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.FromArgb(0, 82, 147);
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(165, 432);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(140, 32);
            btnUpdate.TabIndex = 12;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(220, 53, 69);
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(15, 470);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(140, 32);
            btnDelete.TabIndex = 13;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            // 
            // btnClear
            // 
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Location = new Point(165, 470);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(140, 32);
            btnClear.TabIndex = 14;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI", 10F);
            lblSearch.Location = new Point(350, 80);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(64, 23);
            lblSearch.TabIndex = 2;
            lblSearch.Text = "Search:";
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 10F);
            txtSearch.Location = new Point(420, 77);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Type or area...";
            txtSearch.Size = new Size(300, 30);
            txtSearch.TabIndex = 3;
            // 
            // dgvProperties
            // 
            dgvProperties.AllowUserToAddRows = false;
            dgvProperties.AllowUserToDeleteRows = false;
            dgvProperties.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvProperties.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProperties.BackgroundColor = Color.White;
            dgvProperties.Location = new Point(350, 115);
            dgvProperties.MultiSelect = false;
            dgvProperties.Name = "dgvProperties";
            dgvProperties.ReadOnly = true;
            dgvProperties.RowHeadersVisible = false;
            dgvProperties.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProperties.Size = new Size(635, 475);
            dgvProperties.TabIndex = 4;
            // 
            // OwnerForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1000, 605);
            Controls.Add(dgvProperties);
            Controls.Add(txtSearch);
            Controls.Add(lblSearch);
            Controls.Add(grpDetails);
            Controls.Add(pnlHeader);
            Name = "OwnerForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Owner Panel";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            grpDetails.ResumeLayout(false);
            grpDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numRooms).EndInit();
            ((System.ComponentModel.ISupportInitialize)numRent).EndInit();
            ((System.ComponentModel.ISupportInitialize)picPhoto).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvProperties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlHeader;
        private Label lblWelcome;
        private Button btnLogout;
        private GroupBox grpDetails;
        private Label lblType;
        private ComboBox cboType;
        private Label lblArea;
        private ComboBox cboArea;
        private Label lblRooms;
        private NumericUpDown numRooms;
        private Label lblRent;
        private NumericUpDown numRent;
        private CheckBox chkRented;
        private PictureBox picPhoto;
        private Button btnBrowse;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private Label lblSearch;
        private TextBox txtSearch;
        private DataGridView dgvProperties;
    }
}