using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using InternshipTrackerSystem.Entities;

namespace InternshipTrackerSystem.DAL
{
    public class ApplicationDAL
    {
        private DatabaseHelper dbHelper;

        public ApplicationDAL()
        {
            dbHelper = new DatabaseHelper();
        }

        public bool CreateApplication(Entities.Application application)
        {
            string query = @"INSERT INTO Applications (StudentID, OfferID, ApplicationDate, 
                           Status, CoverLetter, AdditionalDocuments) 
                           VALUES (@StudentID, @OfferID, @ApplicationDate, @Status, 
                           @CoverLetter, @AdditionalDocuments)";

            try
            {
                using (var connection = dbHelper.GetConnection())
                {
                    connection.Open();
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@StudentID", application.StudentID);
                        command.Parameters.AddWithValue("@OfferID", application.OfferID);
                        command.Parameters.AddWithValue("@ApplicationDate", application.ApplicationDate);
                        command.Parameters.AddWithValue("@Status", application.Status);
                        command.Parameters.AddWithValue("@CoverLetter", application.CoverLetter ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@AdditionalDocuments", application.AdditionalDocuments ?? (object)DBNull.Value);
                        return command.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating application: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public DataTable GetApplicationsByStudent(int studentID)
        {
            DataTable dt = new DataTable();
            string query = @"SELECT a.ApplicationID, io.Title, c.CompanyName, a.ApplicationDate, 
                            a.Status, io.ApplicationDeadline 
                            FROM Applications a 
                            INNER JOIN InternshipOffers io ON a.OfferID = io.OfferID 
                            INNER JOIN Companies c ON io.CompanyID = c.CompanyID 
                            WHERE a.StudentID = @StudentID 
                            ORDER BY a.ApplicationDate DESC";

            using (var connection = dbHelper.GetConnection())
            {
                connection.Open();
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@StudentID", studentID);
                    using (var adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            return dt;
        }

        // ADD THIS MISSING METHOD - GetApplicationsByOffer
        public DataTable GetApplicationsByOffer(int offerID)
        {
            DataTable dt = new DataTable();
            string query = @"SELECT a.ApplicationID, s.FirstName, s.LastName, s.StudentIDNumber, 
                            s.Course, a.ApplicationDate, a.Status, a.CoverLetter 
                            FROM Applications a 
                            INNER JOIN Students s ON a.StudentID = s.StudentID 
                            WHERE a.OfferID = @OfferID 
                            ORDER BY a.ApplicationDate DESC";

            using (var connection = dbHelper.GetConnection())
            {
                connection.Open();
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@OfferID", offerID);
                    using (var adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            return dt;
        }

        // ADD THIS MISSING METHOD - UpdateApplicationStatus
        public bool UpdateApplicationStatus(int applicationID, string status)
        {
            string query = "UPDATE Applications SET Status = @Status WHERE ApplicationID = @ApplicationID";

            try
            {
                using (var connection = dbHelper.GetConnection())
                {
                    connection.Open();
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Status", status);
                        command.Parameters.AddWithValue("@ApplicationID", applicationID);
                        return command.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating application status: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // ADDITIONAL HELPER METHOD
        public bool HasStudentApplied(int studentID, int offerID)
        {
            string query = "SELECT COUNT(*) FROM Applications WHERE StudentID = @StudentID AND OfferID = @OfferID";

            using (var connection = dbHelper.GetConnection())
            {
                connection.Open();
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@StudentID", studentID);
                    command.Parameters.AddWithValue("@OfferID", offerID);
                    int count = Convert.ToInt32(command.ExecuteScalar());
                    return count > 0;
                }
            }
        }

        // ADDITIONAL METHOD: Get application by ID
        public Entities.Application GetApplicationByID(int applicationID)
        {
            Entities.Application application = null;
            string query = @"SELECT * FROM Applications WHERE ApplicationID = @ApplicationID";

            using (var connection = dbHelper.GetConnection())
            {
                connection.Open();
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ApplicationID", applicationID);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            application = new Entities.Application
                            {
                                ApplicationID = Convert.ToInt32(reader["ApplicationID"]),
                                StudentID = Convert.ToInt32(reader["StudentID"]),
                                OfferID = Convert.ToInt32(reader["OfferID"]),
                                ApplicationDate = Convert.ToDateTime(reader["ApplicationDate"]),
                                Status = reader["Status"].ToString(),
                                CoverLetter = reader["CoverLetter"]?.ToString(),
                                AdditionalDocuments = reader["AdditionalDocuments"]?.ToString()
                            };
                        }
                    }
                }
            }
            return application;
        }

        // ADDITIONAL METHOD: Get all applications for a company
        public DataTable GetApplicationsByCompany(int companyID)
        {
            DataTable dt = new DataTable();
            string query = @"SELECT a.ApplicationID, s.FirstName, s.LastName, s.StudentIDNumber, 
                            io.Title, c.CompanyName, a.ApplicationDate, a.Status 
                            FROM Applications a 
                            INNER JOIN Students s ON a.StudentID = s.StudentID 
                            INNER JOIN InternshipOffers io ON a.OfferID = io.OfferID 
                            INNER JOIN Companies c ON io.CompanyID = c.CompanyID 
                            WHERE c.CompanyID = @CompanyID 
                            ORDER BY a.ApplicationDate DESC";

            using (var connection = dbHelper.GetConnection())
            {
                connection.Open();
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CompanyID", companyID);
                    using (var adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            return dt;
        }

        // ADDITIONAL METHOD: Delete application
        public bool DeleteApplication(int applicationID)
        {
            string query = "DELETE FROM Applications WHERE ApplicationID = @ApplicationID";

            try
            {
                using (var connection = dbHelper.GetConnection())
                {
                    connection.Open();
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ApplicationID", applicationID);
                        return command.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting application: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
    }
}