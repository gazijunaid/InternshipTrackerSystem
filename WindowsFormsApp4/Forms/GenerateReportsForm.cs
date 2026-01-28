using System;
using System.Drawing;
using System.Windows.Forms;
using InternshipTrackerSystem.Utilities;

namespace InternshipTrackerSystem.Forms
{
    public partial class GenerateReportsForm : Form
    {
        public GenerateReportsForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterParent;
        }

        private void GenerateReportsForm_Load(object sender, EventArgs e)
        {
            dtpStartDate.Value = DateTime.Today.AddMonths(-1);
            dtpEndDate.Value = DateTime.Today;
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            if (ValidateReportParameters())
            {
                try
                {
                    string reportType = cmbReportType.SelectedItem.ToString();
                    DateTime startDate = dtpStartDate.Value;
                    DateTime endDate = dtpEndDate.Value;
                    string format = cmbFormat.SelectedItem.ToString();

                    // Generate report logic here
                    string message = $"Report generated successfully!\n\n" +
                                   $"Type: {reportType}\n" +
                                   $"Period: {startDate:dd/MM/yyyy} to {endDate:dd/MM/yyyy}\n" +
                                   $"Format: {format}";

                    MessageBox.Show(message, "Report Generated",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Show preview or download option
                    if (MessageBox.Show("Would you like to download the report now?", "Download Report",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        // Download logic here
                        MessageBox.Show("Report download started!", "Download",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error generating report: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private bool ValidateReportParameters()
        {
            if (cmbReportType.SelectedItem == null)
            {
                ValidationHelper.ShowValidationError("Please select report type.");
                cmbReportType.Focus();
                return false;
            }

            if (dtpStartDate.Value > dtpEndDate.Value)
            {
                ValidationHelper.ShowValidationError("Start date cannot be after end date.");
                dtpStartDate.Focus();
                return false;
            }

            if (cmbFormat.SelectedItem == null)
            {
                ValidationHelper.ShowValidationError("Please select output format.");
                cmbFormat.Focus();
                return false;
            }

            return true;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmbReportType_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Enable/disable date filters based on report type
            if (cmbReportType.SelectedItem != null)
            {
                string reportType = cmbReportType.SelectedItem.ToString();
                bool enableDates = reportType != "Current System Status";
                dtpStartDate.Enabled = enableDates;
                dtpEndDate.Enabled = enableDates;
            }
        }

        private void btnQuickReport_Click(object sender, EventArgs e)
        {
            // Generate quick reports
            Button btn = (Button)sender;
            string reportType = btn.Tag.ToString();

            cmbReportType.SelectedItem = reportType;
            dtpStartDate.Value = DateTime.Today.AddMonths(-1);
            dtpEndDate.Value = DateTime.Today;
            cmbFormat.SelectedItem = "PDF";

            btnGenerate_Click(sender, e);
        }
    }
}