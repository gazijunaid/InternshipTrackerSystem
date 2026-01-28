using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using InternshipTrackerSystem.Entities;

namespace InternshipTrackerSystem.DAL
{
    public class SupervisorDAL
    {
        private DatabaseHelper dbHelper;

        public SupervisorDAL()
        {
            dbHelper = new DatabaseHelper();
        }

        public bool CreateSupervisor(Supervisor supervisor)
        {
            string query = @"INSERT INTO Supervisors (UserID, FirstName, LastName, Department, 
                           Email, Phone, CreatedDate) 
                           VALUES (@UserID, @FirstName, @LastName, @Department, @Email, @Phone, @CreatedDate)";

            try
            {
                using (var connection = dbHelper.GetConnection())
                {
                    connection.Open();
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserID", supervisor.UserID);
                        command.Parameters.AddWithValue("@FirstName", supervisor.FirstName);
                        command.Parameters.AddWithValue("@LastName", supervisor.LastName);
                        command.Parameters.AddWithValue("@Department", supervisor.Department ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@Email", supervisor.Email ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@Phone", supervisor.Phone ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@CreatedDate", supervisor.CreatedDate);
                        return command.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating supervisor: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public Supervisor GetSupervisorByUserID(int userID)
        {
            Supervisor supervisor = null;
            string query = "SELECT * FROM Supervisors WHERE UserID = @UserID";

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
                            supervisor = new Supervisor
                            {
                                SupervisorID = Convert.ToInt32(reader["SupervisorID"]),
                                UserID = Convert.ToInt32(reader["UserID"]),
                                FirstName = reader["FirstName"].ToString(),
                                LastName = reader["LastName"].ToString(),
                                Department = reader["Department"]?.ToString(),
                                Email = reader["Email"]?.ToString(),
                                Phone = reader["Phone"]?.ToString(),
                                CreatedDate = Convert.ToDateTime(reader["CreatedDate"])
                            };
                        }
                    }
                }
            }
            return supervisor;
        }
    }
}