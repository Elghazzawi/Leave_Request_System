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
        private System.Windows.Forms.Panel pnlSpacer;
        private System.Windows.Forms.Panel pnlTableBorder;
        private System.Windows.Forms.DataGridView dgvAdminRequests;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRequestId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmployee;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLeaveType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDuration;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDate;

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
            this.pnlSpacer = new System.Windows.Forms.Panel();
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
            this.pnlSidebar.Size = new System.Drawing.Size(220, 640);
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
            this.lblLogo.Size = new System.Drawing.Size(220, 100);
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
            this.btnAccept.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.btnAccept.ForeColor = System.Drawing.Color.White;
            this.btnAccept.Location = new System.Drawing.Point(0, 100);
            this.btnAccept.Name = "btnAccept";
            this.btnAccept.Size = new System.Drawing.Size(220, 52);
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
            this.btnReject.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.btnReject.ForeColor = System.Drawing.Color.White;
            this.btnReject.Location = new System.Drawing.Point(0, 152);
            this.btnReject.Name = "btnReject";
            this.btnReject.Size = new System.Drawing.Size(220, 52);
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
            this.btnDelete.Location = new System.Drawing.Point(0, 204);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(220, 48);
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
            this.btnLogout.Location = new System.Drawing.Point(0, 590);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(220, 50);
            this.btnLogout.TabIndex = 4;
            this.btnLogout.Text = "Sign Out";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);

            // 
            // pnlContent
            // 
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.pnlContent.Controls.Add(this.pnlTableBorder);
            this.pnlContent.Controls.Add(this.pnlSpacer);
            this.pnlContent.Controls.Add(this.pnlFilterBorder);
            this.pnlContent.Controls.Add(this.lblHeader);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(220, 0);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Padding = new System.Windows.Forms.Padding(30);
            this.pnlContent.Size = new System.Drawing.Size(780, 640);
            this.pnlContent.TabIndex = 1;

            // 
            // lblHeader
            // 
            this.lblHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblHeader.Location = new System.Drawing.Point(30, 30);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(720, 44);
            this.lblHeader.TabIndex = 0;
            this.lblHeader.Text = "Employee Leave Requests & History";
            this.lblHeader.UseMnemonic = false;

            // 
            // pnlFilterBorder
            // 
            this.pnlFilterBorder.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.pnlFilterBorder.Controls.Add(this.pnlFilterCard);
            this.pnlFilterBorder.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilterBorder.Location = new System.Drawing.Point(30, 74);
            this.pnlFilterBorder.Name = "pnlFilterBorder";
            this.pnlFilterBorder.Padding = new System.Windows.Forms.Padding(1);
            this.pnlFilterBorder.Size = new System.Drawing.Size(720, 152);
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
            this.pnlFilterCard.Size = new System.Drawing.Size(718, 150);
            this.pnlFilterCard.TabIndex = 0;

            // 
            // pnlChartCanvas (GDI+ Donut Chart & Legend)
            // 
            this.pnlChartCanvas.BackColor = System.Drawing.Color.White;
            this.pnlChartCanvas.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlChartCanvas.Location = new System.Drawing.Point(463, 0);
            this.pnlChartCanvas.Name = "pnlChartCanvas";
            this.pnlChartCanvas.Size = new System.Drawing.Size(255, 150);
            this.pnlChartCanvas.TabIndex = 8;
            this.pnlChartCanvas.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlChartCanvas_Paint);

            // 
            // lblFilter
            // 
            this.lblFilter.AutoSize = true;
            this.lblFilter.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblFilter.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblFilter.Location = new System.Drawing.Point(14, 16);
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
            this.cmbEmployees.Location = new System.Drawing.Point(92, 13);
            this.cmbEmployees.Name = "cmbEmployees";
            this.cmbEmployees.Size = new System.Drawing.Size(150, 29);
            this.cmbEmployees.TabIndex = 1;
            this.cmbEmployees.SelectedIndexChanged += new System.EventHandler(this.FilterOrSearch_Changed);

            // 
            // lblStatusFilter
            // 
            this.lblStatusFilter.AutoSize = true;
            this.lblStatusFilter.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblStatusFilter.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblStatusFilter.Location = new System.Drawing.Point(250, 16);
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
            this.cmbStatusFilter.Location = new System.Drawing.Point(308, 13);
            this.cmbStatusFilter.Name = "cmbStatusFilter";
            this.cmbStatusFilter.Size = new System.Drawing.Size(140, 29);
            this.cmbStatusFilter.TabIndex = 3;
            this.cmbStatusFilter.SelectedIndexChanged += new System.EventHandler(this.FilterOrSearch_Changed);

            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSearch.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblSearch.Location = new System.Drawing.Point(14, 54);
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
            this.txtSearch.Location = new System.Drawing.Point(92, 50);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.PlaceholderText = "Search employee, type, or status...";
            this.txtSearch.Size = new System.Drawing.Size(270, 29);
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
            this.btnResetFilters.Location = new System.Drawing.Point(370, 50);
            this.btnResetFilters.Name = "btnResetFilters";
            this.btnResetFilters.Size = new System.Drawing.Size(78, 29);
            this.btnResetFilters.TabIndex = 6;
            this.btnResetFilters.Text = "Reset";
            this.btnResetFilters.UseVisualStyleBackColor = false;
            this.btnResetFilters.Click += new System.EventHandler(this.btnResetFilters_Click);

            // 
            // lblLastRequestInfo
            // 
            this.lblLastRequestInfo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.lblLastRequestInfo.ForeColor = System.Drawing.Color.FromArgb(79, 70, 229);
            this.lblLastRequestInfo.Location = new System.Drawing.Point(14, 90);
            this.lblLastRequestInfo.Name = "lblLastRequestInfo";
            this.lblLastRequestInfo.Size = new System.Drawing.Size(436, 48);
            this.lblLastRequestInfo.TabIndex = 7;
            this.lblLastRequestInfo.Text = "Select an employee above to view remaining leave balance & last leave.";

            // 
            // pnlSpacer
            // 
            this.pnlSpacer.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.pnlSpacer.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSpacer.Location = new System.Drawing.Point(30, 226);
            this.pnlSpacer.Name = "pnlSpacer";
            this.pnlSpacer.Size = new System.Drawing.Size(720, 16);
            this.pnlSpacer.TabIndex = 2;

            // 
            // pnlTableBorder
            // 
            this.pnlTableBorder.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.pnlTableBorder.Controls.Add(this.dgvAdminRequests);
            this.pnlTableBorder.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTableBorder.Location = new System.Drawing.Point(30, 242);
            this.pnlTableBorder.Name = "pnlTableBorder";
            this.pnlTableBorder.Padding = new System.Windows.Forms.Padding(1);
            this.pnlTableBorder.Size = new System.Drawing.Size(720, 368);
            this.pnlTableBorder.TabIndex = 3;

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
            this.dgvAdminRequests.ColumnHeadersHeight = 42;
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
            rowStyle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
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
            this.dgvAdminRequests.RowTemplate.Height = 46;
            this.dgvAdminRequests.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAdminRequests.Size = new System.Drawing.Size(718, 366);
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
            this.ClientSize = new System.Drawing.Size(1000, 640);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlSidebar);
            this.Name = "AdminDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Administrator Dashboard";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.AdminDashboard_FormClosed);
            this.pnlSidebar.ResumeLayout(false);
            this.pnlContent.ResumeLayout(false);
            this.pnlTableBorder.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdminRequests)).EndInit();
            this.pnlFilterBorder.ResumeLayout(false);
            this.pnlFilterCard.PerformLayout();
            this.pnlFilterCard.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion
    }
}