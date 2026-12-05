using RealEstateRental.Data;
using RealEstateRental.Models;

namespace RealEstateRental
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();

            // Connect the controls to their methods
            btnLogin.Click += btnLogin_Click;
            btnExit.Click += btnExit_Click;
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
        }

        private void btnLogin_Click(object? sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            // 1. Check that both fields are filled
            if (username == "" || password == "")
            {
                MessageBox.Show("Please enter username and password.", "Missing info",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Find the user with LINQ
            User? user = DataStore.Users
                .FirstOrDefault(u => u.Username == username && u.Password == password);

            if (user == null)
            {
                MessageBox.Show("Wrong username or password.", "Login failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
                txtPassword.Focus();
                return;
            }

            // 3. Remember who logged in
            DataStore.CurrentUser = user;

            // 4. Open the right form for the role
            Form nextForm;
            if (user.Role == UserRole.Admin)
                nextForm = new AdminForm();
            else if (user.Role == UserRole.Owner)
                nextForm = new OwnerForm();
            else
                nextForm = new TenantForm();

            // 5. When that form closes, come back to Login (= logout)
            nextForm.FormClosed += (s, args) =>
            {
                DataStore.CurrentUser = null;
                txtPassword.Clear();
                this.Show();
            };

            this.Hide();
            nextForm.Show();
        }

        private void btnExit_Click(object? sender, EventArgs e)
        {
            Application.Exit();
        }

        private void chkShowPassword_CheckedChanged(object? sender, EventArgs e)
        {
            // Checked = show the password, unchecked = hide it with dots
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }
    }
}