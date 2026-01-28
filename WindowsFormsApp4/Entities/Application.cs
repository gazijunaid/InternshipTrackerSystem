using System;

namespace InternshipTrackerSystem.Entities
{
    public class Application
    {
        public int ApplicationID { get; set; }
        public int StudentID { get; set; }
        public int OfferID { get; set; }
        public DateTime ApplicationDate { get; set; }
        public string Status { get; set; } // Pending, Accepted, Rejected, Withdrawn
        public string CoverLetter { get; set; }
        public string AdditionalDocuments { get; set; }

        // Navigation properties
        public Student Student { get; set; }
        public InternshipOffer InternshipOffer { get; set; }
    }
}