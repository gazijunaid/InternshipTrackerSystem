using System;
using System.Drawing;
using System.Windows.Forms;
using InternshipTrackerSystem.Utilities;
using InternshipTrackerSystem.Entities;
using InternshipTrackerSystem.BLL;

namespace InternshipTrackerSystem.Forms
{
    public partial class CreateInternshipOfferForm : Form
    {
        private int companyID;
        private int? offerID;
        private bool isEditMode;
        private CompanyBLL companyBLL;

        public CreateInternshipOfferForm(int companyID, int? offerID = null)
        {
            InitializeComponent();
            this.companyID = companyID;
            this.offerID = offerID;
            this.isEditMode = offerID.HasValue;
            companyBLL = new CompanyBLL();
            this.StartPosition = FormStartPosition.CenterParent;
        }

        private void CreateInternshipOfferForm_Load(object sender, EventArgs e)
        {
            if (isEditMode)
            {
                this.Text = "Edit Internship Offer";
                btnSave.Text = "Update Offer";
                LoadOfferData();
            }
            else
            {
                this.Text = "Create Internship Offer";
                btnSave.Text = "Create Offer";
            }

            dtpDeadline.MinDate = DateTime.Today.AddDays(1);
        }

        private void LoadOfferData()
        {
            // Load existing offer data for editing
            // This would come from database in real application
            txtTitle.Text = "Software Development Intern";
            txtDescription.Text = "We are looking for a motivated software development intern to join our team.";
            txtRequirements.Text = "- Computer Science major\n- Knowledge of C# and .NET\n- Good communication skills";
            txtDuration.Text = "3 months";
            numStipend.Value = 1000;
            txtLocation.Text = "Remote";
            dtpDeadline.Value = DateTime.Today.AddDays(30);
            numPositions.Value = 2;
            chkActive.Checked = true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (ValidateOffer())
            {
                try
                {
                    InternshipOffer offer = new InternshipOffer
                    {
                        CompanyID = companyID,
                        Title = txtTitle.Text.Trim(),
                        Description = txtDescription.Text.Trim(),
                        Requirements = txtRequirements.Text.Trim(),
                        Duration = txtDuration.Text.Trim(),
                        Stipend = numStipend.Value,
                        Location = txtLocation.Text.Trim(),
                        ApplicationDeadline = dtpDeadline.Value,
                        PositionsAvailable = (int)numPositions.Value,
                        IsActive = chkActive.Checked,
                        CreatedDate = DateTime.Now
                    };

                    if (isEditMode && offerID.HasValue)
                    {
                        offer.OfferID = offerID.Value;
                        // Update existing offer
                    }
                    else
                    {
                        // Create new offer
                        bool success = companyBLL.CreateInternshipOffer(offer);
                        if (success)
                        {
                            MessageBox.Show("Internship offer created successfully!", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.DialogResult = DialogResult.OK;
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Failed to create internship offer.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error saving offer: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private bool ValidateOffer()
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                ValidationHelper.ShowValidationError("Please enter internship title.");
                txtTitle.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtDescription.Text))
            {
                ValidationHelper.ShowValidationError("Please enter internship description.");
                txtDescription.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtRequirements.Text))
            {
                ValidationHelper.ShowValidationError("Please enter internship requirements.");
                txtRequirements.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtDuration.Text))
            {
                ValidationHelper.ShowValidationError("Please enter internship duration.");
                txtDuration.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtLocation.Text))
            {
                ValidationHelper.ShowValidationError("Please enter internship location.");
                txtLocation.Focus();
                return false;
            }

            if (dtpDeadline.Value <= DateTime.Today)
            {
                ValidationHelper.ShowValidationError("Application deadline must be in the future.");
                dtpDeadline.Focus();
                return false;
            }

            if (numPositions.Value <= 0)
            {
                ValidationHelper.ShowValidationError("Please enter number of positions available.");
                numPositions.Focus();
                return false;
            }

            return true;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtDescription_TextChanged(object sender, EventArgs e)
        {
            lblDescLength.Text = $"{txtDescription.Text.Length}/500 characters";
        }

        private void txtRequirements_TextChanged(object sender, EventArgs e)
        {
            lblReqLength.Text = $"{txtRequirements.Text.Length}/1000 characters";
        }
    }
}