using RealEstateRental.Data;
using RealEstateRental.Models;

namespace RealEstateRental
{
    public partial class TenantForm : Form
    {
        private int selectedPropertyId = 0;   // 0 = nothing selected

        public TenantForm()
        {
            InitializeComponent();

            // Connect events
            Load += TenantForm_Load;
            btnSearch.Click += btnSearch_Click;
            btnReset.Click += btnReset_Click;
            btnRequestVisit.Click += btnRequestVisit_Click;
            btnLogout.Click += btnLogout_Click;
            dgvProperties.CellClick += dgvProperties_CellClick;
        }

        private void TenantForm_Load(object? sender, EventArgs e)
        {
            lblWelcome.Text = "Welcome, " + DataStore.CurrentUser!.FullName;

            // Fill the Area list with "All" + every area that exists (LINQ Distinct)
            cboArea.Items.Add("All");
            var areas = DataStore.Properties
                .Select(p => p.Area)
                .Distinct()
                .OrderBy(a => a);
            foreach (string area in areas)
                cboArea.Items.Add(area);
            cboArea.SelectedIndex = 0;

            // A visit can only be booked from tomorrow onwards
            dtpVisitDate.MinDate = DateTime.Today.AddDays(1);
            dtpVisitDate.Value = DateTime.Today.AddDays(1);

            LoadProperties();
            LoadMyRequests();
        }

        // Search available properties (LINQ query with a JOIN to get the owner)
        private void LoadProperties()
        {
            string area = cboArea.Text;
            decimal min = numMin.Value;
            decimal max = numMax.Value;
            int rooms = (int)numRooms.Value;

            var result =
                from p in DataStore.Properties
                join u in DataStore.Users on p.OwnerId equals u.Id
                where !p.IsRented
                   && (area == "All" || p.Area == area)
                   && p.MonthlyRent >= min
                   && p.MonthlyRent <= max
                   && p.Rooms >= rooms
                orderby p.MonthlyRent
                select new
                {
                    p.Id,
                    p.Type,
                    p.Area,
                    p.Rooms,
                    Rent = p.MonthlyRent,
                    Owner = u.FullName,
                    Phone = u.Phone
                };

            dgvProperties.DataSource = result.ToList();
            dgvProperties.ClearSelection();
            selectedPropertyId = 0;
            picPhoto.ImageLocation = null;
        }

        // Show this tenant's visit requests (JOIN with Properties)
        private void LoadMyRequests()
        {
            int tenantId = DataStore.CurrentUser!.Id;

            var result =
                from v in DataStore.VisitRequests
                join p in DataStore.Properties on v.PropertyId equals p.Id
                where v.TenantId == tenantId
                orderby v.VisitDate descending
                select new
                {
                    Request = v.Id,
                    Property = p.Type + " - " + p.Area,
                    Rent = p.MonthlyRent,
                    Date = v.VisitDate.ToShortDateString(),
                    Status = v.Status.ToString()
                };

            dgvRequests.DataSource = result.ToList();
            dgvRequests.ClearSelection();
        }

        private void btnSearch_Click(object? sender, EventArgs e)
        {
            if (numMin.Value > numMax.Value)
            {
                MessageBox.Show("Min price can't be greater than max price.", "Search",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            LoadProperties();
        }

        private void btnReset_Click(object? sender, EventArgs e)
        {
            cboArea.SelectedIndex = 0;
            numMin.Value = 0;
            numMax.Value = numMax.Maximum;
            numRooms.Value = 0;
            LoadProperties();
        }

        // Clicking a property shows its photo
        private void dgvProperties_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            selectedPropertyId = (int)dgvProperties.Rows[e.RowIndex].Cells["Id"].Value;
            Property? p = DataStore.Properties.FirstOrDefault(x => x.Id == selectedPropertyId);

            picPhoto.ImageLocation = (p != null && File.Exists(p.PhotoPath)) ? p.PhotoPath : null;
        }

        private void btnRequestVisit_Click(object? sender, EventArgs e)
        {
            if (selectedPropertyId == 0)
            {
                MessageBox.Show("Select a property from the table first.", "Request visit",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int tenantId = DataStore.CurrentUser!.Id;

            // Don't allow two pending requests for the same property (LINQ Any)
            bool alreadyPending = DataStore.VisitRequests.Any(v =>
                v.PropertyId == selectedPropertyId &&
                v.TenantId == tenantId &&
                v.Status == VisitStatus.Pending);

            if (alreadyPending)
            {
                MessageBox.Show("You already have a pending request for this property.", "Request visit",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            VisitRequest request = new VisitRequest
            {
                Id = DataStore.NextId(DataStore.VisitRequests, v => v.Id),
                PropertyId = selectedPropertyId,
                TenantId = tenantId,
                VisitDate = dtpVisitDate.Value.Date,
                Status = VisitStatus.Pending
            };

            DataStore.VisitRequests.Add(request);
            LoadMyRequests();
            MessageBox.Show("Visit requested! The owner will accept or decline it.", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnLogout_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}