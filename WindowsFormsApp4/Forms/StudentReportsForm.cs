using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data;

namespace InternshipTrackerSystem.Forms
{
    public partial class StudentReportsForm : Form
    {
        public StudentReportsForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterParent;

            // Use DataBindingComplete event to ensure columns are loaded before formatting
            dgvReports.DataBindingComplete += DgvReports_DataBindingComplete;
            LoadStudentReports();
        }

        private void DgvReports_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            FormatReportsGrid();
        }

        private void LoadStudentReports()
        {
            try
            {
                // Sample data - replace with actual data from database
                DataTable dt = new DataTable();
                dt.Columns.Add("ReportID", typeof(int));
                dt.Columns.Add("ReportType", typeof(string));
                dt.Columns.Add("ReportTitle", typeof(string));
                dt.Columns.Add("SubmissionDate", typeof(DateTime));
                dt.Columns.Add("SupervisorFeedback", typeof(string));
                dt.Columns.Add("Status", typeof(string));

                // Add sample data
                dt.Rows.Add(1, "Weekly Report", "Week 1 Progress", DateTime.Now.AddDays(-7), "Good progress, keep it up!", "Reviewed");
                dt.Rows.Add(2, "Logbook Entry", "Daily Activities", DateTime.Now.AddDays(-3), "Waiting for review", "Pending");
                dt.Rows.Add(3, "Monthly Report", "January Summary", DateTime.Now.AddDays(-10), "Excellent work!", "Reviewed");

                dgvReports.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading reports: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatReportsGrid()
        {
            try
            {
                // Check if DataGridView and columns are properly initialized
                if (dgvReports == null || dgvReports.Columns == null || dgvReports.Columns.Count == 0)
                {
                    Console.WriteLine("DataGridView columns not initialized yet");
                    return;
                }

                // Safe column formatting with null checks
                if (dgvReports.Columns.Contains("ReportID"))
                    dgvReports.Columns["ReportID"].Visible = false;

                if (dgvReports.Columns.Contains("ReportType"))
                    dgvReports.Columns["ReportType"].Width = 120;

                if (dgvReports.Columns.Contains("ReportTitle"))
                    dgvReports.Columns["ReportTitle"].Width = 200;

                if (dgvReports.Columns.Contains("SubmissionDate"))
                {
                    dgvReports.Columns["SubmissionDate"].Width = 100;
                    dgvReports.Columns["SubmissionDate"].DefaultCellStyle.Format = "dd/MM/yyyy";
                }

                if (dgvReports.Columns.Contains("SupervisorFeedback"))
                    dgvReports.Columns["SupervisorFeedback"].Width = 200;

                if (dgvReports.Columns.Contains("Status"))
                    dgvReports.Columns["Status"].Width = 80;

                // Color code status with null checks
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
                            case "Pending":
                                row.DefaultCellStyle.BackColor = Color.LightYellow;
                                break;
                            case "Rejected":
                                row.DefaultCellStyle.BackColor = Color.LightCoral;
                                break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error formatting reports grid: {ex.Message}");
            }
        }

        private void btnViewReport_Click(object sender, EventArgs e)
        {
            if (dgvReports.CurrentRow != null)
            {
                // Safe cell access with null checks
                var titleCell = dgvReports.CurrentRow.Cells["ReportTitle"];
                var typeCell = dgvReports.CurrentRow.Cells["ReportType"];
                var feedbackCell = dgvReports.CurrentRow.Cells["SupervisorFeedback"];

                if (titleCell?.Value != null && typeCell?.Value != null && feedbackCell?.Value != null)
                {
                    string reportTitle = titleCell.Value.ToString();
                    string reportType = typeCell.Value.ToString();
                    string feedback = feedbackCell.Value.ToString();

                    MessageBox.Show($"Report: {reportTitle}\nType: {reportType}\n\nSupervisor Feedback:\n{feedback}",
                        "Report Details", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Some report data is missing or invalid.", "Data Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("Please select a report to view.", "Selection Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDownload_Click(object sender, EventArgs e)
        {
            if (dgvReports.CurrentRow != null)
            {
                var titleCell = dgvReports.CurrentRow.Cells["ReportTitle"];
                if (titleCell?.Value != null)
                {
                    string reportTitle = titleCell.Value.ToString();
                    MessageBox.Show($"Downloading report: {reportTitle}", "Download",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Invalid report data selected.", "Data Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("Please select a report to download.", "Selection Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvReports_SelectionChanged(object sender, EventArgs e)
        {
            // Update button states based on selection
            bool hasSelection = dgvReports.CurrentRow != null;
            btnViewReport.Enabled = hasSelection;
            btnDownload.Enabled = hasSelection;
        }
    }
}