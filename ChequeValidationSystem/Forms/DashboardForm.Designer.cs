namespace ChequeValidationSystem
{
    partial class DashboardForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            imageList1 = new ImageList(components);
            lblGreeting = new Label();
            lblSubTitle = new Label();
            panel1 = new Panel();
            pnlCashIssued = new Guna.UI2.WinForms.Guna2Panel();
            lblCashIssued = new Label();
            label5 = new Label();
            pnlReturned = new Guna.UI2.WinForms.Guna2Panel();
            lblReturned = new Label();
            label7 = new Label();
            pnlAccounts = new Guna.UI2.WinForms.Guna2Panel();
            lblTotalAccounts = new Label();
            label3 = new Label();
            pnlCustomers = new Guna.UI2.WinForms.Guna2Panel();
            lblTotalCustomers = new Label();
            label1 = new Label();
            label2 = new Label();
            dgvRecentActivity = new DataGridView();
            colDate = new DataGridViewTextBoxColumn();
            colChequeNo = new DataGridViewTextBoxColumn();
            colAccountNo = new DataGridViewTextBoxColumn();
            colAmount = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            panel1.SuspendLayout();
            pnlCashIssued.SuspendLayout();
            pnlReturned.SuspendLayout();
            pnlAccounts.SuspendLayout();
            pnlCustomers.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecentActivity).BeginInit();
            SuspendLayout();
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageSize = new Size(16, 16);
            imageList1.TransparentColor = Color.Transparent;
            // 
            // lblGreeting
            // 
            lblGreeting.AutoSize = true;
            lblGreeting.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblGreeting.ForeColor = Color.White;
            lblGreeting.Location = new Point(30, 20);
            lblGreeting.Name = "lblGreeting";
            lblGreeting.Size = new Size(414, 50);
            lblGreeting.TabIndex = 0;
            lblGreeting.Text = "Good Morning, Admin";
            lblGreeting.Click += label1_Click_1;
            // 
            // lblSubTitle
            // 
            lblSubTitle.AutoSize = true;
            lblSubTitle.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSubTitle.ForeColor = Color.White;
            lblSubTitle.Location = new Point(41, 70);
            lblSubTitle.Name = "lblSubTitle";
            lblSubTitle.Size = new Size(382, 25);
            lblSubTitle.TabIndex = 1;
            lblSubTitle.Text = "Cheque Validation Management Dashboard";
            lblSubTitle.Click += lblSubTitle_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Transparent;
            panel1.Controls.Add(pnlCashIssued);
            panel1.Controls.Add(pnlReturned);
            panel1.Controls.Add(pnlAccounts);
            panel1.Controls.Add(pnlCustomers);
            panel1.Location = new Point(20, 110);
            panel1.Name = "panel1";
            panel1.Size = new Size(1350, 150);
            panel1.TabIndex = 2;
            // 
            // pnlCashIssued
            // 
            pnlCashIssued.BackColor = Color.Transparent;
            pnlCashIssued.BackgroundImageLayout = ImageLayout.Zoom;
            pnlCashIssued.BorderRadius = 20;
            pnlCashIssued.BorderThickness = 1;
            pnlCashIssued.Controls.Add(lblCashIssued);
            pnlCashIssued.Controls.Add(label5);
            pnlCashIssued.CustomizableEdges = customizableEdges1;
            pnlCashIssued.FillColor = Color.White;
            pnlCashIssued.Location = new Point(690, 10);
            pnlCashIssued.Name = "pnlCashIssued";
            pnlCashIssued.ShadowDecoration.BorderRadius = 20;
            pnlCashIssued.ShadowDecoration.Color = Color.FromArgb(6, 20, 46);
            pnlCashIssued.ShadowDecoration.CustomizableEdges = customizableEdges2;
            pnlCashIssued.ShadowDecoration.Enabled = true;
            pnlCashIssued.Size = new Size(300, 120);
            pnlCashIssued.TabIndex = 2;
            // 
            // lblCashIssued
            // 
            lblCashIssued.AutoSize = true;
            lblCashIssued.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCashIssued.ForeColor = Color.RoyalBlue;
            lblCashIssued.Location = new Point(68, 45);
            lblCashIssued.Name = "lblCashIssued";
            lblCashIssued.Size = new Size(46, 54);
            lblCashIssued.TabIndex = 1;
            lblCashIssued.Text = "0";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(83, 12);
            label5.Name = "label5";
            label5.Size = new Size(101, 23);
            label5.TabIndex = 0;
            label5.Text = "Cash Issued";
            // 
            // pnlReturned
            // 
            pnlReturned.BackColor = Color.Transparent;
            pnlReturned.BackgroundImageLayout = ImageLayout.Zoom;
            pnlReturned.BorderRadius = 20;
            pnlReturned.BorderThickness = 1;
            pnlReturned.Controls.Add(lblReturned);
            pnlReturned.Controls.Add(label7);
            pnlReturned.CustomizableEdges = customizableEdges3;
            pnlReturned.FillColor = Color.White;
            pnlReturned.Location = new Point(1033, 10);
            pnlReturned.Name = "pnlReturned";
            pnlReturned.ShadowDecoration.BorderRadius = 20;
            pnlReturned.ShadowDecoration.Color = Color.FromArgb(6, 20, 46);
            pnlReturned.ShadowDecoration.CustomizableEdges = customizableEdges4;
            pnlReturned.ShadowDecoration.Depth = 20;
            pnlReturned.ShadowDecoration.Enabled = true;
            pnlReturned.Size = new Size(300, 120);
            pnlReturned.TabIndex = 2;
            // 
            // lblReturned
            // 
            lblReturned.AutoSize = true;
            lblReturned.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblReturned.ForeColor = Color.RoyalBlue;
            lblReturned.Location = new Point(119, 45);
            lblReturned.Name = "lblReturned";
            lblReturned.Size = new Size(46, 54);
            lblReturned.TabIndex = 1;
            lblReturned.Text = "0";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(83, 12);
            label7.Name = "label7";
            label7.Size = new Size(156, 23);
            label7.TabIndex = 0;
            label7.Text = "Returned Cheques";
            // 
            // pnlAccounts
            // 
            pnlAccounts.BackColor = Color.Transparent;
            pnlAccounts.BackgroundImageLayout = ImageLayout.Zoom;
            pnlAccounts.BorderRadius = 20;
            pnlAccounts.BorderThickness = 1;
            pnlAccounts.Controls.Add(lblTotalAccounts);
            pnlAccounts.Controls.Add(label3);
            pnlAccounts.CustomizableEdges = customizableEdges5;
            pnlAccounts.FillColor = Color.White;
            pnlAccounts.Location = new Point(349, 10);
            pnlAccounts.Name = "pnlAccounts";
            pnlAccounts.ShadowDecoration.BorderRadius = 20;
            pnlAccounts.ShadowDecoration.Color = Color.FromArgb(6, 20, 46);
            pnlAccounts.ShadowDecoration.CustomizableEdges = customizableEdges6;
            pnlAccounts.ShadowDecoration.Enabled = true;
            pnlAccounts.Size = new Size(300, 120);
            pnlAccounts.TabIndex = 2;
            // 
            // lblTotalAccounts
            // 
            lblTotalAccounts.AutoSize = true;
            lblTotalAccounts.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalAccounts.ForeColor = Color.RoyalBlue;
            lblTotalAccounts.Location = new Point(119, 45);
            lblTotalAccounts.Name = "lblTotalAccounts";
            lblTotalAccounts.Size = new Size(46, 54);
            lblTotalAccounts.TabIndex = 1;
            lblTotalAccounts.Text = "0";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(83, 12);
            label3.Name = "label3";
            label3.Size = new Size(126, 23);
            label3.TabIndex = 0;
            label3.Text = "Total Accounts";
            // 
            // pnlCustomers
            // 
            pnlCustomers.BackColor = Color.Transparent;
            pnlCustomers.BackgroundImageLayout = ImageLayout.Zoom;
            pnlCustomers.BorderRadius = 20;
            pnlCustomers.BorderThickness = 1;
            pnlCustomers.Controls.Add(lblTotalCustomers);
            pnlCustomers.Controls.Add(label1);
            pnlCustomers.CustomizableEdges = customizableEdges7;
            pnlCustomers.FillColor = Color.White;
            pnlCustomers.Location = new Point(10, 10);
            pnlCustomers.Name = "pnlCustomers";
            pnlCustomers.ShadowDecoration.BorderRadius = 20;
            pnlCustomers.ShadowDecoration.CustomizableEdges = customizableEdges8;
            pnlCustomers.ShadowDecoration.Enabled = true;
            pnlCustomers.Size = new Size(300, 120);
            pnlCustomers.TabIndex = 0;
            // 
            // lblTotalCustomers
            // 
            lblTotalCustomers.AutoSize = true;
            lblTotalCustomers.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalCustomers.ForeColor = Color.RoyalBlue;
            lblTotalCustomers.Location = new Point(119, 45);
            lblTotalCustomers.Name = "lblTotalCustomers";
            lblTotalCustomers.Size = new Size(46, 54);
            lblTotalCustomers.TabIndex = 1;
            lblTotalCustomers.Text = "0";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(83, 12);
            label1.Name = "label1";
            label1.Size = new Size(138, 23);
            label1.TabIndex = 0;
            label1.Text = "Total Customers";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(30, 290);
            label2.Name = "label2";
            label2.Size = new Size(214, 38);
            label2.TabIndex = 3;
            label2.Text = "Recent Activity";
            // 
            // dgvRecentActivity
            // 
            dgvRecentActivity.AllowUserToAddRows = false;
            dgvRecentActivity.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRecentActivity.BackgroundColor = Color.WhiteSmoke;
            dgvRecentActivity.BorderStyle = BorderStyle.Fixed3D;
            dgvRecentActivity.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRecentActivity.Columns.AddRange(new DataGridViewColumn[] { colDate, colChequeNo, colAccountNo, colAmount, colStatus });
            dgvRecentActivity.Location = new Point(30, 330);
            dgvRecentActivity.Name = "dgvRecentActivity";
            dgvRecentActivity.ReadOnly = true;
            dgvRecentActivity.RowHeadersWidth = 51;
            dgvRecentActivity.Size = new Size(1320, 350);
            dgvRecentActivity.TabIndex = 4;
            // 
            // colDate
            // 
            colDate.HeaderText = "Date";
            colDate.MinimumWidth = 6;
            colDate.Name = "colDate";
            colDate.ReadOnly = true;
            // 
            // colChequeNo
            // 
            colChequeNo.HeaderText = "Cheque No";
            colChequeNo.MinimumWidth = 6;
            colChequeNo.Name = "colChequeNo";
            colChequeNo.ReadOnly = true;
            // 
            // colAccountNo
            // 
            colAccountNo.HeaderText = "Account No";
            colAccountNo.MinimumWidth = 6;
            colAccountNo.Name = "colAccountNo";
            colAccountNo.ReadOnly = true;
            // 
            // colAmount
            // 
            colAmount.HeaderText = "Amount";
            colAmount.MinimumWidth = 6;
            colAmount.Name = "colAmount";
            colAmount.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.HeaderText = "Status";
            colStatus.MinimumWidth = 6;
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // DashboardForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            AutoSize = true;
            BackColor = Color.FromArgb(6, 20, 46);
            ClientSize = new Size(1400, 900);
            Controls.Add(dgvRecentActivity);
            Controls.Add(label2);
            Controls.Add(panel1);
            Controls.Add(lblSubTitle);
            Controls.Add(lblGreeting);
            ForeColor = Color.FromArgb(6, 20, 46);
            FormBorderStyle = FormBorderStyle.None;
            Name = "DashboardForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Dashboard";
            WindowState = FormWindowState.Maximized;
            Load += DashboardForm_Load;
            panel1.ResumeLayout(false);
            pnlCashIssued.ResumeLayout(false);
            pnlCashIssued.PerformLayout();
            pnlReturned.ResumeLayout(false);
            pnlReturned.PerformLayout();
            pnlAccounts.ResumeLayout(false);
            pnlAccounts.PerformLayout();
            pnlCustomers.ResumeLayout(false);
            pnlCustomers.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecentActivity).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private ImageList imageList1;
        private Label lblGreeting;
        private Label lblSubTitle;
        private Panel panel1;
        private Guna.UI2.WinForms.Guna2Panel pnlCustomers;
        private Label lblTotalCustomers;
        private Label label1;
        private Guna.UI2.WinForms.Guna2Panel pnlAccounts;
        private Label lblTotalAccounts;
        private Label label3;
        private Guna.UI2.WinForms.Guna2Panel pnlCashIssued;
        private Label lblCashIssued;
        private Label label5;
        private Guna.UI2.WinForms.Guna2Panel pnlReturned;
        private Label lblReturned;
        private Label label7;
        private Label label2;
        private DataGridView dgvRecentActivity;
        private DataGridViewTextBoxColumn colDate;
        private DataGridViewTextBoxColumn colChequeNo;
        private DataGridViewTextBoxColumn colAccountNo;
        private DataGridViewTextBoxColumn colAmount;
        private DataGridViewTextBoxColumn colStatus;
    }
}