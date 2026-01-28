using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using InternshipTrackerSystem.Entities;

namespace InternshipTrackerSystem.DAL
{
    public class StudentDAL
    {
        private DatabaseHelper dbHelper;

        public StudentDAL()
        {
            dbHelper = new DatabaseHelper();
        }

        public bool CreateStudent(Student student)
        {
            string query = @"INSERT INTO Students (UserID, FirstName, LastName, StudentIDNumber, 
                           Phone, Address, Course, YearOfStudy, GPA, ResumeFilePath, CreatedDate) 
                           VALUES (@UserID, @FirstName, @LastName, @StudentIDNumber, @Phone, 
                           @Address, @Course, @YearOfStudy, @GPA, @ResumeFilePath, @CreatedDate)";

            try
            {
                using (var connection = dbHelper.GetConnection())
                {
                    connection.Open();
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserID", student.UserID);
                        command.Parameters.AddWithValue("@FirstName", student.FirstName);
                        command.Parameters.AddWithValue("@LastName", student.LastName);
                        command.Parameters.AddWithValue("@StudentIDNumber", student.StudentIDNumber);
                        command.Parameters.AddWithValue("@Phone", student.Phone ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@Address", student.Address ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@Course", student.Course ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@YearOfStudy", student.YearOfStudy);
                        command.Parameters.AddWithValue("@GPA", student.GPA);
                        command.Parameters.AddWithValue("@ResumeFilePath", student.ResumeFilePath ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@CreatedDate", student.CreatedDate);
                        return command.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating student: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public Student GetStudentByUserID(int userID)
        {
            Student student = null;
            string query = "SELECT * FROM Students WHERE UserID = @UserID";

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
                            student = new Student
                            {
                                StudentID = Convert.ToInt32(reader["StudentID"]),
                                UserID = Convert.ToInt32(reader["UserID"]),
                                FirstName = reader["FirstName"].ToString(),
                                LastName = reader["LastName"].ToString(),
                                StudentIDNumber = reader["StudentIDNumber"].ToString(),
                                Phone = reader["Phone"]?.ToString(),
                                Address = reader["Address"]?.ToString(),
                                Course = reader["Course"]?.ToString(),
                                YearOfStudy = Convert.ToInt32(reader["YearOfStudy"]),
                                GPA = Convert.ToDecimal(reader["GPA"]),
                                ResumeFilePath = reader["ResumeFilePath"]?.ToString(),
                                CreatedDate = Convert.ToDateTime(reader["CreatedDate"])
                            };
                        }
                    }
                }
            }
            return student;
        }

        public DataTable GetAllStudents()
        {
            DataTable dt = new DataTable();
            string query = @"SELECT s.StudentID, s.FirstName, s.LastName, s.StudentIDNumber, 
                            s.Course, s.YearOfStudy, s.GPA, u.Email 
                            FROM Students s 
                            INNER JOIN Users u ON s.UserID = u.UserID 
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