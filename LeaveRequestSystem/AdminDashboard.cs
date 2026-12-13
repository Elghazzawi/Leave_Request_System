using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Windows.Forms;

namespace LeaveRequestSystem
{
    public partial class AdminDashboard : Form
    {
        private BindingSource bsAdminRequests = new BindingSource();
        private DataTable currentAdminTable = new DataTable();

        // Part I: Multithreading & Async Audit Services
        private readonly LeaveAuditService _auditService = new LeaveAuditService();
        private CancellationTokenSource? _auditCts;

        // Part II: Multi-Client TCP Server
        private readonly LeaveTcpServer _tcpServer = new LeaveTcpServer();

        public AdminDashboard()
        {
            InitializeComponent();

            BuildBottomDeckControls();

            dgvAdminRequests.AutoGenerateColumns = false;
            dgvAdminRequests.DataSource = bsAdminRequests;

            // Wire TCP Server events with thread-safe UI marshaling
            _tcpServer.LogMessage += AppendServerLogThreadSafe;
            _tcpServer.ClientsListChanged += UpdateConnectedClientsThreadSafe;
            _tcpServer.ClientPayloadReceived += HandleClientPayloadThreadSafe;

            PopulateFilterDropdowns();
            RefreshAdminView();
        }

        private void BuildBottomDeckControls()
        {
            // Clear any blank designer children and build both panels directly in code
            pnlBottomDeck.Controls.Clear();
            pnlBottomDeck.Dock = DockStyle.Top;
            pnlBottomDeck.Height = 195;
            pnlBottomDeck.Visible = true;
            pnlBottomDeck.SendToBack();
            pnlSpacer1.SendToBack();
            pnlFilterBorder.SendToBack();
            lblHeader.SendToBack();

            // 1. LEFT CARD: Async HR Audit & Report Export
            pnlAuditBorder = new Panel { Dock = DockStyle.Left, Width = 385, Padding = new Padding(1), BackColor = Color.FromArgb(226, 232, 240) };
            pnlAuditCard = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };

            lblAuditTitle = new Label { Text = "Async HR Audit & Report Export", Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold), ForeColor = Color.FromArgb(15, 23, 42), Location = new Point(12, 8), AutoSize = true };
            prgAudit = new ProgressBar { Location = new Point(12, 36), Size = new Size(300, 20) };
            lblAuditPercent = new Label { Text = "0%", Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold), ForeColor = Color.FromArgb(79, 70, 229), Location = new Point(318, 35), AutoSize = true };
            lblAuditStatus = new Label { Text = "Ready: Click Generate to run async audit.", Font = new Font("Segoe UI", 8.5F), ForeColor = Color.FromArgb(100, 116, 139), Location = new Point(12, 62), AutoSize = true };

            btnGenerateReport = new Button { Text = "Generate Report", Location = new Point(12, 88), Size = new Size(148, 34), BackColor = Color.FromArgb(79, 70, 229), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold), Cursor = Cursors.Hand };
            btnGenerateReport.FlatAppearance.BorderSize = 0;
            btnGenerateReport.Click += btnGenerateReport_Click;

            btnCancelReport = new Button { Text = "Cancel", Enabled = false, Location = new Point(168, 88), Size = new Size(92, 34), BackColor = Color.FromArgb(225, 29, 72), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold), Cursor = Cursors.Hand };
            btnCancelReport.FlatAppearance.BorderSize = 0;
            btnCancelReport.Click += btnCancelReport_Click;

            lblAuditResult = new Label { Text = "Processes SQL records on background threads and exports HR_Leave_Audit_Report.csv.", Font = new Font("Segoe UI", 8.5F), ForeColor = Color.FromArgb(51, 65, 85), Location = new Point(12, 130), Size = new Size(358, 54) };

            pnlAuditCard.Controls.AddRange(new Control[] { lblAuditTitle, prgAudit, lblAuditPercent, lblAuditStatus, btnGenerateReport, btnCancelReport, lblAuditResult });
            pnlAuditBorder.Controls.Add(pnlAuditCard);

            // Gap between cards
            pnlDeckGap = new Panel { Dock = DockStyle.Left, Width = 12, BackColor = Color.FromArgb(248, 250, 252) };

            // 2. RIGHT CARD: Multi-Client HR TCP Server
            pnlServerBorder = new Panel { Dock = DockStyle.Fill, Padding = new Padding(1), BackColor = Color.FromArgb(226, 232, 240) };
            pnlServerCard = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };

            lblServerTitle = new Label { Text = "HR TCP Server (Multi-Client)", Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold), ForeColor = Color.FromArgb(15, 23, 42), Location = new Point(12, 8), AutoSize = true };
            lblServerStatus = new Label { Text = "Stopped", Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold), ForeColor = Color.FromArgb(225, 29, 72), Location = new Point(385, 10), AutoSize = true };

            txtServerIp = new TextBox { Text = "127.0.0.1", Location = new Point(12, 34), Size = new Size(105, 27), BorderStyle = BorderStyle.FixedSingle, BackColor = Color.FromArgb(248, 250, 252), Font = new Font("Segoe UI", 9F) };
            txtServerPort = new TextBox { Text = "5000", Location = new Point(123, 34), Size = new Size(60, 27), BorderStyle = BorderStyle.FixedSingle, BackColor = Color.FromArgb(248, 250, 252), Font = new Font("Segoe UI", 9F) };

            btnStartServer = new Button { Text = "Start Server", Location = new Point(191, 34), Size = new Size(90, 27), BackColor = Color.FromArgb(16, 185, 129), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold), Cursor = Cursors.Hand };
            btnStartServer.FlatAppearance.BorderSize = 0;
            btnStartServer.Click += btnStartServer_Click;

            btnStopServer = new Button { Text = "Stop Server", Enabled = false, Location = new Point(287, 34), Size = new Size(88, 27), BackColor = Color.FromArgb(225, 29, 72), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold), Cursor = Cursors.Hand };
            btnStopServer.FlatAppearance.BorderSize = 0;
            btnStopServer.Click += btnStopServer_Click;

            lstConnectedClients = new ListBox { Location = new Point(12, 68), Size = new Size(171, 80), BorderStyle = BorderStyle.FixedSingle, BackColor = Color.FromArgb(248, 250, 252), Font = new Font("Segoe UI", 8.5F) };
            lstServerLog = new ListBox { Location = new Point(191, 68), Size = new Size(340, 80), BorderStyle = BorderStyle.FixedSingle, BackColor = Color.FromArgb(248, 250, 252), Font = new Font("Segoe UI", 8.5F) };

            txtBroadcast = new TextBox { PlaceholderText = "Broadcast HR announcement to all connected employees...", Location = new Point(12, 154), Size = new Size(424, 28), BorderStyle = BorderStyle.FixedSingle, BackColor = Color.FromArgb(248, 250, 252), Font = new Font("Segoe UI", 9F) };
            btnBroadcast = new Button { Text = "Broadcast", Enabled = false, Location = new Point(442, 154), Size = new Size(89, 28), BackColor = Color.FromArgb(79, 70, 229), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold), Cursor = Cursors.Hand };
            btnBroadcast.FlatAppearance.BorderSize = 0;
            btnBroadcast.Click += btnBroadcast_Click;

            pnlServerCard.Controls.AddRange(new Control[] { lblServerTitle, lblServerStatus, txtServerIp, txtServerPort, btnStartServer, btnStopServer, lstConnectedClients, lstServerLog, txtBroadcast, btnBroadcast });
            pnlServerBorder.Controls.Add(pnlServerCard);

            // Add in exact docking order: Fill first, then Left gap, then Left card
            pnlBottomDeck.Controls.Add(pnlServerBorder);
            pnlBottomDeck.Controls.Add(pnlDeckGap);
            pnlBottomDeck.Controls.Add(pnlAuditBorder);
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
        // PART I: ASYNCHRONOUS AUDIT REPORT WITH PROGRESS & CANCELLATION
        // =========================================================================

        private async void btnGenerateReport_Click(object sender, EventArgs e)
        {
            if (_auditCts != null)
                return;

            _auditCts = new CancellationTokenSource();
            btnGenerateReport.Enabled = false;
            btnCancelReport.Enabled = true;
            prgAudit.Value = 0;
            lblAuditPercent.Text = "0%";
            lblAuditStatus.ForeColor = Color.FromArgb(79, 70, 229);
            lblAuditStatus.Text = "Starting background audit...";
            lblAuditResult.Text = "Running worker threads cooperatively without blocking UI...";

            // IProgress<T> automatically marshals progress callbacks safely to the UI Thread
            IProgress<AuditProgressReport> progress = new Progress<AuditProgressReport>(report =>
            {
                prgAudit.Value = Math.Clamp(report.Percentage, 0, 100);
                lblAuditPercent.Text = $"{report.Percentage}%";
                lblAuditStatus.Text = $"{report.State}: {report.Message}";
            });

            try
            {
                AuditResult result = await _auditService.RunFullAuditAsync(progress, _auditCts.Token);

                lblAuditStatus.ForeColor = Color.FromArgb(5, 150, 105);
                lblAuditStatus.Text = "Completed: Audit & CSV Export Ready";
                lblAuditResult.Text =
                    $"Audited {result.TotalRecordsProcessed} records | Approved: {result.TotalApprovedDays}d | " +
                    $"Review: {result.PendingRequests} | Top: {result.MostFrequentType}\r\n" +
                    $"Saved: HR_Leave_Audit_Report.csv";
            }
            catch (OperationCanceledException)
            {
                lblAuditStatus.ForeColor = Color.FromArgb(217, 119, 6);
                lblAuditStatus.Text = "Cancelled: Report generation stopped by user.";
                lblAuditResult.Text = "Operation cancelled safely. Click 'Generate Report' to run again.";
            }
            catch (Exception ex)
            {
                lblAuditStatus.ForeColor = Color.FromArgb(225, 29, 72);
                lblAuditStatus.Text = "Failed: Error during background processing.";
                lblAuditResult.Text = $"Error: {ex.Message}";
                MessageBox.Show($"Background audit failed:\n{ex.Message}",
                                "Audit Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _auditCts?.Dispose();
                _auditCts = null;
                btnGenerateReport.Enabled = true;
                btnCancelReport.Enabled = false;
            }
        }

        private void btnCancelReport_Click(object sender, EventArgs e)
        {
            if (_auditCts != null && !_auditCts.IsCancellationRequested)
            {
                lblAuditStatus.Text = "Cancelling background threads...";
                btnCancelReport.Enabled = false;
                _auditCts.Cancel();
            }
        }

        // =========================================================================
        // PART II: TCP SERVER CONTROLS & THREAD-SAFE UI UPDATES (InvokeRequired)
        // =========================================================================

        private void btnStartServer_Click(object sender, EventArgs e)
        {
            if (_tcpServer.IsRunning)
            {
                MessageBox.Show("The HR TCP Server is already running.",
                                "Server Active", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string ipText = txtServerIp.Text.Trim();
            if (string.IsNullOrEmpty(ipText))
            {
                MessageBox.Show("Please enter a valid Server IP Address (e.g., 127.0.0.1).",
                                "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            IPAddress? ipAddress;
            if (ipText.Equals("localhost", StringComparison.OrdinalIgnoreCase))
            {
                ipAddress = IPAddress.Loopback;
            }
            else if (!IPAddress.TryParse(ipText, out ipAddress))
            {
                MessageBox.Show("Invalid IP Address format. Use 127.0.0.1 or a valid IPv4 address.",
                                "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtServerPort.Text.Trim(), out int port) || port < 1 || port > 65535)
            {
                MessageBox.Show("Please enter a valid Port Number between 1 and 65535.",
                                "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _tcpServer.Start(ipAddress, port);

                btnStartServer.Enabled = false;
                btnStopServer.Enabled = true;
                txtServerIp.Enabled = false;
                txtServerPort.Enabled = false;
                btnBroadcast.Enabled = true;

                lblServerStatus.Text = $"Listening ({ipAddress}:{port})";
                lblServerStatus.ForeColor = Color.FromArgb(5, 150, 105);
            }
            catch (SocketException sockEx)
            {
                MessageBox.Show($"Could not start server on port {port} (Port may already be in use):\n{sockEx.Message}",
                                "Network Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to start server:\n{ex.Message}",
                                "Server Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnStopServer_Click(object sender, EventArgs e)
        {
            _tcpServer.Stop();

            btnStartServer.Enabled = true;
            btnStopServer.Enabled = false;
            txtServerIp.Enabled = true;
            txtServerPort.Enabled = true;
            btnBroadcast.Enabled = false;

            lblServerStatus.Text = "Stopped";
            lblServerStatus.ForeColor = Color.FromArgb(225, 29, 72);
        }

        private async void btnBroadcast_Click(object sender, EventArgs e)
        {
            if (!_tcpServer.IsRunning)
            {
                MessageBox.Show("Start the HR TCP Server before broadcasting messages.",
                                "Server Stopped", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string msg = txtBroadcast.Text.Trim();
            if (string.IsNullOrEmpty(msg))
            {
                MessageBox.Show("Please enter an announcement message to broadcast.",
                                "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            txtBroadcast.Clear();
            await _tcpServer.BroadcastAsync(msg);
        }

        // Thread-safe GUI update using InvokeRequired & BeginInvoke
        private void AppendServerLogThreadSafe(string logEntry)
        {
            if (lstServerLog.IsDisposed) return;

            if (lstServerLog.InvokeRequired)
            {
                lstServerLog.BeginInvoke(new Action<string>(AppendServerLogThreadSafe), logEntry);
                return;
            }

            lstServerLog.Items.Add(logEntry);
            lstServerLog.TopIndex = lstServerLog.Items.Count - 1;
        }

        private void UpdateConnectedClientsThreadSafe(List<string> connectedClients)
        {
            if (lstConnectedClients.IsDisposed) return;

            if (lstConnectedClients.InvokeRequired)
            {
                lstConnectedClients.BeginInvoke(new Action<List<string>>(UpdateConnectedClientsThreadSafe), connectedClients);
                return;
            }

            lstConnectedClients.Items.Clear();
            foreach (string client in connectedClients)
            {
                lstConnectedClients.Items.Add(client);
            }
        }

        private void HandleClientPayloadThreadSafe(string action, string info)
        {
            if (this.IsDisposed) return;

            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action<string, string>(HandleClientPayloadThreadSafe), action, info);
                return;
            }

            if (action == "REFRESH_REQUESTS")
            {
                RefreshAdminView();
            }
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
                g.DrawLine(dividerPen, 0, 12, 0, pnlChartCanvas.Height - 12);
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
                g.DrawString("STATUS BREAKDOWN", titleFont, titleBrush, 16, 10);
            }

            Rectangle chartRect = new Rectangle(16, 34, 80, 80);
            Rectangle innerRect = new Rectangle(35, 53, 42, 42);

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
            using (Font countFont = new Font("Segoe UI", 11.5F, FontStyle.Bold))
            using (SolidBrush countBrush = new SolidBrush(Color.FromArgb(15, 23, 42)))
            {
                SizeF textSize = g.MeasureString(centerText, countFont);
                float textX = innerRect.X + (innerRect.Width - textSize.Width) / 2f;
                float textY = innerRect.Y + (innerRect.Height - textSize.Height) / 2f;
                g.DrawString(centerText, countFont, countBrush, textX, textY);
            }

            DrawLegendItem(g, emerald, $"Accepted: {acceptedCount}", 110, 36);
            DrawLegendItem(g, amber, $"Review: {pendingCount}", 110, 60);
            DrawLegendItem(g, rose, $"Rejected: {rejectedCount}", 110, 84);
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
        // DATAGRIDVIEW STYLING & TRANSACTIONAL ADMIN ACTIONS + SERVER PUSH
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

        private async void btnAccept_Click(object sender, EventArgs e)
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
            string empName = rowView["EmployeeName"]?.ToString() ?? string.Empty;
            string leaveType = rowView["LeaveType"]?.ToString() ?? string.Empty;

            bool committed = DatabaseHelper.ApproveRequestWithTransaction(requestId, employeeId, durationDays, out string resultMessage);

            MessageBox.Show(resultMessage,
                            committed ? "Transaction Committed" : "Transaction Rolled Back",
                            MessageBoxButtons.OK,
                            committed ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            RefreshAdminView(idx);

            // Push live status update to the connected Employee Client over TCP
            if (committed && _tcpServer.IsRunning)
            {
                await _tcpServer.SendToEmployeeAsync(
                    empName,
                    $"STATUS_UPDATE|HR Admin|Your {leaveType} request (#{requestId}, {durationDays}d) was ACCEPTED!");
                AppendServerLogThreadSafe($"[{DateTime.Now:HH:mm:ss}] Pushed ACCEPTED notification to {empName} (#{requestId})");
            }
        }

        private async void btnReject_Click(object sender, EventArgs e)
        {
            if (bsAdminRequests.Current is not DataRowView rowView)
            {
                MessageBox.Show("Please select a request row to reject.",
                                "No Request Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idx = bsAdminRequests.Position;
            int requestId = Convert.ToInt32(rowView["RequestID"]);
            string empName = rowView["EmployeeName"]?.ToString() ?? string.Empty;
            string leaveType = rowView["LeaveType"]?.ToString() ?? string.Empty;

            int rows = DatabaseHelper.UpdateRequestStatus(requestId, "Rejected");
            if (rows > 0)
            {
                RefreshAdminView(idx);

                if (_tcpServer.IsRunning)
                {
                    await _tcpServer.SendToEmployeeAsync(
                        empName,
                        $"STATUS_UPDATE|HR Admin|Your {leaveType} request (#{requestId}) was REJECTED.");
                    AppendServerLogThreadSafe($"[{DateTime.Now:HH:mm:ss}] Pushed REJECTED notification to {empName} (#{requestId})");
                }
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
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

                    if (_tcpServer.IsRunning)
                    {
                        await _tcpServer.SendToEmployeeAsync(
                            empName,
                            $"STATUS_UPDATE|HR Admin|Request #{requestId} was removed by HR.");
                    }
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
            _auditCts?.Cancel();
            _tcpServer.Stop();

            LoginForm login = new LoginForm();
            login.Show();
            this.Hide();
        }

        private void AdminDashboard_FormClosed(object sender, FormClosedEventArgs e)
        {
            _auditCts?.Cancel();
            _tcpServer.Stop();
            Application.Exit();
        }
    }
}