using System.Windows.Forms;

namespace InternshipTrackerSystem.Forms
{
    partial class AdminDashboardForm
    {
        private System.ComponentModel.IContainer components = null;
        private TabControl tabControl1;
        private TabPage tabDashboard;
        private TabPage tabSystem;
        private Panel panel1;
        private Label lblWelcome;
        private Label lblAdminInfo;
        private Button btnLogout;
        private LinkLabel linkChangePassword;
        private Label lblDashboardTitle;
        private Panel panel2;
        private Label lblTotalUsers;
        private Label lblTotalStudents;
        private Label lblTotalCompanies;
        private Label lblTotalSupervisors;
        private Label lblActiveInternships;
        private Label lblPendingApplications;
        private DataGridView dgvActivities;
        private Label label1;
        private Button btnManageUsers;
        private Button btnManageStudents;
        private Button btnManageCompanies;
        private Button btnManageSupervisors;
        private Button btnGenerateReports;
        private Button btnSystemSettings;
        private DataGridView dgvSystemOverview;
        private Label label2;
        private Button btnBackup;
        private Button btnClearLogs;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminDashboardForm));
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabDashboard = new System.Windows.Forms.TabPage();
            this.btnSystemSettings = new System.Windows.Forms.Button();
            this.btnGenerateReports = new System.Windows.Forms.Button();
            this.btnManageSupervisors = new System.Windows.Forms.Button();
            this.btnManageCompanies = new System.Windows.Forms.Button();
            this.btnManageStudents = new System.Windows.Forms.Button();
            this.btnManageUsers = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvActivities = new System.Windows.Forms.DataGridView();
            this.lblPendingApplications = new System.Windows.Forms.Label();
            this.lblActiveInternships = new System.Windows.Forms.Label();
            this.lblTotalSupervisors = new System.Windows.Forms.Label();
            this.lblTotalCompanies = new System.Windows.Forms.Label();
            this.lblTotalStudents = new System.Windows.Forms.Label();
            this.lblTotalUsers = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblDashboardTitle = new System.Windows.Forms.Label();
            this.tabSystem = new System.Windows.Forms.TabPage();
            this.btnClearLogs = new System.Windows.Forms.Button();
            this.btnBackup = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.dgvSystemOverview = new System.Windows.Forms.DataGridView();
            this.panel1 = new System.Windows.Forms.Panel();
            this.linkChangePassword = new System.Windows.Forms.LinkLabel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.lblAdminInfo = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();

            this.tabDashboard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvActivities)).BeginInit();
            this.tabSystem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSystemOverview)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabDashboard);
            this.tabControl1.Controls.Add(this.tabSystem);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 80);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1200, 620);
            this.tabControl1.TabIndex = 0;
            this.tabControl1.SelectedIndexChanged += new System.EventHandler(this.tabControl1_SelectedIndexChanged);
            // 
            // tabDashboard
            // 
            this.tabDashboard.BackColor = System.Drawing.Color.White;
            this.tabDashboard.Controls.Add(this.btnSystemSettings);
            this.tabDashboard.Controls.Add(this.btnGenerateReports);
            this.tabDashboard.Controls.Add(this.btnManageSupervisors);
            this.tabDashboard.Controls.Add(this.btnManageCompanies);
            this.tabDashboard.Controls.Add(this.btnManageStudents);
            this.tabDashboard.Controls.Add(this.btnManageUsers);
            this.tabDashboard.Controls.Add(this.label1);
            this.tabDashboard.Controls.Add(this.dgvActivities);
            this.tabDashboard.Controls.Add(this.lblPendingApplications);
            this.tabDashboard.Controls.Add(this.lblActiveInternships);
            this.tabDashboard.Controls.Add(this.lblTotalSupervisors);
            this.tabDashboard.Controls.Add(this.lblTotalCompanies);
            this.tabDashboard.Controls.Add(this.lblTotalStudents);
            this.tabDashboard.Controls.Add(this.lblTotalUsers);
            this.tabDashboard.Controls.Add(this.panel2);
            this.tabDashboard.Controls.Add(this.lblDashboardTitle);
            this.tabDashboard.Location = new System.Drawing.Point(4, 24);
            this.tabDashboard.Name = "tabDashboard";
            this.tabDashboard.Padding = new System.Windows.Forms.Padding(3);
            this.tabDashboard.Size = new System.Drawing.Size(1192, 592);
            this.tabDashboard.TabIndex = 0;
            this.tabDashboard.Text = "Dashboard";
            // 
          
            // btnGenerateReports
            // 
            this.btnGenerateReports.BackColor = System.Drawing.Color.Teal;
            this.btnGenerateReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGenerateReports.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGenerateReports.ForeColor = System.Drawing.Color.White;
            this.btnGenerateReports.Location = new System.Drawing.Point(350, 520);
            this.btnGenerateReports.Name = "btnGenerateReports";
            this.btnGenerateReports.Size = new System.Drawing.Size(140, 35);
            this.btnGenerateReports.TabIndex = 14;
            this.btnGenerateReports.Text = "Generate Reports";
            this.btnGenerateReports.UseVisualStyleBackColor = false;
            this.btnGenerateReports.Click += new System.EventHandler(this.btnGenerateReports_Click);
            // 
        
         
           
            // btnManageUsers
            // 
            this.btnManageUsers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnManageUsers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnManageUsers.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnManageUsers.ForeColor = System.Drawing.Color.White;
            this.btnManageUsers.Location = new System.Drawing.Point(50, 520);
            this.btnManageUsers.Name = "btnManageUsers";
            this.btnManageUsers.Size = new System.Drawing.Size(140, 35);
            this.btnManageUsers.TabIndex = 10;
            this.btnManageUsers.Text = "Manage Users";
            this.btnManageUsers.UseVisualStyleBackColor = false;
            this.btnManageUsers.Click += new System.EventHandler(this.btnManageUsers_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(50, 250);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(128, 21);
            this.label1.TabIndex = 9;
            this.label1.Text = "Recent Activities";
            // 
            // dgvActivities
            // 
            this.dgvActivities.AllowUserToAddRows = false;
            this.dgvActivities.AllowUserToDeleteRows = false;
            this.dgvActivities.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvActivities.BackgroundColor = System.Drawing.Color.White;
            this.dgvActivities.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvActivities.Location = new System.Drawing.Point(50, 280);
            this.dgvActivities.Name = "dgvActivities";
            this.dgvActivities.ReadOnly = true;
            this.dgvActivities.Size = new System.Drawing.Size(1090, 220);
            this.dgvActivities.TabIndex = 8;
            // 
            // lblPendingApplications
            // 
            this.lblPendingApplications.AutoSize = true;
            this.lblPendingApplications.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPendingApplications.Location = new System.Drawing.Point(400, 200);
            this.lblPendingApplications.Name = "lblPendingApplications";
            this.lblPendingApplications.Size = new System.Drawing.Size(158, 21);
            this.lblPendingApplications.TabIndex = 7;
            this.lblPendingApplications.Text = "Pending Applications: 0";
            // 
            // lblActiveInternships
            // 
            this.lblActiveInternships.AutoSize = true;
            this.lblActiveInternships.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblActiveInternships.Location = new System.Drawing.Point(400, 150);
            this.lblActiveInternships.Name = "lblActiveInternships";
            this.lblActiveInternships.Size = new System.Drawing.Size(141, 21);
            this.lblActiveInternships.TabIndex = 6;
            this.lblActiveInternships.Text = "Active Internships: 0";
            // 
            // lblTotalSupervisors
            // 
            this.lblTotalSupervisors.AutoSize = true;
            this.lblTotalSupervisors.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalSupervisors.Location = new System.Drawing.Point(400, 100);
            this.lblTotalSupervisors.Name = "lblTotalSupervisors";
            this.lblTotalSupervisors.Size = new System.Drawing.Size(130, 21);
            this.lblTotalSupervisors.TabIndex = 5;
            this.lblTotalSupervisors.Text = "Total Supervisors: 0";
            // 
            // lblTotalCompanies
            // 
            this.lblTotalCompanies.AutoSize = true;
            this.lblTotalCompanies.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalCompanies.Location = new System.Drawing.Point(50, 200);
            this.lblTotalCompanies.Name = "lblTotalCompanies";
            this.lblTotalCompanies.Size = new System.Drawing.Size(128, 21);
            this.lblTotalCompanies.TabIndex = 4;
            this.lblTotalCompanies.Text = "Total Companies: 0";
            // 
            // lblTotalStudents
            // 
            this.lblTotalStudents.AutoSize = true;
            this.lblTotalStudents.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalStudents.Location = new System.Drawing.Point(50, 150);
            this.lblTotalStudents.Name = "lblTotalStudents";
            this.lblTotalStudents.Size = new System.Drawing.Size(117, 21);
            this.lblTotalStudents.TabIndex = 3;
            this.lblTotalStudents.Text = "Total Students: 0";
            // 
            // lblTotalUsers
            // 
            this.lblTotalUsers.AutoSize = true;
            this.lblTotalUsers.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalUsers.Location = new System.Drawing.Point(50, 100);
            this.lblTotalUsers.Name = "lblTotalUsers";
            this.lblTotalUsers.Size = new System.Drawing.Size(97, 21);
            this.lblTotalUsers.TabIndex = 2;
            this.lblTotalUsers.Text = "Total Users: 0";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(74)))), ((int)(((byte)(128)))));
            this.panel2.Location = new System.Drawing.Point(0, 60);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1192, 2);
            this.panel2.TabIndex = 1;
            // 
            // lblDashboardTitle
            // 
            this.lblDashboardTitle.AutoSize = true;
            this.lblDashboardTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDashboardTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(74)))), ((int)(((byte)(128)))));
            this.lblDashboardTitle.Location = new System.Drawing.Point(30, 20);
            this.lblDashboardTitle.Name = "lblDashboardTitle";
            this.lblDashboardTitle.Size = new System.Drawing.Size(215, 32);
            this.lblDashboardTitle.TabIndex = 0;
            this.lblDashboardTitle.Text = "Admin Dashboard";
            // 
            // tabSystem
            // 
            this.tabSystem.BackColor = System.Drawing.Color.White;
            this.tabSystem.Controls.Add(this.btnClearLogs);
            this.tabSystem.Controls.Add(this.btnBackup);
            this.tabSystem.Controls.Add(this.label2);
            this.tabSystem.Controls.Add(this.dgvSystemOverview);
            this.tabSystem.Location = new System.Drawing.Point(4, 24);
            this.tabSystem.Name = "tabSystem";
            this.tabSystem.Padding = new System.Windows.Forms.Padding(3);
            this.tabSystem.Size = new System.Drawing.Size(1192, 592);
            this.tabSystem.TabIndex = 1;
            this.tabSystem.Text = "System Overview";
            // 
            // btnClearLogs
            // 
            this.btnClearLogs.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnClearLogs.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearLogs.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClearLogs.ForeColor = System.Drawing.Color.White;
            this.btnClearLogs.Location = new System.Drawing.Point(150, 520);
            this.btnClearLogs.Name = "btnClearLogs";
            this.btnClearLogs.Size = new System.Drawing.Size(120, 35);
            this.btnClearLogs.TabIndex = 3;
            this.btnClearLogs.Text = "Clear Logs";
            this.btnClearLogs.UseVisualStyleBackColor = false;
            this.btnClearLogs.Click += new System.EventHandler(this.btnClearLogs_Click);
            // 
            // btnBackup
            // 
            this.btnBackup.BackColor = System.Drawing.Color.Green;
            this.btnBackup.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBackup.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBackup.ForeColor = System.Drawing.Color.White;
            this.btnBackup.Location = new System.Drawing.Point(20, 520);
            this.btnBackup.Name = "btnBackup";
            this.btnBackup.Size = new System.Drawing.Size(120, 35);
            this.btnBackup.TabIndex = 2;
            this.btnBackup.Text = "System Backup";
            this.btnBackup.UseVisualStyleBackColor = false;
            this.btnBackup.Click += new System.EventHandler(this.btnBackup_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(20, 20);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(132, 21);
            this.label2.TabIndex = 1;
            this.label2.Text = "System Overview";
            // 
            // dgvSystemOverview
            // 
            this.dgvSystemOverview.AllowUserToAddRows = false;
            this.dgvSystemOverview.AllowUserToDeleteRows = false;
            this.dgvSystemOverview.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSystemOverview.BackgroundColor = System.Drawing.Color.White;
            this.dgvSystemOverview.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSystemOverview.Location = new System.Drawing.Point(20, 50);
            this.dgvSystemOverview.Name = "dgvSystemOverview";
            this.dgvSystemOverview.ReadOnly = true;
            this.dgvSystemOverview.Size = new System.Drawing.Size(1150, 450);
            this.dgvSystemOverview.TabIndex = 0;
            this.dgvSystemOverview.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvSystemOverview_CellFormatting);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(74)))), ((int)(((byte)(128)))));
            this.panel1.Controls.Add(this.linkChangePassword);
            this.panel1.Controls.Add(this.btnLogout);
            this.panel1.Controls.Add(this.lblAdminInfo);
            this.panel1.Controls.Add(this.lblWelcome);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1200, 80);
            this.panel1.TabIndex = 1;
            // 
            // linkChangePassword
            // 
            this.linkChangePassword.ActiveLinkColor = System.Drawing.Color.White;
            this.linkChangePassword.AutoSize = true;
            this.linkChangePassword.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linkChangePassword.LinkColor = System.Drawing.Color.White;
            this.linkChangePassword.Location = new System.Drawing.Point(1000, 50);
            this.linkChangePassword.Name = "linkChangePassword";
            this.linkChangePassword.Size = new System.Drawing.Size(103, 15);
            this.linkChangePassword.TabIndex = 3;
            this.linkChangePassword.TabStop = true;
            this.linkChangePassword.Text = "Change Password";
            this.linkChangePassword.VisitedLinkColor = System.Drawing.Color.White;
            this.linkChangePassword.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkChangePassword_LinkClicked);
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.White;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogout.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(74)))), ((int)(((byte)(128)))));
            this.btnLogout.Location = new System.Drawing.Point(1100, 40);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(80, 30);
            this.btnLogout.TabIndex = 2;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // lblAdminInfo
            // 
            this.lblAdminInfo.AutoSize = true;
            this.lblAdminInfo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAdminInfo.ForeColor = System.Drawing.Color.White;
            this.lblAdminInfo.Location = new System.Drawing.Point(30, 45);
            this.lblAdminInfo.Name = "lblAdminInfo";
            this.lblAdminInfo.Size = new System.Drawing.Size(202, 19);
            this.lblAdminInfo.TabIndex = 1;
            this.lblAdminInfo.Text = "System Administrator Dashboard";
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWelcome.ForeColor = System.Drawing.Color.White;
            this.lblWelcome.Location = new System.Drawing.Point(30, 15);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(147, 25);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "Welcome, Admin!";
            // 
            // AdminDashboardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1200, 700);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            
            this.MaximizeBox = false;
            this.Name = "AdminDashboardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Internship Tracker System - Administrator Dashboard";
            this.Load += new System.EventHandler(this.AdminDashboardForm_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabDashboard.ResumeLayout(false);
            this.tabDashboard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvActivities)).EndInit();
            this.tabSystem.ResumeLayout(false);
            this.tabSystem.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSystemOverview)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }
    }
}