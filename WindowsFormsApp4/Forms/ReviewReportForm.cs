using System;
using System.Drawing;
using System.Windows.Forms;
using InternshipTrackerSystem.Utilities;

namespace InternshipTrackerSystem.Forms
{
    public partial class ReviewReportForm : Form
    {
        private int reportID;
        private string studentName;
        private string reportTitle;

        public ReviewReportForm(int reportID, string studentName, string reportTitle)
        {
            InitializeComponent();
            this.reportID = reportID;
            this.studentName = studentName;
            this.reportTitle = reportTitle;
            this.StartPosition = FormStartPosition.CenterParent;
        }

        private void ReviewReportForm_Load(object sender, EventArgs e)
        {
            lblStudentName.Text = studentName;
            lblReportTitle.Text = reportTitle;
            lblReviewDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
            LoadReportContent();
        }

        private void LoadReportContent()
        {
            // Load report content from database
            // This would come from database in real application
            txtReportContent.Text = "This is a sample report content. In the actual application, this would be loaded from the database.\n\n" +
                                   "The student has demonstrated good progress in their internship. They have successfully completed all assigned tasks and shown initiative in learning new technologies.\n\n" +
                                   "Key achievements:\n- Completed project ahead of schedule\n- Demonstrated excellent problem-solving skills\n- Showed good teamwork and communication";
        }

        private void btnSubmitFeedback_Click(object sender, EventArgs e)
        {
            if (ValidateFeedback())
            {
                try
                {
                    string feedback = txtFeedback.Text.Trim();
                    string status = chkApprove.Checked ? "Approved" : "Needs Revision";

                    // Save feedback logic here
                    MessageBox.Show("Feedback submitted successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error submitting feedback: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private bool ValidateFeedback()
        {
            if (string.IsNullOrWhiteSpace(txtFeedback.Text))
            {
                ValidationHelper.ShowValidationError("Please provide feedback for the report.");
                txtFeedback.Focus();
                return false;
            }

            if (!chkApprove.Checked && !chkNeedsRevision.Checked)
            {
                ValidationHelper.ShowValidationError("Please select an approval status.");
                return false;
            }

            return true;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void chkApprove_CheckedChanged(object sender, EventArgs e)
        {
            if (chkApprove.Checked)
            {
                chkNeedsRevision.Checked = false;
            }
        }

        private void chkNeedsRevision_CheckedChanged(object sender, EventArgs e)
        {
            if (chkNeedsRevision.Checked)
            {
                chkApprove.Checked = false;
            }
        }

        private void txtFeedback_TextChanged(object sender, EventArgs e)
        {
            lblFeedbackLength.Text = $"{txtFeedback.Text.Length}/1000 characters";
        }

        private void btnDownloadReport_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Download functionality would be implemented here.", "Download Report",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}