namespace LeaveRequestSystem
{
    partial class AdminDashboard
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Button btnAccept;
        private System.Windows.Forms.Button btnReject;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Panel pnlFilterBorder;
        private System.Windows.Forms.Panel pnlFilterCard;
        private System.Windows.Forms.Panel pnlChartCanvas;
        private System.Windows.Forms.Label lblFilter;
        private System.Windows.Forms.ComboBox cmbEmployees;
        private System.Windows.Forms.Label lblStatusFilter;
        private System.Windows.Forms.ComboBox cmbStatusFilter;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnResetFilters;
        private System.Windows.Forms.Label lblLastRequestInfo;
        private System.Windows.Forms.Panel pnlSpacer1;
        private System.Windows.Forms.Panel pnlTableBorder;
        private System.Windows.Forms.DataGridView dgvAdminRequests;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRequestId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmployee;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLeaveType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDuration;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDate;
        private System.Windows.Forms.Panel pnlSpacer2;
        private System.Windows.Forms.Panel pnlBottomDeck;
        private System.Windows.Forms.Panel pnlAuditBorder;
        private System.Windows.Forms.Panel pnlAuditCard;
        private System.Windows.Forms.Label lblAuditTitle;
        private System.Windows.Forms.ProgressBar prgAudit;
        private System.Windows.Forms.Label lblAuditPercent;
        private System.Windows.Forms.Label lblAuditStatus;
        private System.Windows.Forms.Button btnGenerateReport;
        private System.Windows.Forms.Button btnCancelReport;
        private System.Windows.Forms.Label lblAuditResult;
        private System.Windows.Forms.Panel pnlDeckGap;
        private System.Windows.Forms.Panel pnlServerBorder;
        private System.Windows.Forms.Panel pnlServerCard;
        private System.Windows.Forms.Label lblServerTitle;
        private System.Windows.Forms.Label lblServerStatus;
        private System.Windows.Forms.TextBox txtServerIp;
        private System.Windows.Forms.TextBox txtServerPort;
        private System.Windows.Forms.Button btnStartServer;
        private System.Windows.Forms.Button btnStopServer;
        private System.Windows.Forms.ListBox lstConnectedClients;
        private System.Windows.Forms.ListBox lstServerLog;
        private System.Windows.Forms.TextBox txtBroadcast;
        private System.Windows.Forms.Button btnBroadcast;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle rowStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle altRowStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dateStyle = new System.Windows.Forms.DataGridViewCellStyle();

            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnReject = new System.Windows.Forms.Button();
            this.btnAccept = new System.Windows.Forms.Button();
            this.lblLogo = new System.Windows.Forms.Label();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.pnlTableBorder = new System.Windows.Forms.Panel();
            this.dgvAdminRequests = new System.Windows.Forms.DataGridView();
            this.colRequestId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEmployee = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLeaveType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDuration = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlSpacer2 = new System.Windows.Forms.Panel();
            this.pnlBottomDeck = new System.Windows.Forms.Panel();
            this.pnlServerBorder = new System.Windows.Forms.Panel();
            this.pnlServerCard = new System.Windows.Forms.Panel();
            this.btnBroadcast = new System.Windows.Forms.Button();
            this.txtBroadcast = new System.Windows.Forms.TextBox();
            this.lstServerLog = new System.Windows.Forms.ListBox();
            this.lstConnectedClients = new System.Windows.Forms.ListBox();
            this.btnStopServer = new System.Windows.Forms.Button();
            this.btnStartServer = new System.Windows.Forms.Button();
            this.txtServerPort = new System.Windows.Forms.TextBox();
            this.txtServerIp = new System.Windows.Forms.TextBox();
            this.lblServerStatus = new System.Windows.Forms.Label();
            this.lblServerTitle = new System.Windows.Forms.Label();
            this.pnlDeckGap = new System.Windows.Forms.Panel();
            this.pnlAuditBorder = new System.Windows.Forms.Panel();
            this.pnlAuditCard = new System.Windows.Forms.Panel();
            this.lblAuditResult = new System.Windows.Forms.Label();
            this.btnCancelReport = new System.Windows.Forms.Button();
            this.btnGenerateReport = new System.Windows.Forms.Button();
            this.lblAuditStatus = new System.Windows.Forms.Label();
            this.lblAuditPercent = new System.Windows.Forms.Label();
            this.prgAudit = new System.Windows.Forms.ProgressBar();
            this.lblAuditTitle = new System.Windows.Forms.Label();
            this.pnlSpacer1 = new System.Windows.Forms.Panel();
            this.pnlFilterBorder = new System.Windows.Forms.Panel();
            this.pnlFilterCard = new System.Windows.Forms.Panel();
            this.pnlChartCanvas = new System.Windows.Forms.Panel();
            this.lblLastRequestInfo = new System.Windows.Forms.Label();
            this.btnResetFilters = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblSearch = new System.Windows.Forms.Label();
            this.cmbStatusFilter = new System.Windows.Forms.ComboBox();
            this.lblStatusFilter = new System.Windows.Forms.Label();
            this.cmbEmployees = new System.Windows.Forms.ComboBox();
            this.lblFilter = new System.Windows.Forms.Label();
            this.lblHeader = new System.Windows.Forms.Label();

            this.pnlSidebar.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.pnlTableBorder.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdminRequests)).BeginInit();
            this.pnlBottomDeck.SuspendLayout();
            this.pnlServerBorder.SuspendLayout();
            this.pnlServerCard.SuspendLayout();
            this.pnlAuditBorder.SuspendLayout();
            this.pnlAuditCard.SuspendLayout();
            this.pnlFilterBorder.SuspendLayout();
            this.pnlFilterCard.SuspendLayout();
            this.SuspendLayout();

            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.pnlSidebar.Controls.Add(this.btnLogout);
            this.pnlSidebar.Controls.Add(this.btnDelete);
            this.pnlSidebar.Controls.Add(this.btnReject);
            this.pnlSidebar.Controls.Add(this.btnAccept);
            this.pnlSidebar.Controls.Add(this.lblLogo);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(210, 760);
            this.pnlSidebar.TabIndex = 0;
            this.pnlSidebar.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlSidebar_Paint);

            // 
            // lblLogo
            // 
            this.lblLogo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblLogo.ForeColor = System.Drawing.Color.White;
            this.lblLogo.Location = new System.Drawing.Point(0, 0);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(210, 95);
            this.lblLogo.TabIndex = 0;
            this.lblLogo.Text = "ADMIN\nPORTAL";
            this.lblLogo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // 
            // btnAccept
            // 
            this.btnAccept.BackColor = System.Drawing.Color.FromArgb(16, 185, 129);
            this.btnAccept.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAccept.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnAccept.FlatAppearance.BorderSize = 0;
            this.btnAccept.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAccept.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnAccept.ForeColor = System.Drawing.Color.White;
            this.btnAccept.Location = new System.Drawing.Point(0, 95);
            this.btnAccept.Name = "btnAccept";
            this.btnAccept.Size = new System.Drawing.Size(210, 48);
            this.btnAccept.TabIndex = 1;
            this.btnAccept.Text = "Accept Request";
            this.btnAccept.UseVisualStyleBackColor = false;
            this.btnAccept.Click += new System.EventHandler(this.btnAccept_Click);

            // 
            // btnReject
            // 
            this.btnReject.BackColor = System.Drawing.Color.FromArgb(225, 29, 72);
            this.btnReject.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReject.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnReject.FlatAppearance.BorderSize = 0;
            this.btnReject.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReject.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnReject.ForeColor = System.Drawing.Color.White;
            this.btnReject.Location = new System.Drawing.Point(0, 143);
            this.btnReject.Name = "btnReject";
            this.btnReject.Size = new System.Drawing.Size(210, 48);
            this.btnReject.TabIndex = 2;
            this.btnReject.Text = "Reject Request";
            this.btnReject.UseVisualStyleBackColor = false;
            this.btnReject.Click += new System.EventHandler(this.btnReject_Click);

            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDelete.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(0, 191);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(210, 46);
            this.btnDelete.TabIndex = 3;
            this.btnDelete.Text = "Delete Request";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(0, 712);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(210, 48);
            this.btnLogout.TabIndex = 4;
            this.btnLogout.Text = "Sign Out";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);

            // 
            // pnlContent (Top-to-Bottom Stacked Layout so Bottom Cards Are Always Visible)
            // 
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.pnlContent.Controls.Add(this.pnlTableBorder);
            this.pnlContent.Controls.Add(this.pnlSpacer2);
            this.pnlContent.Controls.Add(this.pnlBottomDeck);
            this.pnlContent.Controls.Add(this.pnlSpacer1);
            this.pnlContent.Controls.Add(this.pnlFilterBorder);
            this.pnlContent.Controls.Add(this.lblHeader);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(210, 0);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Padding = new System.Windows.Forms.Padding(18);
            this.pnlContent.Size = new System.Drawing.Size(970, 760);
            this.pnlContent.TabIndex = 1;

            // 
            // lblHeader
            // 
            this.lblHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 15.5F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblHeader.Location = new System.Drawing.Point(18, 18);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(934, 34);
            this.lblHeader.TabIndex = 0;
            this.lblHeader.Text = "Employee Leave Requests, Async Analytics & HR TCP Server";
            this.lblHeader.UseMnemonic = false;

            // 
            // pnlFilterBorder
            // 
            this.pnlFilterBorder.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.pnlFilterBorder.Controls.Add(this.pnlFilterCard);
            this.pnlFilterBorder.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilterBorder.Location = new System.Drawing.Point(18, 52);
            this.pnlFilterBorder.Name = "pnlFilterBorder";
            this.pnlFilterBorder.Padding = new System.Windows.Forms.Padding(1);
            this.pnlFilterBorder.Size = new System.Drawing.Size(934, 122);
            this.pnlFilterBorder.TabIndex = 1;

            // 
            // pnlFilterCard
            // 
            this.pnlFilterCard.BackColor = System.Drawing.Color.White;
            this.pnlFilterCard.Controls.Add(this.pnlChartCanvas);
            this.pnlFilterCard.Controls.Add(this.lblLastRequestInfo);
            this.pnlFilterCard.Controls.Add(this.btnResetFilters);
            this.pnlFilterCard.Controls.Add(this.txtSearch);
            this.pnlFilterCard.Controls.Add(this.lblSearch);
            this.pnlFilterCard.Controls.Add(this.cmbStatusFilter);
            this.pnlFilterCard.Controls.Add(this.lblStatusFilter);
            this.pnlFilterCard.Controls.Add(this.cmbEmployees);
            this.pnlFilterCard.Controls.Add(this.lblFilter);
            this.pnlFilterCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlFilterCard.Location = new System.Drawing.Point(1, 1);
            this.pnlFilterCard.Name = "pnlFilterCard";
            this.pnlFilterCard.Size = new System.Drawing.Size(932, 120);
            this.pnlFilterCard.TabIndex = 0;

            // 
            // pnlChartCanvas
            // 
            this.pnlChartCanvas.BackColor = System.Drawing.Color.White;
            this.pnlChartCanvas.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlChartCanvas.Location = new System.Drawing.Point(672, 0);
            this.pnlChartCanvas.Name = "pnlChartCanvas";
            this.pnlChartCanvas.Size = new System.Drawing.Size(260, 120);
            this.pnlChartCanvas.TabIndex = 8;
            this.pnlChartCanvas.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlChartCanvas_Paint);

            // 
            // lblFilter
            // 
            this.lblFilter.AutoSize = true;
            this.lblFilter.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblFilter.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblFilter.Location = new System.Drawing.Point(14, 10);
            this.lblFilter.Name = "lblFilter";
            this.lblFilter.Size = new System.Drawing.Size(75, 21);
            this.lblFilter.TabIndex = 0;
            this.lblFilter.Text = "Employee:";

            // 
            // cmbEmployees
            // 
            this.cmbEmployees.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.cmbEmployees.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEmployees.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.cmbEmployees.FormattingEnabled = true;
            this.cmbEmployees.Location = new System.Drawing.Point(92, 7);
            this.cmbEmployees.Name = "cmbEmployees";
            this.cmbEmployees.Size = new System.Drawing.Size(170, 29);
            this.cmbEmployees.TabIndex = 1;
            this.cmbEmployees.SelectedIndexChanged += new System.EventHandler(this.FilterOrSearch_Changed);

            // 
            // lblStatusFilter
            // 
            this.lblStatusFilter.AutoSize = true;
            this.lblStatusFilter.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblStatusFilter.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblStatusFilter.Location = new System.Drawing.Point(276, 10);
            this.lblStatusFilter.Name = "lblStatusFilter";
            this.lblStatusFilter.Size = new System.Drawing.Size(54, 21);
            this.lblStatusFilter.TabIndex = 2;
            this.lblStatusFilter.Text = "Status:";

            // 
            // cmbStatusFilter
            // 
            this.cmbStatusFilter.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.cmbStatusFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatusFilter.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.cmbStatusFilter.FormattingEnabled = true;
            this.cmbStatusFilter.Location = new System.Drawing.Point(334, 7);
            this.cmbStatusFilter.Name = "cmbStatusFilter";
            this.cmbStatusFilter.Size = new System.Drawing.Size(160, 29);
            this.cmbStatusFilter.TabIndex = 3;
            this.cmbStatusFilter.SelectedIndexChanged += new System.EventHandler(this.FilterOrSearch_Changed);

            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSearch.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblSearch.Location = new System.Drawing.Point(14, 42);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(58, 21);
            this.lblSearch.TabIndex = 4;
            this.lblSearch.Text = "Search:";

            // 
            // txtSearch
            // 
            this.txtSearch.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.txtSearch.Location = new System.Drawing.Point(92, 39);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.PlaceholderText = "Search employee, type, or status...";
            this.txtSearch.Size = new System.Drawing.Size(402, 29);
            this.txtSearch.TabIndex = 5;
            this.txtSearch.TextChanged += new System.EventHandler(this.FilterOrSearch_Changed);

            // 
            // btnResetFilters
            // 
            this.btnResetFilters.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.btnResetFilters.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnResetFilters.FlatAppearance.BorderSize = 0;
            this.btnResetFilters.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResetFilters.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnResetFilters.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.btnResetFilters.Location = new System.Drawing.Point(506, 39);
            this.btnResetFilters.Name = "btnResetFilters";
            this.btnResetFilters.Size = new System.Drawing.Size(85, 29);
            this.btnResetFilters.TabIndex = 6;
            this.btnResetFilters.Text = "Reset";
            this.btnResetFilters.UseVisualStyleBackColor = false;
            this.btnResetFilters.Click += new System.EventHandler(this.btnResetFilters_Click);

            // 
            // lblLastRequestInfo
            // 
            this.lblLastRequestInfo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.lblLastRequestInfo.ForeColor = System.Drawing.Color.FromArgb(79, 70, 229);
            this.lblLastRequestInfo.Location = new System.Drawing.Point(14, 72);
            this.lblLastRequestInfo.Name = "lblLastRequestInfo";
            this.lblLastRequestInfo.Size = new System.Drawing.Size(630, 42);
            this.lblLastRequestInfo.TabIndex = 7;
            this.lblLastRequestInfo.Text = "Select an employee above to view remaining leave balance & last leave.";

            // 
            // pnlSpacer1
            // 
            this.pnlSpacer1.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.pnlSpacer1.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSpacer1.Location = new System.Drawing.Point(18, 174);
            this.pnlSpacer1.Name = "pnlSpacer1";
            this.pnlSpacer1.Size = new System.Drawing.Size(934, 10);
            this.pnlSpacer1.TabIndex = 2;

            // 
            // pnlBottomDeck (Docked Top right below Filter so Generate Report & TCP Server always appear!)
            // 
            this.pnlBottomDeck.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBottomDeck.Location = new System.Drawing.Point(18, 184);
            this.pnlBottomDeck.Name = "pnlBottomDeck";
            this.pnlBottomDeck.Size = new System.Drawing.Size(934, 195);
            this.pnlBottomDeck.TabIndex = 3;

            // 
            // pnlAuditBorder
            // 
            this.pnlAuditBorder.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.pnlAuditBorder.Controls.Add(this.pnlAuditCard);
            this.pnlAuditBorder.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlAuditBorder.Location = new System.Drawing.Point(0, 0);
            this.pnlAuditBorder.Name = "pnlAuditBorder";
            this.pnlAuditBorder.Padding = new System.Windows.Forms.Padding(1);
            this.pnlAuditBorder.Size = new System.Drawing.Size(375, 195);
            this.pnlAuditBorder.TabIndex = 0;

            // 
            // pnlAuditCard
            // 
            this.pnlAuditCard.BackColor = System.Drawing.Color.White;
            this.pnlAuditCard.Controls.Add(this.lblAuditResult);
            this.pnlAuditCard.Controls.Add(this.btnCancelReport);
            this.pnlAuditCard.Controls.Add(this.btnGenerateReport);
            this.pnlAuditCard.Controls.Add(this.lblAuditStatus);
            this.pnlAuditCard.Controls.Add(this.lblAuditPercent);
            this.pnlAuditCard.Controls.Add(this.prgAudit);
            this.pnlAuditCard.Controls.Add(this.lblAuditTitle);
            this.pnlAuditCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlAuditCard.Location = new System.Drawing.Point(1, 1);
            this.pnlAuditCard.Name = "pnlAuditCard";
            this.pnlAuditCard.Size = new System.Drawing.Size(373, 193);
            this.pnlAuditCard.TabIndex = 0;

            // 
            // lblAuditTitle
            // 
            this.lblAuditTitle.AutoSize = true;
            this.lblAuditTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblAuditTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblAuditTitle.Location = new System.Drawing.Point(12, 8);
            this.lblAuditTitle.Name = "lblAuditTitle";
            this.lblAuditTitle.Size = new System.Drawing.Size(242, 23);
            this.lblAuditTitle.TabIndex = 0;
            this.lblAuditTitle.Text = "Async HR Audit & Report Export";

            // 
            // prgAudit
            // 
            this.prgAudit.Location = new System.Drawing.Point(12, 36);
            this.prgAudit.Name = "prgAudit";
            this.prgAudit.Size = new System.Drawing.Size(296, 20);
            this.prgAudit.TabIndex = 1;

            // 
            // lblAuditPercent
            // 
            this.lblAuditPercent.AutoSize = true;
            this.lblAuditPercent.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblAuditPercent.ForeColor = System.Drawing.Color.FromArgb(79, 70, 229);
            this.lblAuditPercent.Location = new System.Drawing.Point(314, 35);
            this.lblAuditPercent.Name = "lblAuditPercent";
            this.lblAuditPercent.Size = new System.Drawing.Size(34, 21);
            this.lblAuditPercent.TabIndex = 2;
            this.lblAuditPercent.Text = "0%";

            // 
            // lblAuditStatus
            // 
            this.lblAuditStatus.AutoSize = true;
            this.lblAuditStatus.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular);
            this.lblAuditStatus.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblAuditStatus.Location = new System.Drawing.Point(12, 62);
            this.lblAuditStatus.Name = "lblAuditStatus";
            this.lblAuditStatus.Size = new System.Drawing.Size(222, 19);
            this.lblAuditStatus.TabIndex = 3;
            this.lblAuditStatus.Text = "Ready: Click Generate to run async audit.";

            // 
            // btnGenerateReport
            // 
            this.btnGenerateReport.BackColor = System.Drawing.Color.FromArgb(79, 70, 229);
            this.btnGenerateReport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGenerateReport.FlatAppearance.BorderSize = 0;
            this.btnGenerateReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGenerateReport.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnGenerateReport.ForeColor = System.Drawing.Color.White;
            this.btnGenerateReport.Location = new System.Drawing.Point(12, 88);
            this.btnGenerateReport.Name = "btnGenerateReport";
            this.btnGenerateReport.Size = new System.Drawing.Size(148, 34);
            this.btnGenerateReport.TabIndex = 4;
            this.btnGenerateReport.Text = "Generate Report";
            this.btnGenerateReport.UseVisualStyleBackColor = false;
            this.btnGenerateReport.Click += new System.EventHandler(this.btnGenerateReport_Click);

            // 
            // btnCancelReport
            // 
            this.btnCancelReport.BackColor = System.Drawing.Color.FromArgb(225, 29, 72);
            this.btnCancelReport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancelReport.Enabled = false;
            this.btnCancelReport.FlatAppearance.BorderSize = 0;
            this.btnCancelReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelReport.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnCancelReport.ForeColor = System.Drawing.Color.White;
            this.btnCancelReport.Location = new System.Drawing.Point(168, 88);
            this.btnCancelReport.Name = "btnCancelReport";
            this.btnCancelReport.Size = new System.Drawing.Size(92, 34);
            this.btnCancelReport.TabIndex = 5;
            this.btnCancelReport.Text = "Cancel";
            this.btnCancelReport.UseVisualStyleBackColor = false;
            this.btnCancelReport.Click += new System.EventHandler(this.btnCancelReport_Click);

            // 
            // lblAuditResult
            // 
            this.lblAuditResult.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular);
            this.lblAuditResult.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblAuditResult.Location = new System.Drawing.Point(12, 130);
            this.lblAuditResult.Name = "lblAuditResult";
            this.lblAuditResult.Size = new System.Drawing.Size(348, 54);
            this.lblAuditResult.TabIndex = 6;
            this.lblAuditResult.Text = "Processes SQL records on background threads and exports HR_Leave_Audit_Report.csv.";

            // 
            // pnlDeckGap
            // 
            this.pnlDeckGap.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.pnlDeckGap.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlDeckGap.Location = new System.Drawing.Point(375, 0);
            this.pnlDeckGap.Name = "pnlDeckGap";
            this.pnlDeckGap.Size = new System.Drawing.Size(12, 195);
            this.pnlDeckGap.TabIndex = 1;

            // 
            // pnlServerBorder
            // 
            this.pnlServerBorder.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.pnlServerBorder.Controls.Add(this.pnlServerCard);
            this.pnlServerBorder.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlServerBorder.Location = new System.Drawing.Point(387, 0);
            this.pnlServerBorder.Name = "pnlServerBorder";
            this.pnlServerBorder.Padding = new System.Windows.Forms.Padding(1);
            this.pnlServerBorder.Size = new System.Drawing.Size(547, 195);
            this.pnlServerBorder.TabIndex = 2;

            // 
            // pnlServerCard
            // 
            this.pnlServerCard.BackColor = System.Drawing.Color.White;
            this.pnlServerCard.Controls.Add(this.btnBroadcast);
            this.pnlServerCard.Controls.Add(this.txtBroadcast);
            this.pnlServerCard.Controls.Add(this.lstServerLog);
            this.pnlServerCard.Controls.Add(this.lstConnectedClients);
            this.pnlServerCard.Controls.Add(this.btnStopServer);
            this.pnlServerCard.Controls.Add(this.btnStartServer);
            this.pnlServerCard.Controls.Add(this.txtServerPort);
            this.pnlServerCard.Controls.Add(this.txtServerIp);
            this.pnlServerCard.Controls.Add(this.lblServerStatus);
            this.pnlServerCard.Controls.Add(this.lblServerTitle);
            this.pnlServerCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlServerCard.Location = new System.Drawing.Point(1, 1);
            this.pnlServerCard.Name = "pnlServerCard";
            this.pnlServerCard.Size = new System.Drawing.Size(545, 193);
            this.pnlServerCard.TabIndex = 0;

            // 
            // lblServerTitle
            // 
            this.lblServerTitle.AutoSize = true;
            this.lblServerTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblServerTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblServerTitle.Location = new System.Drawing.Point(12, 8);
            this.lblServerTitle.Name = "lblServerTitle";
            this.lblServerTitle.Size = new System.Drawing.Size(172, 23);
            this.lblServerTitle.TabIndex = 0;
            this.lblServerTitle.Text = "HR TCP Server (Multi-Client)";

            // 
            // lblServerStatus
            // 
            this.lblServerStatus.AutoSize = true;
            this.lblServerStatus.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblServerStatus.ForeColor = System.Drawing.Color.FromArgb(225, 29, 72);
            this.lblServerStatus.Location = new System.Drawing.Point(382, 10);
            this.lblServerStatus.Name = "lblServerStatus";
            this.lblServerStatus.Size = new System.Drawing.Size(66, 20);
            this.lblServerStatus.TabIndex = 1;
            this.lblServerStatus.Text = "Stopped";

            // 
            // txtServerIp
            // 
            this.txtServerIp.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.txtServerIp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtServerIp.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.txtServerIp.Location = new System.Drawing.Point(12, 34);
            this.txtServerIp.Name = "txtServerIp";
            this.txtServerIp.Size = new System.Drawing.Size(105, 27);
            this.txtServerIp.TabIndex = 2;
            this.txtServerIp.Text = "127.0.0.1";

            // 
            // txtServerPort
            // 
            this.txtServerPort.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.txtServerPort.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtServerPort.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.txtServerPort.Location = new System.Drawing.Point(123, 34);
            this.txtServerPort.Name = "txtServerPort";
            this.txtServerPort.Size = new System.Drawing.Size(60, 27);
            this.txtServerPort.TabIndex = 3;
            this.txtServerPort.Text = "5000";

            // 
            // btnStartServer
            // 
            this.btnStartServer.BackColor = System.Drawing.Color.FromArgb(16, 185, 129);
            this.btnStartServer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStartServer.FlatAppearance.BorderSize = 0;
            this.btnStartServer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStartServer.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnStartServer.ForeColor = System.Drawing.Color.White;
            this.btnStartServer.Location = new System.Drawing.Point(191, 34);
            this.btnStartServer.Name = "btnStartServer";
            this.btnStartServer.Size = new System.Drawing.Size(90, 27);
            this.btnStartServer.TabIndex = 4;
            this.btnStartServer.Text = "Start Server";
            this.btnStartServer.UseVisualStyleBackColor = false;
            this.btnStartServer.Click += new System.EventHandler(this.btnStartServer_Click);

            // 
            // btnStopServer
            // 
            this.btnStopServer.BackColor = System.Drawing.Color.FromArgb(225, 29, 72);
            this.btnStopServer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStopServer.Enabled = false;
            this.btnStopServer.FlatAppearance.BorderSize = 0;
            this.btnStopServer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStopServer.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnStopServer.ForeColor = System.Drawing.Color.White;
            this.btnStopServer.Location = new System.Drawing.Point(287, 34);
            this.btnStopServer.Name = "btnStopServer";
            this.btnStopServer.Size = new System.Drawing.Size(88, 27);
            this.btnStopServer.TabIndex = 5;
            this.btnStopServer.Text = "Stop Server";
            this.btnStopServer.UseVisualStyleBackColor = false;
            this.btnStopServer.Click += new System.EventHandler(this.btnStopServer_Click);

            // 
            // lstConnectedClients
            // 
            this.lstConnectedClients.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.lstConnectedClients.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstConnectedClients.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular);
            this.lstConnectedClients.FormattingEnabled = true;
            this.lstConnectedClients.ItemHeight = 19;
            this.lstConnectedClients.Location = new System.Drawing.Point(12, 68);
            this.lstConnectedClients.Name = "lstConnectedClients";
            this.lstConnectedClients.Size = new System.Drawing.Size(171, 80);
            this.lstConnectedClients.TabIndex = 6;

            // 
            // lstServerLog
            // 
            this.lstServerLog.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.lstServerLog.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstServerLog.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular);
            this.lstServerLog.FormattingEnabled = true;
            this.lstServerLog.ItemHeight = 19;
            this.lstServerLog.Location = new System.Drawing.Point(191, 68);
            this.lstServerLog.Name = "lstServerLog";
            this.lstServerLog.Size = new System.Drawing.Size(336, 80);
            this.lstServerLog.TabIndex = 7;

            // 
            // txtBroadcast
            // 
            this.txtBroadcast.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.txtBroadcast.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBroadcast.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.txtBroadcast.Location = new System.Drawing.Point(12, 154);
            this.txtBroadcast.Name = "txtBroadcast";
            this.txtBroadcast.PlaceholderText = "Broadcast HR announcement to all connected employees...";
            this.txtBroadcast.Size = new System.Drawing.Size(420, 28);
            this.txtBroadcast.TabIndex = 8;

            // 
            // btnBroadcast
            // 
            this.btnBroadcast.BackColor = System.Drawing.Color.FromArgb(79, 70, 229);
            this.btnBroadcast.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBroadcast.Enabled = false;
            this.btnBroadcast.FlatAppearance.BorderSize = 0;
            this.btnBroadcast.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBroadcast.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnBroadcast.ForeColor = System.Drawing.Color.White;
            this.btnBroadcast.Location = new System.Drawing.Point(438, 154);
            this.btnBroadcast.Name = "btnBroadcast";
            this.btnBroadcast.Size = new System.Drawing.Size(89, 28);
            this.btnBroadcast.TabIndex = 9;
            this.btnBroadcast.Text = "Broadcast";
            this.btnBroadcast.UseVisualStyleBackColor = false;
            this.btnBroadcast.Click += new System.EventHandler(this.btnBroadcast_Click);

            // 
            // pnlSpacer2
            // 
            this.pnlSpacer2.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.pnlSpacer2.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSpacer2.Location = new System.Drawing.Point(18, 379);
            this.pnlSpacer2.Name = "pnlSpacer2";
            this.pnlSpacer2.Size = new System.Drawing.Size(934, 10);
            this.pnlSpacer2.TabIndex = 4;

            // 
            // pnlTableBorder (Fills the remaining space below the cards)
            // 
            this.pnlTableBorder.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.pnlTableBorder.Controls.Add(this.dgvAdminRequests);
            this.pnlTableBorder.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTableBorder.Location = new System.Drawing.Point(18, 389);
            this.pnlTableBorder.Name = "pnlTableBorder";
            this.pnlTableBorder.Padding = new System.Windows.Forms.Padding(1);
            this.pnlTableBorder.Size = new System.Drawing.Size(934, 353);
            this.pnlTableBorder.TabIndex = 5;

            // 
            // dgvAdminRequests
            // 
            this.dgvAdminRequests.AllowUserToAddRows = false;
            this.dgvAdminRequests.AllowUserToDeleteRows = false;
            this.dgvAdminRequests.AllowUserToResizeColumns = false;
            this.dgvAdminRequests.AllowUserToResizeRows = false;
            this.dgvAdminRequests.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAdminRequests.BackgroundColor = System.Drawing.Color.White;
            this.dgvAdminRequests.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvAdminRequests.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Single;
            this.dgvAdminRequests.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;

            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            headerStyle.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            headerStyle.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            headerStyle.SelectionBackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            headerStyle.SelectionForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            headerStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvAdminRequests.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvAdminRequests.ColumnHeadersHeight = 36;
            this.dgvAdminRequests.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            this.dgvAdminRequests.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colRequestId,
                this.colStatus,
                this.colEmployee,
                this.colLeaveType,
                this.colDuration,
                this.colDate
            });

            rowStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            rowStyle.BackColor = System.Drawing.Color.White;
            rowStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            rowStyle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            rowStyle.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            rowStyle.SelectionBackColor = System.Drawing.Color.FromArgb(238, 242, 255);
            rowStyle.SelectionForeColor = System.Drawing.Color.FromArgb(30, 27, 75);
            rowStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvAdminRequests.DefaultCellStyle = rowStyle;

            altRowStyle.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.dgvAdminRequests.AlternatingRowsDefaultCellStyle = altRowStyle;

            this.dgvAdminRequests.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAdminRequests.EnableHeadersVisualStyles = false;
            this.dgvAdminRequests.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.dgvAdminRequests.Location = new System.Drawing.Point(1, 1);
            this.dgvAdminRequests.MultiSelect = false;
            this.dgvAdminRequests.Name = "dgvAdminRequests";
            this.dgvAdminRequests.ReadOnly = true;
            this.dgvAdminRequests.RowHeadersVisible = false;
            this.dgvAdminRequests.RowTemplate.Height = 38;
            this.dgvAdminRequests.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAdminRequests.Size = new System.Drawing.Size(932, 351);
            this.dgvAdminRequests.TabIndex = 0;
            this.dgvAdminRequests.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvAdminRequests_CellFormatting);

            // 
            // Bound Columns
            // 
            this.colRequestId.DataPropertyName = "RequestID";
            this.colRequestId.FillWeight = 9F;
            this.colRequestId.HeaderText = "ID";
            this.colRequestId.Name = "colRequestId";
            this.colRequestId.ReadOnly = true;

            this.colStatus.DataPropertyName = "Status";
            this.colStatus.FillWeight = 21F;
            this.colStatus.HeaderText = "STATUS";
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;

            this.colEmployee.DataPropertyName = "EmployeeName";
            this.colEmployee.FillWeight = 18F;
            this.colEmployee.HeaderText = "EMPLOYEE";
            this.colEmployee.Name = "colEmployee";
            this.colEmployee.ReadOnly = true;

            this.colLeaveType.DataPropertyName = "LeaveType";
            this.colLeaveType.FillWeight = 17F;
            this.colLeaveType.HeaderText = "LEAVE TYPE";
            this.colLeaveType.Name = "colLeaveType";
            this.colLeaveType.ReadOnly = true;

            this.colDuration.DataPropertyName = "DurationDays";
            this.colDuration.FillWeight = 14F;
            this.colDuration.HeaderText = "DAYS";
            this.colDuration.Name = "colDuration";
            this.colDuration.ReadOnly = true;

            dateStyle.Format = "MMM dd, yyyy";
            this.colDate.DataPropertyName = "RequestDate";
            this.colDate.DefaultCellStyle = dateStyle;
            this.colDate.FillWeight = 21F;
            this.colDate.HeaderText = "SUBMITTED";
            this.colDate.Name = "colDate";
            this.colDate.ReadOnly = true;

            // 
            // AdminDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1180, 760);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlSidebar);
            this.Name = "AdminDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Administrator Dashboard & HR TCP Server";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.AdminDashboard_FormClosed);

            this.pnlSidebar.ResumeLayout(false);
            this.pnlContent.ResumeLayout(false);
            this.pnlTableBorder.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdminRequests)).EndInit();
            this.pnlBottomDeck.ResumeLayout(false);
            this.pnlServerBorder.ResumeLayout(false);
            this.pnlServerCard.PerformLayout();
            this.pnlServerCard.ResumeLayout(false);
            this.pnlAuditBorder.ResumeLayout(false);
            this.pnlAuditCard.PerformLayout();
            this.pnlAuditCard.ResumeLayout(false);
            this.pnlFilterBorder.ResumeLayout(false);
            this.pnlFilterCard.PerformLayout();
            this.pnlFilterCard.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion
    }
}