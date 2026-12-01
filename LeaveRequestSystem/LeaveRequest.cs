using System;

namespace LeaveRequestSystem
{
    public class LeaveRequest
    {
        public int RequestID { get; set; }
        public int EmployeeID { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public string LeaveType { get; set; } = string.Empty;
        public int DurationDays { get; set; }
        public string Status { get; set; } = "Under Review";
        public DateTime RequestDate { get; set; }

        public LeaveRequest(int requestId, int employeeId, string empName, string leaveType, int duration, string status, DateTime requestDate)
        {
            RequestID = requestId;
            EmployeeID = employeeId;
            EmployeeName = empName;
            LeaveType = leaveType;
            DurationDays = duration;
            Status = status;
            RequestDate = requestDate;
        }

        public string GetInfo()
        {
            return $"[{Status.ToUpper()}]  {EmployeeName}  |  {LeaveType} ({DurationDays} days)  •  {RequestDate:MMM dd, yyyy}";
        }
    }
}