using System;
using System.Drawing;
using System.Windows.Forms;
using InternshipTrackerSystem.Utilities;
using InternshipTrackerSystem.Entities;
using InternshipTrackerSystem.BLL;

namespace InternshipTrackerSystem.Forms
{
    public partial class CreateUserForm : Form
    {
        private int? userID;
        private bool isEditMode;
        private UserBLL userBLL;

        public CreateUserForm(int? userID = null)
        {
            InitializeComponent();
            this.userID = userID;
            this.isEditMode = userID.HasValue;
            userBLL = new UserBLL();
            this.StartPosition = FormStartPosition.CenterParent;
        }

        private void CreateUserForm_Load(object sender, EventArgs e)
        {
            if (isEditMode)
            {
                this.Text = "Edit User";
                btnSave.Text = "Update User";
                LoadUserData();
                lblTitle.Text = "Edit User Account";
            }
            else
            {
                this.Text = "Create User";
                btnSave.Text = "Create User";
                txtPassword.Enabled = true;
                txtConfirmPassword.Enabled = true;
                lblTitle.Text = "Create New User Account";
                lblPasswordNote.Visible = false;
            }
        }

        private void LoadUserData()
        {
            if (userID.HasValue)
            {
                var user = userBLL.GetUserByID(userID.Value);
                if (user != null)
                {
                    txtUsername.Text = user.Username;
                    txtEmail.Text = user.Email;
                    cmbUserRole.SelectedItem = user.UserRole;
                    chkIsActive.Checked = user.IsActive;

                    // Disable password fields for editing (separate password change feature)
                    txtPassword.Enabled = false;
                    txtConfirmPassword.Enabled = false;
                    txtPassword.Text = "********";
                    txtConfirmPassword.Text = "********";
                    lblPasswordNote.Visible = true;
                }
                else
                {
                    MessageBox.Show("User not found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (ValidateUser())
            {
                try
                {
                    string username = txtUsername.Text.Trim();
                    string email = txtEmail.Text.Trim();
                    string userRole = cmbUserRole.SelectedItem.ToString();
                    bool isActive = chkIsActive.Checked;

                    if (isEditMode)
                    {
                        // Update existing user
                        var user = new User
                        {
                            UserID = userID.Value,
                            Username = username,
                            Email = email,
                            UserRole = userRole,
                            IsActive = isActive
                        };

                        if (userBLL.UpdateUser(user))
                        {
                            MessageBox.Show("User updated successfully!", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.DialogResult = DialogResult.OK;
                            this.Close();
                        }
                    }
                    else
                    {
                        // Create new user
                        string password = txtPassword.Text;
                        var user = new User(username, email, password, userRole);

                        if (userBLL.CreateUser(user))
                        {
                            MessageBox.Show("User created successfully!", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.DialogResult = DialogResult.OK;
                            this.Close();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error saving user: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private bool ValidateUser()
        {
            // Validate username
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                ValidationHelper.ShowValidationError("Please enter username.");
                txtUsername.Focus();
                return false;
            }

            if (txtUsername.Text.Length < 3)
            {
                ValidationHelper.ShowValidationError("Username must be at least 3 characters long.");
                txtUsername.Focus();
                return false;
            }

            // Validate email
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                ValidationHelper.ShowValidationError("Please enter email address.");
                txtEmail.Focus();
                return false;
            }

            if (!ValidationHelper.IsValidEmail(txtEmail.Text))
            {
                ValidationHelper.ShowValidationError("Please enter a valid email address.");
                txtEmail.Focus();
                return false;
            }

            // Validate user role
            if (cmbUserRole.SelectedItem == null)
            {
                ValidationHelper.ShowValidationError("Please select user role.");
                cmbUserRole.Focus();
                return false;
            }

            // Validate password for new users
            if (!isEditMode)
            {
                if (string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    ValidationHelper.ShowValidationError("Please enter password.");
                    txtPassword.Focus();
                    return false;
                }

                if (txtPassword.Text.Length < 6)
                {
                    ValidationHelper.ShowValidationError("Password must be at least 6 characters long.");
                    txtPassword.Focus();
                    return false;
                }

                if (txtPassword.Text != txtConfirmPassword.Text)
                {
                    ValidationHelper.ShowValidationError("Password and confirmation password do not match.");
                    txtConfirmPassword.Focus();
                    return false;
                }
            }

            return true;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = chkShowPassword.Checked ? '\0' : '*';
            txtConfirmPassword.PasswordChar = chkShowPassword.Checked ? '\0' : '*';
        }

        private void btnGeneratePassword_Click(object sender, EventArgs e)
        {
            if (!isEditMode)
            {
                string generatedPassword = GenerateRandomPassword();
                txtPassword.Text = generatedPassword;
                txtConfirmPassword.Text = generatedPassword;

                // Auto-check show password to see the generated password
                chkShowPassword.Checked = true;

                MessageBox.Show($"Password generated successfully!\n\nGenerated password: {generatedPassword}\n\nPlease note this password for future reference.",
                    "Password Generated", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private string GenerateRandomPassword()
        {
            const string lowercase = "abcdefghijklmnopqrstuvwxyz";
            const string uppercase = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            const string numbers = "0123456789";
            const string symbols = "!@#$%";

            var random = new Random();
            var password = new char[10];

            // Ensure at least one of each type
            password[0] = lowercase[random.Next(lowercase.Length)];
            password[1] = uppercase[random.Next(uppercase.Length)];
            password[2] = numbers[random.Next(numbers.Length)];
            password[3] = symbols[random.Next(symbols.Length)];

            // Fill the rest with random characters
            const string allChars = lowercase + uppercase + numbers + symbols;
            for (int i = 4; i < 10; i++)
            {
                password[i] = allChars[random.Next(allChars.Length)];
            }

            // Shuffle the password
            for (int i = 0; i < 10; i++)
            {
                int randomIndex = random.Next(10);
                char temp = password[i];
                password[i] = password[randomIndex];
                password[randomIndex] = temp;
            }

            return new string(password);
        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {
            // Auto-generate email suggestion for new users
            if (!isEditMode && string.IsNullOrWhiteSpace(txtEmail.Text) && !string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                txtEmail.Text = $"{txtUsername.Text}@university.edu";
            }
        }
    }
}