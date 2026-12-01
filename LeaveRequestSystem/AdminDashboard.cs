using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace LeaveRequestSystem
{
    public partial class AdminDashboard : Form
    {
        private BindingSource bsAdminRequests = new BindingSource();
        private DataTable currentAdminTable = new DataTable();

        public AdminDashboard()
        {
            InitializeComponent();

            dgvAdminRequests.AutoGenerateColumns = false;
            dgvAdminRequests.DataSource = bsAdminRequests;

            PopulateFilterDropdowns();
            RefreshAdminView();
        }

        private void PopulateFilterDropdowns()
        {
            cmbEmployees.Items.Clear();
            cmbEmployees.Items.Add("All Employees");
            foreach (string name in DatabaseHelper.GetEmployeeNames())
            {
                cmbEmployees.Items.Add(name);
            }
            cmbEmployees.SelectedIndex = 0;

            cmbStatusFilter.Items.Clear();
            cmbStatusFilter.Items.Add("All Statuses");
            cmbStatusFilter.Items.Add("Under Review");
            cmbStatusFilter.Items.Add("Accepted");
            cmbStatusFilter.Items.Add("Rejected");
            cmbStatusFilter.SelectedIndex = 0;
        }

        private void RefreshAdminView(int preserveRowIndex = -1)
        {
            string employeeFilter = cmbEmployees.SelectedItem?.ToString() ?? "All Employees";
            string statusFilter = cmbStatusFilter.SelectedItem?.ToString() ?? "All Statuses";
            string searchKeyword = txtSearch.Text.Trim();

            // Disconnected DataSet & DataTable populated via SqlDataAdapter.Fill()
            DataSet ds = DatabaseHelper.GetAdminRequestsDataSet(employeeFilter, statusFilter, searchKeyword);
            currentAdminTable = ds.Tables["LeaveRequests"]!;
            bsAdminRequests.DataSource = currentAdminTable;
            bsAdminRequests.ResetBindings(false);

            if (preserveRowIndex >= 0 && preserveRowIndex < dgvAdminRequests.Rows.Count)
            {
                dgvAdminRequests.ClearSelection();
                dgvAdminRequests.Rows[preserveRowIndex].Selected = true;
                bsAdminRequests.Position = preserveRowIndex;
            }

            UpdateEmployeeHistorySummary(employeeFilter);
            pnlChartCanvas.Invalidate();
        }

        private void UpdateEmployeeHistorySummary(string selectedEmployee)
        {
            if (selectedEmployee == "All Employees")
            {
                lblLastRequestInfo.Text =
                    $"Showing {currentAdminTable.Rows.Count} matching record(s) from SQL Server.\r\n" +
                    $"Select an employee above to view remaining leave balance & last leave.";
                return;
            }

            int remainingBalance = DatabaseHelper.GetEmployeeLeaveBalance(selectedEmployee);

            if (currentAdminTable.Rows.Count == 0)
            {
                lblLastRequestInfo.Text =
                    $"Employee: {selectedEmployee}  •  Remaining Balance: {remainingBalance} days\r\n" +
                    $"No leave requests match the current filter.";
                return;
            }

            // Ordered DESC by RequestDate in SQL, so index 0 is the latest request
            DataRow lastRow = currentAdminTable.Rows[0];
            string leaveType = lastRow["LeaveType"].ToString() ?? string.Empty;
            int duration = Convert.ToInt32(lastRow["DurationDays"]);
            DateTime reqDate = Convert.ToDateTime(lastRow["RequestDate"]);

            TimeSpan elapsed = DateTime.Now - reqDate;
            string timeAgoText;

            if (elapsed.TotalMinutes < 1)
                timeAgoText = "Just now";
            else if (elapsed.TotalHours < 1)
                timeAgoText = $"{(int)elapsed.TotalMinutes} min(s) ago";
            else if (elapsed.TotalDays < 1)
                timeAgoText = $"{(int)elapsed.TotalHours} hr(s) ago";
            else
                timeAgoText = $"{(int)elapsed.TotalDays} day(s) ago";

            lblLastRequestInfo.Text =
                $"Employee: {selectedEmployee}  •  Remaining Balance: {remainingBalance} days\r\n" +
                $"Last: {leaveType} ({duration}d) • {timeAgoText} ({reqDate:MMM dd, yyyy})";
        }

        // =========================================================================
        // GDI+ CUSTOM GRAPHICS & VISUALIZATION
        // =========================================================================

        private void pnlChartCanvas_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            using (Pen dividerPen = new Pen(Color.FromArgb(226, 232, 240), 1))
            {
                g.DrawLine(dividerPen, 0, 14, 0, pnlChartCanvas.Height - 14);
            }

            int acceptedCount = 0;
            int pendingCount = 0;
            int rejectedCount = 0;

            foreach (DataRow row in currentAdminTable.Rows)
            {
                string status = row["Status"]?.ToString() ?? string.Empty;
                if (status.Equals("Accepted", StringComparison.OrdinalIgnoreCase))
                    acceptedCount++;
                else if (status.Equals("Rejected", StringComparison.OrdinalIgnoreCase))
                    rejectedCount++;
                else
                    pendingCount++;
            }

            int total = currentAdminTable.Rows.Count;

            Color emerald = Color.FromArgb(16, 185, 129);
            Color amber = Color.FromArgb(245, 158, 11);
            Color rose = Color.FromArgb(225, 29, 72);
            Color slateEmpty = Color.FromArgb(226, 232, 240);

            using (Font titleFont = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold))
            using (SolidBrush titleBrush = new SolidBrush(Color.FromArgb(100, 116, 139)))
            {
                g.DrawString("STATUS BREAKDOWN", titleFont, titleBrush, 16, 12);
            }

            Rectangle chartRect = new Rectangle(16, 38, 86, 86);
            Rectangle innerRect = new Rectangle(36, 58, 46, 46);

            if (total == 0)
            {
                using (SolidBrush emptyBrush = new SolidBrush(slateEmpty))
                {
                    g.FillEllipse(emptyBrush, chartRect);
                }
            }
            else
            {
                float startAngle = -90f;
                float acceptedSweep = (acceptedCount / (float)total) * 360f;
                float pendingSweep = (pendingCount / (float)total) * 360f;
                float rejectedSweep = 360f - acceptedSweep - pendingSweep;

                if (acceptedCount > 0)
                {
                    using (SolidBrush b = new SolidBrush(emerald))
                        g.FillPie(b, chartRect, startAngle, acceptedSweep);
                    startAngle += acceptedSweep;
                }

                if (pendingCount > 0)
                {
                    using (SolidBrush b = new SolidBrush(amber))
                        g.FillPie(b, chartRect, startAngle, pendingSweep);
                    startAngle += pendingSweep;
                }

                if (rejectedCount > 0)
                {
                    using (SolidBrush b = new SolidBrush(rose))
                        g.FillPie(b, chartRect, startAngle, rejectedSweep);
                }
            }

            g.FillEllipse(Brushes.White, innerRect);

            string centerText = total.ToString();
            using (Font countFont = new Font("Segoe UI", 12F, FontStyle.Bold))
            using (SolidBrush countBrush = new SolidBrush(Color.FromArgb(15, 23, 42)))
            {
                SizeF textSize = g.MeasureString(centerText, countFont);
                float textX = innerRect.X + (innerRect.Width - textSize.Width) / 2f;
                float textY = innerRect.Y + (innerRect.Height - textSize.Height) / 2f;
                g.DrawString(centerText, countFont, countBrush, textX, textY);
            }

            DrawLegendItem(g, emerald, $"Accepted: {acceptedCount}", 114, 42);
            DrawLegendItem(g, amber, $"Review: {pendingCount}", 114, 68);
            DrawLegendItem(g, rose, $"Rejected: {rejectedCount}", 114, 94);
        }

        private void DrawLegendItem(Graphics g, Color dotColor, string label, int x, int y)
        {
            using (SolidBrush dotBrush = new SolidBrush(dotColor))
            {
                g.FillEllipse(dotBrush, x, y + 4, 10, 10);
            }

            using (Font legendFont = new Font("Segoe UI Semibold", 9F, FontStyle.Bold))
            using (SolidBrush textBrush = new SolidBrush(Color.FromArgb(51, 65, 85)))
            {
                g.DrawString(label, legendFont, textBrush, x + 16, y);
            }
        }

        private void pnlSidebar_Paint(object sender, PaintEventArgs e)
        {
            Rectangle accentRect = new Rectangle(pnlSidebar.Width - 4, 0, 4, pnlSidebar.Height);
            using (LinearGradientBrush gradBrush = new LinearGradientBrush(
                accentRect,
                Color.FromArgb(79, 70, 229),
                Color.FromArgb(16, 185, 129),
                LinearGradientMode.Vertical))
            {
                e.Graphics.FillRectangle(gradBrush, accentRect);
            }
        }

        // =========================================================================
        // DATAGRIDVIEW STYLING, FILTER/SEARCH & TRANSACTIONAL ADMIN ACTIONS
        // =========================================================================

        private void dgvAdminRequests_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Value == null) return;

            string colName = dgvAdminRequests.Columns[e.ColumnIndex].Name;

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
            else if (colName == "colEmployee" && e.CellStyle != null)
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

        private void btnAccept_Click(object sender, EventArgs e)
        {
            if (bsAdminRequests.Current is not DataRowView rowView)
            {
                MessageBox.Show("Please select a request row to accept.",
                                "No Request Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idx = bsAdminRequests.Position;
            int requestId = Convert.ToInt32(rowView["RequestID"]);
            int employeeId = Convert.ToInt32(rowView["EmployeeID"]);
            int durationDays = Convert.ToInt32(rowView["DurationDays"]);

            // Execute multi-step SQL Transaction (Update Status + Deduct LeaveBalance)
            bool committed = DatabaseHelper.ApproveRequestWithTransaction(requestId, employeeId, durationDays, out string resultMessage);

            MessageBox.Show(resultMessage,
                            committed ? "Transaction Committed" : "Transaction Rolled Back",
                            MessageBoxButtons.OK,
                            committed ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            RefreshAdminView(idx);
        }

        private void btnReject_Click(object sender, EventArgs e)
        {
            if (bsAdminRequests.Current is not DataRowView rowView)
            {
                MessageBox.Show("Please select a request row to reject.",
                                "No Request Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idx = bsAdminRequests.Position;
            int requestId = Convert.ToInt32(rowView["RequestID"]);

            int rows = DatabaseHelper.UpdateRequestStatus(requestId, "Rejected");
            if (rows > 0)
            {
                RefreshAdminView(idx);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (bsAdminRequests.Current is not DataRowView rowView)
            {
                MessageBox.Show("Please select a request row to delete.",
                                "No Request Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int requestId = Convert.ToInt32(rowView["RequestID"]);
            string empName = rowView["EmployeeName"]?.ToString() ?? string.Empty;

            DialogResult confirm = MessageBox.Show(
                $"Permanently delete Request #{requestId} for {empName}?",
                "Confirm Database Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                int rows = DatabaseHelper.DeleteLeaveRequest(requestId, onlyIfUnderReview: false);
                if (rows > 0)
                {
                    MessageBox.Show($"Request #{requestId} deleted ({rows} row removed).",
                                    "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshAdminView();
                }
            }
        }

        private void FilterOrSearch_Changed(object sender, EventArgs e)
        {
            RefreshAdminView();
        }

        private void btnResetFilters_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            cmbEmployees.SelectedIndex = 0;
            cmbStatusFilter.SelectedIndex = 0;
            RefreshAdminView();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            LoginForm login = new LoginForm();
            login.Show();
            this.Hide();
        }

        private void AdminDashboard_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}