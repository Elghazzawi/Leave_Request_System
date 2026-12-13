CREATE DATABASE LeaveRequestDB;
GO

USE LeaveRequestDB;
GO

CREATE TABLE Employees (
    EmployeeID INT PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    Password NVARCHAR(100) NOT NULL,
    Role NVARCHAR(20) NOT NULL DEFAULT 'Employee'
);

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

INSERT INTO Employees (EmployeeID, Username, Password, Role) VALUES
(100, 'Admin', 'admin123', 'Admin'),
(101, 'Mahmoud', '1234', 'Employee'),
(102, 'Ahmed', '1234', 'Employee');

INSERT INTO LeaveRequests (EmployeeID, LeaveType, DurationDays, Status, RequestDate) VALUES
(101, 'Annual', 4, 'Accepted', DATEADD(DAY, -14, GETDATE())),
(102, 'Sick', 2, 'Rejected', DATEADD(DAY, -6, GETDATE())),
(102, 'Annual', 5, 'Under Review', DATEADD(DAY, -1, GETDATE()));
GO