namespace LeaveRequestSystem
{
    partial class MainDashboard
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Button btnNewRequest;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Panel pnlSummaryBorder;
        private System.Windows.Forms.Panel pnlSummaryCard;
        private System.Windows.Forms.Label lblSummaryInfo;
        private System.Windows.Forms.Panel pnlSpacer1;
        private System.Windows.Forms.Panel pnlEditBorder;
        private System.Windows.Forms.Panel pnlEditCard;
        private System.Windows.Forms.Label lblEditTitle;
        private System.Windows.Forms.Label lblEditRequestId;
        private System.Windows.Forms.ComboBox cmbEditLeaveType;
        private System.Windows.Forms.TextBox txtEditDuration;
        private System.Windows.Forms.Label lblDaysSuffix;
        private System.Windows.Forms.Button btnUpdateRequest;
        private System.Windows.Forms.Button btnDeleteRequest;
        private System.Windows.Forms.Label lblEditHint;
        private System.Windows.Forms.Panel pnlSpacer2;
        private System.Windows.Forms.Panel pnlTableBorder;
        private System.Windows.Forms.DataGridView dgvRequests;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRequestId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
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
            this.btnNewRequest = new System.Windows.Forms.Button();
            this.lblLogo = new System.Windows.Forms.Label();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.pnlTableBorder = new System.Windows.Forms.Panel();
            this.dgvRequests = new System.Windows.Forms.DataGridView();
            this.colRequestId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLeaveType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDuration = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlSpacer2 = new System.Windows.Forms.Panel();
            this.pnlEditBorder = new System.Windows.Forms.Panel();
            this.pnlEditCard = new System.Windows.Forms.Panel();
            this.lblEditHint = new System.Windows.Forms.Label();
            this.btnDeleteRequest = new System.Windows.Forms.Button();
            this.btnUpdateRequest = new System.Windows.Forms.Button();
            this.lblDaysSuffix = new System.Windows.Forms.Label();
            this.txtEditDuration = new System.Windows.Forms.TextBox();
            this.cmbEditLeaveType = new System.Windows.Forms.ComboBox();
            this.lblEditRequestId = new System.Windows.Forms.Label();
            this.lblEditTitle = new System.Windows.Forms.Label();
            this.pnlSpacer1 = new System.Windows.Forms.Panel();
            this.pnlSummaryBorder = new System.Windows.Forms.Panel();
            this.pnlSummaryCard = new System.Windows.Forms.Panel();
            this.lblSummaryInfo = new System.Windows.Forms.Label();
            this.lblHeader = new System.Windows.Forms.Label();

            this.pnlSidebar.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.pnlTableBorder.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRequests)).BeginInit();
            this.pnlEditBorder.SuspendLayout();
            this.pnlEditCard.SuspendLayout();
            this.pnlSummaryBorder.SuspendLayout();
            this.pnlSummaryCard.SuspendLayout();
            this.SuspendLayout();

            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.pnlSidebar.Controls.Add(this.btnLogout);
            this.pnlSidebar.Controls.Add(this.btnNewRequest);
            this.pnlSidebar.Controls.Add(this.lblLogo);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(220, 640);
            this.pnlSidebar.TabIndex = 0;

            // 
            // lblLogo
            // 
            this.lblLogo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblLogo.ForeColor = System.Drawing.Color.White;
            this.lblLogo.Location = new System.Drawing.Point(0, 0);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(220, 100);
            this.lblLogo.TabIndex = 1;
            this.lblLogo.Text = "LEAVE\nSYSTEM";
            this.lblLogo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // 
            // btnNewRequest
            // 
            this.btnNewRequest.BackColor = System.Drawing.Color.FromArgb(79, 70, 229);
            this.btnNewRequest.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNewRequest.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNewRequest.FlatAppearance.BorderSize = 0;
            this.btnNewRequest.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNewRequest.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.btnNewRequest.ForeColor = System.Drawing.Color.White;
            this.btnNewRequest.Location = new System.Drawing.Point(0, 100);
            this.btnNewRequest.Name = "btnNewRequest";
            this.btnNewRequest.Size = new System.Drawing.Size(220, 55);
            this.btnNewRequest.TabIndex = 0;
            this.btnNewRequest.Text = "+ Create Request";
            this.btnNewRequest.UseVisualStyleBackColor = false;
            this.btnNewRequest.Click += new System.EventHandler(this.btnNewRequest_Click);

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
            this.btnLogout.TabIndex = 2;
            this.btnLogout.Text = "Sign Out";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);

            // 
            // pnlContent
            // 
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.pnlContent.Controls.Add(this.pnlTableBorder);
            this.pnlContent.Controls.Add(this.pnlSpacer2);
            this.pnlContent.Controls.Add(this.pnlEditBorder);
            this.pnlContent.Controls.Add(this.pnlSpacer1);
            this.pnlContent.Controls.Add(this.pnlSummaryBorder);
            this.pnlContent.Controls.Add(this.lblHeader);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(220, 0);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Padding = new System.Windows.Forms.Padding(30);
            this.pnlContent.Size = new System.Drawing.Size(760, 640);
            this.pnlContent.TabIndex = 1;

            // 
            // lblHeader
            // 
            this.lblHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblHeader.Location = new System.Drawing.Point(30, 30);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(700, 44);
            this.lblHeader.TabIndex = 0;
            this.lblHeader.Text = "My Leave Requests";
            this.lblHeader.UseMnemonic = false;

            // 
            // pnlSummaryBorder
            // 
            this.pnlSummaryBorder.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.pnlSummaryBorder.Controls.Add(this.pnlSummaryCard);
            this.pnlSummaryBorder.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSummaryBorder.Location = new System.Drawing.Point(30, 74);
            this.pnlSummaryBorder.Name = "pnlSummaryBorder";
            this.pnlSummaryBorder.Padding = new System.Windows.Forms.Padding(1);
            this.pnlSummaryBorder.Size = new System.Drawing.Size(700, 50);
            this.pnlSummaryBorder.TabIndex = 1;

            // 
            // pnlSummaryCard
            // 
            this.pnlSummaryCard.BackColor = System.Drawing.Color.White;
            this.pnlSummaryCard.Controls.Add(this.lblSummaryInfo);
            this.pnlSummaryCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSummaryCard.Location = new System.Drawing.Point(1, 1);
            this.pnlSummaryCard.Name = "pnlSummaryCard";
            this.pnlSummaryCard.Size = new System.Drawing.Size(698, 48);
            this.pnlSummaryCard.TabIndex = 0;

            // 
            // lblSummaryInfo
            // 
            this.lblSummaryInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSummaryInfo.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSummaryInfo.ForeColor = System.Drawing.Color.FromArgb(79, 70, 229);
            this.lblSummaryInfo.Location = new System.Drawing.Point(0, 0);
            this.lblSummaryInfo.Name = "lblSummaryInfo";
            this.lblSummaryInfo.Padding = new System.Windows.Forms.Padding(16, 0, 16, 0);
            this.lblSummaryInfo.Size = new System.Drawing.Size(698, 48);
            this.lblSummaryInfo.TabIndex = 0;
            this.lblSummaryInfo.Text = "Total Requests: 0   |   Approved Days: 0   |   Under Review: 0   |   Remaining Balance: 30 Days";
            this.lblSummaryInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // pnlSpacer1
            // 
            this.pnlSpacer1.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.pnlSpacer1.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSpacer1.Location = new System.Drawing.Point(30, 124);
            this.pnlSpacer1.Name = "pnlSpacer1";
            this.pnlSpacer1.Size = new System.Drawing.Size(700, 14);
            this.pnlSpacer1.TabIndex = 2;

            // 
            // pnlEditBorder (Bound Record Selection & Editing Card)
            // 
            this.pnlEditBorder.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.pnlEditBorder.Controls.Add(this.pnlEditCard);
            this.pnlEditBorder.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlEditBorder.Location = new System.Drawing.Point(30, 138);
            this.pnlEditBorder.Name = "pnlEditBorder";
            this.pnlEditBorder.Padding = new System.Windows.Forms.Padding(1);
            this.pnlEditBorder.Size = new System.Drawing.Size(700, 62);
            this.pnlEditBorder.TabIndex = 3;

            // 
            // pnlEditCard
            // 
            this.pnlEditCard.BackColor = System.Drawing.Color.White;
            this.pnlEditCard.Controls.Add(this.lblEditHint);
            this.pnlEditCard.Controls.Add(this.btnDeleteRequest);
            this.pnlEditCard.Controls.Add(this.btnUpdateRequest);
            this.pnlEditCard.Controls.Add(this.lblDaysSuffix);
            this.pnlEditCard.Controls.Add(this.txtEditDuration);
            this.pnlEditCard.Controls.Add(this.cmbEditLeaveType);
            this.pnlEditCard.Controls.Add(this.lblEditRequestId);
            this.pnlEditCard.Controls.Add(this.lblEditTitle);
            this.pnlEditCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlEditCard.Location = new System.Drawing.Point(1, 1);
            this.pnlEditCard.Name = "pnlEditCard";
            this.pnlEditCard.Size = new System.Drawing.Size(698, 60);
            this.pnlEditCard.TabIndex = 0;

            // 
            // lblEditTitle
            // 
            this.lblEditTitle.AutoSize = true;
            this.lblEditTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblEditTitle.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblEditTitle.Location = new System.Drawing.Point(14, 19);
            this.lblEditTitle.Name = "lblEditTitle";
            this.lblEditTitle.Size = new System.Drawing.Size(72, 21);
            this.lblEditTitle.TabIndex = 0;
            this.lblEditTitle.Text = "Selected:";

            // 
            // lblEditRequestId
            // 
            this.lblEditRequestId.AutoSize = true;
            this.lblEditRequestId.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblEditRequestId.ForeColor = System.Drawing.Color.FromArgb(79, 70, 229);
            this.lblEditRequestId.Location = new System.Drawing.Point(86, 18);
            this.lblEditRequestId.Name = "lblEditRequestId";
            this.lblEditRequestId.Size = new System.Drawing.Size(34, 23);
            this.lblEditRequestId.TabIndex = 1;
            this.lblEditRequestId.Text = "#0";

            // 
            // cmbEditLeaveType
            // 
            this.cmbEditLeaveType.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.cmbEditLeaveType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEditLeaveType.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.cmbEditLeaveType.FormattingEnabled = true;
            this.cmbEditLeaveType.Location = new System.Drawing.Point(130, 14);
            this.cmbEditLeaveType.Name = "cmbEditLeaveType";
            this.cmbEditLeaveType.Size = new System.Drawing.Size(115, 31);
            this.cmbEditLeaveType.TabIndex = 2;

            // 
            // txtEditDuration
            // 
            this.txtEditDuration.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.txtEditDuration.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEditDuration.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.txtEditDuration.Location = new System.Drawing.Point(255, 14);
            this.txtEditDuration.Name = "txtEditDuration";
            this.txtEditDuration.Size = new System.Drawing.Size(52, 30);
            this.txtEditDuration.TabIndex = 3;
            this.txtEditDuration.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;

            // 
            // lblDaysSuffix
            // 
            this.lblDaysSuffix.AutoSize = true;
            this.lblDaysSuffix.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.lblDaysSuffix.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblDaysSuffix.Location = new System.Drawing.Point(311, 19);
            this.lblDaysSuffix.Name = "lblDaysSuffix";
            this.lblDaysSuffix.Size = new System.Drawing.Size(42, 21);
            this.lblDaysSuffix.TabIndex = 4;
            this.lblDaysSuffix.Text = "days";

            // 
            // btnUpdateRequest
            // 
            this.btnUpdateRequest.BackColor = System.Drawing.Color.FromArgb(79, 70, 229);
            this.btnUpdateRequest.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpdateRequest.FlatAppearance.BorderSize = 0;
            this.btnUpdateRequest.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdateRequest.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnUpdateRequest.ForeColor = System.Drawing.Color.White;
            this.btnUpdateRequest.Location = new System.Drawing.Point(362, 13);
            this.btnUpdateRequest.Name = "btnUpdateRequest";
            this.btnUpdateRequest.Size = new System.Drawing.Size(82, 34);
            this.btnUpdateRequest.TabIndex = 5;
            this.btnUpdateRequest.Text = "Update";
            this.btnUpdateRequest.UseVisualStyleBackColor = false;
            this.btnUpdateRequest.Click += new System.EventHandler(this.btnUpdateRequest_Click);

            // 
            // btnDeleteRequest
            // 
            this.btnDeleteRequest.BackColor = System.Drawing.Color.FromArgb(225, 29, 72);
            this.btnDeleteRequest.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeleteRequest.FlatAppearance.BorderSize = 0;
            this.btnDeleteRequest.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteRequest.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnDeleteRequest.ForeColor = System.Drawing.Color.White;
            this.btnDeleteRequest.Location = new System.Drawing.Point(452, 13);
            this.btnDeleteRequest.Name = "btnDeleteRequest";
            this.btnDeleteRequest.Size = new System.Drawing.Size(80, 34);
            this.btnDeleteRequest.TabIndex = 6;
            this.btnDeleteRequest.Text = "Delete";
            this.btnDeleteRequest.UseVisualStyleBackColor = false;
            this.btnDeleteRequest.Click += new System.EventHandler(this.btnDeleteRequest_Click);

            // 
            // lblEditHint
            // 
            this.lblEditHint.AutoSize = true;
            this.lblEditHint.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic);
            this.lblEditHint.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblEditHint.Location = new System.Drawing.Point(540, 20);
            this.lblEditHint.Name = "lblEditHint";
            this.lblEditHint.Size = new System.Drawing.Size(145, 19);
            this.lblEditHint.TabIndex = 7;
            this.lblEditHint.Text = "Editable (Under Review)";

            // 
            // pnlSpacer2
            // 
            this.pnlSpacer2.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.pnlSpacer2.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSpacer2.Location = new System.Drawing.Point(30, 200);
            this.pnlSpacer2.Name = "pnlSpacer2";
            this.pnlSpacer2.Size = new System.Drawing.Size(700, 14);
            this.pnlSpacer2.TabIndex = 4;

            // 
            // pnlTableBorder
            // 
            this.pnlTableBorder.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.pnlTableBorder.Controls.Add(this.dgvRequests);
            this.pnlTableBorder.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTableBorder.Location = new System.Drawing.Point(30, 214);
            this.pnlTableBorder.Name = "pnlTableBorder";
            this.pnlTableBorder.Padding = new System.Windows.Forms.Padding(1);
            this.pnlTableBorder.Size = new System.Drawing.Size(700, 396);
            this.pnlTableBorder.TabIndex = 5;

            // 
            // dgvRequests
            // 
            this.dgvRequests.AllowUserToAddRows = false;
            this.dgvRequests.AllowUserToDeleteRows = false;
            this.dgvRequests.AllowUserToResizeColumns = false;
            this.dgvRequests.AllowUserToResizeRows = false;
            this.dgvRequests.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRequests.BackgroundColor = System.Drawing.Color.White;
            this.dgvRequests.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvRequests.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Single;
            this.dgvRequests.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;

            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            headerStyle.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            headerStyle.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            headerStyle.SelectionBackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            headerStyle.SelectionForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            headerStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvRequests.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvRequests.ColumnHeadersHeight = 42;
            this.dgvRequests.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            this.dgvRequests.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colRequestId,
                this.colStatus,
                this.colLeaveType,
                this.colDuration,
                this.colDate
            });

            rowStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            rowStyle.BackColor = System.Drawing.Color.White;
            rowStyle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            rowStyle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            rowStyle.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            rowStyle.SelectionBackColor = System.Drawing.Color.FromArgb(238, 242, 255);
            rowStyle.SelectionForeColor = System.Drawing.Color.FromArgb(30, 27, 75);
            rowStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvRequests.DefaultCellStyle = rowStyle;

            altRowStyle.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.dgvRequests.AlternatingRowsDefaultCellStyle = altRowStyle;

            this.dgvRequests.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRequests.EnableHeadersVisualStyles = false;
            this.dgvRequests.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.dgvRequests.Location = new System.Drawing.Point(1, 1);
            this.dgvRequests.MultiSelect = false;
            this.dgvRequests.Name = "dgvRequests";
            this.dgvRequests.ReadOnly = true;
            this.dgvRequests.RowHeadersVisible = false;
            this.dgvRequests.RowTemplate.Height = 46;
            this.dgvRequests.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRequests.Size = new System.Drawing.Size(698, 394);
            this.dgvRequests.TabIndex = 0;
            this.dgvRequests.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvRequests_CellFormatting);

            // 
            // Bound Columns
            // 
            this.colRequestId.DataPropertyName = "RequestID";
            this.colRequestId.FillWeight = 11F;
            this.colRequestId.HeaderText = "ID";
            this.colRequestId.Name = "colRequestId";
            this.colRequestId.ReadOnly = true;

            this.colStatus.DataPropertyName = "Status";
            this.colStatus.FillWeight = 23F;
            this.colStatus.HeaderText = "STATUS";
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;

            this.colLeaveType.DataPropertyName = "LeaveType";
            this.colLeaveType.FillWeight = 22F;
            this.colLeaveType.HeaderText = "LEAVE TYPE";
            this.colLeaveType.Name = "colLeaveType";
            this.colLeaveType.ReadOnly = true;

            this.colDuration.DataPropertyName = "DurationDays";
            this.colDuration.FillWeight = 18F;
            this.colDuration.HeaderText = "DURATION";
            this.colDuration.Name = "colDuration";
            this.colDuration.ReadOnly = true;

            dateStyle.Format = "MMM dd, yyyy";
            this.colDate.DataPropertyName = "RequestDate";
            this.colDate.DefaultCellStyle = dateStyle;
            this.colDate.FillWeight = 26F;
            this.colDate.HeaderText = "SUBMITTED";
            this.colDate.Name = "colDate";
            this.colDate.ReadOnly = true;

            // 
            // MainDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(980, 640);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlSidebar);
            this.Name = "MainDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Employee Dashboard";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.MainDashboard_FormClosed);
            this.pnlSidebar.ResumeLayout(false);
            this.pnlContent.ResumeLayout(false);
            this.pnlTableBorder.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRequests)).EndInit();
            this.pnlEditBorder.ResumeLayout(false);
            this.pnlEditCard.PerformLayout();
            this.pnlEditCard.ResumeLayout(false);
            this.pnlSummaryBorder.ResumeLayout(false);
            this.pnlSummaryCard.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion
    }
}