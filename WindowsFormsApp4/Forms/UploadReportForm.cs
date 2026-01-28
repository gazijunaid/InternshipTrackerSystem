using System;
using System.Drawing;
using System.Windows.Forms;
using InternshipTrackerSystem.Utilities;

namespace InternshipTrackerSystem.Forms
{
    public partial class UploadReportForm : Form
    {
        public UploadReportForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterParent;
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "PDF Files (*.pdf)|*.pdf|Word Documents (*.doc;*.docx)|*.doc;*.docx|Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
                openFileDialog.FilterIndex = 1;
                openFileDialog.RestoreDirectory = true;

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    txtFilePath.Text = openFileDialog.FileName;
                }
            }
        }

        private void btnUpload_Click(object sender, EventArgs e)
        {
            if (ValidateReport())
            {
                try
                {
                    // Upload report logic here
                    string reportType = cmbReportType.Text;
                    string title = txtReportTitle.Text;
                    string filePath = txtFilePath.Text;
                    string content = txtReportContent.Text;

                    MessageBox.Show("Report uploaded successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error uploading report: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private bool ValidateReport()
        {
            if (string.IsNullOrWhiteSpace(cmbReportType.Text))
            {
                ValidationHelper.ShowValidationError("Please select a report type.");
                cmbReportType.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtReportTitle.Text))
            {
                ValidationHelper.ShowValidationError("Please enter a report title.");
                txtReportTitle.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtReportContent.Text))
            {
                ValidationHelper.ShowValidationError("Please enter report content.");
                txtReportContent.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtFilePath.Text))
            {
                ValidationHelper.ShowValidationError("Please select a file to upload.");
                btnBrowse.Focus();
                return false;
            }

            return true;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtReportContent_TextChanged(object sender, EventArgs e)
        {
            lblContentLength.Text = $"{txtReportContent.Text.Length}/2000 characters";
        }
    }
}