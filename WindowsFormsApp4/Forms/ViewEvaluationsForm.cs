using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data;
using InternshipTrackerSystem.BLL;

namespace InternshipTrackerSystem.Forms
{
    public partial class ViewEvaluationsForm : Form
    {
        private int supervisorID;
        private SupervisorBLL supervisorBLL;

        public ViewEvaluationsForm(int supervisorID)
        {
            InitializeComponent();
            this.supervisorID = supervisorID;
            supervisorBLL = new SupervisorBLL();
            this.StartPosition = FormStartPosition.CenterParent;
        }

        private void ViewEvaluationsForm_Load(object sender, EventArgs e)
        {
            LoadEvaluations();
        }

        private void LoadEvaluations()
        {
            try
            {
                // Use the BLL to get evaluations from database
                DataTable evaluations = supervisorBLL.GetEvaluations(supervisorID);

                // Check if DataGridView is initialized and data is available
                if (dgvEvaluations != null && evaluations != null)
                {
                    dgvEvaluations.DataSource = evaluations;

                    // Format the grid only if there are columns
                    if (dgvEvaluations.Columns.Count > 0)
                    {
                        dgvEvaluations.Columns["EvaluationID"].Visible = false;
                        dgvEvaluations.Columns["StudentName"].Width = 120;
                        dgvEvaluations.Columns["Company"].Width = 150;
                        dgvEvaluations.Columns["TechnicalSkills"].Width = 60;
                        dgvEvaluations.Columns["CommunicationSkills"].Width = 60;
                        dgvEvaluations.Columns["Punctuality"].Width = 60;
                        dgvEvaluations.Columns["OverallPerformance"].Width = 60;
                        dgvEvaluations.Columns["EvaluationDate"].Width = 100;
                        dgvEvaluations.Columns["EvaluationDate"].DefaultCellStyle.Format = "dd/MM/yyyy";

                        // Color code overall performance
                        foreach (DataGridViewRow row in dgvEvaluations.Rows)
                        {
                            if (row.Cells["OverallPerformance"].Value != null &&
                                row.Cells["OverallPerformance"].Value != DBNull.Value)
                            {
                                int rating = Convert.ToInt32(row.Cells["OverallPerformance"].Value);
                                ColorRowByRating(row, rating);
                            }
                        }
                    }
                }
                else
                {
                    MessageBox.Show("No evaluations found or DataGridView not initialized.", "Information",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading evaluations: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ColorRowByRating(DataGridViewRow row, int rating)
        {
            switch (rating)
            {
                case 5:
                    row.DefaultCellStyle.BackColor = Color.LightGreen;
                    break;
                case 4:
                    row.DefaultCellStyle.BackColor = Color.LightBlue;
                    break;
                case 3:
                    row.DefaultCellStyle.BackColor = Color.LightYellow;
                    break;
                case 2:
                    row.DefaultCellStyle.BackColor = Color.LightSalmon;
                    break;
                case 1:
                    row.DefaultCellStyle.BackColor = Color.LightCoral;
                    break;
                default:
                    row.DefaultCellStyle.BackColor = Color.White;
                    break;
            }
        }

        private void btnViewDetails_Click(object sender, EventArgs e)
        {
            if (dgvEvaluations?.CurrentRow != null)
            {
                try
                {
                    var row = dgvEvaluations.CurrentRow;

                    // Safe null checking for each cell value
                    string studentName = GetSafeCellValue(row, "StudentName");
                    string company = GetSafeCellValue(row, "Company");

                    int technical = GetSafeIntCellValue(row, "TechnicalSkills");
                    int communication = GetSafeIntCellValue(row, "CommunicationSkills");
                    int punctuality = GetSafeIntCellValue(row, "Punctuality");
                    int overall = GetSafeIntCellValue(row, "OverallPerformance");

                    DateTime evalDate = GetSafeDateTimeCellValue(row, "EvaluationDate");

                    string details = $"Evaluation Details:\n\n" +
                                   $"Student: {studentName}\n" +
                                   $"Company: {company}\n" +
                                   $"Evaluation Date: {evalDate:dd/MM/yyyy}\n\n" +
                                   $"Ratings:\n" +
                                   $"Technical Skills: {technical}/5\n" +
                                   $"Communication Skills: {communication}/5\n" +
                                   $"Punctuality: {punctuality}/5\n" +
                                   $"Overall Performance: {overall}/5";

                    MessageBox.Show(details, "Evaluation Details",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error displaying evaluation details: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Please select an evaluation to view details.", "Selection Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Helper methods for safe cell value access
        private string GetSafeCellValue(DataGridViewRow row, string columnName)
        {
            if (row.Cells[columnName]?.Value != null && row.Cells[columnName].Value != DBNull.Value)
                return row.Cells[columnName].Value.ToString();
            return "N/A";
        }

        private int GetSafeIntCellValue(DataGridViewRow row, string columnName)
        {
            if (row.Cells[columnName]?.Value != null && row.Cells[columnName].Value != DBNull.Value)
                return Convert.ToInt32(row.Cells[columnName].Value);
            return 0;
        }

        private DateTime GetSafeDateTimeCellValue(DataGridViewRow row, string columnName)
        {
            if (row.Cells[columnName]?.Value != null && row.Cells[columnName].Value != DBNull.Value)
                return Convert.ToDateTime(row.Cells[columnName].Value);
            return DateTime.MinValue;
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                // Simple export to CSV functionality
                if (dgvEvaluations?.Rows.Count > 0)
                {
                    SaveFileDialog saveFileDialog = new SaveFileDialog();
                    saveFileDialog.Filter = "CSV files (*.csv)|*.csv";
                    saveFileDialog.Title = "Export Evaluations";
                    saveFileDialog.FileName = $"Evaluations_{DateTime.Now:yyyyMMdd}.csv";

                    if (saveFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        ExportToCsv(dgvEvaluations, saveFileDialog.FileName);
                        MessageBox.Show("Evaluations exported successfully!", "Export Complete",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    MessageBox.Show("No data to export.", "Information",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error exporting evaluations: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExportToCsv(DataGridView dataGridView, string filename)
        {
            using (System.IO.StreamWriter sw = new System.IO.StreamWriter(filename))
            {
                // Write headers
                for (int i = 0; i < dataGridView.Columns.Count; i++)
                {
                    if (dataGridView.Columns[i].Visible)
                    {
                        sw.Write(dataGridView.Columns[i].HeaderText);
                        if (i < dataGridView.Columns.Count - 1)
                            sw.Write(",");
                    }
                }
                sw.WriteLine();

                // Write data
                foreach (DataGridViewRow row in dataGridView.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        for (int i = 0; i < dataGridView.Columns.Count; i++)
                        {
                            if (dataGridView.Columns[i].Visible)
                            {
                                var value = row.Cells[i].Value?.ToString() ?? "";
                                // Escape commas and quotes in CSV
                                if (value.Contains(",") || value.Contains("\"") || value.Contains("\n"))
                                {
                                    value = "\"" + value.Replace("\"", "\"\"") + "\"";
                                }
                                sw.Write(value);
                                if (i < dataGridView.Columns.Count - 1)
                                    sw.Write(",");
                            }
                        }
                        sw.WriteLine();
                    }
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (dgvEvaluations?.Rows.Count > 0)
                {
                    string filterRating = cmbFilter.SelectedItem?.ToString();
                    if (filterRating == "All")
                    {
                        foreach (DataGridViewRow row in dgvEvaluations.Rows)
                        {
                            if (!row.IsNewRow)
                                row.Visible = true;
                        }
                    }
                    else if (!string.IsNullOrEmpty(filterRating))
                    {
                        int rating = int.Parse(filterRating);
                        foreach (DataGridViewRow row in dgvEvaluations.Rows)
                        {
                            if (!row.IsNewRow)
                            {
                                if (row.Cells["OverallPerformance"].Value != null &&
                                    row.Cells["OverallPerformance"].Value != DBNull.Value)
                                {
                                    int overallRating = Convert.ToInt32(row.Cells["OverallPerformance"].Value);
                                    row.Visible = overallRating == rating;
                                }
                                else
                                {
                                    row.Visible = false;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error filtering evaluations: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvEvaluations_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            // This event fires after data binding is complete, safe to format here
            try
            {
                if (dgvEvaluations?.Rows.Count > 0)
                {
                    foreach (DataGridViewRow row in dgvEvaluations.Rows)
                    {
                        if (row.Cells["OverallPerformance"].Value != null &&
                            row.Cells["OverallPerformance"].Value != DBNull.Value)
                        {
                            int rating = Convert.ToInt32(row.Cells["OverallPerformance"].Value);
                            ColorRowByRating(row, rating);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Silent fail for formatting - not critical
                System.Diagnostics.Debug.WriteLine($"Formatting error: {ex.Message}");
            }
        }
    }
}