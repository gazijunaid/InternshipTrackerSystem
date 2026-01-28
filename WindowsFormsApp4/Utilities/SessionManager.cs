using InternshipTrackerSystem.Entities;

namespace InternshipTrackerSystem.Utilities
{
    public static class SessionManager
    {
        public static User CurrentUser { get; set; }
        public static Student CurrentStudent { get; set; }
        public static Company CurrentCompany { get; set; }
        public static Supervisor CurrentSupervisor { get; set; }

        public static void ClearSession()
        {
            CurrentUser = null;
            CurrentStudent = null;
            CurrentCompany = null;
            CurrentSupervisor = null;
        }

        public static bool IsLoggedIn()
        {
            return CurrentUser != null;
        }

        public static bool IsStudent()
        {
            return CurrentUser?.UserRole == "Student";
        }

        public static bool IsCompanyHR()
        {
            return CurrentUser?.UserRole == "CompanyHR";
        }

        public static bool IsSupervisor()
        {
            return CurrentUser?.UserRole == "Supervisor";
        }

        public static bool IsAdministrator()
        {
            return CurrentUser?.UserRole == "Administrator";
        }

        // Add this method to safely get username
        public static string GetSafeUsername()
        {
            return CurrentUser?.Username ?? "User";
        }

        // Add this method to safely get user role
        public static string GetSafeUserRole()
        {
            return CurrentUser?.UserRole ?? "Unknown Role";
        }
    }
}