using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace LeaveRequestSystem
{
    public class AuditProgressReport
    {
        public int Percentage { get; set; }
        public string State { get; set; } = "Ready";
        public string Message { get; set; } = string.Empty;
    }

    public class AuditResult
    {
        public int TotalRecordsProcessed { get; set; }
        public int TotalApprovedDays { get; set; }
        public int PendingRequests { get; set; }
        public int RejectedRequests { get; set; }
        public string MostFrequentType { get; set; } = "N/A";
        public string ExportedFilePath { get; set; } = string.Empty;
    }

    public class LeaveAuditService
    {
        // Synchronization lock protecting shared counters and dictionary across worker threads
        private readonly object _syncLock = new object();

        public async Task<AuditResult> RunFullAuditAsync(
            IProgress<AuditProgressReport> progress,
            CancellationToken cancellationToken)
        {
            progress.Report(new AuditProgressReport
            {
                Percentage = 0,
                State = "Processing",
                Message = "Fetching records from SQL Server..."
            });

            // Offload CPU & I/O audit work from the UI Thread using Task.Run
            return await Task.Run(() =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                DataSet ds = DatabaseHelper.GetAdminRequestsDataSet("All Employees", "All Statuses", string.Empty);
                DataTable table = ds.Tables["LeaveRequests"]!;

                int totalRows = table.Rows.Count;
                int sharedApprovedDays = 0;
                int sharedPending = 0;
                int sharedRejected = 0;
                Dictionary<string, int> sharedTypeCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
                List<string> reportLines = new List<string>
                {
                    "RequestID,EmployeeName,LeaveType,DurationDays,Status,RequestDate"
                };

                // Simulate multi-stage audit passes so progress bar & cancellation are clearly observable
                int totalSteps = Math.Max(totalRows * 3, 12);
                int currentStep = 0;

                // Dedicated Worker Thread performing parallel category frequency aggregation with lock()
                Exception? workerThreadException = null;
                Thread categoryWorker = new Thread(() =>
                {
                    try
                    {
                        foreach (DataRow row in table.Rows)
                        {
                            if (cancellationToken.IsCancellationRequested)
                                return;

                            string leaveType = row["LeaveType"]?.ToString() ?? "Unknown";

                            lock (_syncLock)
                            {
                                if (!sharedTypeCounts.ContainsKey(leaveType))
                                    sharedTypeCounts[leaveType] = 0;
                                sharedTypeCounts[leaveType]++;
                            }

                            Thread.Sleep(90); // Background worker thread delay (never blocks UI)
                        }
                    }
                    catch (Exception ex)
                    {
                        workerThreadException = ex;
                    }
                });
                categoryWorker.IsBackground = true;
                categoryWorker.Start();

                // Main Task worker loop aggregating totals and building CSV audit lines
                for (int i = 0; i < totalRows; i++)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    DataRow row = table.Rows[i];
                    int reqId = Convert.ToInt32(row["RequestID"]);
                    string empName = row["EmployeeName"]?.ToString() ?? string.Empty;
                    string leaveType = row["LeaveType"]?.ToString() ?? string.Empty;
                    int days = Convert.ToInt32(row["DurationDays"]);
                    string status = row["Status"]?.ToString() ?? string.Empty;
                    DateTime date = Convert.ToDateTime(row["RequestDate"]);

                    lock (_syncLock)
                    {
                        if (status.Equals("Accepted", StringComparison.OrdinalIgnoreCase))
                            sharedApprovedDays += days;
                        else if (status.Equals("Rejected", StringComparison.OrdinalIgnoreCase))
                            sharedRejected++;
                        else
                            sharedPending++;

                        reportLines.Add($"{reqId},{empName},{leaveType},{days},{status},{date:yyyy-MM-dd}");
                    }

                    // 3 micro-steps per record for smooth progress updates and responsive cancellation
                    for (int sub = 0; sub < 3; sub++)
                    {
                        cancellationToken.ThrowIfCancellationRequested();
                        Thread.Sleep(110);
                        currentStep++;

                        int pct = Math.Min(90, (int)((currentStep / (double)totalSteps) * 90));
                        progress.Report(new AuditProgressReport
                        {
                            Percentage = pct,
                            State = "In Progress",
                            Message = $"Auditing record {i + 1} of {totalRows} ({empName})..."
                        });
                    }
                }

                // Wait cooperatively for the secondary worker thread to finish
                while (categoryWorker.IsAlive)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    Thread.Sleep(50);
                }

                if (workerThreadException != null)
                {
                    throw workerThreadException;
                }

                cancellationToken.ThrowIfCancellationRequested();

                progress.Report(new AuditProgressReport
                {
                    Percentage = 95,
                    State = "In Progress",
                    Message = "Writing CSV audit report to disk..."
                });

                string topType = "N/A";
                int topCount = 0;

                lock (_syncLock)
                {
                    foreach (var kvp in sharedTypeCounts)
                    {
                        if (kvp.Value > topCount)
                        {
                            topCount = kvp.Value;
                            topType = $"{kvp.Key} ({kvp.Value})";
                        }
                    }
                }

                string exportPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "HR_Leave_Audit_Report.csv");
                File.WriteAllLines(exportPath, reportLines, Encoding.UTF8);

                progress.Report(new AuditProgressReport
                {
                    Percentage = 100,
                    State = "Completed",
                    Message = "Audit report generated successfully."
                });

                return new AuditResult
                {
                    TotalRecordsProcessed = totalRows,
                    TotalApprovedDays = sharedApprovedDays,
                    PendingRequests = sharedPending,
                    RejectedRequests = sharedRejected,
                    MostFrequentType = topType,
                    ExportedFilePath = exportPath
                };
            }, cancellationToken);
        }
    }
}