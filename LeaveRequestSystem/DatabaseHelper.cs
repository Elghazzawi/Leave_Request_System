using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace LeaveRequestSystem
{
    public static class DatabaseHelper
    {
        private static readonly string masterConnString =
            @"Server=(localdb)\MSSQLLocalDB;Database=master;Integrated Security=True;TrustServerCertificate=True;";

        private static readonly string dbConnString =
            @"Server=(localdb)\MSSQLLocalDB;Database=LeaveRequestDB;Integrated Security=True;TrustServerCertificate=True;";

        // =========================================================================
        // 1. DATABASE INITIALIZATION & SCHEMA MIGRATION
        // =========================================================================
        public static void InitializeDatabase()
        {
            try
            {
                // 1. Create database if missing
                using (SqlConnection masterConn = new SqlConnection(masterConnString))
                {
                    masterConn.Open();
                    using (SqlCommand cmd = new SqlCommand("IF DB_ID('LeaveRequestDB') IS NULL CREATE DATABASE LeaveRequestDB;", masterConn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }

                using (SqlConnection conn = new SqlConnection(dbConnString))
                {
                    conn.Open();

                    // 2. Create Employees table if missing
                    string createEmpSql = @"
                        IF OBJECT_ID('Employees', 'U') IS NULL
                        CREATE TABLE Employees (
                            EmployeeID   INT PRIMARY KEY IDENTITY(1,1),
                            Username     NVARCHAR(50)  NOT NULL UNIQUE,
                            Password     NVARCHAR(100) NOT NULL,
                            Role         NVARCHAR(20)  NOT NULL,
                            LeaveBalance INT           NOT NULL CONSTRAINT DF_Employees_LeaveBalance DEFAULT 30,
                            CONSTRAINT CK_Employees_LeaveBalance CHECK (LeaveBalance >= 0)
                        );";
                    using (SqlCommand cmd = new SqlCommand(createEmpSql, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    // 3. Create LeaveRequests table if missing
                    string createReqSql = @"
                        IF OBJECT_ID('LeaveRequests', 'U') IS NULL
                        CREATE TABLE LeaveRequests (
                            RequestID    INT PRIMARY KEY IDENTITY(1,1),
                            EmployeeID   INT          NOT NULL FOREIGN KEY REFERENCES Employees(EmployeeID),
                            LeaveType    NVARCHAR(50) NOT NULL,
                            DurationDays INT          NOT NULL,
                            Status       NVARCHAR(20) NOT NULL DEFAULT 'Under Review',
                            RequestDate  DATETIME     NOT NULL DEFAULT GETDATE()
                        );";
                    using (SqlCommand cmd = new SqlCommand(createReqSql, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    // 4. Migrate existing Employees table in isolated SQL commands
                    using (SqlCommand checkColCmd = new SqlCommand("SELECT CASE WHEN COL_LENGTH('Employees', 'LeaveBalance') IS NULL THEN 1 ELSE 0 END;", conn))
                    {
                        bool needsMigration = Convert.ToInt32(checkColCmd.ExecuteScalar()) == 1;
                        if (needsMigration)
                        {
                            using (SqlCommand alterCmd = new SqlCommand(
                                "ALTER TABLE Employees ADD LeaveBalance INT NOT NULL CONSTRAINT DF_Employees_LeaveBalance DEFAULT 30 WITH VALUES;", conn))
                            {
                                alterCmd.ExecuteNonQuery();
                            }

                            using (SqlCommand constraintCmd = new SqlCommand(
                                "ALTER TABLE Employees ADD CONSTRAINT CK_Employees_LeaveBalance CHECK (LeaveBalance >= 0);", conn))
                            {
                                constraintCmd.ExecuteNonQuery();
                            }

                            using (SqlCommand syncCmd = new SqlCommand(
                                "UPDATE Employees SET LeaveBalance = 26 WHERE Username = 'Mahmoud';", conn))
                            {
                                syncCmd.ExecuteNonQuery();
                            }
                        }
                    }

                    // 5. Seed initial data if Employees table is empty
                    using (SqlCommand countCmd = new SqlCommand("SELECT COUNT(*) FROM Employees;", conn))
                    {
                        int count = Convert.ToInt32(countCmd.ExecuteScalar());
                        if (count == 0)
                        {
                            string seedSql = @"
                                INSERT INTO Employees (Username, Password, Role, LeaveBalance) VALUES
                                ('Admin',   'admin123', 'Admin',    30),
                                ('Mahmoud', '1234',     'Employee', 26),
                                ('Ahmed',   '1234',     'Employee', 30);

                                DECLARE @MahmoudID INT = (SELECT EmployeeID FROM Employees WHERE Username = 'Mahmoud');
                                DECLARE @AhmedID   INT = (SELECT EmployeeID FROM Employees WHERE Username = 'Ahmed');

                                INSERT INTO LeaveRequests (EmployeeID, LeaveType, DurationDays, Status, RequestDate) VALUES
                                (@MahmoudID, 'Annual', 4, 'Accepted',     DATEADD(DAY, -14, GETDATE())),
                                (@AhmedID,   'Sick',   2, 'Rejected',     DATEADD(DAY, -6,  GETDATE())),
                                (@AhmedID,   'Annual', 5, 'Under Review', DATEADD(DAY, -1,  GETDATE()));";

                            using (SqlCommand seedCmd = new SqlCommand(seedSql, conn))
                            {
                                seedCmd.ExecuteNonQuery();
                            }
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show($"SQL Server initialization error ({sqlEx.Number}):\n{sqlEx.Message}",
                                "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw;
            }
        }
        // =========================================================================
        // 2. CONNECTED DATA ACCESS (SqlDataReader & ExecuteScalar)
        // =========================================================================
        public static Employee? AuthenticateUser(string username, string password)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(dbConnString))
                {
                    string query = @"
                        SELECT EmployeeID, Username, Password, Role, LeaveBalance
                        FROM Employees
                        WHERE Username = @Username AND Password = @Password";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username;
                        cmd.Parameters.Add("@Password", SqlDbType.NVarChar, 100).Value = password;

                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                int id = reader.GetInt32(reader.GetOrdinal("EmployeeID"));
                                string name = reader.IsDBNull(reader.GetOrdinal("Username")) ? string.Empty : reader.GetString(reader.GetOrdinal("Username"));
                                string pass = reader.IsDBNull(reader.GetOrdinal("Password")) ? string.Empty : reader.GetString(reader.GetOrdinal("Password"));
                                string role = reader.IsDBNull(reader.GetOrdinal("Role")) ? "Employee" : reader.GetString(reader.GetOrdinal("Role"));
                                int balance = reader.IsDBNull(reader.GetOrdinal("LeaveBalance")) ? 30 : reader.GetInt32(reader.GetOrdinal("LeaveBalance"));

                                return new Employee(id, name, pass, role, balance);
                            }
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show($"Authentication database error:\n{sqlEx.Message}",
                                "SQL Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return null;
        }

        public static List<string> GetEmployeeNames()
        {
            List<string> names = new List<string>();
            try
            {
                using (SqlConnection conn = new SqlConnection(dbConnString))
                {
                    string query = "SELECT Username FROM Employees WHERE Role = 'Employee' ORDER BY Username ASC";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                if (!reader.IsDBNull(0))
                                {
                                    names.Add(reader.GetString(0));
                                }
                            }
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show($"Error loading employees:\n{sqlEx.Message}",
                                "SQL Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return names;
        }

        public static int GetEmployeeLeaveBalance(string username)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(dbConnString))
                {
                    string query = "SELECT ISNULL(LeaveBalance, 0) FROM Employees WHERE Username = @Username";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username;
                        conn.Open();
                        object? result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                        {
                            return Convert.ToInt32(result);
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show($"Error retrieving leave balance:\n{sqlEx.Message}",
                                "SQL Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return 0;
        }

        public static int GetApprovedDaysSum(int employeeId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(dbConnString))
                {
                    string query = @"
                        SELECT ISNULL(SUM(DurationDays), 0)
                        FROM LeaveRequests
                        WHERE EmployeeID = @EmployeeID AND Status = 'Accepted'";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.Add("@EmployeeID", SqlDbType.Int).Value = employeeId;
                        conn.Open();
                        object? result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                        {
                            return Convert.ToInt32(result);
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show($"Error calculating approved days:\n{sqlEx.Message}",
                                "SQL Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return 0;
        }

        // =========================================================================
        // 3. DISCONNECTED DATA ACCESS (SqlDataAdapter, DataSet, DataTable)
        // =========================================================================
        public static DataTable GetEmployeeRequestsTable(int employeeId)
        {
            DataTable dt = new DataTable("EmployeeRequests");
            try
            {
                using (SqlConnection conn = new SqlConnection(dbConnString))
                {
                    string query = @"
                        SELECT r.RequestID, r.EmployeeID, e.Username AS EmployeeName,
                               r.LeaveType, r.DurationDays, r.Status, r.RequestDate
                        FROM LeaveRequests r
                        INNER JOIN Employees e ON r.EmployeeID = e.EmployeeID
                        WHERE r.EmployeeID = @EmployeeID
                        ORDER BY r.RequestDate DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.Add("@EmployeeID", SqlDbType.Int).Value = employeeId;

                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show($"Error loading your requests:\n{sqlEx.Message}",
                                "SQL Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return dt;
        }

        public static DataSet GetAdminRequestsDataSet(string employeeFilter, string statusFilter, string searchKeyword)
        {
            DataSet ds = new DataSet("LeaveManagementDS");
            try
            {
                using (SqlConnection conn = new SqlConnection(dbConnString))
                {
                    string query = @"
                        SELECT r.RequestID, r.EmployeeID, e.Username AS EmployeeName,
                               r.LeaveType, r.DurationDays, r.Status, r.RequestDate
                        FROM LeaveRequests r
                        INNER JOIN Employees e ON r.EmployeeID = e.EmployeeID
                        WHERE 1 = 1";

                    if (!string.IsNullOrEmpty(employeeFilter) && employeeFilter != "All Employees")
                    {
                        query += " AND e.Username = @Username";
                    }

                    if (!string.IsNullOrEmpty(statusFilter) && statusFilter != "All Statuses")
                    {
                        query += " AND r.Status = @Status";
                    }

                    if (!string.IsNullOrWhiteSpace(searchKeyword))
                    {
                        query += " AND (e.Username LIKE @Search OR r.LeaveType LIKE @Search OR r.Status LIKE @Search)";
                    }

                    query += " ORDER BY r.RequestDate DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (!string.IsNullOrEmpty(employeeFilter) && employeeFilter != "All Employees")
                        {
                            cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = employeeFilter;
                        }

                        if (!string.IsNullOrEmpty(statusFilter) && statusFilter != "All Statuses")
                        {
                            cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 20).Value = statusFilter;
                        }

                        if (!string.IsNullOrWhiteSpace(searchKeyword))
                        {
                            cmd.Parameters.Add("@Search", SqlDbType.NVarChar, 100).Value = $"%{searchKeyword.Trim()}%";
                        }

                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            adapter.Fill(ds, "LeaveRequests");
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show($"Error filtering/searching requests:\n{sqlEx.Message}",
                                "SQL Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            if (!ds.Tables.Contains("LeaveRequests"))
            {
                ds.Tables.Add(new DataTable("LeaveRequests"));
            }

            return ds;
        }

        // =========================================================================
        // 4. CRUD OPERATIONS (INSERT, UPDATE, DELETE with ExecuteNonQuery)
        // =========================================================================
        public static int AddLeaveRequest(int employeeId, string leaveType, int durationDays)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(dbConnString))
                {
                    string query = @"
                        INSERT INTO LeaveRequests (EmployeeID, LeaveType, DurationDays, Status, RequestDate)
                        VALUES (@EmployeeID, @LeaveType, @DurationDays, 'Under Review', GETDATE())";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.Add("@EmployeeID", SqlDbType.Int).Value = employeeId;
                        cmd.Parameters.Add("@LeaveType", SqlDbType.NVarChar, 50).Value = leaveType;
                        cmd.Parameters.Add("@DurationDays", SqlDbType.Int).Value = durationDays;

                        conn.Open();
                        return cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show($"Failed to insert leave request:\n{sqlEx.Message}",
                                "Insert Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 0;
            }
        }

        public static int UpdatePendingRequest(int requestId, string leaveType, int durationDays)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(dbConnString))
                {
                    string query = @"
                        UPDATE LeaveRequests
                        SET LeaveType = @LeaveType, DurationDays = @DurationDays
                        WHERE RequestID = @RequestID AND Status = 'Under Review'";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.Add("@LeaveType", SqlDbType.NVarChar, 50).Value = leaveType;
                        cmd.Parameters.Add("@DurationDays", SqlDbType.Int).Value = durationDays;
                        cmd.Parameters.Add("@RequestID", SqlDbType.Int).Value = requestId;

                        conn.Open();
                        return cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show($"Failed to update leave request:\n{sqlEx.Message}",
                                "Update Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 0;
            }
        }

        public static int UpdateRequestStatus(int requestId, string newStatus)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(dbConnString))
                {
                    string query = "UPDATE LeaveRequests SET Status = @Status WHERE RequestID = @RequestID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 20).Value = newStatus;
                        cmd.Parameters.Add("@RequestID", SqlDbType.Int).Value = requestId;

                        conn.Open();
                        return cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show($"Failed to update status:\n{sqlEx.Message}",
                                "Update Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 0;
            }
        }

        public static int DeleteLeaveRequest(int requestId, bool onlyIfUnderReview = false)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(dbConnString))
                {
                    string query = "DELETE FROM LeaveRequests WHERE RequestID = @RequestID";
                    if (onlyIfUnderReview)
                    {
                        query += " AND Status = 'Under Review'";
                    }

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.Add("@RequestID", SqlDbType.Int).Value = requestId;

                        conn.Open();
                        return cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show($"Failed to delete request:\n{sqlEx.Message}",
                                "Delete Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 0;
            }
        }

        // =========================================================================
        // 5. DATABASE TRANSACTION (BeginTransaction, Commit, Rollback)
        // =========================================================================
        public static bool ApproveRequestWithTransaction(int requestId, int employeeId, int durationDays, out string message)
        {
            message = string.Empty;
            SqlConnection? conn = null;
            SqlTransaction? transaction = null;

            try
            {
                conn = new SqlConnection(dbConnString);
                conn.Open();
                transaction = conn.BeginTransaction();

                // Operation 1: Update LeaveRequest status to 'Accepted'
                string updateReqSql = @"
                    UPDATE LeaveRequests
                    SET Status = 'Accepted'
                    WHERE RequestID = @RequestID AND Status <> 'Accepted'";

                using (SqlCommand cmdReq = new SqlCommand(updateReqSql, conn, transaction))
                {
                    cmdReq.Parameters.Add("@RequestID", SqlDbType.Int).Value = requestId;
                    int rowsUpdated = cmdReq.ExecuteNonQuery();
                    if (rowsUpdated == 0)
                    {
                        transaction.Rollback();
                        message = "This request is already Accepted or no longer exists.";
                        return false;
                    }
                }

                // Operation 2: Deduct leave days from the employee's LeaveBalance
                string deductBalanceSql = @"
                    UPDATE Employees
                    SET LeaveBalance = LeaveBalance - @DurationDays
                    WHERE EmployeeID = @EmployeeID";

                using (SqlCommand cmdEmp = new SqlCommand(deductBalanceSql, conn, transaction))
                {
                    cmdEmp.Parameters.Add("@DurationDays", SqlDbType.Int).Value = durationDays;
                    cmdEmp.Parameters.Add("@EmployeeID", SqlDbType.Int).Value = employeeId;
                    cmdEmp.ExecuteNonQuery();
                }

                // Both operations succeeded -> Commit transaction permanently
                transaction.Commit();
                message = $"Transaction Committed: Request #{requestId} accepted and {durationDays} day(s) deducted from employee balance.";
                return true;
            }
            catch (SqlException sqlEx)
            {
                try
                {
                    transaction?.Rollback();
                }
                catch { }

                if (sqlEx.Number == 547)
                {
                    message = "Transaction Rolled Back: Employee does not have enough remaining leave balance for this request. Request remains 'Under Review'.";
                }
                else
                {
                    message = $"Transaction Rolled Back due to SQL Error ({sqlEx.Number}): {sqlEx.Message}";
                }
                return false;
            }
            catch (Exception ex)
            {
                try
                {
                    transaction?.Rollback();
                }
                catch { }

                message = $"Transaction Rolled Back due to unexpected error: {ex.Message}";
                return false;
            }
            finally
            {
                transaction?.Dispose();
                if (conn != null && conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
                conn?.Dispose();
            }
        }
    }
}                