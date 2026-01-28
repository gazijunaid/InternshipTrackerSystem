using InternshipTrackerSystem.BLL;
using InternshipTrackerSystem.Utilities;
using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace InternshipTrackerSystem.Forms
{
    public partial class CompanyDashboardForm : Form
    {
        private CompanyBLL companyBLL;
        private int currentCompanyID;

        public CompanyDashboardForm()
        {
            InitializeComponent();
            companyBLL = new CompanyBLL();
            this.StartPosition = FormStartPosition.CenterScreen;
            // In real app, get company ID from session
            currentCompanyID = 1; // Temporary

        }

        private void CompanyDashboardForm_Load(object sender, EventArgs e)
        {
            LoadCompanyProfile();
            
            LoadCompanyOffers();
            UpdateWelcomeMessage();
            LoadDashboardStats();
        }
        
        private void UpdateWelcomeMessage()
        {
            lblWelcome.Text = $"Welcome, {SessionManager.CurrentUser.Username}";
            lblCompanyInfo.Text = "Company HR Dashboard";
        }

        private void LoadCompanyProfile()
        {
            // Load company profile data
            // This would come from database in real application
            txtCompanyName.Text = "Tech Solutions Inc.";
            txtIndustry.Text = "Information Technology";
            txtCompanySize.Text = "Large";
            txtContactPerson.Text = "John Smith";
            txtContactEmail.Text = "hr@techsolutions.com";
            txtContactPhone.Text = "+1-555-0123";
            txtAddress.Text = "123 Business Ave, Tech City";
            txtWebsite.Text = "www.techsolutions.com";
        }

        private void LoadCompanyOffers()
        {
            try
            {
                DataTable offers = companyBLL.GetCompanyOffers(currentCompanyID);

                if (offers == null)
                {
                    MessageBox.Show("No offers data returned from database.", "Information",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Clear existing data source first
                dgvOffers.DataSource = null;
                dgvOffers.Columns.Clear();

                dgvOffers.DataSource = offers;

                // Wait for the data binding to complete
                dgvOffers.BindingContext = new BindingContext();

                // Format columns after data is bound
                FormatDataGridViewColumns();

                if (offers.Rows.Count == 0)
                {
                    MessageBox.Show("No internship offers found. Create your first offer!", "Information",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading offers: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatDataGridViewColumns()
        {
            if (dgvOffers.Columns.Count == 0) return;

            // Suspend layout for better performance
            dgvOffers.SuspendLayout();

            try
            {
                // Configure each column safely
                ConfigureColumn("OfferID", false, 0);
                ConfigureColumn("Title", true, 200);
                ConfigureColumn("Description", true, 250);
                ConfigureColumn("Location", true, 100);
                ConfigureColumn("ApplicationDeadline", true, 100, "dd/MM/yyyy");
                ConfigureColumn("PositionsAvailable", true, 70);
                ConfigureColumn("IsActive", true, 60);

                // Apply color coding for active status
                ApplyRowFormatting();
            }
            finally
            {
                dgvOffers.ResumeLayout();
            }
        }

        private void ConfigureColumn(string columnName, bool visible, int width, string format = null)
        {
            if (dgvOffers.Columns.Contains(columnName) && dgvOffers.Columns[columnName] != null)
            {
                var column = dgvOffers.Columns[columnName];
                column.Visible = visible;

                if (visible && width > 0)
                {
                    column.Width = width;
                }

                if (!string.IsNullOrEmpty(format) && column.DefaultCellStyle != null)
                {
                    column.DefaultCellStyle.Format = format;
                }
            }
        }

        private void ApplyRowFormatting()
        {
            if (!dgvOffers.Columns.Contains("IsActive")) return;

            foreach (DataGridViewRow row in dgvOffers.Rows)
            {
                if (row.IsNewRow) continue; // Skip the new row

                if (row.Cells["IsActive"]?.Value != null)
                {
                    try
                    {
                        bool isActive = Convert.ToBoolean(row.Cells["IsActive"].Value);
                        row.DefaultCellStyle.BackColor = isActive ? Color.LightGreen : Color.LightGray;
                    }
                    catch
                    {
                        row.DefaultCellStyle.BackColor = Color.White;
                    }
                }
            }
        }

        // Helper method for safe column setup
        // C#
        private void SafeColumnSetup(DataGridView dataGridView, string columnName, bool visible, int width)
        {
            if (dataGridView == null || dataGridView.Columns == null)
                return;

            // Ensure call runs on UI thread
            if (dataGridView.InvokeRequired)
            {
                dataGridView.Invoke(new Action(() => SafeColumnSetup(dataGridView, columnName, visible, width)));
                return;
            }

            var col = dataGridView.Columns
                        .Cast<DataGridViewColumn>()
                        .FirstOrDefault(c => string.Equals(c.Name, columnName, StringComparison.Ordinal));

            if (col == null || col.DataGridView == null)
                return;

            try
            {
                col.Visible = visible;
                if (visible && width > 0)
                {
                    // If AutoSize is enabled, set AutoSizeMode or temporarily disable
                    var prevMode = dataGridView.AutoSizeColumnsMode;
                    dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
                    col.Width = width;
                    dataGridView.AutoSizeColumnsMode = prevMode;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error setting up column {columnName}: {ex.Message}");
            }
        }



        private void LoadDashboardStats()
        {
            // Load dashboard statistics
            lblTotalOffers.Text = "Total Offers: 5";
            lblActiveOffers.Text = "Active Offers: 3";
            lblTotalApplications.Text = "Total Applications: 25";
            lblPendingApplications.Text = "Pending Review: 8";
        }

        private void btnUpdateProfile_Click(object sender, EventArgs e)
        {
            if (ValidateCompanyProfile())
            {
                try
                {
                    // Update company profile logic here
                    MessageBox.Show("Company profile updated successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadCompanyProfile();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error updating profile: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private bool ValidateCompanyProfile()
        {
            if (string.IsNullOrWhiteSpace(txtCompanyName.Text))
            {
                ValidationHelper.ShowValidationError("Please enter company name.");
                txtCompanyName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtContactPerson.Text))
            {
                ValidationHelper.ShowValidationError("Please enter contact person name.");
                txtContactPerson.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtContactEmail.Text))
            {
                ValidationHelper.ShowValidationError("Please enter contact email.");
                txtContactEmail.Focus();
                return false;
            }

            if (!ValidationHelper.IsValidEmail(txtContactEmail.Text))
            {
                ValidationHelper.ShowValidationError("Please enter a valid email address.");
                txtContactEmail.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtContactPhone.Text) && !ValidationHelper.IsValidPhone(txtContactPhone.Text))
            {
                ValidationHelper.ShowValidationError("Please enter a valid phone number.");
                txtContactPhone.Focus();
                return false;
            }

            return true;
        }

        private void btnCreateOffer_Click(object sender, EventArgs e)
        {
            CreateInternshipOfferForm createForm = new CreateInternshipOfferForm(currentCompanyID);
            if (createForm.ShowDialog() == DialogResult.OK)
            {
                LoadCompanyOffers();
            }
        }

        private void btnEditOffer_Click(object sender, EventArgs e)
        {
            if (dgvOffers.CurrentRow != null)
            {
                int offerID = Convert.ToInt32(dgvOffers.CurrentRow.Cells["OfferID"].Value);
                string title = dgvOffers.CurrentRow.Cells["Title"].Value.ToString();

                CreateInternshipOfferForm editForm = new CreateInternshipOfferForm(currentCompanyID, offerID);
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    LoadCompanyOffers();
                }
            }
            else
            {
                MessageBox.Show("Please select an offer to edit.", "Selection Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnViewApplications_Click(object sender, EventArgs e)
        {
            if (dgvOffers.CurrentRow != null)
            {
                int offerID = Convert.ToInt32(dgvOffers.CurrentRow.Cells["OfferID"].Value);
                string title = dgvOffers.CurrentRow.Cells["Title"].Value.ToString();

                ViewApplicationsForm applicationsForm = new ViewApplicationsForm(offerID, title);
                applicationsForm.ShowDialog();
            }
            else
            {
                MessageBox.Show("Please select an offer to view applications.", "Selection Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnToggleActive_Click(object sender, EventArgs e)
        {
            if (dgvOffers.CurrentRow != null)
            {
                int offerID = Convert.ToInt32(dgvOffers.CurrentRow.Cells["OfferID"].Value);
                string title = dgvOffers.CurrentRow.Cells["Title"].Value.ToString();
                bool isActive = Convert.ToBoolean(dgvOffers.CurrentRow.Cells["IsActive"].Value);

                string action = isActive ? "deactivate" : "activate";
                if (ValidationHelper.ConfirmAction($"Are you sure you want to {action} the offer '{title}'?"))
                {
                    try
                    {
                        // Toggle active status logic here
                        MessageBox.Show($"Offer {action}d successfully!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadCompanyOffers();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error updating offer status: {ex.Message}", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select an offer to update.", "Selection Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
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
            if (tabControl1.SelectedTab == tabOffers)
            {
                LoadCompanyOffers();
            }
        }

        private void dgvOffers_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvOffers.Columns[e.ColumnIndex].Name == "ApplicationDeadline" && e.Value != null)
            {
                DateTime deadline = Convert.ToDateTime(e.Value);
                if (deadline < DateTime.Today)
                {
                    e.CellStyle.ForeColor = Color.Red;
                    e.CellStyle.Font = new Font(dgvOffers.Font, FontStyle.Bold);
                }
            }
        }

        private void btnViewAllApplications_Click(object sender, EventArgs e)
        {
            AllApplicationsForm allAppsForm = new AllApplicationsForm(currentCompanyID);
            allAppsForm.ShowDialog();
        }
    }
}