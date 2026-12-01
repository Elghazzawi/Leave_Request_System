using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;

namespace LeaveRequestSystem
{
    public static class DatabaseHelper
    {
        private static readonly string MasterConnectionString =
            @"Server=(localdb)\MSSQLLocalDB;Database=master;Integrated Security=True;TrustServerCertificate=True;";

        private static readonly string ConnectionString =
            @"Server=(localdb)\MSSQLLocalDB;Database=LeaveRequestDB;Integrated Security=True;TrustServerCertificate=True;";

        /// <summary>
        /// Ensures LeaveRequestDB, tables, and initial seed accounts exist in SQL Server LocalDB.
        /// </summary>
        public static void InitializeDatabase()
        {
            using (SqlConnection masterConn = new SqlConnection(MasterConnectionString))
            {
                masterConn.Open();
                string createDbSql = @"
                    IF DB_ID('LeaveRequestDB') IS NULL
                    BEGIN
                        CREATE DATABASE LeaveRequestDB;
                    END";

                using (SqlCommand cmd = new SqlCommand(createDbSql, masterConn))
                {
                    cmd.ExecuteNonQuery();
                }
            }

            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                string schemaSql = @"
                    IF OBJECT_ID('Employees', 'U') IS NULL
                    BEGIN
                        CREATE TABLE Employees (
                            EmployeeID INT PRIMARY KEY,
                            Username NVARCHAR(50) NOT NULL UNIQUE,
                            Password NVARCHAR(100) NOT NULL,
                            Role NVARCHAR(20) NOT NULL DEFAULT 'Employee'
                        );

                        INSERT INTO Employees (EmployeeID, Username, Password, Role) VALUES
                        (100, 'Admin', 'admin123', 'Admin'),
                        (101, 'Mahmoud', '1234', 'Employee'),
                        (102, 'Ahmed', '1234', 'Employee');
                    END

                    IF OBJECT_ID('LeaveRequests', 'U') IS NULL
                    BEGIN
                        CREATE TABLE LeaveRequests (
                            RequestID INT IDENTITY(1,1) PRIMARY KEY,
                            EmployeeID INT NOT NULL,
                            LeaveType NVARCHAR(50) NOT NULL,
                            DurationDays INT NOT NULL,
                            Status NVARCHAR(20) NOT NULL DEFAULT 'Under Review',
                            RequestDate DATETIME NOT NULL DEFAULT GETDATE(),
                            CONSTRAINT FK_LeaveRequests_Employees FOREIGN KEY (EmployeeID)
                                REFERENCES Employees(EmployeeID) ON DELETE CASCADE
                        );

                        INSERT INTO LeaveRequests (EmployeeID, LeaveType, DurationDays, Status, RequestDate) VALUES
                        (101, 'Annual', 4, 'Accepted', DATEADD(DAY, -14, GETDATE())),
                        (102, 'Sick', 2, 'Rejected', DATEADD(DAY, -6, GETDATE())),
                        (102, 'Annual', 5, 'Under Review', DATEADD(DAY, -1, GETDATE()));
                    END";

                using (SqlCommand cmd = new SqlCommand(schemaSql, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// READ: Authenticates user credentials using parameterized SQL and returns an Employee object.
        /// </summary>
        public static Employee? AuthenticateUser(string username, string password)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                string query = @"SELECT EmployeeID, Username, Password, Role 
                                 FROM Employees 
                                 WHERE Username = @Username AND Password = @Password";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Username", username);
                    cmd.Parameters.AddWithValue("@Password", password);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Employee(
                                reader.GetInt32(0),
                                reader.GetString(1),
                                reader.GetString(2),
                                reader.GetString(3)
                            );
                        }
                    }
                }
            }
            return null;
        }

        /// <summary>
        /// CREATE: Inserts a new leave request record into SQL Server.
        /// </summary>
        public static void AddLeaveRequest(int employeeId, string leaveType, int durationDays)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                string query = @"INSERT INTO LeaveRequests (EmployeeID, LeaveType, DurationDays, Status, RequestDate)
                                 VALUES (@EmployeeID, @LeaveType, @DurationDays, 'Under Review', @RequestDate)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@EmployeeID", employeeId);
                    cmd.Parameters.AddWithValue("@LeaveType", leaveType);
                    cmd.Parameters.AddWithValue("@DurationDays", durationDays);
                    cmd.Parameters.AddWithValue("@RequestDate", DateTime.Now);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// READ: Retrieves leave requests for a single employee via INNER JOIN.
        /// </summary>
        public static List<LeaveRequest> GetRequestsByEmployee(int employeeId)
        {
            List<LeaveRequest> results = new List<LeaveRequest>();

            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                string query = @"SELECT r.RequestID, r.EmployeeID, e.Username, r.LeaveType, r.DurationDays, r.Status, r.RequestDate
                                 FROM LeaveRequests r
                                 INNER JOIN Employees e ON r.EmployeeID = e.EmployeeID
                                 WHERE r.EmployeeID = @EmployeeID
                                 ORDER BY r.RequestDate DESC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@EmployeeID", employeeId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            results.Add(new LeaveRequest(
                                reader.GetInt32(0),
                                reader.GetInt32(1),
                                reader.GetString(2),
                                reader.GetString(3),
                                reader.GetInt32(4),
                                reader.GetString(5),
                                reader.GetDateTime(6)
                            ));
                        }
                    }
                }
            }

            return results;
        }

        /// <summary>
        /// READ: Retrieves all leave requests across all employees for the Admin portal.
        /// </summary>
        public static List<LeaveRequest> GetAllRequests()
        {
            List<LeaveRequest> results = new List<LeaveRequest>();

            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                string query = @"SELECT r.RequestID, r.EmployeeID, e.Username, r.LeaveType, r.DurationDays, r.Status, r.RequestDate
                                 FROM LeaveRequests r
                                 INNER JOIN Employees e ON r.EmployeeID = e.EmployeeID
                                 ORDER BY r.RequestDate DESC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        results.Add(new LeaveRequest(
                            reader.GetInt32(0),
                            reader.GetInt32(1),
                            reader.GetString(2),
                            reader.GetString(3),
                            reader.GetInt32(4),
                            reader.GetString(5),
                            reader.GetDateTime(6)
                        ));
                    }
                }
            }

            return results;
        }

        /// <summary>
        /// UPDATE: Updates the status ('Accepted' or 'Rejected') of a specific request by Primary Key.
        /// </summary>
        public static void UpdateRequestStatus(int requestId, string newStatus)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                string query = @"UPDATE LeaveRequests 
                                 SET Status = @Status 
                                 WHERE RequestID = @RequestID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Status", newStatus);
                    cmd.Parameters.AddWithValue("@RequestID", requestId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// DELETE: Permanently removes a leave request record by Primary Key.
        /// </summary>
        public static void DeleteLeaveRequest(int requestId)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                string query = @"DELETE FROM LeaveRequests WHERE RequestID = @RequestID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@RequestID", requestId);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}