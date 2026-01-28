using System;
using System.Drawing;
using System.Windows.Forms;
using InternshipTrackerSystem.Utilities;
using InternshipTrackerSystem.BLL;

namespace InternshipTrackerSystem.Forms
{
    public partial class ApplyForInternshipForm : Form
    {
        private int offerID;
        private string internshipTitle;
        private string companyName;
        private StudentBLL studentBLL;

        public ApplyForInternshipForm(int offerID, string title, string company)
        {
            InitializeComponent();
            this.offerID = offerID;
            this.internshipTitle = title;
            this.companyName = company;
            studentBLL = new StudentBLL();
            this.StartPosition = FormStartPosition.CenterParent;
        }

        private void ApplyForInternshipForm_Load(object sender, EventArgs e)
        {
            lblInternshipTitle.Text = internshipTitle;
            lblCompanyName.Text = companyName;
            lblApplicationDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
            lblStudentName.Text = $"{SessionManager.CurrentStudent.FirstName} {SessionManager.CurrentStudent.LastName}";
            lblStudentID.Text = SessionManager.CurrentStudent.StudentIDNumber;
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            string coverLetter = txtCoverLetter.Text.Trim();

            if (ValidateApplication(coverLetter))
            {
                try
                {
                    bool success = studentBLL.ApplyForInternship(
                        SessionManager.CurrentStudent.StudentID,
                        offerID,
                        coverLetter
                    );

                    if (success)
                    {
                        MessageBox.Show("Application submitted successfully!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Failed to submit application. You may have already applied for this internship.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error submitting application: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private bool ValidateApplication(string coverLetter)
        {
            if (string.IsNullOrWhiteSpace(coverLetter))
            {
                ValidationHelper.ShowValidationError("Please write a cover letter for your application.");
                txtCoverLetter.Focus();
                return false;
            }

            if (coverLetter.Length < 50)
            {
                ValidationHelper.ShowValidationError("Cover letter should be at least 50 characters long.");
                txtCoverLetter.Focus();
                return false;
            }

            return true;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtCoverLetter_TextChanged(object sender, EventArgs e)
        {
            lblCharacterCount.Text = $"{txtCoverLetter.Text.Length}/1000 characters";
        }
    }
}