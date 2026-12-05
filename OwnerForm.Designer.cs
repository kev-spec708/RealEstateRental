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
            btnVisits = new Button();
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
            btnContracts = new Button();
            pnlHeader.SuspendLayout();
            grpDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numRooms).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numRent).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picPhoto).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(0, 82, 147);
            pnlHeader.Controls.Add(btnContracts);
            pnlHeader.Controls.Add(btnVisits);
            pnlHeader.Controls.Add(lblWelcome);
            pnlHeader.Controls.Add(btnLogout);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Margin = new Padding(3, 2, 3, 2);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(858, 45);
            pnlHeader.TabIndex = 0;
            // 
            // btnVisits
            // 
            btnVisits.BackColor = Color.White;
            btnVisits.FlatStyle = FlatStyle.Flat;
            btnVisits.Location = new Point(653, 11);
            btnVisits.Name = "btnVisits";
            btnVisits.Size = new Size(94, 23);
            btnVisits.TabIndex = 5;
            btnVisits.Text = "Visit Requests";
            btnVisits.UseVisualStyleBackColor = false;
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblWelcome.ForeColor = Color.White;
            lblWelcome.Location = new Point(18, 10);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(93, 25);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Welcome";
            // 
            // btnLogout
            // 
            btnLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLogout.BackColor = Color.White;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.ForeColor = Color.FromArgb(0, 82, 147);
            btnLogout.Location = new Point(753, 11);
            btnLogout.Margin = new Padding(3, 2, 3, 2);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(88, 22);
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
            grpDetails.Location = new Point(13, 56);
            grpDetails.Margin = new Padding(3, 2, 3, 2);
            grpDetails.Name = "grpDetails";
            grpDetails.Padding = new Padding(3, 2, 3, 2);
            grpDetails.Size = new Size(280, 386);
            grpDetails.TabIndex = 1;
            grpDetails.TabStop = false;
            grpDetails.Text = "Property Details";
            // 
            // lblType
            // 
            lblType.AutoSize = true;
            lblType.Location = new Point(13, 22);
            lblType.Name = "lblType";
            lblType.Size = new Size(37, 19);
            lblType.TabIndex = 0;
            lblType.Text = "Type";
            // 
            // cboType
            // 
            cboType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboType.Location = new Point(13, 39);
            cboType.Margin = new Padding(3, 2, 3, 2);
            cboType.Name = "cboType";
            cboType.Size = new Size(254, 25);
            cboType.TabIndex = 1;
            // 
            // lblArea
            // 
            lblArea.AutoSize = true;
            lblArea.Location = new Point(13, 68);
            lblArea.Name = "lblArea";
            lblArea.Size = new Size(37, 19);
            lblArea.TabIndex = 2;
            lblArea.Text = "Area";
            // 
            // cboArea
            // 
            cboArea.Location = new Point(13, 84);
            cboArea.Margin = new Padding(3, 2, 3, 2);
            cboArea.Name = "cboArea";
            cboArea.Size = new Size(254, 25);
            cboArea.TabIndex = 3;
            // 
            // lblRooms
            // 
            lblRooms.AutoSize = true;
            lblRooms.Location = new Point(13, 112);
            lblRooms.Name = "lblRooms";
            lblRooms.Size = new Size(51, 19);
            lblRooms.TabIndex = 4;
            lblRooms.Text = "Rooms";
            // 
            // numRooms
            // 
            numRooms.Location = new Point(13, 129);
            numRooms.Margin = new Padding(3, 2, 3, 2);
            numRooms.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            numRooms.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numRooms.Name = "numRooms";
            numRooms.Size = new Size(114, 25);
            numRooms.TabIndex = 5;
            numRooms.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblRent
            // 
            lblRent.AutoSize = true;
            lblRent.Location = new Point(140, 112);
            lblRent.Name = "lblRent";
            lblRent.Size = new Size(113, 19);
            lblRent.TabIndex = 6;
            lblRent.Text = "Monthly Rent ($)";
            // 
            // numRent
            // 
            numRent.Increment = new decimal(new int[] { 50, 0, 0, 0 });
            numRent.Location = new Point(140, 129);
            numRent.Margin = new Padding(3, 2, 3, 2);
            numRent.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numRent.Name = "numRent";
            numRent.Size = new Size(127, 25);
            numRent.TabIndex = 7;
            // 
            // chkRented
            // 
            chkRented.AutoSize = true;
            chkRented.Location = new Point(13, 159);
            chkRented.Margin = new Padding(3, 2, 3, 2);
            chkRented.Name = "chkRented";
            chkRented.Size = new Size(71, 23);
            chkRented.TabIndex = 8;
            chkRented.Text = "Rented";
            chkRented.UseVisualStyleBackColor = true;
            // 
            // picPhoto
            // 
            picPhoto.BorderStyle = BorderStyle.FixedSingle;
            picPhoto.Location = new Point(13, 184);
            picPhoto.Margin = new Padding(3, 2, 3, 2);
            picPhoto.Name = "picPhoto";
            picPhoto.Size = new Size(254, 106);
            picPhoto.SizeMode = PictureBoxSizeMode.Zoom;
            picPhoto.TabIndex = 9;
            picPhoto.TabStop = false;
            // 
            // btnBrowse
            // 
            btnBrowse.Location = new Point(13, 294);
            btnBrowse.Margin = new Padding(3, 2, 3, 2);
            btnBrowse.Name = "btnBrowse";
            btnBrowse.Size = new Size(254, 24);
            btnBrowse.TabIndex = 10;
            btnBrowse.Text = "Choose Photo...";
            btnBrowse.UseVisualStyleBackColor = true;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(40, 167, 69);
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(13, 324);
            btnAdd.Margin = new Padding(3, 2, 3, 2);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(122, 24);
            btnAdd.TabIndex = 11;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.FromArgb(0, 82, 147);
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(144, 324);
            btnUpdate.Margin = new Padding(3, 2, 3, 2);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(122, 24);
            btnUpdate.TabIndex = 12;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(220, 53, 69);
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(13, 352);
            btnDelete.Margin = new Padding(3, 2, 3, 2);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(122, 24);
            btnDelete.TabIndex = 13;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            // 
            // btnClear
            // 
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Location = new Point(144, 352);
            btnClear.Margin = new Padding(3, 2, 3, 2);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(122, 24);
            btnClear.TabIndex = 14;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI", 10F);
            lblSearch.Location = new Point(306, 60);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(52, 19);
            lblSearch.TabIndex = 2;
            lblSearch.Text = "Search:";
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 10F);
            txtSearch.Location = new Point(368, 58);
            txtSearch.Margin = new Padding(3, 2, 3, 2);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Type or area...";
            txtSearch.Size = new Size(263, 25);
            txtSearch.TabIndex = 3;
            // 
            // btnContracts
            // 
            btnContracts.BackColor = Color.White;
            btnContracts.FlatStyle = FlatStyle.Flat;
            btnContracts.Location = new Point(467, 10);
            btnContracts.Name = "btnContracts";
            btnContracts.Size = new Size(180, 30);
            btnContracts.TabIndex = 4;
            btnContracts.Text = "Contracts";
            btnContracts.UseVisualStyleBackColor = false;
            // 
            // OwnerForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(858, 454);
            Controls.Add(txtSearch);
            Controls.Add(lblSearch);
            Controls.Add(grpDetails);
            Controls.Add(pnlHeader);
            ForeColor = Color.FromArgb(0, 82, 147);
            Margin = new Padding(3, 2, 3, 2);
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
        private Button btnVisits;
        private Button btnContracts;
    }
}
