using InternshipTrackerSystem.DAL;
using InternshipTrackerSystem.Entities;
using System;
using System.Windows.Forms;

namespace InternshipTrackerSystem.BLL
{
    public class UserBLL
    {
        private UserDAL userDAL;

        public UserBLL()
        {
            userDAL = new UserDAL();
        }

        public User Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter both username and password.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }

            return userDAL.AuthenticateUser(username, password);
        }

        public bool CreateUser(User user)
        {
            // Validate user data
            if (string.IsNullOrWhiteSpace(user.Username) || string.IsNullOrWhiteSpace(user.Email))
            {
                MessageBox.Show("Please provide both username and email.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (userDAL.CheckUsernameExists(user.Username))
            {
                MessageBox.Show("Username already exists. Please choose a different username.",
                    "Duplicate Username", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (userDAL.CheckEmailExists(user.Email))
            {
                MessageBox.Show("Email address already exists. Please use a different email.",
                    "Duplicate Email", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(user.Password) || user.Password.Length < 6)
            {
                MessageBox.Show("Password must be at least 6 characters long.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return userDAL.CreateUser(user);
        }

        public bool UpdateUser(User user)
        {
            if (string.IsNullOrWhiteSpace(user.Username) || string.IsNullOrWhiteSpace(user.Email))
            {
                MessageBox.Show("Please provide both username and email.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return userDAL.UpdateUser(user);
        }

        public bool ChangePassword(int userID, string currentPassword, string newPassword, string confirmPassword)
        {
            if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < 6)
            {
                MessageBox.Show("New password must be at least 6 characters long.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (newPassword != confirmPassword)
            {
                MessageBox.Show("New password and confirmation password do not match.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // In a real application, you would verify the current password first
            return userDAL.UpdateUserPassword(userID, newPassword);
        }

        public bool ToggleUserActiveStatus(int userID, bool isActive)
        {
            return userDAL.ToggleUserActiveStatus(userID, isActive);
        }

        public System.Data.DataTable GetAllUsers()
        {
            try
            {
                return userDAL.GetAllUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error retrieving users: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return new System.Data.DataTable(); // Return empty DataTable instead of null
            }
        }

        public User GetUserByID(int userID)
        {
            return userDAL.GetUserByID(userID);
        }

        public bool RegisterUser(User user, string userType, object userDetails)
        {
            // First create the user account
            if (CreateUser(user))
            {
                // Then create the specific user type profile
                switch (userType)
                {
                    case "Student":
                        return CreateStudentProfile(user.UserID, (Student)userDetails);
                    case "CompanyHR":
                        return CreateCompanyProfile(user.UserID, (Company)userDetails);
                    case "Supervisor":
                        return CreateSupervisorProfile(user.UserID, (Supervisor)userDetails);
                    default:
                        return true;
                }
            }
            return false;
        }

        private bool CreateStudentProfile(int userID, Student student)
        {
            student.UserID = userID;
            StudentDAL studentDAL = new StudentDAL();
            return studentDAL.CreateStudent(student);
        }

        private bool CreateCompanyProfile(int userID, Company company)
        {
            company.UserID = userID;
            CompanyDAL companyDAL = new CompanyDAL();
            return companyDAL.CreateCompany(company);
        }

        private bool CreateSupervisorProfile(int userID, Supervisor supervisor)
        {
            supervisor.UserID = userID;
            SupervisorDAL supervisorDAL = new SupervisorDAL();
            return supervisorDAL.CreateSupervisor(supervisor);
        }
    }
}