using System;

namespace InternshipTrackerSystem.Entities
{
    public class Student
    {
        public int StudentID { get; set; }
        public int UserID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string StudentIDNumber { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string Course { get; set; }
        public int YearOfStudy { get; set; }
        public decimal GPA { get; set; }
        public string ResumeFilePath { get; set; }
        public DateTime CreatedDate { get; set; }

        // Navigation properties
        public User User { get; set; }
    }
}