using InternshipTrackerSystem.DAL;
using InternshipTrackerSystem.Entities;
using System;
using System.Data;

namespace InternshipTrackerSystem.BLL
{
    public class CompanyBLL
    {
        private CompanyDAL companyDAL;
        private InternshipOfferDAL offerDAL;
        private ApplicationDAL applicationDAL;

        public CompanyBLL()
        {
            companyDAL = new CompanyDAL();
            offerDAL = new InternshipOfferDAL();
            applicationDAL = new ApplicationDAL();
        }

        public bool CreateInternshipOffer(InternshipOffer offer)
        {
            // Validate offer data
            if (string.IsNullOrWhiteSpace(offer.Title) || offer.ApplicationDeadline < DateTime.Today)
                return false;

            return offerDAL.CreateOffer(offer);
        }

        public DataTable GetCompanyOffers(int companyID)
        {
            return offerDAL.GetOffersByCompany(companyID);
        }

        public DataTable GetApplicationsForOffer(int offerID)
        {
            return applicationDAL.GetApplicationsByOffer(offerID);
        }

        public bool ProcessApplication(int applicationID, string action)
        {
            string status = action == "accept" ? "Accepted" : "Rejected";
            return applicationDAL.UpdateApplicationStatus(applicationID, status);
        }

        // Add this method to get company by user ID
        public Company GetCompanyByUserID(int userID)
        {
            // This would typically come from the database
            // For now, return a sample company
            return new Company
            {
                CompanyID = 1,
                UserID = userID,
                CompanyName = "Tech Solutions Inc.",
                Industry = "Information Technology",
                CompanySize = "Large",
                ContactPerson = "John Smith",
                ContactEmail = "hr@techsolutions.com",
                ContactPhone = "+1-555-0123",
                Address = "123 Business Ave, Tech City",
                Website = "www.techsolutions.com"
            };
        }
    }
}