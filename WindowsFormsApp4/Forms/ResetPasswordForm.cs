using System;
using System.Drawing;
using System.Windows.Forms;
using InternshipTrackerSystem.Utilities;
using InternshipTrackerSystem.BLL;

namespace InternshipTrackerSystem.Forms
{
    public partial class ResetPasswordForm : Form
    {
        private int userID;
        private string username;
        private UserBLL userBLL;

        public ResetPasswordForm(int userID, string username)
        {
            InitializeComponent();
            this.userID = userID;
            this.username = username;
            userBLL = new UserBLL();
            this.StartPosition = FormStartPosition.CenterParent;
        }

        private void ResetPasswordForm_Load(object sender, EventArgs e)
        {
            lblUsername.Text = username;
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            if (ValidateInput())
            {
                try
                {
                    string newPassword = txtNewPassword.Text;

                    // Use ChangePassword method with empty current password for admin reset
                    if (userBLL.ChangePassword(userID, "", newPassword, txtConfirmPassword.Text))
                    {
                        MessageBox.Show("Password reset successfully!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error resetting password: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtNewPassword.Text))
            {
                ValidationHelper.ShowValidationError("Please enter new password.");
                txtNewPassword.Focus();
                return false;
            }

            if (txtNewPassword.Text.Length < 6)
            {
                ValidationHelper.ShowValidationError("Password must be at least 6 characters long.");
                txtNewPassword.Focus();
                return false;
            }

            if (txtNewPassword.Text != txtConfirmPassword.Text)
            {
                ValidationHelper.ShowValidationError("New password and confirmation password do not match.");
                txtConfirmPassword.Focus();
                return false;
            }

            return true;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtNewPassword.PasswordChar = chkShowPassword.Checked ? '\0' : '*';
            txtConfirmPassword.PasswordChar = chkShowPassword.Checked ? '\0' : '*';
        }

        private void btnGeneratePassword_Click(object sender, EventArgs e)
        {
            string generatedPassword = GenerateRandomPassword();
            txtNewPassword.Text = generatedPassword;
            txtConfirmPassword.Text = generatedPassword;
            chkShowPassword.Checked = true;

            MessageBox.Show($"Password generated: {generatedPassword}", "Password Generated",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private string GenerateRandomPassword()
        {
            const string lowercase = "abcdefghijklmnopqrstuvwxyz";
            const string uppercase = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            const string numbers = "0123456789";
            const string symbols = "!@#$%";

            var random = new Random();
            var password = new char[10];

            password[0] = lowercase[random.Next(lowercase.Length)];
            password[1] = uppercase[random.Next(uppercase.Length)];
            password[2] = numbers[random.Next(numbers.Length)];
            password[3] = symbols[random.Next(symbols.Length)];

            const string allChars = lowercase + uppercase + numbers + symbols;
            for (int i = 4; i < 10; i++)
            {
                password[i] = allChars[random.Next(allChars.Length)];
            }

            // Shuffle
            for (int i = 0; i < 10; i++)
            {
                int randomIndex = random.Next(10);
                char temp = password[i];
                password[i] = password[randomIndex];
                password[randomIndex] = temp;
            }

            return new string(password);
        }
    }
}