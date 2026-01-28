using System;
using System.Drawing;
using System.Windows.Forms;
using InternshipTrackerSystem.Utilities;

namespace InternshipTrackerSystem.Forms
{
    public partial class StudentEvaluationForm : Form
    {
        private int studentID;
        private string studentName;

        public StudentEvaluationForm(int studentID, string studentName)
        {
            InitializeComponent();
            this.studentID = studentID;
            this.studentName = studentName;
            this.StartPosition = FormStartPosition.CenterParent;
        }

        private void StudentEvaluationForm_Load(object sender, EventArgs e)
        {
            lblStudentName.Text = studentName;
            lblEvaluationDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (ValidateEvaluation())
            {
                try
                {
                    // Save evaluation logic here
                    int technicalSkills = GetSelectedRating(grpTechnicalSkills);
                    int communicationSkills = GetSelectedRating(grpCommunicationSkills);
                    int punctuality = GetSelectedRating(grpPunctuality);
                    int overallPerformance = GetSelectedRating(grpOverallPerformance);
                    string comments = txtComments.Text.Trim();

                    MessageBox.Show("Evaluation submitted successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error submitting evaluation: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private bool ValidateEvaluation()
        {
            if (GetSelectedRating(grpTechnicalSkills) == 0)
            {
                ValidationHelper.ShowValidationError("Please rate technical skills.");
                return false;
            }

            if (GetSelectedRating(grpCommunicationSkills) == 0)
            {
                ValidationHelper.ShowValidationError("Please rate communication skills.");
                return false;
            }

            if (GetSelectedRating(grpPunctuality) == 0)
            {
                ValidationHelper.ShowValidationError("Please rate punctuality.");
                return false;
            }

            if (GetSelectedRating(grpOverallPerformance) == 0)
            {
                ValidationHelper.ShowValidationError("Please rate overall performance.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtComments.Text))
            {
                ValidationHelper.ShowValidationError("Please provide comments for the evaluation.");
                txtComments.Focus();
                return false;
            }

            return true;
        }

        private int GetSelectedRating(GroupBox groupBox)
        {
            foreach (Control control in groupBox.Controls)
            {
                if (control is RadioButton radioButton && radioButton.Checked)
                {
                    return int.Parse(radioButton.Tag.ToString());
                }
            }
            return 0;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void UpdateOverallRating()
        {
            int technical = GetSelectedRating(grpTechnicalSkills);
            int communication = GetSelectedRating(grpCommunicationSkills);
            int punctuality = GetSelectedRating(grpPunctuality);

            if (technical > 0 && communication > 0 && punctuality > 0)
            {
                double average = (technical + communication + punctuality) / 3.0;
                int overall = (int)Math.Round(average);

                // Set the corresponding radio button
                string radioButtonName = "radioOverall" + overall;
                foreach (Control control in grpOverallPerformance.Controls)
                {
                    if (control is RadioButton radioButton && radioButton.Name == radioButtonName)
                    {
                        radioButton.Checked = true;
                        break;
                    }
                }
            }
        }

        private void TechnicalSkill_CheckedChanged(object sender, EventArgs e)
        {
            UpdateOverallRating();
        }

        private void CommunicationSkill_CheckedChanged(object sender, EventArgs e)
        {
            UpdateOverallRating();
        }

        private void Punctuality_CheckedChanged(object sender, EventArgs e)
        {
            UpdateOverallRating();
        }

        private void txtComments_TextChanged(object sender, EventArgs e)
        {
            lblCommentLength.Text = $"{txtComments.Text.Length}/500 characters";
        }
    }
}