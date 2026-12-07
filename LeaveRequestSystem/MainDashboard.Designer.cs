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
        private System.Windows.Forms.Panel pnlSpacer3;
        private System.Windows.Forms.Panel pnlClientBorder;
        private System.Windows.Forms.Panel pnlClientCard;
        private System.Windows.Forms.Label lblClientTitle;
        private System.Windows.Forms.Label lblClientStatus;
        private System.Windows.Forms.TextBox txtClientIp;
        private System.Windows.Forms.TextBox txtClientPort;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.Button btnDisconnect;
        private System.Windows.Forms.ListBox lstClientMessages;
        private System.Windows.Forms.TextBox txtClientMessage;
        private System.Windows.Forms.Button btnSendMessage;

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
            this.pnlSpacer3 = new System.Windows.Forms.Panel();
            this.pnlClientBorder = new System.Windows.Forms.Panel();
            this.pnlClientCard = new System.Windows.Forms.Panel();
            this.btnSendMessage = new System.Windows.Forms.Button();
            this.txtClientMessage = new System.Windows.Forms.TextBox();
            this.lstClientMessages = new System.Windows.Forms.ListBox();
            this.btnDisconnect = new System.Windows.Forms.Button();
            this.btnConnect = new System.Windows.Forms.Button();
            this.txtClientPort = new System.Windows.Forms.TextBox();
            this.txtClientIp = new System.Windows.Forms.TextBox();
            this.lblClientStatus = new System.Windows.Forms.Label();
            this.lblClientTitle = new System.Windows.Forms.Label();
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
            this.pnlClientBorder.SuspendLayout();
            this.pnlClientCard.SuspendLayout();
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
            this.pnlSidebar.Size = new System.Drawing.Size(210, 740);
            this.pnlSidebar.TabIndex = 0;

            // 
            // lblLogo
            // 
            this.lblLogo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblLogo.ForeColor = System.Drawing.Color.White;
            this.lblLogo.Location = new System.Drawing.Point(0, 0);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(210, 95);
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
            this.btnNewRequest.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnNewRequest.ForeColor = System.Drawing.Color.White;
            this.btnNewRequest.Location = new System.Drawing.Point(0, 95);
            this.btnNewRequest.Name = "btnNewRequest";
            this.btnNewRequest.Size = new System.Drawing.Size(210, 52);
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
            this.btnLogout.Location = new System.Drawing.Point(0, 692);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(210, 48);
            this.btnLogout.TabIndex = 2;
            this.btnLogout.Text = "Sign Out";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);

            // 
            // pnlContent
            // 
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.pnlContent.Controls.Add(this.pnlTableBorder);
            this.pnlContent.Controls.Add(this.pnlSpacer3);
            this.pnlContent.Controls.Add(this.pnlClientBorder);
            this.pnlContent.Controls.Add(this.pnlSpacer2);
            this.pnlContent.Controls.Add(this.pnlEditBorder);
            this.pnlContent.Controls.Add(this.pnlSpacer1);
            this.pnlContent.Controls.Add(this.pnlSummaryBorder);
            this.pnlContent.Controls.Add(this.lblHeader);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(210, 0);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Padding = new System.Windows.Forms.Padding(24);
            this.pnlContent.Size = new System.Drawing.Size(830, 740);
            this.pnlContent.TabIndex = 1;

            // 
            // lblHeader
            // 
            this.lblHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblHeader.Location = new System.Drawing.Point(24, 24);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(782, 40);
            this.lblHeader.TabIndex = 0;
            this.lblHeader.Text = "My Leave Requests";
            this.lblHeader.UseMnemonic = false;

            // 
            // pnlSummaryBorder
            // 
            this.pnlSummaryBorder.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.pnlSummaryBorder.Controls.Add(this.pnlSummaryCard);
            this.pnlSummaryBorder.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSummaryBorder.Location = new System.Drawing.Point(24, 64);
            this.pnlSummaryBorder.Name = "pnlSummaryBorder";
            this.pnlSummaryBorder.Padding = new System.Windows.Forms.Padding(1);
            this.pnlSummaryBorder.Size = new System.Drawing.Size(782, 46);
            this.pnlSummaryBorder.TabIndex = 1;

            // 
            // pnlSummaryCard
            // 
            this.pnlSummaryCard.BackColor = System.Drawing.Color.White;
            this.pnlSummaryCard.Controls.Add(this.lblSummaryInfo);
            this.pnlSummaryCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSummaryCard.Location = new System.Drawing.Point(1, 1);
            this.pnlSummaryCard.Name = "pnlSummaryCard";
            this.pnlSummaryCard.Size = new System.Drawing.Size(780, 44);
            this.pnlSummaryCard.TabIndex = 0;

            // 
            // lblSummaryInfo
            // 
            this.lblSummaryInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSummaryInfo.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSummaryInfo.ForeColor = System.Drawing.Color.FromArgb(79, 70, 229);
            this.lblSummaryInfo.Location = new System.Drawing.Point(0, 0);
            this.lblSummaryInfo.Name = "lblSummaryInfo";
            this.lblSummaryInfo.Padding = new System.Windows.Forms.Padding(14, 0, 14, 0);
            this.lblSummaryInfo.Size = new System.Drawing.Size(780, 44);
            this.lblSummaryInfo.TabIndex = 0;
            this.lblSummaryInfo.Text = "Total Requests: 0   |   Approved Days: 0   |   Under Review: 0   |   Remaining Balance: 30 Days";
            this.lblSummaryInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // pnlSpacer1
            // 
            this.pnlSpacer1.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.pnlSpacer1.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSpacer1.Location = new System.Drawing.Point(24, 110);
            this.pnlSpacer1.Name = "pnlSpacer1";
            this.pnlSpacer1.Size = new System.Drawing.Size(782, 12);
            this.pnlSpacer1.TabIndex = 2;

            // 
            // pnlEditBorder
            // 
            this.pnlEditBorder.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.pnlEditBorder.Controls.Add(this.pnlEditCard);
            this.pnlEditBorder.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlEditBorder.Location = new System.Drawing.Point(24, 122);
            this.pnlEditBorder.Name = "pnlEditBorder";
            this.pnlEditBorder.Padding = new System.Windows.Forms.Padding(1);
            this.pnlEditBorder.Size = new System.Drawing.Size(782, 56);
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
            this.pnlEditCard.Size = new System.Drawing.Size(780, 54);
            this.pnlEditCard.TabIndex = 0;

            // 
            // lblEditTitle
            // 
            this.lblEditTitle.AutoSize = true;
            this.lblEditTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblEditTitle.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblEditTitle.Location = new System.Drawing.Point(14, 16);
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
            this.lblEditRequestId.Location = new System.Drawing.Point(86, 15);
            this.lblEditRequestId.Name = "lblEditRequestId";
            this.lblEditRequestId.Size = new System.Drawing.Size(34, 23);
            this.lblEditRequestId.TabIndex = 1;
            this.lblEditRequestId.Text = "#0";

            // 
            // cmbEditLeaveType
            // 
            this.cmbEditLeaveType.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.cmbEditLeaveType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEditLeaveType.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.cmbEditLeaveType.FormattingEnabled = true;
            this.cmbEditLeaveType.Location = new System.Drawing.Point(130, 12);
            this.cmbEditLeaveType.Name = "cmbEditLeaveType";
            this.cmbEditLeaveType.Size = new System.Drawing.Size(120, 29);
            this.cmbEditLeaveType.TabIndex = 2;

            // 
            // txtEditDuration
            // 
            this.txtEditDuration.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.txtEditDuration.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEditDuration.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.txtEditDuration.Location = new System.Drawing.Point(260, 12);
            this.txtEditDuration.Name = "txtEditDuration";
            this.txtEditDuration.Size = new System.Drawing.Size(52, 29);
            this.txtEditDuration.TabIndex = 3;
            this.txtEditDuration.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;

            // 
            // lblDaysSuffix
            // 
            this.lblDaysSuffix.AutoSize = true;
            this.lblDaysSuffix.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.lblDaysSuffix.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblDaysSuffix.Location = new System.Drawing.Point(316, 16);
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
            this.btnUpdateRequest.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnUpdateRequest.ForeColor = System.Drawing.Color.White;
            this.btnUpdateRequest.Location = new System.Drawing.Point(370, 11);
            this.btnUpdateRequest.Name = "btnUpdateRequest";
            this.btnUpdateRequest.Size = new System.Drawing.Size(84, 32);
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
            this.btnDeleteRequest.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnDeleteRequest.ForeColor = System.Drawing.Color.White;
            this.btnDeleteRequest.Location = new System.Drawing.Point(462, 11);
            this.btnDeleteRequest.Name = "btnDeleteRequest";
            this.btnDeleteRequest.Size = new System.Drawing.Size(82, 32);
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
            this.lblEditHint.Location = new System.Drawing.Point(556, 17);
            this.lblEditHint.Name = "lblEditHint";
            this.lblEditHint.Size = new System.Drawing.Size(145, 19);
            this.lblEditHint.TabIndex = 7;
            this.lblEditHint.Text = "Editable (Under Review)";

            // 
            // pnlSpacer2
            // 
            this.pnlSpacer2.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.pnlSpacer2.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSpacer2.Location = new System.Drawing.Point(24, 178);
            this.pnlSpacer2.Name = "pnlSpacer2";
            this.pnlSpacer2.Size = new System.Drawing.Size(782, 12);
            this.pnlSpacer2.TabIndex = 4;

            // 
            // pnlClientBorder (Bottom TCP Client Partition)
            // 
            this.pnlClientBorder.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.pnlClientBorder.Controls.Add(this.pnlClientCard);
            this.pnlClientBorder.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlClientBorder.Location = new System.Drawing.Point(24, 526);
            this.pnlClientBorder.Name = "pnlClientBorder";
            this.pnlClientBorder.Padding = new System.Windows.Forms.Padding(1);
            this.pnlClientBorder.Size = new System.Drawing.Size(782, 190);
            this.pnlClientBorder.TabIndex = 6;

            // 
            // pnlClientCard
            // 
            this.pnlClientCard.BackColor = System.Drawing.Color.White;
            this.pnlClientCard.Controls.Add(this.btnSendMessage);
            this.pnlClientCard.Controls.Add(this.txtClientMessage);
            this.pnlClientCard.Controls.Add(this.lstClientMessages);
            this.pnlClientCard.Controls.Add(this.btnDisconnect);
            this.pnlClientCard.Controls.Add(this.btnConnect);
            this.pnlClientCard.Controls.Add(this.txtClientPort);
            this.pnlClientCard.Controls.Add(this.txtClientIp);
            this.pnlClientCard.Controls.Add(this.lblClientStatus);
            this.pnlClientCard.Controls.Add(this.lblClientTitle);
            this.pnlClientCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlClientCard.Location = new System.Drawing.Point(1, 1);
            this.pnlClientCard.Name = "pnlClientCard";
            this.pnlClientCard.Size = new System.Drawing.Size(780, 188);
            this.pnlClientCard.TabIndex = 0;

            // 
            // lblClientTitle
            // 
            this.lblClientTitle.AutoSize = true;
            this.lblClientTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblClientTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblClientTitle.Location = new System.Drawing.Point(14, 10);
            this.lblClientTitle.Name = "lblClientTitle";
            this.lblClientTitle.Size = new System.Drawing.Size(214, 23);
            this.lblClientTitle.TabIndex = 0;
            this.lblClientTitle.Text = "HR Live Notification TCP Client";

            // 
            // txtClientIp
            // 
            this.txtClientIp.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.txtClientIp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtClientIp.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.txtClientIp.Location = new System.Drawing.Point(242, 8);
            this.txtClientIp.Name = "txtClientIp";
            this.txtClientIp.Size = new System.Drawing.Size(110, 27);
            this.txtClientIp.TabIndex = 1;
            this.txtClientIp.Text = "127.0.0.1";

            // 
            // txtClientPort
            // 
            this.txtClientPort.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.txtClientPort.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtClientPort.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.txtClientPort.Location = new System.Drawing.Point(358, 8);
            this.txtClientPort.Name = "txtClientPort";
            this.txtClientPort.Size = new System.Drawing.Size(60, 27);
            this.txtClientPort.TabIndex = 2;
            this.txtClientPort.Text = "5000";

            // 
            // btnConnect
            // 
            this.btnConnect.BackColor = System.Drawing.Color.FromArgb(16, 185, 129);
            this.btnConnect.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConnect.FlatAppearance.BorderSize = 0;
            this.btnConnect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConnect.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnConnect.ForeColor = System.Drawing.Color.White;
            this.btnConnect.Location = new System.Drawing.Point(426, 8);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(80, 27);
            this.btnConnect.TabIndex = 3;
            this.btnConnect.Text = "Connect";
            this.btnConnect.UseVisualStyleBackColor = false;
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);

            // 
            // btnDisconnect
            // 
            this.btnDisconnect.BackColor = System.Drawing.Color.FromArgb(225, 29, 72);
            this.btnDisconnect.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDisconnect.Enabled = false;
            this.btnDisconnect.FlatAppearance.BorderSize = 0;
            this.btnDisconnect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDisconnect.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnDisconnect.ForeColor = System.Drawing.Color.White;
            this.btnDisconnect.Location = new System.Drawing.Point(512, 8);
            this.btnDisconnect.Name = "btnDisconnect";
            this.btnDisconnect.Size = new System.Drawing.Size(88, 27);
            this.btnDisconnect.TabIndex = 4;
            this.btnDisconnect.Text = "Disconnect";
            this.btnDisconnect.UseVisualStyleBackColor = false;
            this.btnDisconnect.Click += new System.EventHandler(this.btnDisconnect_Click);

            // 
            // lblClientStatus
            // 
            this.lblClientStatus.AutoSize = true;
            this.lblClientStatus.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblClientStatus.ForeColor = System.Drawing.Color.FromArgb(225, 29, 72);
            this.lblClientStatus.Location = new System.Drawing.Point(610, 11);
            this.lblClientStatus.Name = "lblClientStatus";
            this.lblClientStatus.Size = new System.Drawing.Size(96, 20);
            this.lblClientStatus.TabIndex = 5;
            this.lblClientStatus.Text = "Disconnected";

            // 
            // lstClientMessages
            // 
            this.lstClientMessages.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.lstClientMessages.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstClientMessages.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular);
            this.lstClientMessages.FormattingEnabled = true;
            this.lstClientMessages.ItemHeight = 19;
            this.lstClientMessages.Location = new System.Drawing.Point(14, 42);
            this.lstClientMessages.Name = "lstClientMessages";
            this.lstClientMessages.Size = new System.Drawing.Size(752, 102);
            this.lstClientMessages.TabIndex = 6;

            // 
            // txtClientMessage
            // 
            this.txtClientMessage.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.txtClientMessage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtClientMessage.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.txtClientMessage.Location = new System.Drawing.Point(14, 150);
            this.txtClientMessage.Name = "txtClientMessage";
            this.txtClientMessage.PlaceholderText = "Send an inquiry or status check message to HR Server...";
            this.txtClientMessage.Size = new System.Drawing.Size(646, 27);
            this.txtClientMessage.TabIndex = 7;

            // 
            // btnSendMessage
            // 
            this.btnSendMessage.BackColor = System.Drawing.Color.FromArgb(79, 70, 229);
            this.btnSendMessage.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSendMessage.Enabled = false;
            this.btnSendMessage.FlatAppearance.BorderSize = 0;
            this.btnSendMessage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSendMessage.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnSendMessage.ForeColor = System.Drawing.Color.White;
            this.btnSendMessage.Location = new System.Drawing.Point(668, 150);
            this.btnSendMessage.Name = "btnSendMessage";
            this.btnSendMessage.Size = new System.Drawing.Size(98, 27);
            this.btnSendMessage.TabIndex = 8;
            this.btnSendMessage.Text = "Send to HR";
            this.btnSendMessage.UseVisualStyleBackColor = false;
            this.btnSendMessage.Click += new System.EventHandler(this.btnSendMessage_Click);

            // 
            // pnlSpacer3
            // 
            this.pnlSpacer3.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.pnlSpacer3.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSpacer3.Location = new System.Drawing.Point(24, 514);
            this.pnlSpacer3.Name = "pnlSpacer3";
            this.pnlSpacer3.Size = new System.Drawing.Size(782, 12);
            this.pnlSpacer3.TabIndex = 5;

            // 
            // pnlTableBorder
            // 
            this.pnlTableBorder.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.pnlTableBorder.Controls.Add(this.dgvRequests);
            this.pnlTableBorder.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTableBorder.Location = new System.Drawing.Point(24, 190);
            this.pnlTableBorder.Name = "pnlTableBorder";
            this.pnlTableBorder.Padding = new System.Windows.Forms.Padding(1);
            this.pnlTableBorder.Size = new System.Drawing.Size(782, 324);
            this.pnlTableBorder.TabIndex = 7;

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
            this.dgvRequests.ColumnHeadersHeight = 38;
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
            rowStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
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
            this.dgvRequests.RowTemplate.Height = 40;
            this.dgvRequests.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRequests.Size = new System.Drawing.Size(780, 322);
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
            this.ClientSize = new System.Drawing.Size(1040, 740);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlSidebar);
            this.Name = "MainDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Employee Dashboard & HR TCP Client";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.MainDashboard_FormClosed);

            this.pnlSidebar.ResumeLayout(false);
            this.pnlContent.ResumeLayout(false);
            this.pnlTableBorder.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRequests)).EndInit();
            this.pnlClientBorder.ResumeLayout(false);
            this.pnlClientCard.PerformLayout();
            this.pnlClientCard.ResumeLayout(false);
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