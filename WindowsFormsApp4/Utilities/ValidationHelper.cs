using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace InternshipTrackerSystem.Utilities
{
    public static class ValidationHelper
    {
        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern);
        }

        public static bool IsValidPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return true; // Phone is optional

            string pattern = @"^\+?[0-9]{10,15}$";
            return Regex.IsMatch(phone, pattern);
        }

        public static bool IsValidGPA(decimal gpa)
        {
            return gpa >= 0 && gpa <= 4.0m;
        }

        public static bool IsValidYearOfStudy(int year)
        {
            return year >= 1 && year <= 5;
        }

        public static void ShowValidationError(string message)
        {
            MessageBox.Show(message, "Validation Error",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static bool ConfirmAction(string message)
        {
            return MessageBox.Show(message, "Confirm Action",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }
    }
}