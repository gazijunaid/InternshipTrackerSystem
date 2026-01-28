using System;

namespace InternshipTrackerSystem.Entities
{
    public class User
    {
        public int UserID { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string UserRole { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }

        public User() { }

        public User(string username, string email, string password, string userRole)
        {
            Username = username;
            Email = email;
            Password = password;
            UserRole = userRole;
            IsActive = true;
            CreatedDate = DateTime.Now;
        }
    }
}