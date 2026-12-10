
using Microsoft.Data.Sqlite;

namespace LibraryManagementApp
{
    public static class Database
    {
        private static string connectionString =
            "Data Source=library.db";

        public static void Initialize()
        {
            using var connection = new SqliteConnection(connectionString);
            connection.Open();

            string sql = @"
                CREATE TABLE IF NOT EXISTS attendance_records (
                    AttendanceID INTEGER PRIMARY KEY AUTOINCREMENT,
                    EmployeeID TEXT NOT NULL,
                    Date TEXT NOT NULL,
                    TimeIn TEXT,
                    TimeOut INTEGER,
                    Status TEXT
                );";

            using var command = new SqliteCommand(sql, connection);
            command.ExecuteNonQuery();
        }

        public static SqliteConnection GetConnection()
        {
            return new SqliteConnection(connectionString);
        }
    }
}

