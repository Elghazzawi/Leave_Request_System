# Employee Leave Request Management System (LeaveRequestSystem)

---

## A. Problem Definition & Requirements

### Project Name
**Employee Leave Request Management System (`LeaveRequestSystem`)** — Desktop HR & Employee Portal with Asynchronous Analytics and Multi-Client TCP Real-Time Notifications.

### Project Description
`LeaveRequestSystem` is a C# Windows Forms (.NET) desktop application backed by Microsoft SQL Server (`LeaveRequestDB`) that streamlines employee leave submissions, HR administrative approvals, real-time analytics, and live client-server communication. The system combines ADO.NET transactional database operations, GDI+ custom status visualizations, background multithreaded report auditing with cooperative cancellation, and a multi-client TCP/IP socket server/client architecture for instant HR notifications and broadcasts.

### Problem Definition
Manual or disconnected leave management workflows suffer from three core operational bottlenecks:
1. **Delayed Request Visibility & Status Tracking:** Employees lack immediate feedback when HR reviews, approves, or rejects leave requests, while administrators must manually cross-check leave balances before approving days off.
2. **UI Freezing During Heavy Data & File Operations:** Generating enterprise leave audit reports and exporting CSV datasets synchronously on the main UI thread causes desktop applications to hang and become unresponsive.
3. **Lack of Real-Time HR-to-Employee Communication:** Traditional database-only desktop tools require manual polling/refreshing to detect newly submitted leave requests or company-wide HR announcements.

### Project Objectives
* Provide role-based portals (**Employee Portal** and **Administrator Portal**) backed by relational SQL Server storage (`Employees` and `LeaveRequests` tables).
* Ensure data integrity during leave approvals by atomically updating request status and deducting employee leave balances inside an ADO.NET SQL transaction.
* Offload long-running SQL audit and CSV export operations onto background threads using `async`/`await`, `Task.Run`, `Thread`, `IProgress<T>`, `lock`, and `CancellationTokenSource` so the UI remains responsive at all times.
* Implement a multi-client TCP socket server (`TcpListener`) and employee TCP clients (`TcpClient`) over `NetworkStream` with UTF-8 framing, thread-safe UI marshaling (`InvokeRequired` / `BeginInvoke`), and live bidirectional notifications.

### Target Users & Main Actors
* **Employee (e.g., `Mahmoud`, `Ahmed`):** Submits new leave requests (`Annual`, `Sick`, `Unpaid`), monitors remaining annual leave balance, deletes unreviewed requests, connects to the HR TCP Server for live approval/rejection alerts, and sends real-time inquiries to HR.
* **HR Administrator (`Admin`):** Filters and searches all employee leave records, inspects remaining balances and custom GDI+ status charts, approves (transactional balance deduction), rejects, or deletes requests, runs asynchronous background audit exports, and manages the multi-client HR TCP Server and announcements.

### Main Functional Requirements
* **FR-1 Authentication & Role Routing:** Authenticate users against SQL Server credentials and route them to either `MainDashboard` (Employee) or `AdminDashboard` (Administrator).
* **FR-2 Employee Leave Submission & Management:** Allow employees to submit leave requests with duration validation, view personal request history in a styled `DataGridView`, and cancel requests still in `Under Review` status.
* **FR-3 Administrative Filtering, Search & GDI+ Analytics:** Filter leave requests by employee name, status (`Under Review`, `Accepted`, `Rejected`), and keyword search while dynamically rendering a GDI+ donut status breakdown chart.
* **FR-4 Transactional Approval & Status Updates:** Atomically update request status to `Accepted` and decrement the employee's `LeaveBalance` inside a database transaction (`ApproveRequestWithTransaction`), rolling back on insufficient balance or errors.
* **FR-5 Asynchronous Audit & CSV Export:** Execute multi-threaded background record processing with live `ProgressBar` updates, cooperative cancellation (`Cancel` button), and automated export to `HR_Leave_Audit_Report.csv`.
* **FR-6 Multi-Client TCP Server & Live Notifications:** Start/stop a TCP server on a configurable IP (`127.0.0.1`) and port (`5000`), accept multiple concurrent employee clients, push targeted `ACCEPTED`/`REJECTED` notifications upon HR action, and broadcast company-wide announcements.

---

## B. Technical Documentation

### Main Project Modules & Features
* **`LoginForm` (`LoginForm.cs` / `.Designer.cs`):** Entry point handling user login validation and role-based dashboard launch.
* **`MainDashboard` (`MainDashboard.cs` / `.Designer.cs`):** Employee workspace displaying remaining leave balance, leave submission controls, personal `DataGridView`, and the embedded **HR Live Notification TCP Client** panel.
* **`AdminDashboard` (`AdminDashboard.cs` / `.Designer.cs`):** HR control center featuring dynamic employee/status filters, GDI+ status donut chart (`pnlChartCanvas`), transactional `Accept`/`Reject`/`Delete` actions, **Async HR Audit & Report Export** panel, and **HR TCP Server (Multi-Client)** panel.
* **`DatabaseHelper` (`DatabaseHelper.cs`):** Centralized ADO.NET data access layer managing SQL Server connections, parameterized CRUD queries, `DataSet` population, and ACID transaction handling.
* **`LeaveAuditService` (`LeaveAuditService.cs`):** Multithreaded background worker service performing SQL record auditing, parallel leave-type aggregation, progress reporting, cancellation checks, and CSV report generation.
* **`LeaveTcpServer` (`LeaveTcpServer.cs`):** Asynchronous multi-client TCP server built on `TcpListener` supporting concurrent client sessions, targeted employee messaging, and broadcast distribution.
* **`LeaveTcpClient` (`LeaveTcpClient.cs`):** Asynchronous TCP client built on `TcpClient` and `NetworkStream` handling connection lifecycle, message framing, and incoming HR notifications.

### Technologies Used
* **Language & Runtime:** C# / .NET (`net8.0-windows`)
* **UI Framework:**