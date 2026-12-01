using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace LeaveRequestSystem
{
    public partial class MainDashboard : Form
    {
        private Employee currentEmployee;

        public MainDashboard(Employee employee)
        {
            InitializeComponent();
            currentEmployee = employee;

            lblHeader.Text = $"Welcome back, {currentEmployee.Name}";
            RefreshList();
        }

        public void RefreshList()
        {
            try
            {
                List<LeaveRequest> myRequests = DatabaseHelper.GetRequestsByEmployee(currentEmployee.ID);
                dgvRequests.Rows.Clear();

                int totalRequests = myRequests.Count;
                int acceptedDays = 0;
                int underReviewCount = 0;

                foreach (LeaveRequest req in myRequests)
                {
                    if (req.Status.Equals("Accepted", StringComparison.OrdinalIgnoreCase))
                        acceptedDays += req.DurationDays;
                    else if (req.Status.Equals("Under Review", StringComparison.OrdinalIgnoreCase))
                        underReviewCount++;

                    dgvRequests.Rows.Add(
                        req.Status.ToUpper(),
                        req.LeaveType,
                        $"{req.DurationDays} {(req.DurationDays == 1 ? "Day" : "Days")}",
                        req.RequestDate.ToString("MMM dd, yyyy")
                    );
                }

                lblSummaryInfo.Text =
                    $"My Leave Summary  •  Total Requests: {totalRequests}   |   Approved Days: {acceptedDays}   |   Under Review: {underReviewCount}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unable to load requests from database:\n{ex.Message}",
                                "Database Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }

        private void dgvRequests_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Value == null) return;

            if (e.ColumnIndex == 0 && e.CellStyle != null)
            {
                string status = e.Value.ToString() ?? string.Empty;
                e.CellStyle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);

                if (status == "ACCEPTED")
                {
                    e.CellStyle.ForeColor = Color.FromArgb(5, 150, 105);
                    e.CellStyle.BackColor = Color.FromArgb(236, 253, 245);
                    e.CellStyle.SelectionForeColor = Color.FromArgb(5, 150, 105);
                    e.CellStyle.SelectionBackColor = Color.FromArgb(209, 250, 229);
                }
                else if (status == "REJECTED")
                {
                    e.CellStyle.ForeColor = Color.FromArgb(225, 29, 72);
                    e.CellStyle.BackColor = Color.FromArgb(255, 241, 242);
                    e.CellStyle.SelectionForeColor = Color.FromArgb(225, 29, 72);
                    e.CellStyle.SelectionBackColor = Color.FromArgb(255, 228, 230);
                }
                else
                {
                    e.CellStyle.ForeColor = Color.FromArgb(217, 119, 6);
                    e.CellStyle.BackColor = Color.FromArgb(255, 251, 235);
                    e.CellStyle.SelectionForeColor = Color.FromArgb(217, 119, 6);
                    e.CellStyle.SelectionBackColor = Color.FromArgb(254, 243, 199);
                }
            }
            else if (e.ColumnIndex == 1 && e.CellStyle != null)
            {
                e.CellStyle.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            }
        }

        private void btnNewRequest_Click(object sender, EventArgs e)
        {
            NewRequestForm requestForm = new NewRequestForm(currentEmployee);
            requestForm.ShowDialog();
            RefreshList();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            LoginForm login = new LoginForm();
            login.Show();
            this.Hide();
        }

        private void MainDashboard_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}