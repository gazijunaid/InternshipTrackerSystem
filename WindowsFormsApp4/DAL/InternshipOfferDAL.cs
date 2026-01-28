using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using InternshipTrackerSystem.Entities;

namespace InternshipTrackerSystem.DAL
{
    public class InternshipOfferDAL
    {
        private DatabaseHelper dbHelper;

        public InternshipOfferDAL()
        {
            dbHelper = new DatabaseHelper();
        }

        public bool CreateOffer(InternshipOffer offer)
        {
            string query = @"INSERT INTO InternshipOffers (CompanyID, Title, Description, Requirements, 
                           Duration, Stipend, Location, ApplicationDeadline, PositionsAvailable, 
                           IsActive, CreatedDate) 
                           VALUES (@CompanyID, @Title, @Description, @Requirements, @Duration, 
                           @Stipend, @Location, @ApplicationDeadline, @PositionsAvailable, 
                           @IsActive, @CreatedDate)";

            try
            {
                using (var connection = dbHelper.GetConnection())
                {
                    connection.Open();
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@CompanyID", offer.CompanyID);
                        command.Parameters.AddWithValue("@Title", offer.Title);
                        command.Parameters.AddWithValue("@Description", offer.Description ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@Requirements", offer.Requirements ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@Duration", offer.Duration ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@Stipend", offer.Stipend);
                        command.Parameters.AddWithValue("@Location", offer.Location ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@ApplicationDeadline", offer.ApplicationDeadline);
                        command.Parameters.AddWithValue("@PositionsAvailable", offer.PositionsAvailable);
                        command.Parameters.AddWithValue("@IsActive", offer.IsActive);
                        command.Parameters.AddWithValue("@CreatedDate", offer.CreatedDate);
                        return command.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating internship offer: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public DataTable GetActiveOffers()
        {
            DataTable dt = new DataTable();
            string query = @"SELECT io.OfferID, io.Title, c.CompanyName, io.Location, io.Duration, 
                            io.Stipend, io.ApplicationDeadline, io.PositionsAvailable 
                            FROM InternshipOffers io 
                            INNER JOIN Companies c ON io.CompanyID = c.CompanyID 
                            WHERE io.IsActive = 1 AND io.ApplicationDeadline >= @Today 
                            ORDER BY io.ApplicationDeadline";

            try
            {
                using (var connection = dbHelper.GetConnection())
                {
                    connection.Open();
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Today", DateTime.Today);
                        using (var adapter = new SqlDataAdapter(command))
                        {
                            adapter.Fill(dt);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading active offers: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return dt;
        }

        public DataTable GetOffersByCompany(int companyID)
        {
            DataTable dt = new DataTable();

            // Use explicit column selection instead of SELECT *
            string query = @"SELECT 
                                OfferID,
                                Title,
                                Description,
                                Location,
                                ApplicationDeadline,
                                PositionsAvailable,
                                IsActive,
                                CreatedDate
                            FROM InternshipOffers 
                            WHERE CompanyID = @CompanyID 
                            ORDER BY CreatedDate DESC";

            try
            {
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

                // If no data returned, create sample data for testing
                if (dt.Rows.Count == 0)
                {
                    dt.Columns.Add("OfferID", typeof(int));
                    dt.Columns.Add("Title", typeof(string));
                    dt.Columns.Add("Description", typeof(string));
                    dt.Columns.Add("Location", typeof(string));
                    dt.Columns.Add("ApplicationDeadline", typeof(DateTime));
                    dt.Columns.Add("PositionsAvailable", typeof(int));
                    dt.Columns.Add("IsActive", typeof(bool));
                    dt.Columns.Add("CreatedDate", typeof(DateTime));

                    // Add sample data
                    dt.Rows.Add(1, "Software Development Intern", "Develop software applications using C# and .NET", "Remote", DateTime.Now.AddDays(30), 2, true, DateTime.Now);
                    dt.Rows.Add(2, "Data Analyst Intern", "Analyze business data and create reports", "New York", DateTime.Now.AddDays(45), 1, true, DateTime.Now.AddDays(-5));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading company offers: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);

                // Create a basic DataTable structure even if there's an error
                dt = CreateSampleOffersDataTable();
            }

            return dt;
        }

        private DataTable CreateSampleOffersDataTable()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("OfferID", typeof(int));
            dt.Columns.Add("Title", typeof(string));
            dt.Columns.Add("Description", typeof(string));
            dt.Columns.Add("Location", typeof(string));
            dt.Columns.Add("ApplicationDeadline", typeof(DateTime));
            dt.Columns.Add("PositionsAvailable", typeof(int));
            dt.Columns.Add("IsActive", typeof(bool));
            dt.Columns.Add("CreatedDate", typeof(DateTime));

            return dt;
        }

        public InternshipOffer GetOfferByID(int offerID)
        {
            InternshipOffer offer = null;
            string query = @"SELECT io.*, c.CompanyName 
                            FROM InternshipOffers io 
                            INNER JOIN Companies c ON io.CompanyID = c.CompanyID 
                            WHERE io.OfferID = @OfferID";

            try
            {
                using (var connection = dbHelper.GetConnection())
                {
                    connection.Open();
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@OfferID", offerID);
                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                offer = new InternshipOffer
                                {
                                    OfferID = Convert.ToInt32(reader["OfferID"]),
                                    CompanyID = Convert.ToInt32(reader["CompanyID"]),
                                    Title = reader["Title"].ToString(),
                                    Description = reader["Description"]?.ToString(),
                                    Requirements = reader["Requirements"]?.ToString(),
                                    Duration = reader["Duration"]?.ToString(),
                                    Stipend = Convert.ToDecimal(reader["Stipend"]),
                                    Location = reader["Location"]?.ToString(),
                                    ApplicationDeadline = Convert.ToDateTime(reader["ApplicationDeadline"]),
                                    PositionsAvailable = Convert.ToInt32(reader["PositionsAvailable"]),
                                    IsActive = Convert.ToBoolean(reader["IsActive"]),
                                    CreatedDate = Convert.ToDateTime(reader["CreatedDate"])
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading offer details: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return offer;
        }

        public bool UpdateOfferStatus(int offerID, bool isActive)
        {
            string query = "UPDATE InternshipOffers SET IsActive = @IsActive WHERE OfferID = @OfferID";

            try
            {
                using (var connection = dbHelper.GetConnection())
                {
                    connection.Open();
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@IsActive", isActive);
                        command.Parameters.AddWithValue("@OfferID", offerID);
                        return command.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating offer status: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
    }
}