using RealEstateRental.Data;
using RealEstateRental.Models;

namespace RealEstateRental
{
    public partial class AdminForm : Form
    {
        public AdminForm()
        {
            InitializeComponent();

            // Connect events
            Load += AdminForm_Load;
            cboRole.SelectedIndexChanged += (s, e) => LoadUsers();
            btnLogout.Click += (s, e) => Close();
        }

        private void AdminForm_Load(object? sender, EventArgs e)
        {
            lblWelcome.Text = "Welcome, " + DataStore.CurrentUser!.FullName;

            LoadSummary();
            LoadReport();

            cboRole.Items.AddRange(new object[] { "All", "Admin", "Owner", "Tenant" });
            cboRole.SelectedIndex = 0;   // this also loads the users table
        }

        // The 5 boxes at the top (LINQ Count and Sum)
        private void LoadSummary()
        {
            int total = DataStore.Properties.Count;
            int available = DataStore.Properties.Count(p => !p.IsRented);
            int rented = DataStore.Properties.Count(p => p.IsRented);
            int users = DataStore.Users.Count;
            decimal income = DataStore.Payments.Sum(p => p.Amount);

            lblTotalProps.Text = $"Properties\n{total}";
            lblAvailable.Text = $"Available\n{available}";
            lblRented.Text = $"Rented\n{rented}";
            lblUsersCount.Text = $"Users\n{users}";
            lblIncome.Text = $"Rent collected\n${income}";
        }

        // Admin report: available and rented properties in each area (LINQ GroupBy)
        private void LoadReport()
        {
            var report = DataStore.Properties
                .GroupBy(p => p.Area)
                .Select(g => new
                {
                    Area = g.Key,
                    Total = g.Count(),
                    Available = g.Count(p => !p.IsRented),
                    Rented = g.Count(p => p.IsRented),
                    AvgRent = Math.Round(g.Average(p => p.MonthlyRent), 2)
                })
                .OrderBy(x => x.Area)
                .ToList();

            dgvReport.DataSource = report;
            dgvReport.ClearSelection();
        }

        // All users, filtered by role (passwords are NOT shown)
        private void LoadUsers()
        {
            string role = cboRole.Text;

            var users = DataStore.Users
                .Where(u => role == "All" || u.Role.ToString() == role)
                .OrderBy(u => u.Role)
                .ThenBy(u => u.FullName)
                .Select(u => new
                {
                    u.Id,
                    Name = u.FullName,
                    u.Username,
                    u.Phone,
                    Role = u.Role.ToString(),
                    Properties = DataStore.Properties.Count(p => p.OwnerId == u.Id)
                })
                .ToList();

            dgvUsers.DataSource = users;
            dgvUsers.ClearSelection();
        }
    }
}