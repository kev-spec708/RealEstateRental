using RealEstateRental.Data;
using RealEstateRental.Models;

namespace RealEstateRental
{
    public partial class VisitRequestsForm : Form
    {
        public VisitRequestsForm()
        {
            InitializeComponent();

            // Connect events
            Load += VisitRequestsForm_Load;
            cboFilter.SelectedIndexChanged += (s, e) => LoadRequests();
            btnAccept.Click += btnAccept_Click;
            btnDecline.Click += btnDecline_Click;
            btnClose.Click += (s, e) => Close();
        }

        private void VisitRequestsForm_Load(object? sender, EventArgs e)
        {
            cboFilter.Items.AddRange(new object[] { "All", "Pending", "Accepted", "Declined" });
            cboFilter.SelectedIndex = 1;   // show Pending first (this also loads the table)
        }

        // Requests for THIS owner's properties: join requests + properties + tenants
        private void LoadRequests()
        {
            int ownerId = DataStore.CurrentUser!.Id;
            string filter = cboFilter.Text;

            var result =
                from v in DataStore.VisitRequests
                join p in DataStore.Properties on v.PropertyId equals p.Id
                join t in DataStore.Users on v.TenantId equals t.Id
                where p.OwnerId == ownerId
                   && (filter == "All" || v.Status.ToString() == filter)
                orderby v.VisitDate
                select new
                {
                    v.Id,
                    Property = p.Type + " - " + p.Area,
                    Tenant = t.FullName,
                    Phone = t.Phone,
                    Date = v.VisitDate.ToShortDateString(),
                    Status = v.Status.ToString()
                };

            dgvRequests.DataSource = result.ToList();
            dgvRequests.ClearSelection();
        }

        private void btnAccept_Click(object? sender, EventArgs e)
        {
            ChangeStatus(VisitStatus.Accepted);
        }

        private void btnDecline_Click(object? sender, EventArgs e)
        {
            ChangeStatus(VisitStatus.Declined);
        }

        private void ChangeStatus(VisitStatus newStatus)
        {
            if (dgvRequests.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a request from the table first.", "Visit Requests",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = (int)dgvRequests.SelectedRows[0].Cells["Id"].Value;
            VisitRequest? request = DataStore.VisitRequests.FirstOrDefault(v => v.Id == id);
            if (request == null) return;

            // Only pending requests can be answered
            if (request.Status != VisitStatus.Pending)
            {
                MessageBox.Show($"This request was already {request.Status.ToString().ToLower()}.", "Visit Requests",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            request.Status = newStatus;
            LoadRequests();

            MessageBox.Show($"Request {newStatus.ToString().ToLower()}.", "Done",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}