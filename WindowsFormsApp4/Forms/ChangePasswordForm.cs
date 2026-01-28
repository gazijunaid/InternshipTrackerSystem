using System;
using System.Drawing;
using System.Windows.Forms;
using InternshipTrackerSystem.BLL;
using InternshipTrackerSystem.Utilities;

namespace InternshipTrackerSystem.Forms
{
    public partial class ChangePasswordForm : Form
    {
        private UserBLL userBLL;

        public ChangePasswordForm()
        {
            InitializeComponent();
            userBLL = new UserBLL();
            this.StartPosition = FormStartPosition.CenterParent;
        }

        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            string currentPassword = txtCurrentPassword.Text;
            string newPassword = txtNewPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            if (ValidateInputs(currentPassword, newPassword, confirmPassword))
            {
                if (SessionManager.IsLoggedIn())
                {
                    bool success = userBLL.ChangePassword(
                        SessionManager.CurrentUser.UserID,
                        currentPassword,
                        newPassword,
                        confirmPassword
                    );

                    if (success)
                    {
                        MessageBox.Show("Password changed successfully!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Failed to change password. Please try again.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Please login first to change password.", "Not Logged In",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    this.Close();
                }
            }
        }

        private bool ValidateInputs(string currentPassword, string newPassword, string confirmPassword)
        {
            if (string.IsNullOrWhiteSpace(currentPassword))
            {
                ValidationHelper.ShowValidationError("Please enter your current password.");
                txtCurrentPassword.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(newPassword))
            {
                ValidationHelper.ShowValidationError("Please enter your new password.");
                txtNewPassword.Focus();
                return false;
            }

            if (newPassword.Length < 6)
            {
                ValidationHelper.ShowValidationError("New password must be at least 6 characters long.");
                txtNewPassword.Focus();
                return false;
            }

            if (newPassword != confirmPassword)
            {
                ValidationHelper.ShowValidationError("New password and confirmation password do not match.");
                txtConfirmPassword.Focus();
                return false;
            }

            if (newPassword == currentPassword)
            {
                ValidationHelper.ShowValidationError("New password cannot be the same as current password.");
                txtNewPassword.Focus();
                return false;
            }

            return true;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtCurrentPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                txtNewPassword.Focus();
            }
        }

        private void txtNewPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                txtConfirmPassword.Focus();
            }
        }

        private void txtConfirmPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnChangePassword_Click(sender, e);
            }
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtCurrentPassword.PasswordChar = chkShowPassword.Checked ? '\0' : '*';
            txtNewPassword.PasswordChar = chkShowPassword.Checked ? '\0' : '*';
            txtConfirmPassword.PasswordChar = chkShowPassword.Checked ? '\0' : '*';
        }
    }
}