using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using InternshipTrackerSystem.DAL;
using InternshipTrackerSystem.Entities;

namespace InternshipTrackerSystem.BLL
{
    public class SupervisorBLL
    {
        private SupervisorDAL supervisorDAL;
        private DatabaseHelper dbHelper;

        public SupervisorBLL()
        {
            supervisorDAL = new SupervisorDAL();
            dbHelper = new DatabaseHelper();
        }

        public DataTable GetAssignedStudents(int supervisorID)
        {
            DataTable dt = new DataTable();
            string query = @"SELECT s.StudentID, 
                                    s.FirstName + ' ' + s.LastName as FullName,
                                    s.StudentIDNumber,
                                    s.Course,
                                    s.YearOfStudy,
                                    s.GPA,
                                    c.CompanyName as InternshipCompany,
                                    a.Status as InternshipStatus
                             FROM Students s
                             INNER JOIN StudentSupervisorAssignments ssa ON s.StudentID = ssa.StudentID
                             LEFT JOIN Applications a ON s.StudentID = a.StudentID AND a.Status = 'Accepted'
                             LEFT JOIN InternshipOffers io ON a.OfferID = io.OfferID
                             LEFT JOIN Companies c ON io.CompanyID = c.CompanyID
                             WHERE ssa.SupervisorID = @SupervisorID AND ssa.IsActive = 1
                             ORDER BY s.LastName, s.FirstName";

            try
            {
                using (var connection = dbHelper.GetConnection())
                {
                    connection.Open();
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@SupervisorID", supervisorID);
                        using (var adapter = new SqlDataAdapter(command))
                        {
                            adapter.Fill(dt);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading assigned students: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return dt;
        }

        public DataTable GetStudentReports(int supervisorID)
        {
            DataTable dt = new DataTable();
            string query = @"SELECT sr.ReportID,
                                    s.FirstName + ' ' + s.LastName as StudentName,
                                    sr.ReportType,
                                    sr.ReportTitle,
                                    sr.SubmissionDate,
                                    CASE 
                                        WHEN sr.SupervisorFeedback IS NULL THEN 'Pending Review'
                                        WHEN DATEDIFF(day, sr.SubmissionDate, GETDATE()) > 7 THEN 'Overdue'
                                        ELSE 'Reviewed'
                                    END as Status,
                                    DATEDIFF(day, sr.SubmissionDate, GETDATE()) as DaysSinceSubmission
                             FROM StudentReports sr
                             INNER JOIN Students s ON sr.StudentID = s.StudentID
                             INNER JOIN StudentSupervisorAssignments ssa ON s.StudentID = ssa.StudentID
                             WHERE ssa.SupervisorID = @SupervisorID AND ssa.IsActive = 1
                             ORDER BY sr.SubmissionDate DESC";

            try
            {
                using (var connection = dbHelper.GetConnection())
                {
                    connection.Open();
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@SupervisorID", supervisorID);
                        using (var adapter = new SqlDataAdapter(command))
                        {
                            adapter.Fill(dt);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading student reports: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return dt;
        }

        public DataTable GetEvaluations(int supervisorID)
        {
            DataTable dt = new DataTable();
            string query = @"SELECT e.EvaluationID,
                                    s.FirstName + ' ' + s.LastName as StudentName,
                                    c.CompanyName as Company,
                                    e.TechnicalSkills,
                                    e.CommunicationSkills,
                                    e.Punctuality,
                                    e.OverallPerformance,
                                    e.EvaluationDate
                             FROM Evaluations e
                             INNER JOIN Students s ON e.StudentID = s.StudentID
                             INNER JOIN InternshipOffers io ON e.OfferID = io.OfferID
                             INNER JOIN Companies c ON io.CompanyID = c.CompanyID
                             WHERE e.SupervisorID = @SupervisorID
                             ORDER BY e.EvaluationDate DESC";

            try
            {
                using (var connection = dbHelper.GetConnection())
                {
                    connection.Open();
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@SupervisorID", supervisorID);
                        using (var adapter = new SqlDataAdapter(command))
                        {
                            adapter.Fill(dt);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading evaluations: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return dt;
        }

        public bool SubmitEvaluation(Evaluation evaluation)
        {
            string query = @"INSERT INTO Evaluations (StudentID, SupervisorID, OfferID, 
                                   TechnicalSkills, CommunicationSkills, Punctuality, 
                                   OverallPerformance, Comments, EvaluationDate)
                             VALUES (@StudentID, @SupervisorID, @OfferID, 
                                   @TechnicalSkills, @CommunicationSkills, @Punctuality, 
                                   @OverallPerformance, @Comments, @EvaluationDate)";

            try
            {
                using (var connection = dbHelper.GetConnection())
                {
                    connection.Open();
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@StudentID", evaluation.StudentID);
                        command.Parameters.AddWithValue("@SupervisorID", evaluation.SupervisorID);
                        command.Parameters.AddWithValue("@OfferID", evaluation.OfferID);
                        command.Parameters.AddWithValue("@TechnicalSkills", evaluation.TechnicalSkills);
                        command.Parameters.AddWithValue("@CommunicationSkills", evaluation.CommunicationSkills);
                        command.Parameters.AddWithValue("@Punctuality", evaluation.Punctuality);
                        command.Parameters.AddWithValue("@OverallPerformance", evaluation.OverallPerformance);
                        command.Parameters.AddWithValue("@Comments", evaluation.Comments ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@EvaluationDate", evaluation.EvaluationDate);

                        return command.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error submitting evaluation: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public bool SubmitReportFeedback(int reportID, string feedback, bool isApproved)
        {
            string query = @"UPDATE StudentReports 
                             SET SupervisorFeedback = @Feedback, 
                                 FeedbackDate = GETDATE()
                             WHERE ReportID = @ReportID";

            try
            {
                using (var connection = dbHelper.GetConnection())
                {
                    connection.Open();
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Feedback", feedback);
                        command.Parameters.AddWithValue("@ReportID", reportID);

                        return command.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error submitting feedback: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public DataTable GetStudentDetails(int studentID)
        {
            DataTable dt = new DataTable();
            string query = @"SELECT s.StudentID, s.FirstName, s.LastName, s.StudentIDNumber,
                                    s.Course, s.YearOfStudy, s.GPA, s.Phone, s.Email,
                                    c.CompanyName, io.Title as InternshipTitle,
                                    a.Status as ApplicationStatus
                             FROM Students s
                             LEFT JOIN Applications a ON s.StudentID = a.StudentID
                             LEFT JOIN InternshipOffers io ON a.OfferID = io.OfferID
                             LEFT JOIN Companies c ON io.CompanyID = c.CompanyID
                             WHERE s.StudentID = @StudentID";

            try
            {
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
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading student details: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return dt;
        }

        public DataTable GetReportDetails(int reportID)
        {
            DataTable dt = new DataTable();
            string query = @"SELECT sr.ReportID, sr.ReportType, sr.ReportTitle, 
                                    sr.ReportContent, sr.FilePath, sr.SubmissionDate,
                                    sr.SupervisorFeedback, sr.FeedbackDate,
                                    s.FirstName + ' ' + s.LastName as StudentName
                             FROM StudentReports sr
                             INNER JOIN Students s ON sr.StudentID = s.StudentID
                             WHERE sr.ReportID = @ReportID";

            try
            {
                using (var connection = dbHelper.GetConnection())
                {
                    connection.Open();
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ReportID", reportID);
                        using (var adapter = new SqlDataAdapter(command))
                        {
                            adapter.Fill(dt);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading report details: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return dt;
        }

        public int GetPendingReportsCount(int supervisorID)
        {
            string query = @"SELECT COUNT(*) 
                             FROM StudentReports sr
                             INNER JOIN Students s ON sr.StudentID = s.StudentID
                             INNER JOIN StudentSupervisorAssignments ssa ON s.StudentID = ssa.StudentID
                             WHERE ssa.SupervisorID = @SupervisorID 
                             AND sr.SupervisorFeedback IS NULL
                             AND ssa.IsActive = 1";

            try
            {
                using (var connection = dbHelper.GetConnection())
                {
                    connection.Open();
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@SupervisorID", supervisorID);
                        return Convert.ToInt32(command.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error getting pending reports count: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 0;
            }
        }

        public int GetCompletedEvaluationsCount(int supervisorID)
        {
            string query = @"SELECT COUNT(*) 
                             FROM Evaluations 
                             WHERE SupervisorID = @SupervisorID";

            try
            {
                using (var connection = dbHelper.GetConnection())
                {
                    connection.Open();
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@SupervisorID", supervisorID);
                        return Convert.ToInt32(command.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error getting completed evaluations count: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 0;
            }
        }

        public int GetAssignedStudentsCount(int supervisorID)
        {
            string query = @"SELECT COUNT(*) 
                             FROM StudentSupervisorAssignments 
                             WHERE SupervisorID = @SupervisorID AND IsActive = 1";

            try
            {
                using (var connection = dbHelper.GetConnection())
                {
                    connection.Open();
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@SupervisorID", supervisorID);
                        return Convert.ToInt32(command.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error getting assigned students count: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 0;
            }
        }

        public int GetOverdueReportsCount(int supervisorID)
        {
            string query = @"SELECT COUNT(*) 
                             FROM StudentReports sr
                             INNER JOIN Students s ON sr.StudentID = s.StudentID
                             INNER JOIN StudentSupervisorAssignments ssa ON s.StudentID = ssa.StudentID
                             WHERE ssa.SupervisorID = @SupervisorID 
                             AND sr.SupervisorFeedback IS NULL
                             AND DATEDIFF(day, sr.SubmissionDate, GETDATE()) > 7
                             AND ssa.IsActive = 1";

            try
            {
                using (var connection = dbHelper.GetConnection())
                {
                    connection.Open();
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@SupervisorID", supervisorID);
                        return Convert.ToInt32(command.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error getting overdue reports count: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 0;
            }
        }

        public bool UpdateSupervisorProfile(Supervisor supervisor)
        {
            string query = @"UPDATE Supervisors 
                             SET FirstName = @FirstName,
                                 LastName = @LastName,
                                 Department = @Department,
                                 Phone = @Phone
                             WHERE SupervisorID = @SupervisorID";

            try
            {
                using (var connection = dbHelper.GetConnection())
                {
                    connection.Open();
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@FirstName", supervisor.FirstName);
                        command.Parameters.AddWithValue("@LastName", supervisor.LastName);
                        command.Parameters.AddWithValue("@Department", supervisor.Department ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@Phone", supervisor.Phone ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@SupervisorID", supervisor.SupervisorID);

                        return command.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating supervisor profile: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public Supervisor GetSupervisorByUserID(int userID)
        {
            Supervisor supervisor = null;
            string query = "SELECT * FROM Supervisors WHERE UserID = @UserID";

            try
            {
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
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading supervisor profile: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return supervisor;
        }

        public DataTable GetStudentInternshipDetails(int studentID)
        {
            DataTable dt = new DataTable();
            string query = @"SELECT a.ApplicationID, c.CompanyName, io.Title as InternshipTitle,
                                    io.Duration, io.Location, a.ApplicationDate, a.Status,
                                    io.ApplicationDeadline
                             FROM Applications a
                             INNER JOIN InternshipOffers io ON a.OfferID = io.OfferID
                             INNER JOIN Companies c ON io.CompanyID = c.CompanyID
                             WHERE a.StudentID = @StudentID
                             ORDER BY a.ApplicationDate DESC";

            try
            {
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
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading student internship details: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return dt;
        }

        public bool SendReminderToStudent(int studentID, string message)
        {
            // This would typically integrate with an email service
            // For now, we'll just log the reminder
            string query = @"INSERT INTO StudentReminders (StudentID, Message, SentDate, SentBy)
                             VALUES (@StudentID, @Message, GETDATE(), 'Supervisor')";

            try
            {
                using (var connection = dbHelper.GetConnection())
                {
                    connection.Open();
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@StudentID", studentID);
                        command.Parameters.AddWithValue("@Message", message);

                        return command.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error sending reminder: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public DataTable GetEvaluationSummary(int supervisorID)
        {
            DataTable dt = new DataTable();
            string query = @"SELECT 
                                AVG(CAST(TechnicalSkills as float)) as AvgTechnical,
                                AVG(CAST(CommunicationSkills as float)) as AvgCommunication,
                                AVG(CAST(Punctuality as float)) as AvgPunctuality,
                                AVG(CAST(OverallPerformance as float)) as AvgOverall,
                                COUNT(*) as TotalEvaluations
                             FROM Evaluations
                             WHERE SupervisorID = @SupervisorID";

            try
            {
                using (var connection = dbHelper.GetConnection())
                {
                    connection.Open();
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@SupervisorID", supervisorID);
                        using (var adapter = new SqlDataAdapter(command))
                        {
                            adapter.Fill(dt);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading evaluation summary: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return dt;
        }
    }
}