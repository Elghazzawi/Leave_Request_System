using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace LeaveRequestSystem
{
    public partial class MainDashboard : Form
    {
        private Employee currentEmployee;
        private BindingSource bsRequests = new BindingSource();

        public MainDashboard(Employee employee)
        {
            InitializeComponent();
            currentEmployee = employee;

            cmbEditLeaveType.Items.Add("Annual");
            cmbEditLeaveType.Items.Add("Sick");
            cmbEditLeaveType.Items.Add("Unpaid");

            // Initialize Data Binding between DataTable -> BindingSource -> Controls
            bsRequests.DataSource = CreateEmptySchema();
            dgvRequests.AutoGenerateColumns = false;
            dgvRequests.DataSource = bsRequests;

            lblEditRequestId.DataBindings.Add("Text", bsRequests, "RequestID", true, DataSourceUpdateMode.Never, "None", "#0");
            cmbEditLeaveType.DataBindings.Add("SelectedItem", bsRequests, "LeaveType", true, DataSourceUpdateMode.Never);
            txtEditDuration.DataBindings.Add("Text", bsRequests, "DurationDays", true, DataSourceUpdateMode.Never, "");

            bsRequests.CurrentChanged += BsRequests_CurrentChanged;

            lblHeader.Text = $"Welcome back, {currentEmployee.Name}";
            RefreshList();
        }

        private DataTable CreateEmptySchema()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("RequestID", typeof(int));
            dt.Columns.Add("EmployeeID", typeof(int));
            dt.Columns.Add("EmployeeName", typeof(string));
            dt.Columns.Add("LeaveType", typeof(string));
            dt.Columns.Add("DurationDays", typeof(int));
            dt.Columns.Add("Status", typeof(string));
            dt.Columns.Add("RequestDate", typeof(DateTime));
            return dt;
        }

        public void RefreshList()
        {
            DataTable dt = DatabaseHelper.GetEmployeeRequestsTable(currentEmployee.ID);
            bsRequests.DataSource = dt;
            bsRequests.ResetBindings(false);

            int totalRequests = dt.Rows.Count;
            int underReviewCount = 0;

            foreach (DataRow row in dt.Rows)
            {
                if (row["Status"].ToString()!.Equals("Under Review", StringComparison.OrdinalIgnoreCase))
                {
                    underReviewCount++;
                }
            }

            // ExecuteScalar() database statistics
            int approvedDays = DatabaseHelper.GetApprovedDaysSum(currentEmployee.ID);
            int remainingBalance = DatabaseHelper.GetEmployeeLeaveBalance(currentEmployee.Name);

            lblSummaryInfo.Text =
                $"Total Requests: {totalRequests}   |   Approved Days: {approvedDays}   |   Under Review: {underReviewCount}   |   Remaining Balance: {remainingBalance} Days";

            UpdateEditBarState();
        }

        private void BsRequests_CurrentChanged(object? sender, EventArgs e)
        {
            UpdateEditBarState();
        }

        private void UpdateEditBarState()
        {
            if (bsRequests.Current is DataRowView rowView)
            {
                string status = rowView["Status"]?.ToString() ?? string.Empty;
                bool isEditable = status.Equals("Under Review", StringComparison.OrdinalIgnoreCase);

                lblEditHint.Text = isEditable
                    ? "Editable (Under Review)"
                    : $"Locked ({status})";
                lblEditHint.ForeColor = isEditable
                    ? Color.FromArgb(5, 150, 105)
                    : Color.FromArgb(100, 116, 139);
            }
            else
            {
                lblEditHint.Text = "No row selected";
                lblEditHint.ForeColor = Color.FromArgb(100, 116, 139);
            }
        }

        private void btnUpdateRequest_Click(object sender, EventArgs e)
        {
            if (bsRequests.Current is not DataRowView rowView)
            {
                MessageBox.Show("Please select a request row from the table first.",
                                "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string status = rowView["Status"]?.ToString() ?? string.Empty;
            if (!status.Equals("Under Review", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show($"Only 'Under Review' requests can be edited. This request is already {status}.",
                                "Action Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbEditLeaveType.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a valid leave type.",
                                "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtEditDuration.Text, out int newDays) || newDays <= 0 || newDays > 30)
            {
                MessageBox.Show("Duration must be a whole number between 1 and 30 days.",
                                "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int requestId = Convert.ToInt32(rowView["RequestID"]);
            int rowsAffected = DatabaseHelper.UpdatePendingRequest(requestId, cmbEditLeaveType.Text, newDays);

            if (rowsAffected > 0)
            {
                MessageBox.Show($"Request #{requestId} updated successfully ({rowsAffected} row affected).",
                                "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshList();
            }
        }

        private void btnDeleteRequest_Click(object sender, EventArgs e)
        {
            if (bsRequests.Current is not DataRowView rowView)
            {
                MessageBox.Show("Please select a request row to delete.",
                                "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string status = rowView["Status"]?.ToString() ?? string.Empty;
            if (!status.Equals("Under Review", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show($"Only 'Under Review' requests can be deleted by employees. This request is already {status}.",
                                "Action Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int requestId = Convert.ToInt32(rowView["RequestID"]);
            DialogResult confirm = MessageBox.Show(
                $"Are you sure you want to permanently delete Request #{requestId}?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                int rowsAffected = DatabaseHelper.DeleteLeaveRequest(requestId, onlyIfUnderReview: true);
                if (rowsAffected > 0)
                {
                    MessageBox.Show($"Request #{requestId} deleted from database ({rowsAffected} row removed).",
                                    "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshList();
                }
            }
        }

        private void dgvRequests_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Value == null) return;

            string colName = dgvRequests.Columns[e.ColumnIndex].Name;

            if (colName == "colRequestId")
            {
                e.Value = $"#{e.Value}";
                e.FormattingApplied = true;
            }
            else if (colName == "colStatus" && e.CellStyle != null)
            {
                string status = e.Value.ToString()!.ToUpper();
                e.Value = status;
                e.FormattingApplied = true;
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
            else if (colName == "colLeaveType" && e.CellStyle != null)
            {
                e.CellStyle.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            }
            else if (colName == "colDuration")
            {
                int days = Convert.ToInt32(e.Value);
                e.Value = $"{days} {(days == 1 ? "Day" : "Days")}";
                e.FormattingApplied = true;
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