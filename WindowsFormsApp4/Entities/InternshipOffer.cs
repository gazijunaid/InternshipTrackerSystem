using System;

namespace InternshipTrackerSystem.Entities
{
    public class InternshipOffer
    {
        public int OfferID { get; set; }
        public int CompanyID { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Requirements { get; set; }
        public string Duration { get; set; }
        public decimal Stipend { get; set; }
        public string Location { get; set; }
        public DateTime ApplicationDeadline { get; set; }
        public int PositionsAvailable { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }

        // Navigation properties
        public Company Company { get; set; }
    }
}