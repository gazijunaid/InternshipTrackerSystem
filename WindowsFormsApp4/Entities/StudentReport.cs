using System;

namespace InternshipTrackerSystem.Entities
{
    public class StudentReport
    {
        public int ReportID { get; set; }
        public int StudentID { get; set; }
        public string ReportType { get; set; }
        public string ReportTitle { get; set; }
        public string ReportContent { get; set; }
        public string FilePath { get; set; }
        public DateTime SubmissionDate { get; set; }
        public string SupervisorFeedback { get; set; }
        public DateTime? FeedbackDate { get; set; }

        // Navigation properties
        public Student Student { get; set; }
    }
}