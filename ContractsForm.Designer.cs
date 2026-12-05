namespace RealEstateRental
{
    partial class ContractsForm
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
            grpNew = new GroupBox();
            lblProperty = new Label();
            cboProperty = new ComboBox();
            lblTenant = new Label();
            cboTenant = new ComboBox();
            lblStart = new Label();
            dtpStart = new DateTimePicker();
            lblEnd = new Label();
            dtpEnd = new DateTimePicker();
            lblRent = new Label();
            numRent = new NumericUpDown();
            btnCreate = new Button();
            lblContracts = new Label();
            dgvContracts = new DataGridView();
            grpPayment = new GroupBox();
            lblSelected = new Label();
            lblMonth = new Label();
            dtpMonth = new DateTimePicker();
            lblAmount = new Label();
            numAmount = new NumericUpDown();
            btnPay = new Button();
            lblTotal = new Label();
            lblPayments = new Label();
            dgvPayments = new DataGridView();
            btnContracts = new Button();
            pnlHeader.SuspendLayout();
            grpNew.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numRent).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvContracts).BeginInit();
            grpPayment.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numAmount).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvPayments).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(0, 82, 147);
            pnlHeader.Controls.Add(btnContracts);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Margin = new Padding(3, 2, 3, 2);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(875, 41);
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(13, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(193, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Contracts & Payments";
            // 
            // grpNew
            // 
            grpNew.Controls.Add(lblProperty);
            grpNew.Controls.Add(cboProperty);
            grpNew.Controls.Add(lblTenant);
            grpNew.Controls.Add(cboTenant);
            grpNew.Controls.Add(lblStart);
            grpNew.Controls.Add(dtpStart);
            grpNew.Controls.Add(lblEnd);
            grpNew.Controls.Add(dtpEnd);
            grpNew.Controls.Add(lblRent);
            grpNew.Controls.Add(numRent);
            grpNew.Controls.Add(btnCreate);
            grpNew.Font = new Font("Segoe UI", 10F);
            grpNew.Location = new Point(13, 49);
            grpNew.Margin = new Padding(3, 2, 3, 2);
            grpNew.Name = "grpNew";
            grpNew.Padding = new Padding(3, 2, 3, 2);
            grpNew.Size = new Size(849, 82);
            grpNew.TabIndex = 1;
            grpNew.TabStop = false;
            grpNew.Text = "New Contract";
            // 
            // lblProperty
            // 
            lblProperty.AutoSize = true;
            lblProperty.Location = new Point(13, 22);
            lblProperty.Name = "lblProperty";
            lblProperty.Size = new Size(120, 19);
            lblProperty.TabIndex = 0;
            lblProperty.Text = "Available property";
            // 
            // cboProperty
            // 
            cboProperty.DropDownStyle = ComboBoxStyle.DropDownList;
            cboProperty.Location = new Point(13, 40);
            cboProperty.Margin = new Padding(3, 2, 3, 2);
            cboProperty.Name = "cboProperty";
            cboProperty.Size = new Size(228, 25);
            cboProperty.TabIndex = 1;
            // 
            // lblTenant
            // 
            lblTenant.AutoSize = true;
            lblTenant.Location = new Point(254, 22);
            lblTenant.Name = "lblTenant";
            lblTenant.Size = new Size(50, 19);
            lblTenant.TabIndex = 2;
            lblTenant.Text = "Tenant";
            // 
            // cboTenant
            // 
            cboTenant.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTenant.Location = new Point(254, 40);
            cboTenant.Margin = new Padding(3, 2, 3, 2);
            cboTenant.Name = "cboTenant";
            cboTenant.Size = new Size(176, 25);
            cboTenant.TabIndex = 3;
            // 
            // lblStart
            // 
            lblStart.AutoSize = true;
            lblStart.Location = new Point(442, 22);
            lblStart.Name = "lblStart";
            lblStart.Size = new Size(69, 19);
            lblStart.TabIndex = 4;
            lblStart.Text = "Start date";
            // 
            // dtpStart
            // 
            dtpStart.Format = DateTimePickerFormat.Short;
            dtpStart.Location = new Point(442, 40);
            dtpStart.Margin = new Padding(3, 2, 3, 2);
            dtpStart.Name = "dtpStart";
            dtpStart.Size = new Size(114, 25);
            dtpStart.TabIndex = 5;
            // 
            // lblEnd
            // 
            lblEnd.AutoSize = true;
            lblEnd.Location = new Point(569, 22);
            lblEnd.Name = "lblEnd";
            lblEnd.Size = new Size(63, 19);
            lblEnd.TabIndex = 6;
            lblEnd.Text = "End date";
            // 
            // dtpEnd
            // 
            dtpEnd.Format = DateTimePickerFormat.Short;
            dtpEnd.Location = new Point(569, 40);
            dtpEnd.Margin = new Padding(3, 2, 3, 2);
            dtpEnd.Name = "dtpEnd";
            dtpEnd.Size = new Size(114, 25);
            dtpEnd.TabIndex = 7;
            // 
            // lblRent
            // 
            lblRent.AutoSize = true;
            lblRent.Location = new Point(696, 22);
            lblRent.Name = "lblRent";
            lblRent.Size = new Size(49, 19);
            lblRent.TabIndex = 8;
            lblRent.Text = "Rent $";
            // 
            // numRent
            // 
            numRent.Increment = new decimal(new int[] { 50, 0, 0, 0 });
            numRent.Location = new Point(696, 40);
            numRent.Margin = new Padding(3, 2, 3, 2);
            numRent.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numRent.Name = "numRent";
            numRent.Size = new Size(70, 25);
            numRent.TabIndex = 9;
            // 
            // btnCreate
            // 
            btnCreate.BackColor = Color.FromArgb(40, 167, 69);
            btnCreate.FlatStyle = FlatStyle.Flat;
            btnCreate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCreate.ForeColor = Color.White;
            btnCreate.Location = new Point(774, 38);
            btnCreate.Margin = new Padding(3, 2, 3, 2);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(66, 27);
            btnCreate.TabIndex = 10;
            btnCreate.Text = "Create";
            btnCreate.UseVisualStyleBackColor = false;
            // 
            // lblContracts
            // 
            lblContracts.AutoSize = true;
            lblContracts.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblContracts.Location = new Point(13, 139);
            lblContracts.Name = "lblContracts";
            lblContracts.Size = new Size(76, 20);
            lblContracts.TabIndex = 2;
            lblContracts.Text = "Contracts";
            // 
            // dgvContracts
            // 
            dgvContracts.AllowUserToAddRows = false;
            dgvContracts.AllowUserToDeleteRows = false;
            dgvContracts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvContracts.BackgroundColor = Color.White;
            dgvContracts.Location = new Point(13, 159);
            dgvContracts.Margin = new Padding(3, 2, 3, 2);
            dgvContracts.MultiSelect = false;
            dgvContracts.Name = "dgvContracts";
            dgvContracts.ReadOnly = true;
            dgvContracts.RowHeadersVisible = false;
            dgvContracts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvContracts.Size = new Size(849, 150);
            dgvContracts.TabIndex = 3;
            // 
            // grpPayment
            // 
            grpPayment.Controls.Add(lblSelected);
            grpPayment.Controls.Add(lblMonth);
            grpPayment.Controls.Add(dtpMonth);
            grpPayment.Controls.Add(lblAmount);
            grpPayment.Controls.Add(numAmount);
            grpPayment.Controls.Add(btnPay);
            grpPayment.Controls.Add(lblTotal);
            grpPayment.Font = new Font("Segoe UI", 10F);
            grpPayment.Location = new Point(13, 316);
            grpPayment.Margin = new Padding(3, 2, 3, 2);
            grpPayment.Name = "grpPayment";
            grpPayment.Padding = new Padding(3, 2, 3, 2);
            grpPayment.Size = new Size(315, 154);
            grpPayment.TabIndex = 4;
            grpPayment.TabStop = false;
            grpPayment.Text = "Record Payment";
            // 
            // lblSelected
            // 
            lblSelected.Location = new Point(13, 22);
            lblSelected.Name = "lblSelected";
            lblSelected.Size = new Size(289, 19);
            lblSelected.TabIndex = 0;
            lblSelected.Text = "Select a contract above";
            // 
            // lblMonth
            // 
            lblMonth.AutoSize = true;
            lblMonth.Location = new Point(13, 46);
            lblMonth.Name = "lblMonth";
            lblMonth.Size = new Size(51, 19);
            lblMonth.TabIndex = 1;
            lblMonth.Text = "Month";
            // 
            // dtpMonth
            // 
            dtpMonth.CustomFormat = "yyyy-MM";
            dtpMonth.Format = DateTimePickerFormat.Custom;
            dtpMonth.Location = new Point(13, 64);
            dtpMonth.Margin = new Padding(3, 2, 3, 2);
            dtpMonth.Name = "dtpMonth";
            dtpMonth.ShowUpDown = true;
            dtpMonth.Size = new Size(132, 25);
            dtpMonth.TabIndex = 2;
            // 
            // lblAmount
            // 
            lblAmount.AutoSize = true;
            lblAmount.Location = new Point(158, 46);
            lblAmount.Name = "lblAmount";
            lblAmount.Size = new Size(71, 19);
            lblAmount.TabIndex = 3;
            lblAmount.Text = "Amount $";
            // 
            // numAmount
            // 
            numAmount.Location = new Point(158, 64);
            numAmount.Margin = new Padding(3, 2, 3, 2);
            numAmount.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numAmount.Name = "numAmount";
            numAmount.Size = new Size(140, 25);
            numAmount.TabIndex = 4;
            // 
            // btnPay
            // 
            btnPay.BackColor = Color.FromArgb(0, 82, 147);
            btnPay.FlatStyle = FlatStyle.Flat;
            btnPay.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnPay.ForeColor = Color.White;
            btnPay.Location = new Point(13, 98);
            btnPay.Margin = new Padding(3, 2, 3, 2);
            btnPay.Name = "btnPay";
            btnPay.Size = new Size(284, 27);
            btnPay.TabIndex = 5;
            btnPay.Text = "Record Payment";
            btnPay.UseVisualStyleBackColor = false;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotal.Location = new Point(13, 130);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(100, 19);
            lblTotal.TabIndex = 6;
            lblTotal.Text = "Total paid: $0";
            // 
            // lblPayments
            // 
            lblPayments.AutoSize = true;
            lblPayments.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblPayments.Location = new Point(341, 316);
            lblPayments.Name = "lblPayments";
            lblPayments.Size = new Size(78, 20);
            lblPayments.TabIndex = 5;
            lblPayments.Text = "Payments";
            // 
            // dgvPayments
            // 
            dgvPayments.AllowUserToAddRows = false;
            dgvPayments.AllowUserToDeleteRows = false;
            dgvPayments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPayments.BackgroundColor = Color.White;
            dgvPayments.Location = new Point(341, 336);
            dgvPayments.Margin = new Padding(3, 2, 3, 2);
            dgvPayments.Name = "dgvPayments";
            dgvPayments.ReadOnly = true;
            dgvPayments.RowHeadersVisible = false;
            dgvPayments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPayments.Size = new Size(521, 135);
            dgvPayments.TabIndex = 6;
            // 
            // btnContracts
            // 
            btnContracts.BackColor = Color.White;
            btnContracts.FlatStyle = FlatStyle.Flat;
            btnContracts.ForeColor = Color.FromArgb(0, 82, 147);
            btnContracts.Location = new Point(507, 8);
            btnContracts.Name = "btnContracts";
            btnContracts.Size = new Size(180, 30);
            btnContracts.TabIndex = 7;
            btnContracts.Text = "Contracts";
            btnContracts.UseVisualStyleBackColor = false;
            // 
            // ContractsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(875, 480);
            Controls.Add(dgvPayments);
            Controls.Add(lblPayments);
            Controls.Add(grpPayment);
            Controls.Add(dgvContracts);
            Controls.Add(lblContracts);
            Controls.Add(grpNew);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(3, 2, 3, 2);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ContractsForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Contracts & Payments";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            grpNew.ResumeLayout(false);
            grpNew.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numRent).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvContracts).EndInit();
            grpPayment.ResumeLayout(false);
            grpPayment.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numAmount).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvPayments).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTitle;
        private GroupBox grpNew;
        private Label lblProperty;
        private ComboBox cboProperty;
        private Label lblTenant;
        private ComboBox cboTenant;
        private Label lblStart;
        private DateTimePicker dtpStart;
        private Label lblEnd;
        private DateTimePicker dtpEnd;
        private Label lblRent;
        private NumericUpDown numRent;
        private Button btnCreate;
        private Label lblContracts;
        private DataGridView dgvContracts;
        private GroupBox grpPayment;
        private Label lblSelected;
        private Label lblMonth;
        private DateTimePicker dtpMonth;
        private Label lblAmount;
        private NumericUpDown numAmount;
        private Button btnPay;
        private Label lblPayments;
        private DataGridView dgvPayments;
        private Label lblTotal;
        private Button btnContracts;
    }
}