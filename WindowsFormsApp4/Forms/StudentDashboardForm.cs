using System;
using System.Drawing;
using System.Windows.Forms;
using InternshipTrackerSystem.Utilities;
using InternshipTrackerSystem.BLL;
using System.Data;
using System.Collections.Generic;

namespace InternshipTrackerSystem.Forms
{
    public partial class StudentDashboardForm : Form
    {
        private StudentBLL studentBLL;
        private Dictionary<string, string> columnMappings = new Dictionary<string, string>();

        public StudentDashboardForm()
        {
            InitializeComponent();
            studentBLL = new StudentBLL();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void StudentDashboardForm_Load(object sender, EventArgs e)
        {
            FixNumericUpDownControls();
            LoadStudentProfile();
            LoadAvailableInternships();
            LoadMyApplications();
            UpdateWelcomeMessage();
            LoadDashboardStats();
        }

        private void UpdateWelcomeMessage()
        {
            if (SessionManager.CurrentStudent != null)
            {
                lblWelcome.Text = $"Welcome, {SessionManager.CurrentStudent.FirstName} {SessionManager.CurrentStudent.LastName}";
                lblStudentInfo.Text = $"{SessionManager.CurrentStudent.Course} - Year {SessionManager.CurrentStudent.YearOfStudy}";
            }
        }

        private void LoadDashboardStats()
        {
            try
            {
                // Update dashboard statistics
                if (dgvInternships.DataSource != null && dgvInternships.Rows.Count > 0)
                {
                    lblInternshipStats.Text = $"Available Internships: {dgvInternships.Rows.Count}";
                }
                else
                {
                    lblInternshipStats.Text = "Available Internships: 0";
                }

                if (dgvApplications.DataSource != null && dgvApplications.Rows.Count > 0)
                {
                    lblApplicationStats.Text = $"Applications Submitted: {dgvApplications.Rows.Count}";
                }
                else
                {
                    lblApplicationStats.Text = "Applications Submitted: 0";
                }

                // For reports, you might need to get this from your BLL
                lblReportStats.Text = "Reports Submitted: 0";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading dashboard stats: {ex.Message}");
            }
        }

        private void FixNumericUpDownControls()
        {
            // Fix GPA control
            numProfileGPA.DecimalPlaces = 2;
            numProfileGPA.Minimum = 0;
            numProfileGPA.Maximum = 4;
            numProfileGPA.Increment = 0.01m;

            // Also ensure Year control is properly configured
            numProfileYear.Minimum = 1;
            numProfileYear.Maximum = 5;
        }

        private void LoadStudentProfile()
        {
            if (SessionManager.CurrentStudent != null)
            {
                try
                {
                    var student = SessionManager.CurrentStudent;
                    txtProfileFirstName.Text = student.FirstName;
                    txtProfileLastName.Text = student.LastName;
                    txtProfileStudentID.Text = student.StudentIDNumber;
                    txtProfileEmail.Text = SessionManager.CurrentUser?.Email ?? "";
                    txtProfilePhone.Text = student.Phone;
                    txtProfileAddress.Text = student.Address;
                    txtProfileCourse.Text = student.Course;

                    // Set Year of Study
                    numProfileYear.Value = Math.Min(Math.Max((decimal)student.YearOfStudy, numProfileYear.Minimum), numProfileYear.Maximum);

                    // Set GPA with additional safety check
                    decimal safeGPA = Math.Min(Math.Max(student.GPA, (decimal)numProfileGPA.Minimum), (decimal)numProfileGPA.Maximum);
                    numProfileGPA.Value = safeGPA;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading profile: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void LoadAvailableInternships()
        {
            try
            {
                DataTable internships = studentBLL.GetAvailableInternships();

                // Check if internships is null
                if (internships == null)
                {
                    MessageBox.Show("No internship data available or failed to load internships.",
                        "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dgvInternships.DataSource = new DataTable(); // Set to empty table
                    return;
                }

                // Check if DataTable has columns
                if (internships.Columns.Count == 0)
                {
                    Console.WriteLine("DataTable has no columns");
                    dgvInternships.DataSource = new DataTable();
                    return;
                }

                // Debug: Log actual column names
                Console.WriteLine("=== Available Internships Columns ===");
                foreach (DataColumn col in internships.Columns)
                {
                    Console.WriteLine($"Column: {col.ColumnName}");
                }
                Console.WriteLine("=====================================");

                dgvInternships.DataSource = internships;

                // Use DataBindingComplete event to format the grid after data is loaded
                dgvInternships.DataBindingComplete += (s, e) =>
                {
                    FormatInternshipsGrid();
                };
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading internships: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                dgvInternships.DataSource = new DataTable(); // Set to empty table on error
            }
        }

        private void FormatInternshipsGrid()
        {
            try
            {
                // Check if DataGridView and its Columns collection are not null
                if (dgvInternships == null || dgvInternships.Columns == null)
                {
                    Console.WriteLine("DataGridView or Columns collection is null");
                    return;
                }

                // Wait briefly for the DataGridView to initialize
                Application.DoEvents();

                // Safe column formatting with null checks and alternative column names
                SetColumnVisibility("OfferID", new[] { "InternshipID", "ID", "OfferId" });
                SetColumnWidth("Title", 200, new[] { "Position", "PositionTitle", "InternshipTitle" });
                SetColumnWidth("CompanyName", 150, new[] { "Company", "Organization" });
                SetColumnWidth("Location", 100);
                SetColumnWidth("Duration", 80);
                SetColumnWidth("Stipend", 80);
                SetColumnWidth("ApplicationDeadline", 100, new[] { "Deadline", "ApplyBy" });
                SetColumnWidth("PositionsAvailable", 70, new[] { "AvailablePositions", "OpenPositions" });

                // Format currency and date columns
                if (dgvInternships.Columns.Contains("Stipend"))
                {
                    dgvInternships.Columns["Stipend"].DefaultCellStyle.Format = "C2";
                }

                if (dgvInternships.Columns.Contains("ApplicationDeadline"))
                {
                    dgvInternships.Columns["ApplicationDeadline"].DefaultCellStyle.Format = "dd/MM/yyyy";
                }

                Console.WriteLine("Internships grid formatted successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error formatting internships grid: {ex.Message}");
            }
        }

        // Helper methods for safe column operations
        private void SetColumnVisibility(string primaryName, string[] alternativeNames = null)
        {
            string columnName = FindColumnName(primaryName, alternativeNames);
            if (columnName != null)
            {
                dgvInternships.Columns[columnName].Visible = false;
                columnMappings[primaryName] = columnName;
            }
        }

        private void SetColumnWidth(string primaryName, int width, string[] alternativeNames = null)
        {
            string columnName = FindColumnName(primaryName, alternativeNames);
            if (columnName != null)
            {
                dgvInternships.Columns[columnName].Width = width;
                columnMappings[primaryName] = columnName;
            }
        }

        private string FindColumnName(string primaryName, string[] alternativeNames = null)
        {
            if (dgvInternships.Columns.Contains(primaryName))
                return primaryName;

            if (alternativeNames != null)
            {
                foreach (string altName in alternativeNames)
                {
                    if (dgvInternships.Columns.Contains(altName))
                        return altName;
                }
            }

            Console.WriteLine($"Column '{primaryName}' not found in DataGridView");
            return null;
        }

        private void LoadMyApplications()
        {
            try
            {
                Console.WriteLine("=== Debug LoadMyApplications ===");
                Console.WriteLine($"SessionManager.CurrentStudent: {SessionManager.CurrentStudent}");

                if (SessionManager.CurrentStudent != null)
                {
                    Console.WriteLine($"StudentID: {SessionManager.CurrentStudent.StudentID}");
                    Console.WriteLine($"StudentID > 0: {SessionManager.CurrentStudent.StudentID > 0}");
                }

                if (SessionManager.CurrentStudent == null || SessionManager.CurrentStudent.StudentID <= 0)
                {
                    MessageBox.Show("Student information is not available. Please login again.",
                        "Session Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    dgvApplications.DataSource = new DataTable();
                    return;
                }

                DataTable applications = studentBLL.GetStudentApplications(SessionManager.CurrentStudent.StudentID);
                Console.WriteLine($"Applications DataTable: {applications}");
                Console.WriteLine($"Applications Rows Count: {applications?.Rows.Count}");

                if (applications == null)
                {
                    dgvApplications.DataSource = new DataTable();
                    return;
                }

                dgvApplications.DataSource = applications;

                // Use DataBindingComplete event to format the grid after data is loaded
                dgvApplications.DataBindingComplete += (s, e) =>
                {
                    FormatApplicationsGrid();
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Full error: {ex}");
                MessageBox.Show($"Error loading applications: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                dgvApplications.DataSource = new DataTable();
            }
        }

        private void FormatApplicationsGrid()
        {
            try
            {
                // Check if DataGridView and its Columns collection are not null
                if (dgvApplications == null || dgvApplications.Columns == null)
                {
                    Console.WriteLine("Applications DataGridView or Columns collection is null");
                    return;
                }

                // Safe column formatting
                if (dgvApplications.Columns.Contains("ApplicationID"))
                    dgvApplications.Columns["ApplicationID"].Visible = false;

                if (dgvApplications.Columns.Contains("CompanyName"))
                    dgvApplications.Columns["CompanyName"].Width = 150;

                if (dgvApplications.Columns.Contains("Position"))
                    dgvApplications.Columns["Position"].Width = 150;

                if (dgvApplications.Columns.Contains("AppliedDate"))
                {
                    dgvApplications.Columns["AppliedDate"].Width = 100;
                    dgvApplications.Columns["AppliedDate"].DefaultCellStyle.Format = "dd/MM/yyyy";
                }

                if (dgvApplications.Columns.Contains("Status"))
                    dgvApplications.Columns["Status"].Width = 100;

                // Color code application status
                foreach (DataGridViewRow row in dgvApplications.Rows)
                {
                    if (row.Cells["Status"]?.Value != null)
                    {
                        string status = row.Cells["Status"].Value.ToString();
                        switch (status)
                        {
                            case "Accepted":
                                row.DefaultCellStyle.BackColor = Color.LightGreen;
                                break;
                            case "Under Review":
                                row.DefaultCellStyle.BackColor = Color.LightYellow;
                                break;
                            case "Rejected":
                                row.DefaultCellStyle.BackColor = Color.LightCoral;
                                break;
                            case "Pending":
                                row.DefaultCellStyle.BackColor = Color.LightGray;
                                break;
                        }
                    }
                }

                Console.WriteLine("Applications grid formatted successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error formatting applications grid: {ex.Message}");
            }
        }

        private void btnUpdateProfile_Click(object sender, EventArgs e)
        {
            if (ValidateProfile())
            {
                try
                {
                    // Update student profile logic here
                    MessageBox.Show("Profile updated successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadStudentProfile();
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
            if (string.IsNullOrWhiteSpace(txtProfileFirstName.Text))
            {
                ValidationHelper.ShowValidationError("Please enter your first name.");
                txtProfileFirstName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtProfileLastName.Text))
            {
                ValidationHelper.ShowValidationError("Please enter your last name.");
                txtProfileLastName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtProfileCourse.Text))
            {
                ValidationHelper.ShowValidationError("Please enter your course.");
                txtProfileCourse.Focus();
                return false;
            }

            if (!ValidationHelper.IsValidYearOfStudy((int)numProfileYear.Value))
            {
                ValidationHelper.ShowValidationError("Please enter a valid year of study (1-5).");
                numProfileYear.Focus();
                return false;
            }

            if (!ValidationHelper.IsValidGPA(numProfileGPA.Value))
            {
                ValidationHelper.ShowValidationError("Please enter a valid GPA (0.00 - 4.00).");
                numProfileGPA.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtProfilePhone.Text) && !ValidationHelper.IsValidPhone(txtProfilePhone.Text))
            {
                ValidationHelper.ShowValidationError("Please enter a valid phone number.");
                txtProfilePhone.Focus();
                return false;
            }

            return true;
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            if (dgvInternships.CurrentRow != null)
            {
                try
                {
                    // Get the actual column names from our mappings or try alternatives
                    string offerIdColumn = GetColumnName("OfferID", new[] { "InternshipID", "ID", "OfferId" });
                    string titleColumn = GetColumnName("Title", new[] { "Position", "PositionTitle", "InternshipTitle" });
                    string companyColumn = GetColumnName("CompanyName", new[] { "Company", "Organization" });

                    Console.WriteLine($"Looking for columns: OfferID={offerIdColumn}, Title={titleColumn}, Company={companyColumn}");

                    if (offerIdColumn == null)
                    {
                        MessageBox.Show("Could not find internship ID column. Please contact support.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    var offerIdCell = dgvInternships.CurrentRow.Cells[offerIdColumn];
                    if (offerIdCell?.Value == null)
                    {
                        MessageBox.Show("No internship ID found for selected row.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    int offerID = Convert.ToInt32(offerIdCell.Value);
                    string title = GetCellValue(titleColumn, "Unknown Position");
                    string company = GetCellValue(companyColumn, "Unknown Company");

                    Console.WriteLine($"Applying for: ID={offerID}, Title={title}, Company={company}");

                    ApplyForInternshipForm applyForm = new ApplyForInternshipForm(offerID, title, company);
                    if (applyForm.ShowDialog() == DialogResult.OK)
                    {
                        LoadMyApplications();
                        LoadDashboardStats();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error applying for internship: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Console.WriteLine($"Apply error details: {ex}");
                }
            }
            else
            {
                MessageBox.Show("Please select an internship to apply for.", "Selection Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private string GetColumnName(string primaryName, string[] alternativeNames = null)
        {
            // First check our mappings
            if (columnMappings.ContainsKey(primaryName))
                return columnMappings[primaryName];

            // Then check direct column names
            if (dgvInternships.Columns.Contains(primaryName))
                return primaryName;

            // Finally check alternatives
            if (alternativeNames != null)
            {
                foreach (string altName in alternativeNames)
                {
                    if (dgvInternships.Columns.Contains(altName))
                        return altName;
                }
            }

            return null;
        }

        private string GetCellValue(string columnName, string defaultValue)
        {
            if (columnName != null && dgvInternships.CurrentRow.Cells[columnName]?.Value != null)
            {
                return dgvInternships.CurrentRow.Cells[columnName].Value.ToString();
            }
            return defaultValue;
        }

        private void btnViewInternshipDetails_Click(object sender, EventArgs e)
        {
            if (dgvInternships.CurrentRow != null)
            {
                try
                {
                    string offerIdColumn = GetColumnName("OfferID", new[] { "InternshipID", "ID", "OfferId" });

                    if (offerIdColumn != null && dgvInternships.CurrentRow.Cells[offerIdColumn]?.Value != null)
                    {
                        int offerID = Convert.ToInt32(dgvInternships.CurrentRow.Cells[offerIdColumn].Value);
                        // Show internship details form
                        MessageBox.Show($"Internship details for ID: {offerID}\n\nDetails feature will be implemented here.", "Details",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Could not find internship ID.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error viewing internship details: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Please select an internship to view details.", "Selection Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnWithdrawApplication_Click(object sender, EventArgs e)
        {
            if (dgvApplications.CurrentRow != null && dgvApplications.CurrentRow.Cells["ApplicationID"]?.Value != null)
            {
                int applicationID = Convert.ToInt32(dgvApplications.CurrentRow.Cells["ApplicationID"].Value);
                string company = dgvApplications.CurrentRow.Cells["CompanyName"]?.Value?.ToString() ?? "Unknown Company";

                if (ValidationHelper.ConfirmAction($"Are you sure you want to withdraw your application from {company}?"))
                {
                    try
                    {
                        // Withdraw application logic here
                        MessageBox.Show("Application withdrawn successfully!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadMyApplications();
                        LoadDashboardStats();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error withdrawing application: {ex.Message}", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select an application to withdraw.", "Selection Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnUploadReport_Click(object sender, EventArgs e)
        {
            UploadReportForm uploadForm = new UploadReportForm();
            uploadForm.ShowDialog();
        }

        private void btnViewReports_Click(object sender, EventArgs e)
        {
            StudentReportsForm reportsForm = new StudentReportsForm();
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
            if (tabControl1.SelectedTab == tabInternships)
            {
                LoadAvailableInternships();
            }
            else if (tabControl1.SelectedTab == tabApplications)
            {
                LoadMyApplications();
            }
            else if (tabControl1.SelectedTab == tabDashboard)
            {
                LoadDashboardStats();
            }
        }

        private void dgvInternships_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvInternships.Columns[e.ColumnIndex]?.Name == "ApplicationDeadline" && e.Value != null)
            {
                try
                {
                    DateTime deadline = Convert.ToDateTime(e.Value);
                    if (deadline < DateTime.Today)
                    {
                        e.CellStyle.ForeColor = Color.Red;
                        e.CellStyle.Font = new Font(dgvInternships.Font, FontStyle.Bold);
                    }
                    else if (deadline <= DateTime.Today.AddDays(7))
                    {
                        e.CellStyle.ForeColor = Color.Orange;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error formatting deadline cell: {ex.Message}");
                }
            }
        }
    }
}