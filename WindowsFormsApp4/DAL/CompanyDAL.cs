using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using InternshipTrackerSystem.Entities;

namespace InternshipTrackerSystem.DAL
{
    public class CompanyDAL
    {
        private DatabaseHelper dbHelper;

        public CompanyDAL()
        {
            dbHelper = new DatabaseHelper();
        }

        public bool CreateCompany(Company company)
        {
            string query = @"INSERT INTO Companies (UserID, CompanyName, Industry, CompanySize, 
                           ContactPerson, ContactEmail, ContactPhone, Address, Website, CreatedDate) 
                           VALUES (@UserID, @CompanyName, @Industry, @CompanySize, @ContactPerson, 
                           @ContactEmail, @ContactPhone, @Address, @Website, @CreatedDate)";

            try
            {
                using (var connection = dbHelper.GetConnection())
                {
                    connection.Open();
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserID", company.UserID);
                        command.Parameters.AddWithValue("@CompanyName", company.CompanyName);
                        command.Parameters.AddWithValue("@Industry", company.Industry ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@CompanySize", company.CompanySize ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@ContactPerson", company.ContactPerson ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@ContactEmail", company.ContactEmail ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@ContactPhone", company.ContactPhone ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@Address", company.Address ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@Website", company.Website ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@CreatedDate", company.CreatedDate);
                        return command.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating company: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public Company GetCompanyByUserID(int userID)
        {
            Company company = null;
            string query = "SELECT * FROM Companies WHERE UserID = @UserID";

            using (var connection = dbHelper.GetConnection())
            {
                connection.Open();
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserID", userID);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            company = new Company
                            {
                                CompanyID = Convert.ToInt32(reader["CompanyID"]),
                                UserID = Convert.ToInt32(reader["UserID"]),
                                CompanyName = reader["CompanyName"].ToString(),
                                Industry = reader["Industry"]?.ToString(),
                                CompanySize = reader["CompanySize"]?.ToString(),
                                ContactPerson = reader["ContactPerson"]?.ToString(),
                                ContactEmail = reader["ContactEmail"]?.ToString(),
                                ContactPhone = reader["ContactPhone"]?.ToString(),
                                Address = reader["Address"]?.ToString(),
                                Website = reader["Website"]?.ToString(),
                                CreatedDate = Convert.ToDateTime(reader["CreatedDate"])
                            };
                        }
                    }
                }
            }
            return company;
        }

        public DataTable GetAllCompanies()
        {
            DataTable dt = new DataTable();
            string query = @"SELECT c.CompanyID, c.CompanyName, c.Industry, c.CompanySize, 
                            c.ContactPerson, c.ContactEmail, u.Username, u.Email 
                            FROM Companies c 
                            INNER JOIN Users u ON c.UserID = u.UserID 
                            WHERE u.IsActive = 1";

            using (var connection = dbHelper.GetConnection())
            {
                connection.Open();
                using (var command = new SqlCommand(query, connection))
                {
                    using (var adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            return dt;
        }
    }
}