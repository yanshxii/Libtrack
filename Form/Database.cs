
    using Microsoft.Data.Sqlite;

    namespace LibraryManagementApp
    {
        public class Database
        {
            private static string connectionString =
                "Data Source=library.db";

            public static void Initialize()
            {
                using var connection = new SqliteConnection(connectionString);
                connection.Open();

                string sql = @"
                    CREATE TABLE IF NOT EXISTS Books (
                        BookID INTEGER PRIMARY KEY AUTOINCREMENT,
                        Title TEXT NOT NULL,
                        Author TEXT NOT NULL,
                        Category TEXT,
                        Quantity INTEGER NOT NULL
                    );";

                using var command = new SqliteCommand(sql, connection);
                command.ExecuteNonQuery();
            }

            public static SqliteConnection GetConnection()
            {
                return new SqliteConnection(connectionString);
            }
        

        public static SqliteConnection Open()
            {
                var conn = new SqliteConnection(
                    "Data Source=library.db");

                conn.Open();
                return conn;
            }
        }
    }

