using InternshipTrackerSystem.DAL;
using InternshipTrackerSystem.Entities;
using System;

namespace InternshipTrackerSystem.BLL
{
    public class StudentBLL
    {
        private StudentDAL studentDAL;
        private ApplicationDAL applicationDAL;

        public StudentBLL()
        {
            studentDAL = new StudentDAL();
            applicationDAL = new ApplicationDAL();
        }

        public Student GetStudentProfile(int userID)
        {
            return studentDAL.GetStudentByUserID(userID);
        }

        public System.Data.DataTable GetAvailableInternships()
        {
            InternshipOfferDAL offerDAL = new InternshipOfferDAL();
            return offerDAL.GetActiveOffers();
        }

        public bool ApplyForInternship(int studentID, int offerID, string coverLetter)
        {
            // Check if already applied
            if (HasAlreadyApplied(studentID, offerID))
                return false;

            Entities.Application application = new Entities.Application // Fully qualified
            {
                StudentID = studentID,
                OfferID = offerID,
                ApplicationDate = System.DateTime.Now,
                Status = "Pending",
                CoverLetter = coverLetter
            };

            return applicationDAL.CreateApplication(application);
        }

        public System.Data.DataTable GetStudentApplications(int studentID)
        {
            var applications = applicationDAL.GetApplicationsByStudent(studentID);

            // Debug: Check what columns we get from DAL
            Console.WriteLine("=== Debug: GetStudentApplications Columns ===");
            foreach (System.Data.DataColumn column in applications.Columns)
            {
                Console.WriteLine($"Column: {column.ColumnName}");
            }
            Console.WriteLine("=============================================");

            return applications;
        }

        private bool HasAlreadyApplied(int studentID, int offerID)
        {
            System.Data.DataTable applications = applicationDAL.GetApplicationsByStudent(studentID);

            // Debug: Check what columns exist
            Console.WriteLine("=== Debug: Applications Table Columns ===");
            foreach (System.Data.DataColumn column in applications.Columns)
            {
                Console.WriteLine($"Column: {column.ColumnName}");
            }
            Console.WriteLine("=========================================");

            // Try different possible column names
            string offerIdColumn = null;
            if (applications.Columns.Contains("OfferID"))
                offerIdColumn = "OfferID";
            else if (applications.Columns.Contains("InternshipOfferID"))
                offerIdColumn = "InternshipOfferID";
            else if (applications.Columns.Contains("OfferId"))
                offerIdColumn = "OfferId";
            else if (applications.Columns.Contains("InternshipID"))
                offerIdColumn = "InternshipID";

            if (offerIdColumn == null)
            {
                Console.WriteLine("No OfferID column found in applications table");
                return false;
            }

            foreach (System.Data.DataRow row in applications.Rows)
            {
                if (row[offerIdColumn] != DBNull.Value && Convert.ToInt32(row[offerIdColumn]) == offerID)
                    return true;
            }
            return false;
        }
    }
}