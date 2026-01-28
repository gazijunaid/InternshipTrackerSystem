using System;
using System.Windows.Forms;
using InternshipTrackerSystem.Utilities;
using InternshipTrackerSystem.BLL;
using InternshipTrackerSystem.Entities;

namespace InternshipTrackerSystem.Forms
{
    public partial class RegistrationForm : Form
    {
        private UserBLL userBLL;

        public RegistrationForm()
        {
            InitializeComponent();
            userBLL = new UserBLL();
            this.StartPosition = FormStartPosition.CenterParent;
        }

        private void RegistrationForm_Load(object sender, EventArgs e)
        {
            cmbUserType.SelectedIndex = 0;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (ValidateRegistration())
            {
                try
                {
                    string userType = cmbUserType.Text;
                    User user = new User(
                        txtUsername.Text.Trim(),
                        txtEmail.Text.Trim(),
                        txtPassword.Text,
                        userType
                    );

                    bool success = userBLL.RegisterUser(user, userType, CreateUserDetails(userType));

                    if (success)
                    {
                        MessageBox.Show("Registration successful! You can now login.", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Registration failed. Please try again.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error during registration: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private object CreateUserDetails(string userType)
        {
            switch (userType)
            {
                case "Student":
                    return new Student
                    {
                        FirstName = txtFirstName.Text.Trim(),
                        LastName = txtLastName.Text.Trim(),
                        StudentIDNumber = txtStudentID.Text.Trim(),
                        Phone = txtPhone.Text.Trim(),
                        Course = txtCourse.Text.Trim(),
                        YearOfStudy = (int)numYear.Value,
                        GPA = numGPA.Value
                    };
                case "CompanyHR":
                    return new Company
                    {
                        CompanyName = txtCompanyName.Text.Trim(),
                        ContactPerson = txtContactPerson.Text.Trim(),
                        ContactEmail = txtContactEmail.Text.Trim(),
                        ContactPhone = txtContactPhone.Text.Trim()
                    };
                case "Supervisor":
                    return new Supervisor
                    {
                        FirstName = txtFirstName.Text.Trim(),
                        LastName = txtLastName.Text.Trim(),
                        Department = txtDepartment.Text.Trim()
                    };
                default:
                    return null;
            }
        }

        private bool ValidateRegistration()
        {
            // Basic validation
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                ValidationHelper.ShowValidationError("Please enter a username.");
                txtUsername.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text) || !ValidationHelper.IsValidEmail(txtEmail.Text))
            {
                ValidationHelper.ShowValidationError("Please enter a valid email address.");
                txtEmail.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPassword.Text) || txtPassword.Text.Length < 6)
            {
                ValidationHelper.ShowValidationError("Password must be at least 6 characters long.");
                txtPassword.Focus();
                return false;
            }

            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                ValidationHelper.ShowValidationError("Passwords do not match.");
                txtConfirmPassword.Focus();
                return false;
            }

            // User type specific validation
            string userType = cmbUserType.Text;
            switch (userType)
            {
                case "Student":
                    if (string.IsNullOrWhiteSpace(txtFirstName.Text) || string.IsNullOrWhiteSpace(txtLastName.Text))
                    {
                        ValidationHelper.ShowValidationError("Please enter your first and last name.");
                        return false;
                    }
                    if (string.IsNullOrWhiteSpace(txtStudentID.Text))
                    {
                        ValidationHelper.ShowValidationError("Please enter your student ID.");
                        return false;
                    }
                    break;
                case "CompanyHR":
                    if (string.IsNullOrWhiteSpace(txtCompanyName.Text))
                    {
                        ValidationHelper.ShowValidationError("Please enter company name.");
                        return false;
                    }
                    break;
                case "Supervisor":
                    if (string.IsNullOrWhiteSpace(txtFirstName.Text) || string.IsNullOrWhiteSpace(txtLastName.Text))
                    {
                        ValidationHelper.ShowValidationError("Please enter your first and last name.");
                        return false;
                    }
                    break;
            }

            return true;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmbUserType_SelectedIndexChanged(object sender, EventArgs e)
        {
            string userType = cmbUserType.Text;

            // Show/hide relevant fields based on user type
            pnlStudent.Visible = (userType == "Student");
            pnlCompany.Visible = (userType == "CompanyHR");
            pnlSupervisor.Visible = (userType == "Supervisor");
        }
    }
}