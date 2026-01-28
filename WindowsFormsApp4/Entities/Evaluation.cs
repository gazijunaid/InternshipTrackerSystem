using System;

namespace InternshipTrackerSystem.Entities
{
    public class Evaluation
    {
        public int EvaluationID { get; set; }
        public int StudentID { get; set; }
        public int SupervisorID { get; set; }
        public int OfferID { get; set; }
        public int TechnicalSkills { get; set; } // 1-5
        public int CommunicationSkills { get; set; } // 1-5
        public int Punctuality { get; set; } // 1-5
        public int OverallPerformance { get; set; } // 1-5
        public string Comments { get; set; }
        public DateTime EvaluationDate { get; set; }

        // Navigation properties
        public Student Student { get; set; }
        public Supervisor Supervisor { get; set; }
        public InternshipOffer InternshipOffer { get; set; }
    }
}