using RealEstateRental.Data;
using RealEstateRental.Models;

namespace RealEstateRental
{
    public partial class OwnerForm : Form
    {
        private int selectedId = 0;          // 0 = no property selected
        private string currentPhotoPath = "";

        public OwnerForm()
        {
            InitializeComponent();

            // Connect events
            Load += OwnerForm_Load;
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
            btnBrowse.Click += btnBrowse_Click;
            btnLogout.Click += btnLogout_Click;
            btnVisits.Click += btnVisits_Click;                 // NEW
            btnContracts.Click += btnContracts_Click;
            txtSearch.TextChanged += txtSearch_TextChanged;
            dgvProperties.CellClick += dgvProperties_CellClick;
        }

        private void OwnerForm_Load(object? sender, EventArgs e)
        {
            lblWelcome.Text = "Welcome, " + DataStore.CurrentUser!.FullName;

            cboType.Items.AddRange(new object[] { "Apartment", "House", "Studio", "Villa", "Office" });
            cboArea.Items.AddRange(new object[] { "Beirut", "Jounieh", "Byblos", "Tripoli", "Saida", "Tyre", "Zahle" });

            LoadProperties();
            UpdateVisitsButton();                               // NEW
        }

        // Shows the owner's properties in the table (LINQ: Where, OrderBy, Select)
        private void LoadProperties()
        {
            int ownerId = DataStore.CurrentUser!.Id;
            string search = txtSearch.Text.Trim().ToLower();

            var list = DataStore.Properties
                .Where(p => p.OwnerId == ownerId)
                .Where(p => search == ""
                         || p.Type.ToLower().Contains(search)
                         || p.Area.ToLower().Contains(search))
                .OrderBy(p => p.Id)
                .Select(p => new
                {
                    p.Id,
                    p.Type,
                    p.Area,
                    p.Rooms,
                    Rent = p.MonthlyRent,
                    Status = p.IsRented ? "Rented" : "Available"
                })
                .ToList();

            dgvProperties.DataSource = list;
            dgvProperties.ClearSelection();
        }

        // Clicking a row fills the fields on the left
        private void dgvProperties_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;   // header clicked

            int id = (int)dgvProperties.Rows[e.RowIndex].Cells["Id"].Value;
            Property? p = DataStore.Properties.FirstOrDefault(x => x.Id == id);
            if (p == null) return;

            selectedId = p.Id;
            cboType.Text = p.Type;
            cboArea.Text = p.Area;
            numRooms.Value = p.Rooms;
            numRent.Value = p.MonthlyRent;
            chkRented.Checked = p.IsRented;

            currentPhotoPath = p.PhotoPath;
            picPhoto.ImageLocation = File.Exists(p.PhotoPath) ? p.PhotoPath : null;
        }

        private bool ValidateInput()
        {
            if (cboType.SelectedIndex < 0)
            {
                MessageBox.Show("Please choose a property type.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (cboArea.Text.Trim() == "")
            {
                MessageBox.Show("Please enter the area.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (numRent.Value <= 0)
            {
                MessageBox.Show("Monthly rent must be greater than 0.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            Property p = new Property
            {
                Id = DataStore.NextId(DataStore.Properties, x => x.Id),
                OwnerId = DataStore.CurrentUser!.Id,
                Type = cboType.Text,
                Area = cboArea.Text.Trim(),
                Rooms = (int)numRooms.Value,
                MonthlyRent = numRent.Value,
                IsRented = chkRented.Checked,
                PhotoPath = currentPhotoPath
            };

            DataStore.Properties.Add(p);
            LoadProperties();
            ClearFields();
            MessageBox.Show("Property added.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Select a property from the table first.", "Update", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!ValidateInput()) return;

            Property? p = DataStore.Properties.FirstOrDefault(x => x.Id == selectedId);
            if (p == null) return;

            p.Type = cboType.Text;
            p.Area = cboArea.Text.Trim();
            p.Rooms = (int)numRooms.Value;
            p.MonthlyRent = numRent.Value;
            p.IsRented = chkRented.Checked;
            p.PhotoPath = currentPhotoPath;

            LoadProperties();
            ClearFields();
            MessageBox.Show("Property updated.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Select a property from the table first.", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Property? p = DataStore.Properties.FirstOrDefault(x => x.Id == selectedId);
            if (p == null) return;

            if (p.IsRented)
            {
                MessageBox.Show("You can't delete a property that is currently rented.", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult answer = MessageBox.Show($"Delete this {p.Type} in {p.Area}?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            // Remove its visit requests too
            DataStore.VisitRequests.RemoveAll(v => v.PropertyId == p.Id);
            DataStore.Properties.Remove(p);

            LoadProperties();
            ClearFields();
            UpdateVisitsButton();                               // NEW (count may change)
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            selectedId = 0;
            cboType.SelectedIndex = -1;
            cboArea.Text = "";
            numRooms.Value = 1;
            numRent.Value = 0;
            chkRented.Checked = false;
            currentPhotoPath = "";
            picPhoto.ImageLocation = null;
            dgvProperties.ClearSelection();
        }

        private void btnBrowse_Click(object? sender, EventArgs e)
        {
            using OpenFileDialog ofd = new OpenFileDialog();
            ofd.Title = "Choose a property photo";
            ofd.Filter = "Images|*.jpg;*.jpeg;*.png;*.bmp";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                currentPhotoPath = ofd.FileName;
                picPhoto.ImageLocation = currentPhotoPath;
            }
        }

        private void txtSearch_TextChanged(object? sender, EventArgs e)
        {
            LoadProperties();   // live search while typing
        }

        // NEW: opens the visit requests window
        private void btnVisits_Click(object? sender, EventArgs e)
        {
            using VisitRequestsForm form = new VisitRequestsForm();
            form.ShowDialog();      // waits until it's closed
            UpdateVisitsButton();   // refresh the pending count
        }

        // NEW: shows how many pending requests this owner has, e.g. "Visit Requests (2)"
        private void UpdateVisitsButton()
        {
            int ownerId = DataStore.CurrentUser!.Id;

            int pending = DataStore.VisitRequests.Count(v =>
                v.Status == VisitStatus.Pending &&
                DataStore.Properties.Any(p => p.Id == v.PropertyId && p.OwnerId == ownerId));

            btnVisits.Text = $"Visit Requests ({pending})";
        }
                // Opens the contracts & payments window
        private void btnContracts_Click(object? sender, EventArgs e)
        {
            using ContractsForm form = new ContractsForm();
            form.ShowDialog();
            LoadProperties();   // a property may now be "Rented"
        }
        private void btnLogout_Click(object? sender, EventArgs e)
        {
            Close();   // LoginForm shows itself again when this closes
        }
    }
}