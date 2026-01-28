using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data;

namespace InternshipTrackerSystem.Forms
{
    public partial class AllApplicationsForm : Form
    {
        private int companyID;

        public AllApplicationsForm(int companyID)
        {
            InitializeComponent();
            this.companyID = companyID;
            this.StartPosition = FormStartPosition.CenterParent;
            LoadAllApplications();
        }

        private void LoadAllApplications()
        {
            // Load all applications across all offers for this company
            // This would come from database in real application
            DataTable dt = new DataTable();
            dt.Columns.Add("ApplicationID", typeof(int));
            dt.Columns.Add("OfferTitle", typeof(string));
            dt.Columns.Add("StudentName", typeof(string));
            dt.Columns.Add("StudentID", typeof(string));
            dt.Columns.Add("Course", typeof(string));
            dt.Columns.Add("ApplicationDate", typeof(DateTime));
            dt.Columns.Add("Status", typeof(string));

            // Sample data
            dt.Rows.Add(1, "Software Dev Intern", "John Doe", "S12345", "Computer Science", DateTime.Now.AddDays(-5), "Pending");
            dt.Rows.Add(2, "Software Dev Intern", "Jane Smith", "S12346", "Software Engineering", DateTime.Now.AddDays(-3), "Accepted");
            dt.Rows.Add(3, "Data Analyst Intern", "Mike Johnson", "S12347", "Data Science", DateTime.Now.AddDays(-2), "Pending");
            dt.Rows.Add(4, "UX Design Intern", "Sarah Wilson", "S12348", "Design", DateTime.Now.AddDays(-1), "Rejected");

            dgvAllApplications.DataSource = dt;

            // Format the grid
            if (dgvAllApplications.Columns.Count > 0)
            {
                dgvAllApplications.Columns["ApplicationID"].Visible = false;
                dgvAllApplications.Columns["OfferTitle"].Width = 150;
                dgvAllApplications.Columns["StudentName"].Width = 120;
                dgvAllApplications.Columns["StudentID"].Width = 80;
                dgvAllApplications.Columns["Course"].Width = 150;
                dgvAllApplications.Columns["ApplicationDate"].Width = 100;
                dgvAllApplications.Columns["ApplicationDate"].DefaultCellStyle.Format = "dd/MM/yyyy";
                dgvAllApplications.Columns["Status"].Width = 80;

                // Color code status
                foreach (DataGridViewRow row in dgvAllApplications.Rows)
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

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            // Export functionality
            MessageBox.Show("Export functionality would be implemented here.", "Export",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void cmbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Filter applications by status
            string filterStatus = cmbFilter.SelectedItem?.ToString();
            if (filterStatus == "All")
            {
                foreach (DataGridViewRow row in dgvAllApplications.Rows)
                {
                    row.Visible = true;
                }
            }
            else
            {
                foreach (DataGridViewRow row in dgvAllApplications.Rows)
                {
                    string status = row.Cells["Status"].Value?.ToString();
                    row.Visible = status == filterStatus;
                }
            }
        }
    }
}