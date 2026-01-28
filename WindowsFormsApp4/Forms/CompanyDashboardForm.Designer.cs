using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InternshipTrackerSystem.Forms
{
    partial class CompanyDashboardForm
    {
        private System.ComponentModel.IContainer components = null;
        private TabControl tabControl1;
        private TabPage tabDashboard;
        private TabPage tabProfile;
        private TabPage tabOffers;
        private Panel panel1;
        private Label lblWelcome;
        private Label lblCompanyInfo;
        private Button btnLogout;
        private LinkLabel linkChangePassword;
        private Label lblDashboardTitle;
        private Panel panel2;
        private Label lblTotalOffers;
        private Label lblActiveOffers;
        private Label lblTotalApplications;
        private Label lblPendingApplications;
        private Label label1;
        private TextBox txtCompanyName;
        private Label label2;
        private TextBox txtIndustry;
        private Label label3;
        private TextBox txtCompanySize;
        private Label label4;
        private TextBox txtContactPerson;
        private Label label5;
        private TextBox txtContactEmail;
        private Label label6;
        private TextBox txtContactPhone;
        private Label label7;
        private TextBox txtAddress;
        private Label label8;
        private TextBox txtWebsite;
        private Button btnUpdateProfile;
        private DataGridView dgvOffers;
        private Button btnCreateOffer;
        private Button btnEditOffer;
        private Button btnViewApplications;
        private Button btnToggleActive;
        private Button btnViewAllApplications;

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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CompanyDashboardForm));
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabDashboard = new System.Windows.Forms.TabPage();
            this.lblPendingApplications = new System.Windows.Forms.Label();
            this.lblTotalApplications = new System.Windows.Forms.Label();
            this.lblActiveOffers = new System.Windows.Forms.Label();
            this.lblTotalOffers = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblDashboardTitle = new System.Windows.Forms.Label();
            this.tabProfile = new System.Windows.Forms.TabPage();
            this.btnUpdateProfile = new System.Windows.Forms.Button();
            this.txtWebsite = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtContactPhone = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtContactEmail = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtContactPerson = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtCompanySize = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtIndustry = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtCompanyName = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.tabOffers = new System.Windows.Forms.TabPage();
            this.btnViewAllApplications = new System.Windows.Forms.Button();
            this.btnToggleActive = new System.Windows.Forms.Button();
            this.btnViewApplications = new System.Windows.Forms.Button();
            this.btnEditOffer = new System.Windows.Forms.Button();
            this.btnCreateOffer = new System.Windows.Forms.Button();
            this.dgvOffers = new System.Windows.Forms.DataGridView();
            this.panel1 = new System.Windows.Forms.Panel();
            this.linkChangePassword = new System.Windows.Forms.LinkLabel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.lblCompanyInfo = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.tabDashboard.SuspendLayout();
            this.tabProfile.SuspendLayout();
            this.tabOffers.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOffers)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabDashboard);
            this.tabControl1.Controls.Add(this.tabProfile);
            this.tabControl1.Controls.Add(this.tabOffers);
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
            this.tabDashboard.Controls.Add(this.lblPendingApplications);
            this.tabDashboard.Controls.Add(this.lblTotalApplications);
            this.tabDashboard.Controls.Add(this.lblActiveOffers);
            this.tabDashboard.Controls.Add(this.lblTotalOffers);
            this.tabDashboard.Controls.Add(this.panel2);
            this.tabDashboard.Controls.Add(this.lblDashboardTitle);
            this.tabDashboard.Location = new System.Drawing.Point(4, 24);
            this.tabDashboard.Name = "tabDashboard";
            this.tabDashboard.Padding = new System.Windows.Forms.Padding(3);
            this.tabDashboard.Size = new System.Drawing.Size(992, 492);
            this.tabDashboard.TabIndex = 0;
            this.tabDashboard.Text = "Dashboard";
            // 
            // lblPendingApplications
            // 
            this.lblPendingApplications.AutoSize = true;
            this.lblPendingApplications.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPendingApplications.Location = new System.Drawing.Point(50, 250);
            this.lblPendingApplications.Name = "lblPendingApplications";
            this.lblPendingApplications.Size = new System.Drawing.Size(158, 21);
            this.lblPendingApplications.TabIndex = 5;
            this.lblPendingApplications.Text = "Pending Applications: 0";
            // 
            // lblTotalApplications
            // 
            this.lblTotalApplications.AutoSize = true;
            this.lblTotalApplications.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalApplications.Location = new System.Drawing.Point(50, 200);
            this.lblTotalApplications.Name = "lblTotalApplications";
            this.lblTotalApplications.Size = new System.Drawing.Size(137, 21);
            this.lblTotalApplications.TabIndex = 4;
            this.lblTotalApplications.Text = "Total Applications: 0";
            // 
            // lblActiveOffers
            // 
            this.lblActiveOffers.AutoSize = true;
            this.lblActiveOffers.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblActiveOffers.Location = new System.Drawing.Point(50, 150);
            this.lblActiveOffers.Name = "lblActiveOffers";
            this.lblActiveOffers.Size = new System.Drawing.Size(107, 21);
            this.lblActiveOffers.TabIndex = 3;
            this.lblActiveOffers.Text = "Active Offers: 0";
            // 
            // lblTotalOffers
            // 
            this.lblTotalOffers.AutoSize = true;
            this.lblTotalOffers.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalOffers.Location = new System.Drawing.Point(50, 100);
            this.lblTotalOffers.Name = "lblTotalOffers";
            this.lblTotalOffers.Size = new System.Drawing.Size(97, 21);
            this.lblTotalOffers.TabIndex = 2;
            this.lblTotalOffers.Text = "Total Offers: 0";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(74)))), ((int)(((byte)(128)))));
            this.panel2.Location = new System.Drawing.Point(0, 60);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(992, 2);
            this.panel2.TabIndex = 1;
            // 
            // lblDashboardTitle
            // 
            this.lblDashboardTitle.AutoSize = true;
            this.lblDashboardTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDashboardTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(74)))), ((int)(((byte)(128)))));
            this.lblDashboardTitle.Location = new System.Drawing.Point(30, 20);
            this.lblDashboardTitle.Name = "lblDashboardTitle";
            this.lblDashboardTitle.Size = new System.Drawing.Size(249, 32);
            this.lblDashboardTitle.TabIndex = 0;
            this.lblDashboardTitle.Text = "Company Dashboard";
            // 
            // tabProfile
            // 
            this.tabProfile.BackColor = System.Drawing.Color.White;
            this.tabProfile.Controls.Add(this.btnUpdateProfile);
            this.tabProfile.Controls.Add(this.txtWebsite);
            this.tabProfile.Controls.Add(this.label8);
            this.tabProfile.Controls.Add(this.txtAddress);
            this.tabProfile.Controls.Add(this.label7);
            this.tabProfile.Controls.Add(this.txtContactPhone);
            this.tabProfile.Controls.Add(this.label6);
            this.tabProfile.Controls.Add(this.txtContactEmail);
            this.tabProfile.Controls.Add(this.label5);
            this.tabProfile.Controls.Add(this.txtContactPerson);
            this.tabProfile.Controls.Add(this.label4);
            this.tabProfile.Controls.Add(this.txtCompanySize);
            this.tabProfile.Controls.Add(this.label3);
            this.tabProfile.Controls.Add(this.txtIndustry);
            this.tabProfile.Controls.Add(this.label2);
            this.tabProfile.Controls.Add(this.txtCompanyName);
            this.tabProfile.Controls.Add(this.label1);
            this.tabProfile.Location = new System.Drawing.Point(4, 24);
            this.tabProfile.Name = "tabProfile";
            this.tabProfile.Padding = new System.Windows.Forms.Padding(3);
            this.tabProfile.Size = new System.Drawing.Size(992, 492);
            this.tabProfile.TabIndex = 1;
            this.tabProfile.Text = "Company Profile";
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
            // txtWebsite
            // 
            this.txtWebsite.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtWebsite.Location = new System.Drawing.Point(150, 320);
            this.txtWebsite.Name = "txtWebsite";
            this.txtWebsite.Size = new System.Drawing.Size(250, 25);
            this.txtWebsite.TabIndex = 7;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(50, 322);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(54, 17);
            this.label8.TabIndex = 14;
            this.label8.Text = "Website";
            // 
            // txtAddress
            // 
            this.txtAddress.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAddress.Location = new System.Drawing.Point(150, 280);
            this.txtAddress.Multiline = true;
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(300, 60);
            this.txtAddress.TabIndex = 6;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(50, 282);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(56, 17);
            this.label7.TabIndex = 12;
            this.label7.Text = "Address";
            // 
            // txtContactPhone
            // 
            this.txtContactPhone.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtContactPhone.Location = new System.Drawing.Point(150, 240);
            this.txtContactPhone.Name = "txtContactPhone";
            this.txtContactPhone.Size = new System.Drawing.Size(150, 25);
            this.txtContactPhone.TabIndex = 5;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(50, 242);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(86, 17);
            this.label6.TabIndex = 10;
            this.label6.Text = "Contact Phone";
            // 
            // txtContactEmail
            // 
            this.txtContactEmail.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtContactEmail.Location = new System.Drawing.Point(150, 200);
            this.txtContactEmail.Name = "txtContactEmail";
            this.txtContactEmail.Size = new System.Drawing.Size(250, 25);
            this.txtContactEmail.TabIndex = 4;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(50, 202);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(85, 17);
            this.label5.TabIndex = 8;
            this.label5.Text = "Contact Email";
            // 
            // txtContactPerson
            // 
            this.txtContactPerson.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtContactPerson.Location = new System.Drawing.Point(150, 160);
            this.txtContactPerson.Name = "txtContactPerson";
            this.txtContactPerson.Size = new System.Drawing.Size(200, 25);
            this.txtContactPerson.TabIndex = 3;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(50, 162);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(92, 17);
            this.label4.TabIndex = 6;
            this.label4.Text = "Contact Person";
            // 
            // txtCompanySize
            // 
            this.txtCompanySize.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCompanySize.Location = new System.Drawing.Point(150, 120);
            this.txtCompanySize.Name = "txtCompanySize";
            this.txtCompanySize.Size = new System.Drawing.Size(150, 25);
            this.txtCompanySize.TabIndex = 2;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(50, 122);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(89, 17);
            this.label3.TabIndex = 4;
            this.label3.Text = "Company Size";
            // 
            // txtIndustry
            // 
            this.txtIndustry.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtIndustry.Location = new System.Drawing.Point(150, 80);
            this.txtIndustry.Name = "txtIndustry";
            this.txtIndustry.Size = new System.Drawing.Size(200, 25);
            this.txtIndustry.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(50, 82);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(54, 17);
            this.label2.TabIndex = 2;
            this.label2.Text = "Industry";
            // 
            // txtCompanyName
            // 
            this.txtCompanyName.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCompanyName.Location = new System.Drawing.Point(150, 40);
            this.txtCompanyName.Name = "txtCompanyName";
            this.txtCompanyName.Size = new System.Drawing.Size(250, 25);
            this.txtCompanyName.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(50, 42);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(99, 17);
            this.label1.TabIndex = 0;
            this.label1.Text = "Company Name";
            // 
            // tabOffers
            // 
            this.tabOffers.BackColor = System.Drawing.Color.White;
            this.tabOffers.Controls.Add(this.btnViewAllApplications);
            this.tabOffers.Controls.Add(this.btnToggleActive);
            this.tabOffers.Controls.Add(this.btnViewApplications);
            this.tabOffers.Controls.Add(this.btnEditOffer);
            this.tabOffers.Controls.Add(this.btnCreateOffer);
            this.tabOffers.Controls.Add(this.dgvOffers);
            this.tabOffers.Location = new System.Drawing.Point(4, 24);
            this.tabOffers.Name = "tabOffers";
            this.tabOffers.Padding = new System.Windows.Forms.Padding(3);
            this.tabOffers.Size = new System.Drawing.Size(992, 492);
            this.tabOffers.TabIndex = 2;
            this.tabOffers.Text = "Internship Offers";
            // 
            // btnViewAllApplications
            // 
            this.btnViewAllApplications.BackColor = System.Drawing.Color.Purple;
            this.btnViewAllApplications.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewAllApplications.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnViewAllApplications.ForeColor = System.Drawing.Color.White;
            this.btnViewAllApplications.Location = new System.Drawing.Point(520, 440);
            this.btnViewAllApplications.Name = "btnViewAllApplications";
            this.btnViewAllApplications.Size = new System.Drawing.Size(150, 35);
            this.btnViewAllApplications.TabIndex = 5;
            this.btnViewAllApplications.Text = "View All Applications";
            this.btnViewAllApplications.UseVisualStyleBackColor = false;
            this.btnViewAllApplications.Click += new System.EventHandler(this.btnViewAllApplications_Click);
            // 
            // btnToggleActive
            // 
            this.btnToggleActive.BackColor = System.Drawing.Color.Orange;
            this.btnToggleActive.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToggleActive.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnToggleActive.ForeColor = System.Drawing.Color.White;
            this.btnToggleActive.Location = new System.Drawing.Point(390, 440);
            this.btnToggleActive.Name = "btnToggleActive";
            this.btnToggleActive.Size = new System.Drawing.Size(120, 35);
            this.btnToggleActive.TabIndex = 4;
            this.btnToggleActive.Text = "Toggle Active";
            this.btnToggleActive.UseVisualStyleBackColor = false;
            this.btnToggleActive.Click += new System.EventHandler(this.btnToggleActive_Click);
            // 
            // btnViewApplications
            // 
            this.btnViewApplications.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(74)))), ((int)(((byte)(128)))));
            this.btnViewApplications.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewApplications.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnViewApplications.ForeColor = System.Drawing.Color.White;
            this.btnViewApplications.Location = new System.Drawing.Point(260, 440);
            this.btnViewApplications.Name = "btnViewApplications";
            this.btnViewApplications.Size = new System.Drawing.Size(120, 35);
            this.btnViewApplications.TabIndex = 3;
            this.btnViewApplications.Text = "View Applications";
            this.btnViewApplications.UseVisualStyleBackColor = false;
            this.btnViewApplications.Click += new System.EventHandler(this.btnViewApplications_Click);
            // 
            // btnEditOffer
            // 
            this.btnEditOffer.BackColor = System.Drawing.Color.Teal;
            this.btnEditOffer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditOffer.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEditOffer.ForeColor = System.Drawing.Color.White;
            this.btnEditOffer.Location = new System.Drawing.Point(130, 440);
            this.btnEditOffer.Name = "btnEditOffer";
            this.btnEditOffer.Size = new System.Drawing.Size(120, 35);
            this.btnEditOffer.TabIndex = 2;
            this.btnEditOffer.Text = "Edit Offer";
            this.btnEditOffer.UseVisualStyleBackColor = false;
            this.btnEditOffer.Click += new System.EventHandler(this.btnEditOffer_Click);
            // 
            // btnCreateOffer
            // 
            this.btnCreateOffer.BackColor = System.Drawing.Color.Green;
            this.btnCreateOffer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreateOffer.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCreateOffer.ForeColor = System.Drawing.Color.White;
            this.btnCreateOffer.Location = new System.Drawing.Point(20, 440);
            this.btnCreateOffer.Name = "btnCreateOffer";
            this.btnCreateOffer.Size = new System.Drawing.Size(100, 35);
            this.btnCreateOffer.TabIndex = 1;
            this.btnCreateOffer.Text = "Create Offer";
            this.btnCreateOffer.UseVisualStyleBackColor = false;
            this.btnCreateOffer.Click += new System.EventHandler(this.btnCreateOffer_Click);
            // 
            // dgvOffers
            // 
            this.dgvOffers.AllowUserToAddRows = false;
            this.dgvOffers.AllowUserToDeleteRows = false;
            this.dgvOffers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOffers.BackgroundColor = System.Drawing.Color.White;
            this.dgvOffers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOffers.Location = new System.Drawing.Point(20, 20);
            this.dgvOffers.MultiSelect = false;
            this.dgvOffers.Name = "dgvOffers";
            this.dgvOffers.ReadOnly = true;
            this.dgvOffers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOffers.Size = new System.Drawing.Size(950, 400);
            this.dgvOffers.TabIndex = 0;
            this.dgvOffers.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvOffers_CellFormatting);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(74)))), ((int)(((byte)(128)))));
            this.panel1.Controls.Add(this.linkChangePassword);
            this.panel1.Controls.Add(this.btnLogout);
            this.panel1.Controls.Add(this.lblCompanyInfo);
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
            // lblCompanyInfo
            // 
            this.lblCompanyInfo.AutoSize = true;
            this.lblCompanyInfo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCompanyInfo.ForeColor = System.Drawing.Color.White;
            this.lblCompanyInfo.Location = new System.Drawing.Point(30, 45);
            this.lblCompanyInfo.Name = "lblCompanyInfo";
            this.lblCompanyInfo.Size = new System.Drawing.Size(159, 19);
            this.lblCompanyInfo.TabIndex = 1;
            this.lblCompanyInfo.Text = "Company HR Dashboard";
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
            this.lblWelcome.Text = "Welcome, HR User!";
            // 
            // CompanyDashboardForm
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
            this.Name = "CompanyDashboardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Internship Tracker System - Company HR Dashboard";
            this.Load += new System.EventHandler(this.CompanyDashboardForm_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabDashboard.ResumeLayout(false);
            this.tabDashboard.PerformLayout();
            this.tabProfile.ResumeLayout(false);
            this.tabProfile.PerformLayout();
            this.tabOffers.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOffers)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }
    }
}
