using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.IO;

namespace InternshipTrackerSystem.DAL
{
    public class DatabaseHelper
    {
        private string connectionString;

        public DatabaseHelper()
        {
            // Try different connection strings for LocalDB
            string basePath = AppDomain.CurrentDomain.BaseDirectory;
            string mdfPath = Path.Combine(basePath, "InternshipTrackerSystem.mdf");

            if (File.Exists(mdfPath))
            {
                connectionString = $@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename={mdfPath};Integrated Security=True;Connect Timeout=30";
            }
            else
            {
                // Fallback connection string
                connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=InternshipTrackerSystem;Integrated Security=True;Connect Timeout=30";
            }
        }

        public SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        public bool TestConnection()
        {
            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database connection failed: {ex.Message}\n\nConnection String: {connectionString}",
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public void ExecuteNonQuery(string query, SqlParameter[] parameters = null)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                using (var command = new SqlCommand(query, connection))
                {
                    if (parameters != null)
                        command.Parameters.AddRange(parameters);
                    command.ExecuteNonQuery();
                }
            }
        }

        // Add this method to initialize the database if it doesn't exist
        public void InitializeDatabase()
        {
            try
            {
                string createDbQuery = @"
                IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'InternshipTrackerSystem')
                BEGIN
                    CREATE DATABASE InternshipTrackerSystem;
                END";

                using (var connection = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=master;Integrated Security=True"))
                {
                    connection.Open();
                    using (var command = new SqlCommand(createDbQuery, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                }

                // Now create tables
                CreateTables();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error initializing database: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CreateTables()
        {
            string createTablesQuery = @"
            USE InternshipTrackerSystem;

            IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Users' AND xtype='U')
            BEGIN
                CREATE TABLE Users (
                    UserID INT IDENTITY(1,1) PRIMARY KEY,
                    Username NVARCHAR(50) UNIQUE NOT NULL,
                    Email NVARCHAR(100) UNIQUE NOT NULL,
                    Password NVARCHAR(255) NOT NULL,
                    UserRole NVARCHAR(20) NOT NULL CHECK (UserRole IN ('Student', 'CompanyHR', 'Supervisor', 'Administrator')),
                    IsActive BIT DEFAULT 1,
                    CreatedDate DATETIME DEFAULT GETDATE()
                );

                -- Insert default administrator
                INSERT INTO Users (Username, Email, Password, UserRole) 
                VALUES ('admin', 'admin@university.edu', 'admin123', 'Administrator');

                PRINT 'Users table created successfully.';
            END
            ELSE
            BEGIN
                PRINT 'Users table already exists.';
            END";

            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    using (var command = new SqlCommand(createTablesQuery, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating tables: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}