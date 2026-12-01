using System;
using System.Windows.Forms;

namespace LeaveRequestSystem
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            this.FormClosed += (s, args) => Application.Exit();

            try
            {
                DatabaseHelper.InitializeDatabase();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database initialization error:\n{ex.Message}",
                                "SQL Server Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both username and password.",
                                "Missing Credentials",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Employee? authenticatedUser = DatabaseHelper.AuthenticateUser(username, password);

                if (authenticatedUser != null)
                {
                    txtPassword.Clear();

                    if (authenticatedUser.Role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
                    {
                        AdminDashboard adminForm = new AdminDashboard();
                        adminForm.Show();
                    }
                    else
                    {
                        MainDashboard dashboard = new MainDashboard(authenticatedUser);
                        dashboard.Show();
                    }

                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid username or password. Please try again.",
                                    "Authentication Failed",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database connection failed:\n{ex.Message}",
                                "Database Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }
    }
}