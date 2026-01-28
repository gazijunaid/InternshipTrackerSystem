using System;

namespace InternshipTrackerSystem.Entities
{
    public class Company
    {
        public int CompanyID { get; set; }
        public int UserID { get; set; }
        public string CompanyName { get; set; }
        public string Industry { get; set; }
        public string CompanySize { get; set; }
        public string ContactPerson { get; set; }
        public string ContactEmail { get; set; }
        public string ContactPhone { get; set; }
        public string Address { get; set; }
        public string Website { get; set; }
        public DateTime CreatedDate { get; set; }

        // Navigation properties
        public User User { get; set; }
    }
}