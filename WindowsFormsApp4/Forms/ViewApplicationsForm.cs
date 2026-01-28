using System;
using System.Drawing;
using System.Windows.Forms;
using InternshipTrackerSystem.BLL;
using System.Data;

namespace InternshipTrackerSystem.Forms
{
    public partial class ViewApplicationsForm : Form
    {
        private int offerID;
        private string offerTitle;
        private CompanyBLL companyBLL;

        public ViewApplicationsForm(int offerID, string offerTitle)
        {
            InitializeComponent();
            this.offerID = offerID;
            this.offerTitle = offerTitle;
            companyBLL = new CompanyBLL();
            this.StartPosition = FormStartPosition.CenterParent;
        }

        private void ViewApplicationsForm_Load(object sender, EventArgs e)
        {
            lblOfferTitle.Text = offerTitle;
            LoadApplications();
        }

        private void LoadApplications()
        {
            try
            {
                DataTable applications = companyBLL.GetApplicationsForOffer(offerID);
                dgvApplications.DataSource = applications;

                // Format the grid
                if (dgvApplications.Columns.Count > 0)
                {
                    dgvApplications.Columns["ApplicationID"].Visible = false;
                    dgvApplications.Columns["FirstName"].Width = 100;
                    dgvApplications.Columns["LastName"].Width = 100;
                    dgvApplications.Columns["StudentIDNumber"].Width = 100;
                    dgvApplications.Columns["Course"].Width = 150;
                    dgvApplications.Columns["ApplicationDate"].Width = 100;
                    dgvApplications.Columns["ApplicationDate"].DefaultCellStyle.Format = "dd/MM/yyyy";
                    dgvApplications.Columns["Status"].Width = 80;
                    dgvApplications.Columns["CoverLetter"].Width = 200;

                    // Color code status
                    foreach (DataGridViewRow row in dgvApplications.Rows)
                    {
                        if (row.Cells["Status"].Value != null)
                        {
                            string status = row.Cells["Status"].Value.ToString();
                            switch (status)
                            {
                                case "Accepted":
                                    row.DefaultCellStyle.BackColor = Color.LightGreen;
                                    break;
                                case "Rejected":
                                    row.DefaultCellStyle.BackColor = Color.LightCoral;
                                    break;
                                case "Pending":
                                    row.DefaultCellStyle.BackColor = Color.LightYellow;
                                    break;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading applications: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAccept_Click(object sender, EventArgs e)
        {
            ProcessApplication("accept");
        }

        private void btnReject_Click(object sender, EventArgs e)
        {
            ProcessApplication("reject");
        }

        private void ProcessApplication(string action)
        {
            if (dgvApplications.CurrentRow != null)
            {
                int applicationID = Convert.ToInt32(dgvApplications.CurrentRow.Cells["ApplicationID"].Value);
                string studentName = $"{dgvApplications.CurrentRow.Cells["FirstName"].Value} {dgvApplications.CurrentRow.Cells["LastName"].Value}";
                string currentStatus = dgvApplications.CurrentRow.Cells["Status"].Value.ToString();

                if (currentStatus != "Pending")
                {
                    MessageBox.Show($"This application has already been {currentStatus.ToLower()}.", "Already Processed",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string actionText = action == "accept" ? "accept" : "reject";
                if (MessageBox.Show($"Are you sure you want to {actionText} {studentName}'s application?",
                    $"Confirm {actionText.ToTitleCase()}", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        bool success = companyBLL.ProcessApplication(applicationID, action);
                        if (success)
                        {
                            MessageBox.Show($"Application {actionText}ed successfully!", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadApplications();
                        }
                        else
                        {
                            MessageBox.Show($"Failed to {actionText} application.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error processing application: {ex.Message}", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select an application to process.", "Selection Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnViewCoverLetter_Click(object sender, EventArgs e)
        {
            if (dgvApplications.CurrentRow != null)
            {
                string coverLetter = dgvApplications.CurrentRow.Cells["CoverLetter"].Value?.ToString();
                string studentName = $"{dgvApplications.CurrentRow.Cells["FirstName"].Value} {dgvApplications.CurrentRow.Cells["LastName"].Value}";

                if (string.IsNullOrWhiteSpace(coverLetter))
                {
                    MessageBox.Show("No cover letter available for this application.", "No Cover Letter",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show($"Cover Letter from {studentName}:\n\n{coverLetter}", "Cover Letter",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Please select an application to view cover letter.", "Selection Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnViewStudentProfile_Click(object sender, EventArgs e)
        {
            if (dgvApplications.CurrentRow != null)
            {
                string studentName = $"{dgvApplications.CurrentRow.Cells["FirstName"].Value} {dgvApplications.CurrentRow.Cells["LastName"].Value}";
                string studentID = dgvApplications.CurrentRow.Cells["StudentIDNumber"].Value.ToString();
                string course = dgvApplications.CurrentRow.Cells["Course"].Value.ToString();

                MessageBox.Show($"Student Profile:\n\nName: {studentName}\nStudent ID: {studentID}\nCourse: {course}",
                    "Student Profile", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Please select an application to view student profile.", "Selection Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            // Implement search functionality
            string searchText = txtSearch.Text.ToLower();
            foreach (DataGridViewRow row in dgvApplications.Rows)
            {
                string studentName = $"{row.Cells["FirstName"].Value} {row.Cells["LastName"].Value}".ToLower();
                string studentID = row.Cells["StudentIDNumber"].Value.ToString().ToLower();
                string course = row.Cells["Course"].Value.ToString().ToLower();

                bool visible = studentName.Contains(searchText) || studentID.Contains(searchText) || course.Contains(searchText);
                row.Visible = visible;
            }
        }
    }

    public static class StringExtensions
    {
        public static string ToTitleCase(this string str)
        {
            if (string.IsNullOrEmpty(str))
                return str;
            return char.ToUpper(str[0]) + str.Substring(1).ToLower();
        }
    }
}