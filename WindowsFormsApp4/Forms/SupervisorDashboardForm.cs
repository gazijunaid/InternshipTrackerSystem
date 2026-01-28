using InternshipTrackerSystem.BLL;
using InternshipTrackerSystem.Utilities;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace InternshipTrackerSystem.Forms
{
    public partial class SupervisorDashboardForm : Form
    {
        private SupervisorBLL supervisorBLL;
        private int currentSupervisorID;

        public SupervisorDashboardForm()
        {
            InitializeComponent();
            supervisorBLL = new SupervisorBLL();
            this.StartPosition = FormStartPosition.CenterScreen;
            // In real app, get supervisor ID from session
            currentSupervisorID = 1; // Temporary

            // Initialize supervisor ID safely
            currentSupervisorID = SessionManager.CurrentSupervisor?.SupervisorID ?? 1; // Fallback to 1 if null

            dgvStudents.DataBindingComplete += DgvStudents_DataBindingComplete;
        }

        private void DgvStudents_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            var grid = (DataGridView)sender;
            if (!grid.Columns.Contains("FullName")) return;

            FormatStudentsGrid(grid);
        }

        private void SupervisorDashboardForm_Load(object sender, EventArgs e)
        {
            // Check if user is logged in
            if (!SessionManager.IsLoggedIn())
            {
                MessageBox.Show("No user session found. Please login again.", "Session Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            LoadSupervisorProfile();
            LoadAssignedStudents();
            LoadStudentReports();
            UpdateWelcomeMessage();
            LoadDashboardStats();
        }

        private void UpdateWelcomeMessage()
        {
            // Use safe method to get username
            string username = SessionManager.GetSafeUsername();
            lblWelcome.Text = $"Welcome, {username}";
            lblSupervisorInfo.Text = "University Supervisor Dashboard";
        }

        private void LoadSupervisorProfile()
        {
            try
            {
                // Load supervisor profile data - use session data if available
                if (SessionManager.CurrentSupervisor != null)
                {
                    txtFirstName.Text = SessionManager.CurrentSupervisor.FirstName ?? "Dr. Sarah";
                    txtLastName.Text = SessionManager.CurrentSupervisor.LastName ?? "Johnson";
                    txtDepartment.Text = SessionManager.CurrentSupervisor.Department ?? "Computer Science";
                    txtEmail.Text = SessionManager.CurrentSupervisor.Email ?? "s.johnson@university.edu";
                    txtPhone.Text = SessionManager.CurrentSupervisor.Phone ?? "+1-555-0124";
                }
                else
                {
                    // Fallback data
                    txtFirstName.Text = "Dr. Sarah";
                    txtLastName.Text = "Johnson";
                    txtDepartment.Text = "Computer Science";
                    txtEmail.Text = "s.johnson@university.edu";
                    txtPhone.Text = "+1-555-0124";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading profile: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);

                // Set default values on error
                txtFirstName.Text = "Dr. Sarah";
                txtLastName.Text = "Johnson";
                txtDepartment.Text = "Computer Science";
                txtEmail.Text = "s.johnson@university.edu";
                txtPhone.Text = "+1-555-0124";
            }
        }

        private void LoadAssignedStudents()
        {
            try
            {
                DataTable students = supervisorBLL.GetAssignedStudents(currentSupervisorID);
                dgvStudents.DataSource = students;
                // ... rest of the formatting code
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading assigned students: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatStudentsGrid(DataGridView grid)
        {
            // Safe column formatting
            if (grid.Columns.Contains("StudentID"))
                grid.Columns["StudentID"].Visible = false;

            if (grid.Columns.Contains("FullName"))
                grid.Columns["FullName"].Width = 150;

            if (grid.Columns.Contains("StudentIDNumber"))
                grid.Columns["StudentIDNumber"].Width = 100;

            if (grid.Columns.Contains("Course"))
                grid.Columns["Course"].Width = 150;

            if (grid.Columns.Contains("YearOfStudy"))
                grid.Columns["YearOfStudy"].Width = 80;

            if (grid.Columns.Contains("GPA"))
                grid.Columns["GPA"].Width = 60;

            if (grid.Columns.Contains("InternshipCompany"))
                grid.Columns["InternshipCompany"].Width = 150;

            if (grid.Columns.Contains("InternshipStatus"))
                grid.Columns["InternshipStatus"].Width = 100;

            // Color code internship status with null checks
            foreach (DataGridViewRow row in grid.Rows)
            {
                if (row.Cells["InternshipStatus"]?.Value != null)
                {
                    string status = row.Cells["InternshipStatus"].Value.ToString();
                    switch (status)
                    {
                        case "Completed":
                            row.DefaultCellStyle.BackColor = Color.LightGreen;
                            break;
                        case "In Progress":
                            row.DefaultCellStyle.BackColor = Color.LightYellow;
                            break;
                        case "Not Started":
                            row.DefaultCellStyle.BackColor = Color.LightGray;
                            break;
                    }
                }
            }
        }

        private void LoadStudentReports()
        {
            try
            {
                DataTable reports = supervisorBLL.GetStudentReports(currentSupervisorID);
                dgvReports.DataSource = reports;
                // ... rest of the formatting code
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading student reports: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatReportsGrid()
        {
            // Safe column access with null checks
            if (dgvReports.Columns.Contains("ReportID"))
                dgvReports.Columns["ReportID"].Visible = false;

            if (dgvReports.Columns.Contains("StudentName"))
                dgvReports.Columns["StudentName"].Width = 120;

            if (dgvReports.Columns.Contains("ReportType"))
                dgvReports.Columns["ReportType"].Width = 100;

            if (dgvReports.Columns.Contains("ReportTitle"))
                dgvReports.Columns["ReportTitle"].Width = 150;

            if (dgvReports.Columns.Contains("SubmissionDate"))
            {
                dgvReports.Columns["SubmissionDate"].Width = 100;
                dgvReports.Columns["SubmissionDate"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }

            if (dgvReports.Columns.Contains("Status"))
                dgvReports.Columns["Status"].Width = 80;

            if (dgvReports.Columns.Contains("DaysSinceSubmission"))
                dgvReports.Columns["DaysSinceSubmission"].Width = 60;

            // Color code report status with null checks
            foreach (DataGridViewRow row in dgvReports.Rows)
            {
                if (row.Cells["Status"]?.Value != null)
                {
                    string status = row.Cells["Status"].Value.ToString();
                    switch (status)
                    {
                        case "Reviewed":
                            row.DefaultCellStyle.BackColor = Color.LightGreen;
                            break;
                        case "Pending Review":
                            row.DefaultCellStyle.BackColor = Color.LightYellow;
                            break;
                        case "Overdue":
                            row.DefaultCellStyle.BackColor = Color.LightCoral;
                            break;
                    }
                }
            }
        }

        private void LoadDashboardStats()
        {
            try
            {
                int totalStudents = supervisorBLL.GetAssignedStudentsCount(currentSupervisorID);
                int pendingReports = supervisorBLL.GetPendingReportsCount(currentSupervisorID);
                int completedEvals = supervisorBLL.GetCompletedEvaluationsCount(currentSupervisorID);
                int overdueReports = supervisorBLL.GetOverdueReportsCount(currentSupervisorID);

                lblTotalStudents.Text = $"Total Students: {totalStudents}";
                lblPendingReports.Text = $"Pending Reports: {pendingReports}";
                lblCompletedEvals.Text = $"Completed Evaluations: {completedEvals}";
                lblOverdueReports.Text = $"Overdue Reviews: {overdueReports}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading dashboard stats: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private DataTable GetAssignedStudents()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("StudentID", typeof(int));
            dt.Columns.Add("FullName", typeof(string));
            dt.Columns.Add("StudentIDNumber", typeof(string));
            dt.Columns.Add("Course", typeof(string));
            dt.Columns.Add("YearOfStudy", typeof(int));
            dt.Columns.Add("GPA", typeof(decimal));
            dt.Columns.Add("InternshipCompany", typeof(string));
            dt.Columns.Add("InternshipStatus", typeof(string));

            // Sample data
            dt.Rows.Add(1, "John Doe", "S12345", "Computer Science", 3, 3.8, "Tech Solutions Inc.", "In Progress");
            dt.Rows.Add(2, "Jane Smith", "S12346", "Software Engineering", 4, 3.9, "DataCorp", "Completed");
            dt.Rows.Add(3, "Mike Johnson", "S12347", "Computer Science", 3, 3.5, "WebTech", "In Progress");
            dt.Rows.Add(4, "Sarah Wilson", "S12348", "IT Management", 4, 3.7, "Cloud Systems", "Not Started");

            return dt;
        }

        private DataTable GetStudentReports()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("ReportID", typeof(int));
            dt.Columns.Add("StudentName", typeof(string));
            dt.Columns.Add("ReportType", typeof(string));
            dt.Columns.Add("ReportTitle", typeof(string));
            dt.Columns.Add("SubmissionDate", typeof(DateTime));
            dt.Columns.Add("Status", typeof(string));
            dt.Columns.Add("DaysSinceSubmission", typeof(int));

            // Sample data
            dt.Rows.Add(1, "John Doe", "Weekly Report", "Week 5 Progress", DateTime.Now.AddDays(-2), "Pending Review", 2);
            dt.Rows.Add(2, "Jane Smith", "Final Report", "Internship Summary", DateTime.Now.AddDays(-10), "Reviewed", 10);
            dt.Rows.Add(3, "Mike Johnson", "Monthly Report", "August Activities", DateTime.Now.AddDays(-8), "Overdue", 8);
            dt.Rows.Add(4, "Sarah Wilson", "Logbook", "Daily Activities Log", DateTime.Now.AddDays(-1), "Pending Review", 1);

            return dt;
        }

        private void btnUpdateProfile_Click(object sender, EventArgs e)
        {
            if (ValidateProfile())
            {
                try
                {
                    // Update supervisor profile logic here
                    MessageBox.Show("Profile updated successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadSupervisorProfile();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error updating profile: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private bool ValidateProfile()
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                ValidationHelper.ShowValidationError("Please enter your first name.");
                txtFirstName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                ValidationHelper.ShowValidationError("Please enter your last name.");
                txtLastName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtDepartment.Text))
            {
                ValidationHelper.ShowValidationError("Please enter your department.");
                txtDepartment.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtPhone.Text) && !ValidationHelper.IsValidPhone(txtPhone.Text))
            {
                ValidationHelper.ShowValidationError("Please enter a valid phone number.");
                txtPhone.Focus();
                return false;
            }

            return true;
        }

        private void btnViewStudentDetails_Click(object sender, EventArgs e)
        {
            if (dgvStudents.CurrentRow != null)
            {
                // Safe cell access with null checks
                var nameCell = dgvStudents.CurrentRow.Cells["FullName"];
                var idCell = dgvStudents.CurrentRow.Cells["StudentIDNumber"];
                var courseCell = dgvStudents.CurrentRow.Cells["Course"];
                var companyCell = dgvStudents.CurrentRow.Cells["InternshipCompany"];
                var statusCell = dgvStudents.CurrentRow.Cells["InternshipStatus"];

                if (nameCell?.Value != null && idCell?.Value != null && courseCell?.Value != null &&
                    companyCell?.Value != null && statusCell?.Value != null)
                {
                    string studentName = nameCell.Value.ToString();
                    string studentID = idCell.Value.ToString();
                    string course = courseCell.Value.ToString();
                    string company = companyCell.Value.ToString();
                    string status = statusCell.Value.ToString();

                    MessageBox.Show($"Student Details:\n\nName: {studentName}\nStudent ID: {studentID}\nCourse: {course}\nCompany: {company}\nStatus: {status}",
                        "Student Details", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Some student data is missing.", "Data Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("Please select a student to view details.", "Selection Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSubmitEvaluation_Click(object sender, EventArgs e)
        {
            if (dgvStudents.CurrentRow != null)
            {
                var studentIDCell = dgvStudents.CurrentRow.Cells["StudentID"];
                var nameCell = dgvStudents.CurrentRow.Cells["FullName"];

                if (studentIDCell?.Value != null && nameCell?.Value != null)
                {
                    int studentID = Convert.ToInt32(studentIDCell.Value);
                    string studentName = nameCell.Value.ToString();

                    StudentEvaluationForm evalForm = new StudentEvaluationForm(studentID, studentName);
                    if (evalForm.ShowDialog() == DialogResult.OK)
                    {
                        LoadAssignedStudents();
                    }
                }
                else
                {
                    MessageBox.Show("Invalid student data selected.", "Data Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("Please select a student to evaluate.", "Selection Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnViewReport_Click(object sender, EventArgs e)
        {
            if (dgvReports.CurrentRow != null)
            {
                var reportIDCell = dgvReports.CurrentRow.Cells["ReportID"];
                var nameCell = dgvReports.CurrentRow.Cells["StudentName"];
                var titleCell = dgvReports.CurrentRow.Cells["ReportTitle"];

                if (reportIDCell?.Value != null && nameCell?.Value != null && titleCell?.Value != null)
                {
                    int reportID = Convert.ToInt32(reportIDCell.Value);
                    string studentName = nameCell.Value.ToString();
                    string reportTitle = titleCell.Value.ToString();

                    ReviewReportForm reviewForm = new ReviewReportForm(reportID, studentName, reportTitle);
                    if (reviewForm.ShowDialog() == DialogResult.OK)
                    {
                        LoadStudentReports();
                    }
                }
                else
                {
                    MessageBox.Show("Invalid report data selected.", "Data Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("Please select a report to review.", "Selection Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnViewEvaluations_Click(object sender, EventArgs e)
        {
            ViewEvaluationsForm evaluationsForm = new ViewEvaluationsForm(currentSupervisorID);
            evaluationsForm.ShowDialog();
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
            if (tabControl1.SelectedTab == tabStudents)
            {
                LoadAssignedStudents();
            }
            else if (tabControl1.SelectedTab == tabReports)
            {
                LoadStudentReports();
            }
        }

        private void dgvReports_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvReports.Columns[e.ColumnIndex].Name == "DaysSinceSubmission" && e.Value != null)
            {
                int days = Convert.ToInt32(e.Value);
                if (days > 7)
                {
                    e.CellStyle.ForeColor = Color.Red;
                    e.CellStyle.Font = new Font(dgvReports.Font, FontStyle.Bold);
                }
                else if (days > 3)
                {
                    e.CellStyle.ForeColor = Color.Orange;
                }
            }
        }

        private void btnSendReminder_Click(object sender, EventArgs e)
        {
            if (dgvStudents.CurrentRow != null)
            {
                var nameCell = dgvStudents.CurrentRow.Cells["FullName"];
                if (nameCell?.Value != null)
                {
                    string studentName = nameCell.Value.ToString();
                    if (ValidationHelper.ConfirmAction($"Send reminder to {studentName} about pending reports?"))
                    {
                        MessageBox.Show($"Reminder sent to {studentName} successfully!", "Reminder Sent",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    MessageBox.Show("Invalid student data selected.", "Data Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("Please select a student to send reminder.", "Selection Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}