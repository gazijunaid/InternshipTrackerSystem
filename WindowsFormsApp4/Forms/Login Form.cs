using System;
using System.Drawing;
using System.Windows.Forms;
using InternshipTrackerSystem.BLL;
using InternshipTrackerSystem.Utilities;

namespace InternshipTrackerSystem.Forms
{
    public partial class LoginForm : Form
    {
        private UserBLL userBLL;

        public LoginForm()
        {
            InitializeComponent();
            userBLL = new UserBLL();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (ValidateInputs(username, password))
            {
                var user = userBLL.Login(username, password);
                if (user != null)
                {
                    SessionManager.CurrentUser = user;
                    LoadUserSpecificData();
                    RedirectToDashboard();
                }
                else
                {
                    MessageBox.Show("Invalid username or password!", "Login Failed",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtUsername.Focus();
                }
            }
        }

        private bool ValidateInputs(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                ValidationHelper.ShowValidationError("Please enter your username or email.");
                txtUsername.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                ValidationHelper.ShowValidationError("Please enter your password.");
                txtPassword.Focus();
                return false;
            }

            return true;
        }

        private void LoadUserSpecificData()
        {
            // Load additional user data based on role
            switch (SessionManager.CurrentUser.UserRole)
            {
                case "Student":
                    StudentBLL studentBLL = new StudentBLL();
                    SessionManager.CurrentStudent = studentBLL.GetStudentProfile(SessionManager.CurrentUser.UserID);
                    break;
                case "CompanyHR":
                    CompanyBLL companyBLL = new CompanyBLL();
                    // SessionManager.CurrentCompany = companyBLL.GetCompanyByUserID(SessionManager.CurrentUser.UserID);
                    break;
                case "Supervisor":
                    SupervisorBLL supervisorBLL = new SupervisorBLL();
                    // SessionManager.CurrentSupervisor = supervisorBLL.GetSupervisorByUserID(SessionManager.CurrentUser.UserID);
                    break;
            }
        }

        private void RedirectToDashboard()
        {
            Form dashboard = null;

            switch (SessionManager.CurrentUser.UserRole)
            {
                case "Student":
                    dashboard = new StudentDashboardForm();
                    break;
                case "CompanyHR":
                    dashboard = new CompanyDashboardForm();
                    break;
                case "Supervisor":
                    dashboard = new SupervisorDashboardForm();
                    break;
                case "Administrator":
                    dashboard = new AdminDashboardForm();
                    break;
                default:
                    MessageBox.Show("Unknown user role!", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
            }

            this.Hide();
            dashboard.ShowDialog();
            this.Show();
            ClearForm();
        }

        private void linkChangePassword_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ChangePasswordForm changePasswordForm = new ChangePasswordForm();
            changePasswordForm.ShowDialog();
        }

        private void linkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            RegistrationForm registrationForm = new RegistrationForm();
            registrationForm.ShowDialog();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            if (ValidationHelper.ConfirmAction("Are you sure you want to exit the application?"))
            {
                Application.Exit();
            }
        }

        private void ClearForm()
        {
            txtUsername.Clear();
            txtPassword.Clear();
            SessionManager.ClearSession();
            txtUsername.Focus();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            // Test database connection
            DAL.DatabaseHelper dbHelper = new DAL.DatabaseHelper();
            if (!dbHelper.TestConnection())
            {
                MessageBox.Show("Cannot connect to database. Please check your connection.",
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnLogin.Enabled = false;
            }
        }

        private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnLogin_Click(sender, e);
            }
        }
    }
}