using RealEstateRental.Data;
using RealEstateRental.Models;

namespace RealEstateRental
{
    public partial class ContractsForm : Form
    {
        private int selectedContractId = 0;   // 0 = no contract selected

        public ContractsForm()
        {
            InitializeComponent();

            // Connect events
            Load += ContractsForm_Load;
            cboProperty.SelectedIndexChanged += cboProperty_SelectedIndexChanged;
            btnCreate.Click += btnCreate_Click;
            dgvContracts.CellClick += dgvContracts_CellClick;
            btnPay.Click += btnPay_Click;
        }

        private void ContractsForm_Load(object? sender, EventArgs e)
        {
            dtpStart.Value = DateTime.Today;
            dtpEnd.Value = DateTime.Today.AddYears(1);
            dtpMonth.Value = DateTime.Today;

            LoadPropertyCombo();
            LoadTenantCombo();
            LoadContracts();
        }

        // Only this owner's properties that are NOT rented yet
        private void LoadPropertyCombo()
        {
            int ownerId = DataStore.CurrentUser!.Id;

            var list = DataStore.Properties
                .Where(p => p.OwnerId == ownerId && !p.IsRented)
                .Select(p => new { p.Id, Text = $"#{p.Id} {p.Type} - {p.Area} (${p.MonthlyRent})" })
                .ToList();

            cboProperty.DataSource = null;
            cboProperty.DisplayMember = "Text";
            cboProperty.ValueMember = "Id";
            cboProperty.DataSource = list;
            cboProperty.SelectedIndex = -1;
            numRent.Value = 0;
        }

        // All users with the Tenant role
        private void LoadTenantCombo()
        {
            var list = DataStore.Users
                .Where(u => u.Role == UserRole.Tenant)
                .Select(u => new { u.Id, Text = u.FullName })
                .ToList();

            cboTenant.DisplayMember = "Text";
            cboTenant.ValueMember = "Id";
            cboTenant.DataSource = list;
            cboTenant.SelectedIndex = -1;
        }

        // When a property is chosen, fill in its rent automatically
        private void cboProperty_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cboProperty.SelectedValue is int propertyId)
            {
                Property? p = DataStore.Properties.FirstOrDefault(x => x.Id == propertyId);
                if (p != null) numRent.Value = p.MonthlyRent;
            }
        }

        // Contracts on this owner's properties (JOIN contracts + properties + tenants)
        private void LoadContracts()
        {
            int ownerId = DataStore.CurrentUser!.Id;

            var result =
                from c in DataStore.Contracts
                join p in DataStore.Properties on c.PropertyId equals p.Id
                join t in DataStore.Users on c.TenantId equals t.Id
                where p.OwnerId == ownerId
                orderby c.StartDate descending
                select new
                {
                    c.Id,
                    Property = p.Type + " - " + p.Area,
                    Tenant = t.FullName,
                    Start = c.StartDate.ToShortDateString(),
                    End = c.EndDate.ToShortDateString(),
                    Rent = c.MonthlyRent,
                    Paid = DataStore.Payments.Where(x => x.ContractId == c.Id).Sum(x => x.Amount)
                };

            dgvContracts.DataSource = result.ToList();
            dgvContracts.ClearSelection();
        }

        private void btnCreate_Click(object? sender, EventArgs e)
        {
            // Validation
            if (cboProperty.SelectedValue is not int propertyId)
            {
                MessageBox.Show("Choose an available property.", "New contract", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cboTenant.SelectedValue is not int tenantId)
            {
                MessageBox.Show("Choose a tenant.", "New contract", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (dtpEnd.Value.Date <= dtpStart.Value.Date)
            {
                MessageBox.Show("End date must be after start date.", "New contract", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (numRent.Value <= 0)
            {
                MessageBox.Show("Rent must be greater than 0.", "New contract", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Property? property = DataStore.Properties.FirstOrDefault(p => p.Id == propertyId);
            if (property == null || property.IsRented)
            {
                MessageBox.Show("This property is not available.", "New contract", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Create the contract AND mark the property as rented
            // (in Phase 2 these two steps will be one database transaction)
            Contract contract = new Contract
            {
                Id = DataStore.NextId(DataStore.Contracts, c => c.Id),
                PropertyId = propertyId,
                TenantId = tenantId,
                StartDate = dtpStart.Value.Date,
                EndDate = dtpEnd.Value.Date,
                MonthlyRent = numRent.Value
            };
            DataStore.Contracts.Add(contract);
            property.IsRented = true;

            LoadPropertyCombo();   // that property disappears from the list
            cboTenant.SelectedIndex = -1;
            LoadContracts();

            MessageBox.Show("Contract created. The property is now rented.", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Selecting a contract shows its payments
        private void dgvContracts_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            selectedContractId = (int)dgvContracts.Rows[e.RowIndex].Cells["Id"].Value;
            Contract? c = DataStore.Contracts.FirstOrDefault(x => x.Id == selectedContractId);
            if (c == null) return;

            lblSelected.Text = $"Contract #{c.Id} selected";
            numAmount.Value = c.MonthlyRent;
            LoadPayments();
        }

        private void LoadPayments()
        {
            var list = DataStore.Payments
                .Where(x => x.ContractId == selectedContractId)
                .OrderBy(x => x.Month)
                .Select(x => new
                {
                    x.Id,
                    x.Month,
                    Date = x.PaymentDate.ToShortDateString(),
                    x.Amount
                })
                .ToList();

            dgvPayments.DataSource = list;
            dgvPayments.ClearSelection();

            decimal total = list.Sum(x => x.Amount);   // LINQ Sum
            lblTotal.Text = $"Total paid: ${total}";
        }

        private void btnPay_Click(object? sender, EventArgs e)
        {
            if (selectedContractId == 0)
            {
                MessageBox.Show("Select a contract from the table first.", "Payment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (numAmount.Value <= 0)
            {
                MessageBox.Show("Amount must be greater than 0.", "Payment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string month = dtpMonth.Value.ToString("yyyy-MM");

            // Don't allow paying the same month twice (LINQ Any)
            bool alreadyPaid = DataStore.Payments.Any(x => x.ContractId == selectedContractId && x.Month == month);
            if (alreadyPaid)
            {
                MessageBox.Show($"Rent for {month} is already paid.", "Payment", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Payment payment = new Payment
            {
                Id = DataStore.NextId(DataStore.Payments, x => x.Id),
                ContractId = selectedContractId,
                PaymentDate = DateTime.Today,
                Amount = numAmount.Value,
                Month = month
            };
            DataStore.Payments.Add(payment);

            LoadPayments();
            LoadContracts();   // refresh the "Paid" column

            MessageBox.Show($"Payment for {month} recorded.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}