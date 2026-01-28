using System.Windows.Forms;

namespace InternshipTrackerSystem.Forms
{
    partial class StudentDashboardForm
    {
        private System.ComponentModel.IContainer components = null;
        private TabControl tabControl1;
        private TabPage tabDashboard;
        private TabPage tabProfile;
        private TabPage tabInternships;
        private TabPage tabApplications;
        private TabPage tabReports;
        private Label lblWelcome;
        private Label lblStudentInfo;
        private Button btnLogout;
        private LinkLabel linkChangePassword;
        private Panel panel1;
        private Label label1;
        private Label label2;
        private TextBox txtProfileFirstName;
        private TextBox txtProfileLastName;
        private Label label3;
        private TextBox txtProfileStudentID;
        private Label label4;
        private TextBox txtProfileEmail;
        private Label label5;
        private TextBox txtProfilePhone;
        private Label label6;
        private TextBox txtProfileAddress;
        private Label label7;
        private TextBox txtProfileCourse;
        private Label label8;
        private NumericUpDown numProfileYear;
        private Label label9;
        private NumericUpDown numProfileGPA;
        private Button btnUpdateProfile;
        private DataGridView dgvInternships;
        private Button btnApply;
        private Button btnViewInternshipDetails;
        private DataGridView dgvApplications;
        private Button btnWithdrawApplication;
        private Button btnUploadReport;
        private Button btnViewReports;
        private Label lblDashboardTitle;
        private Panel panel2;
        private Label lblInternshipStats;
        private Label lblApplicationStats;
        private Label lblReportStats;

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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StudentDashboardForm));
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabDashboard = new System.Windows.Forms.TabPage();
            this.lblReportStats = new System.Windows.Forms.Label();
            this.lblApplicationStats = new System.Windows.Forms.Label();
            this.lblInternshipStats = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblDashboardTitle = new System.Windows.Forms.Label();
            this.tabProfile = new System.Windows.Forms.TabPage();
            this.btnUpdateProfile = new System.Windows.Forms.Button();
            this.numProfileGPA = new System.Windows.Forms.NumericUpDown();
            this.label9 = new System.Windows.Forms.Label();
            this.numProfileYear = new System.Windows.Forms.NumericUpDown();
            this.label8 = new System.Windows.Forms.Label();
            this.txtProfileCourse = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtProfileAddress = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtProfilePhone = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtProfileEmail = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtProfileStudentID = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtProfileLastName = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtProfileFirstName = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.tabInternships = new System.Windows.Forms.TabPage();
            this.btnViewInternshipDetails = new System.Windows.Forms.Button();
            this.btnApply = new System.Windows.Forms.Button();
            this.dgvInternships = new System.Windows.Forms.DataGridView();
            this.tabApplications = new System.Windows.Forms.TabPage();
            this.btnWithdrawApplication = new System.Windows.Forms.Button();
            this.dgvApplications = new System.Windows.Forms.DataGridView();
            this.tabReports = new System.Windows.Forms.TabPage();
            this.btnViewReports = new System.Windows.Forms.Button();
            this.btnUploadReport = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.linkChangePassword = new System.Windows.Forms.LinkLabel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.lblStudentInfo = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.tabDashboard.SuspendLayout();
            this.tabProfile.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numProfileGPA)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numProfileYear)).BeginInit();
            this.tabInternships.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInternships)).BeginInit();
            this.tabApplications.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvApplications)).BeginInit();
            this.tabReports.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabDashboard);
            this.tabControl1.Controls.Add(this.tabProfile);
            this.tabControl1.Controls.Add(this.tabInternships);
            this.tabControl1.Controls.Add(this.tabApplications);
            this.tabControl1.Controls.Add(this.tabReports);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 80);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1000, 520);
            this.tabControl1.TabIndex = 0;
            this.tabControl1.SelectedIndexChanged += new System.EventHandler(this.tabControl1_SelectedIndexChanged);
            // 
            // tabDashboard
            // 
            this.tabDashboard.BackColor = System.Drawing.Color.White;
            this.tabDashboard.Controls.Add(this.lblReportStats);
            this.tabDashboard.Controls.Add(this.lblApplicationStats);
            this.tabDashboard.Controls.Add(this.lblInternshipStats);
            this.tabDashboard.Controls.Add(this.panel2);
            this.tabDashboard.Controls.Add(this.lblDashboardTitle);
            this.tabDashboard.Location = new System.Drawing.Point(4, 24);
            this.tabDashboard.Name = "tabDashboard";
            this.tabDashboard.Padding = new System.Windows.Forms.Padding(3);
            this.tabDashboard.Size = new System.Drawing.Size(992, 492);
            this.tabDashboard.TabIndex = 0;
            this.tabDashboard.Text = "Dashboard";
            // 
            // lblReportStats
            // 
            this.lblReportStats.AutoSize = true;
            this.lblReportStats.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReportStats.Location = new System.Drawing.Point(50, 300);
            this.lblReportStats.Name = "lblReportStats";
            this.lblReportStats.Size = new System.Drawing.Size(150, 21);
            this.lblReportStats.TabIndex = 4;
            this.lblReportStats.Text = "Reports Submitted: 0";
            // 
            // lblApplicationStats
            // 
            this.lblApplicationStats.AutoSize = true;
            this.lblApplicationStats.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblApplicationStats.Location = new System.Drawing.Point(50, 250);
            this.lblApplicationStats.Name = "lblApplicationStats";
            this.lblApplicationStats.Size = new System.Drawing.Size(172, 21);
            this.lblApplicationStats.TabIndex = 3;
            this.lblApplicationStats.Text = "Applications Submitted: 0";
            // 
            // lblInternshipStats
            // 
            this.lblInternshipStats.AutoSize = true;
            this.lblInternshipStats.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInternshipStats.Location = new System.Drawing.Point(50, 200);
            this.lblInternshipStats.Name = "lblInternshipStats";
            this.lblInternshipStats.Size = new System.Drawing.Size(159, 21);
            this.lblInternshipStats.TabIndex = 2;
            this.lblInternshipStats.Text = "Available Internships: 0";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(74)))), ((int)(((byte)(128)))));
            this.panel2.Location = new System.Drawing.Point(0, 100);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(992, 2);
            this.panel2.TabIndex = 1;
            // 
            // lblDashboardTitle
            // 
            this.lblDashboardTitle.AutoSize = true;
            this.lblDashboardTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDashboardTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(74)))), ((int)(((byte)(128)))));
            this.lblDashboardTitle.Location = new System.Drawing.Point(30, 50);
            this.lblDashboardTitle.Name = "lblDashboardTitle";
            this.lblDashboardTitle.Size = new System.Drawing.Size(239, 32);
            this.lblDashboardTitle.TabIndex = 0;
            this.lblDashboardTitle.Text = "Student Dashboard";
            // 
            // tabProfile
            // 
            this.tabProfile.BackColor = System.Drawing.Color.White;
            this.tabProfile.Controls.Add(this.btnUpdateProfile);
            this.tabProfile.Controls.Add(this.numProfileGPA);
            this.tabProfile.Controls.Add(this.label9);
            this.tabProfile.Controls.Add(this.numProfileYear);
            this.tabProfile.Controls.Add(this.label8);
            this.tabProfile.Controls.Add(this.txtProfileCourse);
            this.tabProfile.Controls.Add(this.label7);
            this.tabProfile.Controls.Add(this.txtProfileAddress);
            this.tabProfile.Controls.Add(this.label6);
            this.tabProfile.Controls.Add(this.txtProfilePhone);
            this.tabProfile.Controls.Add(this.label5);
            this.tabProfile.Controls.Add(this.txtProfileEmail);
            this.tabProfile.Controls.Add(this.label4);
            this.tabProfile.Controls.Add(this.txtProfileStudentID);
            this.tabProfile.Controls.Add(this.label3);
            this.tabProfile.Controls.Add(this.txtProfileLastName);
            this.tabProfile.Controls.Add(this.label2);
            this.tabProfile.Controls.Add(this.txtProfileFirstName);
            this.tabProfile.Controls.Add(this.label1);
            this.tabProfile.Location = new System.Drawing.Point(4, 24);
            this.tabProfile.Name = "tabProfile";
            this.tabProfile.Padding = new System.Windows.Forms.Padding(3);
            this.tabProfile.Size = new System.Drawing.Size(992, 492);
            this.tabProfile.TabIndex = 1;
            this.tabProfile.Text = "My Profile";
            // 
            // btnUpdateProfile
            // 
            this.btnUpdateProfile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(74)))), ((int)(((byte)(128)))));
            this.btnUpdateProfile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdateProfile.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdateProfile.ForeColor = System.Drawing.Color.White;
            this.btnUpdateProfile.Location = new System.Drawing.Point(150, 400);
            this.btnUpdateProfile.Name = "btnUpdateProfile";
            this.btnUpdateProfile.Size = new System.Drawing.Size(120, 35);
            this.btnUpdateProfile.TabIndex = 8;
            this.btnUpdateProfile.Text = "Update Profile";
            this.btnUpdateProfile.UseVisualStyleBackColor = false;
            this.btnUpdateProfile.Click += new System.EventHandler(this.btnUpdateProfile_Click);
            // 
            // numProfileGPA
            // 
            this.numProfileGPA.DecimalPlaces = 2;
            this.numProfileGPA.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numProfileGPA.Increment = new decimal(new int[] {
    1,
    0,
    0,
    131072});
            this.numProfileGPA.Location = new System.Drawing.Point(150, 350);
            this.numProfileGPA.Maximum = new decimal(new int[] {
    4,  // CHANGED: Maximum GPA is 4.00
    0,
    0,
    0});
            this.numProfileGPA.Minimum = new decimal(new int[] {
    0,  // CHANGED: Minimum GPA is 0.00
    0,
    0,
    0});
            this.numProfileGPA.Name = "numProfileGPA";
            this.numProfileGPA.Size = new System.Drawing.Size(80, 25);
            this.numProfileGPA.TabIndex = 7;
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(50, 352);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(32, 17);
            this.label9.TabIndex = 16;
            this.label9.Text = "GPA";
            // 
            // numProfileYear
            // 
            this.numProfileYear.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numProfileYear.Location = new System.Drawing.Point(150, 310);
            this.numProfileYear.Maximum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.numProfileYear.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numProfileYear.Name = "numProfileYear";
            this.numProfileYear.Size = new System.Drawing.Size(60, 25);
            this.numProfileYear.TabIndex = 6;
            this.numProfileYear.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(50, 312);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(86, 17);
            this.label8.TabIndex = 14;
            this.label8.Text = "Year of Study";
            // 
            // txtProfileCourse
            // 
            this.txtProfileCourse.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtProfileCourse.Location = new System.Drawing.Point(150, 270);
            this.txtProfileCourse.Name = "txtProfileCourse";
            this.txtProfileCourse.Size = new System.Drawing.Size(250, 25);
            this.txtProfileCourse.TabIndex = 5;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(50, 272);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(50, 17);
            this.label7.TabIndex = 12;
            this.label7.Text = "Course";
            // 
            // txtProfileAddress
            // 
            this.txtProfileAddress.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtProfileAddress.Location = new System.Drawing.Point(150, 230);
            this.txtProfileAddress.Multiline = true;
            this.txtProfileAddress.Name = "txtProfileAddress";
            this.txtProfileAddress.Size = new System.Drawing.Size(300, 60);
            this.txtProfileAddress.TabIndex = 4;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(50, 232);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(56, 17);
            this.label6.TabIndex = 10;
            this.label6.Text = "Address";
            // 
            // txtProfilePhone
            // 
            this.txtProfilePhone.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtProfilePhone.Location = new System.Drawing.Point(150, 190);
            this.txtProfilePhone.Name = "txtProfilePhone";
            this.txtProfilePhone.Size = new System.Drawing.Size(150, 25);
            this.txtProfilePhone.TabIndex = 3;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(50, 192);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(44, 17);
            this.label5.TabIndex = 8;
            this.label5.Text = "Phone";
            // 
            // txtProfileEmail
            // 
            this.txtProfileEmail.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtProfileEmail.Location = new System.Drawing.Point(150, 150);
            this.txtProfileEmail.Name = "txtProfileEmail";
            this.txtProfileEmail.ReadOnly = true;
            this.txtProfileEmail.Size = new System.Drawing.Size(250, 25);
            this.txtProfileEmail.TabIndex = 7;
            this.txtProfileEmail.TabStop = false;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(50, 152);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(39, 17);
            this.label4.TabIndex = 6;
            this.label4.Text = "Email";
            // 
            // txtProfileStudentID
            // 
            this.txtProfileStudentID.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtProfileStudentID.Location = new System.Drawing.Point(150, 110);
            this.txtProfileStudentID.Name = "txtProfileStudentID";
            this.txtProfileStudentID.ReadOnly = true;
            this.txtProfileStudentID.Size = new System.Drawing.Size(150, 25);
            this.txtProfileStudentID.TabIndex = 5;
            this.txtProfileStudentID.TabStop = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(50, 112);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(65, 17);
            this.label3.TabIndex = 4;
            this.label3.Text = "Student ID";
            // 
            // txtProfileLastName
            // 
            this.txtProfileLastName.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtProfileLastName.Location = new System.Drawing.Point(150, 70);
            this.txtProfileLastName.Name = "txtProfileLastName";
            this.txtProfileLastName.Size = new System.Drawing.Size(150, 25);
            this.txtProfileLastName.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(50, 72);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(67, 17);
            this.label2.TabIndex = 2;
            this.label2.Text = "Last Name";
            // 
            // txtProfileFirstName
            // 
            this.txtProfileFirstName.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtProfileFirstName.Location = new System.Drawing.Point(150, 30);
            this.txtProfileFirstName.Name = "txtProfileFirstName";
            this.txtProfileFirstName.Size = new System.Drawing.Size(150, 25);
            this.txtProfileFirstName.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(50, 32);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(69, 17);
            this.label1.TabIndex = 0;
            this.label1.Text = "First Name";
            // 
            // tabInternships
            // 
            this.tabInternships.BackColor = System.Drawing.Color.White;
            this.tabInternships.Controls.Add(this.btnViewInternshipDetails);
            this.tabInternships.Controls.Add(this.btnApply);
            this.tabInternships.Controls.Add(this.dgvInternships);
            this.tabInternships.Location = new System.Drawing.Point(4, 24);
            this.tabInternships.Name = "tabInternships";
            this.tabInternships.Padding = new System.Windows.Forms.Padding(3);
            this.tabInternships.Size = new System.Drawing.Size(992, 492);
            this.tabInternships.TabIndex = 2;
            this.tabInternships.Text = "Available Internships";
            // 
            // btnViewInternshipDetails
            // 
            this.btnViewInternshipDetails.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(74)))), ((int)(((byte)(128)))));
            this.btnViewInternshipDetails.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewInternshipDetails.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnViewInternshipDetails.ForeColor = System.Drawing.Color.White;
            this.btnViewInternshipDetails.Location = new System.Drawing.Point(150, 440);
            this.btnViewInternshipDetails.Name = "btnViewInternshipDetails";
            this.btnViewInternshipDetails.Size = new System.Drawing.Size(120, 35);
            this.btnViewInternshipDetails.TabIndex = 2;
            this.btnViewInternshipDetails.Text = "View Details";
            this.btnViewInternshipDetails.UseVisualStyleBackColor = false;
            this.btnViewInternshipDetails.Click += new System.EventHandler(this.btnViewInternshipDetails_Click);
            // 
            // btnApply
            // 
            this.btnApply.BackColor = System.Drawing.Color.Green;
            this.btnApply.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApply.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnApply.ForeColor = System.Drawing.Color.White;
            this.btnApply.Location = new System.Drawing.Point(20, 440);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(120, 35);
            this.btnApply.TabIndex = 1;
            this.btnApply.Text = "Apply Now";
            this.btnApply.UseVisualStyleBackColor = false;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            // 
            // dgvInternships
            // 
            this.dgvInternships.AllowUserToAddRows = false;
            this.dgvInternships.AllowUserToDeleteRows = false;
            this.dgvInternships.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvInternships.BackgroundColor = System.Drawing.Color.White;
            this.dgvInternships.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvInternships.Location = new System.Drawing.Point(20, 20);
            this.dgvInternships.MultiSelect = false;
            this.dgvInternships.Name = "dgvInternships";
            this.dgvInternships.ReadOnly = true;
            this.dgvInternships.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvInternships.Size = new System.Drawing.Size(950, 400);
            this.dgvInternships.TabIndex = 0;
            this.dgvInternships.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvInternships_CellFormatting);
            // 
            // tabApplications
            // 
            this.tabApplications.BackColor = System.Drawing.Color.White;
            this.tabApplications.Controls.Add(this.btnWithdrawApplication);
            this.tabApplications.Controls.Add(this.dgvApplications);
            this.tabApplications.Location = new System.Drawing.Point(4, 24);
            this.tabApplications.Name = "tabApplications";
            this.tabApplications.Padding = new System.Windows.Forms.Padding(3);
            this.tabApplications.Size = new System.Drawing.Size(992, 492);
            this.tabApplications.TabIndex = 3;
            this.tabApplications.Text = "My Applications";
            // 
            // btnWithdrawApplication
            // 
            this.btnWithdrawApplication.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnWithdrawApplication.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnWithdrawApplication.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnWithdrawApplication.ForeColor = System.Drawing.Color.White;
            this.btnWithdrawApplication.Location = new System.Drawing.Point(20, 440);
            this.btnWithdrawApplication.Name = "btnWithdrawApplication";
            this.btnWithdrawApplication.Size = new System.Drawing.Size(120, 35);
            this.btnWithdrawApplication.TabIndex = 1;
            this.btnWithdrawApplication.Text = "Withdraw";
            this.btnWithdrawApplication.UseVisualStyleBackColor = false;
            this.btnWithdrawApplication.Click += new System.EventHandler(this.btnWithdrawApplication_Click);
            // 
            // dgvApplications
            // 
            this.dgvApplications.AllowUserToAddRows = false;
            this.dgvApplications.AllowUserToDeleteRows = false;
            this.dgvApplications.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvApplications.BackgroundColor = System.Drawing.Color.White;
            this.dgvApplications.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvApplications.Location = new System.Drawing.Point(20, 20);
            this.dgvApplications.MultiSelect = false;
            this.dgvApplications.Name = "dgvApplications";
            this.dgvApplications.ReadOnly = true;
            this.dgvApplications.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvApplications.Size = new System.Drawing.Size(950, 400);
            this.dgvApplications.TabIndex = 0;
            // 
            // tabReports
            // 
            this.tabReports.BackColor = System.Drawing.Color.White;
            this.tabReports.Controls.Add(this.btnViewReports);
            this.tabReports.Controls.Add(this.btnUploadReport);
            this.tabReports.Location = new System.Drawing.Point(4, 24);
            this.tabReports.Name = "tabReports";
            this.tabReports.Padding = new System.Windows.Forms.Padding(3);
            this.tabReports.Size = new System.Drawing.Size(992, 492);
            this.tabReports.TabIndex = 4;
            this.tabReports.Text = "Reports & Logbooks";
            // 
            // btnViewReports
            // 
            this.btnViewReports.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(74)))), ((int)(((byte)(128)))));
            this.btnViewReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewReports.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnViewReports.ForeColor = System.Drawing.Color.White;
            this.btnViewReports.Location = new System.Drawing.Point(150, 50);
            this.btnViewReports.Name = "btnViewReports";
            this.btnViewReports.Size = new System.Drawing.Size(120, 35);
            this.btnViewReports.TabIndex = 1;
            this.btnViewReports.Text = "View Reports";
            this.btnViewReports.UseVisualStyleBackColor = false;
            this.btnViewReports.Click += new System.EventHandler(this.btnViewReports_Click);
            // 
            // btnUploadReport
            // 
            this.btnUploadReport.BackColor = System.Drawing.Color.Green;
            this.btnUploadReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUploadReport.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUploadReport.ForeColor = System.Drawing.Color.White;
            this.btnUploadReport.Location = new System.Drawing.Point(20, 50);
            this.btnUploadReport.Name = "btnUploadReport";
            this.btnUploadReport.Size = new System.Drawing.Size(120, 35);
            this.btnUploadReport.TabIndex = 0;
            this.btnUploadReport.Text = "Upload Report";
            this.btnUploadReport.UseVisualStyleBackColor = false;
            this.btnUploadReport.Click += new System.EventHandler(this.btnUploadReport_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(74)))), ((int)(((byte)(128)))));
            this.panel1.Controls.Add(this.linkChangePassword);
            this.panel1.Controls.Add(this.btnLogout);
            this.panel1.Controls.Add(this.lblStudentInfo);
            this.panel1.Controls.Add(this.lblWelcome);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1000, 80);
            this.panel1.TabIndex = 1;
            // 
            // linkChangePassword
            // 
            this.linkChangePassword.ActiveLinkColor = System.Drawing.Color.White;
            this.linkChangePassword.AutoSize = true;
            this.linkChangePassword.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linkChangePassword.LinkColor = System.Drawing.Color.White;
            this.linkChangePassword.Location = new System.Drawing.Point(800, 50);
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
            this.btnLogout.Location = new System.Drawing.Point(900, 40);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(80, 30);
            this.btnLogout.TabIndex = 2;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // lblStudentInfo
            // 
            this.lblStudentInfo.AutoSize = true;
            this.lblStudentInfo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStudentInfo.ForeColor = System.Drawing.Color.White;
            this.lblStudentInfo.Location = new System.Drawing.Point(30, 45);
            this.lblStudentInfo.Name = "lblStudentInfo";
            this.lblStudentInfo.Size = new System.Drawing.Size(120, 19);
            this.lblStudentInfo.TabIndex = 1;
            this.lblStudentInfo.Text = "Course - Year X";
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWelcome.ForeColor = System.Drawing.Color.White;
            this.lblWelcome.Location = new System.Drawing.Point(30, 15);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(180, 25);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "Welcome, Student!";
            // 
            // StudentDashboardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            
            this.MaximizeBox = false;
            this.Name = "StudentDashboardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Internship Tracker System - Student Dashboard";
            this.Load += new System.EventHandler(this.StudentDashboardForm_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabDashboard.ResumeLayout(false);
            this.tabDashboard.PerformLayout();
            this.tabProfile.ResumeLayout(false);
            this.tabProfile.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numProfileGPA)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numProfileYear)).EndInit();
            this.tabInternships.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvInternships)).EndInit();
            this.tabApplications.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvApplications)).EndInit();
            this.tabReports.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }
    }
}