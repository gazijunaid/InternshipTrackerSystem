using System;

namespace InternshipTrackerSystem.Entities
{
    public class Supervisor
    {
        public int SupervisorID { get; set; }
        public int UserID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Department { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public DateTime CreatedDate { get; set; }

        // Navigation properties
        public User User { get; set; }
    }
}