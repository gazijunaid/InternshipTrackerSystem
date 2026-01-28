using System;
using System.Drawing;
using System.Windows.Forms;
using InternshipTrackerSystem.Utilities;
using System.Data;

namespace InternshipTrackerSystem.Forms
{
    public partial class AdminDashboardForm : Form
    {
        public AdminDashboardForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void AdminDashboardForm_Load(object sender, EventArgs e)
        {
            LoadDashboardStats();
            LoadRecentActivities();
            LoadSystemOverview();
            UpdateWelcomeMessage();
        }

        private void UpdateWelcomeMessage()
        {
            lblWelcome.Text = $"Welcome, {SessionManager.CurrentUser.Username}";
            lblAdminInfo.Text = "System Administrator Dashboard";
        }

        private void LoadDashboardStats()
        {
            // Load dashboard statistics
            lblTotalUsers.Text = "Total Users: 156";
            lblTotalStudents.Text = "Total Students: 120";
            lblTotalCompanies.Text = "Total Companies: 25";
            lblTotalSupervisors.Text = "Total Supervisors: 11";
            lblActiveInternships.Text = "Active Internships: 45";
            lblPendingApplications.Text = "Pending Applications: 67";
        }

        private void LoadRecentActivities()
        {
            // Load recent activities
            DataTable activities = GetRecentActivities();
            dgvActivities.DataSource = activities;

            // Format the grid
            if (dgvActivities.Columns.Count > 0)
            {
                dgvActivities.Columns["ActivityID"].Visible = false;
                dgvActivities.Columns["User"].Width = 120;
                dgvActivities.Columns["Action"].Width = 150;
                dgvActivities.Columns["Details"].Width = 200;
                dgvActivities.Columns["Timestamp"].Width = 120;
                dgvActivities.Columns["Timestamp"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            }
        }

        // LoadSystemOverview: set DataSource, do NOT depend on cells being ready immediately.
        private void LoadSystemOverview()
        {
            var overview = GetSystemOverview();
            if (overview == null || dgvSystemOverview == null) return;

            // Unsubscribe formatting to avoid events during initial bind (optional)
            dgvSystemOverview.CellFormatting -= dgvSystemOverview_CellFormatting;

            dgvSystemOverview.DataSource = overview;

            // Use DataBindingComplete to do layout work
            dgvSystemOverview.DataBindingComplete -= dgvSystemOverview_DataBindingComplete;
            dgvSystemOverview.DataBindingComplete += dgvSystemOverview_DataBindingComplete;

            // re-subscribe formatting
            dgvSystemOverview.CellFormatting += dgvSystemOverview_CellFormatting;
        }

        private void dgvSystemOverview_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvSystemOverview.Columns.Count == 0) return;
            if (dgvSystemOverview.Columns.Contains("Metric"))
                dgvSystemOverview.Columns["Metric"].Width = 200;
            if (dgvSystemOverview.Columns.Contains("Value"))
                dgvSystemOverview.Columns["Value"].Width = 100;
            if (dgvSystemOverview.Columns.Contains("Status"))
                dgvSystemOverview.Columns["Status"].Width = 80;
        }

        private DataTable GetRecentActivities()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("ActivityID", typeof(int));
            dt.Columns.Add("User", typeof(string));
            dt.Columns.Add("Action", typeof(string));
            dt.Columns.Add("Details", typeof(string));
            dt.Columns.Add("Timestamp", typeof(DateTime));

            // Sample data
            dt.Rows.Add(1, "John Doe (Student)", "Applied for Internship", "Software Dev at Tech Solutions", DateTime.Now.AddMinutes(-30));
            dt.Rows.Add(2, "Tech Solutions Inc.", "Created Internship Offer", "Data Analyst Position", DateTime.Now.AddHours(-2));
            dt.Rows.Add(3, "Dr. Sarah Johnson", "Submitted Evaluation", "Evaluation for Jane Smith", DateTime.Now.AddHours(-5));
            dt.Rows.Add(4, "Jane Smith (Student)", "Uploaded Report", "Weekly Progress Report", DateTime.Now.AddHours(-8));
            dt.Rows.Add(5, "Admin", "Created User Account", "New supervisor account", DateTime.Now.AddDays(-1));

            return dt;
        }

        private DataTable GetSystemOverview()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Metric", typeof(string));
            dt.Columns.Add("Value", typeof(string));
            dt.Columns.Add("Status", typeof(string));

            // Sample data
            dt.Rows.Add("Database Size", "245 MB", "Normal");
            dt.Rows.Add("Active Sessions", "23", "Good");
            dt.Rows.Add("System Uptime", "15 days", "Stable");
            dt.Rows.Add("Pending Notifications", "12", "Attention");
            dt.Rows.Add("Backup Status", "Yesterday", "Current");
            dt.Rows.Add("Security Log", "No issues", "Secure");

            return dt;
        }

        private void btnManageUsers_Click(object sender, EventArgs e)
        {
            ManageUsersForm usersForm = new ManageUsersForm();
            usersForm.ShowDialog();
        }

        private void btnGenerateReports_Click(object sender, EventArgs e)
        {
            GenerateReportsForm reportsForm = new GenerateReportsForm();
            reportsForm.ShowDialog();
        }

        private void linkChangePassword_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ChangePasswordForm changePasswordForm = new ChangePasswordForm();
            changePasswordForm.ShowDialog();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (ValidationHelper.ConfirmAction("Are you sure you want to logout?"))
            {
                SessionManager.ClearSession();
                this.Close();
            }
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl1.SelectedTab == tabDashboard)
            {
                LoadDashboardStats();
                LoadRecentActivities();
            }
            else if (tabControl1.SelectedTab == tabSystem)
            {
                LoadSystemOverview();
            }
        }

        private void dgvSystemOverview_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvSystemOverview.Columns[e.ColumnIndex].Name == "Status" && e.Value != null)
            {
                string status = e.Value.ToString();
                switch (status)
                {
                    case "Good":
                    case "Normal":
                    case "Stable":
                    case "Current":
                    case "Secure":
                        e.CellStyle.BackColor = Color.LightGreen;
                        break;
                    case "Attention":
                        e.CellStyle.BackColor = Color.LightYellow;
                        break;
                    case "Warning":
                        e.CellStyle.BackColor = Color.LightCoral;
                        break;
                }
            }
        }

        private void btnBackup_Click(object sender, EventArgs e)
        {
            if (ValidationHelper.ConfirmAction("Are you sure you want to create a system backup?"))
            {
                // Backup logic here
                MessageBox.Show("System backup completed successfully!", "Backup Complete",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnClearLogs_Click(object sender, EventArgs e)
        {
            if (ValidationHelper.ConfirmAction("Are you sure you want to clear all activity logs?"))
            {
                // Clear logs logic here
                MessageBox.Show("Activity logs cleared successfully!", "Logs Cleared",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadRecentActivities();
            }
        }
    }
}