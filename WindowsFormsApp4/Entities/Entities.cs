using System;

namespace InternshipTrackerSystem.Entities
{
    public class StudentSupervisorAssignment
    {
        public int AssignmentID { get; set; }
        public int StudentID { get; set; }
        public int SupervisorID { get; set; }
        public DateTime AssignedDate { get; set; }
        public bool IsActive { get; set; }

        // Navigation properties
        public Student Student { get; set; }
        public Supervisor Supervisor { get; set; }
    }
}