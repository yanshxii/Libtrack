
using Microsoft.Data.Sqlite;
using System;
using System.IO;

namespace LibTrack;

public static class Database
{
    public static string DatabasePath =>
        Path.Combine(AppContext.BaseDirectory, "libtrack.db");

    public static string ConnectionString =>
        $"Data Source={DatabasePath}";

    public static SqliteConnection GetConnection()
    {
        var connection = new SqliteConnection(ConnectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "PRAGMA foreign_keys = ON;";
        command.ExecuteNonQuery();

        return connection;
    }

    public static void Initialize()
    {
        Directory.CreateDirectory(AppContext.BaseDirectory);

        using var connection = GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = """
        CREATE TABLE IF NOT EXISTS Categories (
            CategoryID INTEGER PRIMARY KEY AUTOINCREMENT,
            CategoryName TEXT NOT NULL UNIQUE,
            Description TEXT
        );

        CREATE TABLE IF NOT EXISTS Books (
            BookID INTEGER PRIMARY KEY AUTOINCREMENT,
            Title TEXT NOT NULL,
            Author TEXT NOT NULL,
            CategoryID INTEGER,
            Description TEXT,
            FOREIGN KEY (CategoryID) REFERENCES Categories(CategoryID)
        );

        CREATE TABLE IF NOT EXISTS BookCopies (
            CopyID INTEGER PRIMARY KEY AUTOINCREMENT,
            BookID INTEGER NOT NULL,
            Status TEXT NOT NULL DEFAULT 'Available'
                CHECK (Status IN ('Available', 'Borrowed', 'Sold')),
            AcquisitionDate TEXT NOT NULL,
            FOREIGN KEY (BookID) REFERENCES Books(BookID)
        );

        CREATE TABLE IF NOT EXISTS Borrowers (
            BorrowerID INTEGER PRIMARY KEY AUTOINCREMENT,
            FullName TEXT NOT NULL,
            ContactNumber TEXT,
            Address TEXT
        );

        CREATE TABLE IF NOT EXISTS Transactions (
            TransactionID INTEGER PRIMARY KEY AUTOINCREMENT,
            TransactionDate TEXT NOT NULL,
            TotalAmount REAL NOT NULL DEFAULT 0,
            TransactionType TEXT NOT NULL
                CHECK (TransactionType IN ('Borrowing', 'Sale'))
        );

        CREATE TABLE IF NOT EXISTS BorrowTransactions (
            TransactionID INTEGER PRIMARY KEY,
            BorrowerID INTEGER NOT NULL,
            CopyID INTEGER NOT NULL,
            DueDate TEXT NOT NULL,
            ReturnDate TEXT,
            BorrowingFee REAL NOT NULL DEFAULT 0,
            Status TEXT NOT NULL DEFAULT 'Active'
                CHECK (Status IN ('Active', 'Returned', 'Overdue')),
            FOREIGN KEY (TransactionID) REFERENCES Transactions(TransactionID),
            FOREIGN KEY (BorrowerID) REFERENCES Borrowers(BorrowerID),
            FOREIGN KEY (CopyID) REFERENCES BookCopies(CopyID)
        );

        CREATE TABLE IF NOT EXISTS SalesTransactions (
            SalesTransactionID INTEGER PRIMARY KEY AUTOINCREMENT,
            TransactionID INTEGER NOT NULL UNIQUE,
            BookID INTEGER NOT NULL,
            QuantitySold INTEGER NOT NULL DEFAULT 1,
            UnitPrice REAL NOT NULL DEFAULT 0,

            FOREIGN KEY (TransactionID)
                REFERENCES Transactions(TransactionID),

            FOREIGN KEY (BookID)
                REFERENCES Books(BookID)
        );

        CREATE TABLE IF NOT EXISTS SalesTransactionCopies (
            SalesTransactionID INTEGER NOT NULL,
            CopyID INTEGER NOT NULL,
            PRIMARY KEY (SalesTransactionID, CopyID),
            FOREIGN KEY (SalesTransactionID)
                REFERENCES SalesTransactions(SalesTransactionID),
            FOREIGN KEY (CopyID)
                REFERENCES BookCopies(CopyID)
        );

        CREATE TABLE IF NOT EXISTS Employees (
            EmployeeID INTEGER PRIMARY KEY AUTOINCREMENT,
            FullName TEXT NOT NULL,
            Position TEXT NOT NULL,
            ContactNumber TEXT
        );

        CREATE TABLE IF NOT EXISTS AttendanceRecords (
            AttendanceID INTEGER PRIMARY KEY AUTOINCREMENT,
            EmployeeID INTEGER NOT NULL,
            FullName TEXT NOT NULL,
            AttendanceDate TEXT NOT NULL,
            TimeIn TEXT,
            TimeOut TEXT,
            MorningTimeIn TEXT,
            MorningTimeOut TEXT,
            AfternoonTimeIn TEXT,
            AfternoonTimeOut TEXT,
            FOREIGN KEY (EmployeeID) REFERENCES Employees(EmployeeID),
            UNIQUE(EmployeeID, AttendanceDate)
        );

        CREATE TABLE IF NOT EXISTS Payments (
            PaymentId INTEGER PRIMARY KEY AUTOINCREMENT,
            TransactionId INTEGER NOT NULL UNIQUE,
            PaymentDate TEXT NOT NULL,
            PaymentMethod TEXT NOT NULL,
            PaymentStatus TEXT NOT NULL DEFAULT 'Pending',
            FOREIGN KEY (TransactionId)
                REFERENCES Transactions(TransactionID)
        );

        CREATE INDEX IF NOT EXISTS IX_Books_Title
            ON Books(Title);

        CREATE INDEX IF NOT EXISTS IX_BookCopies_BookID
            ON BookCopies(BookID);

        CREATE INDEX IF NOT EXISTS IX_BookCopies_Status
            ON BookCopies(Status);

        CREATE INDEX IF NOT EXISTS IX_BorrowTransactions_BorrowerID
            ON BorrowTransactions(BorrowerID);

        CREATE INDEX IF NOT EXISTS IX_AttendanceRecords_Date
            ON AttendanceRecords(AttendanceDate);
        """;

        command.ExecuteNonQuery();
        EnsureBookArchiveColumn();

        SeedCategories(connection);
    }

    private static void EnsureBookArchiveColumn()
    {
        using var connection = GetConnection();

        using var checkCommand = new SqliteCommand(
            "PRAGMA table_info(Books);",
            connection);

        bool columnExists = false;

        using (var reader = checkCommand.ExecuteReader())
        {
            while (reader.Read())
            {
                if (reader["name"]?.ToString() == "IsDeleted")
                {
                    columnExists = true;
                    break;
                }
            }
        }

        if (!columnExists)
        {
            using var alterCommand = new SqliteCommand(
                @"ALTER TABLE Books
                ADD COLUMN IsDeleted INTEGER NOT NULL DEFAULT 0;",
                connection);

            alterCommand.ExecuteNonQuery();
        }
    }


    private static void AddColumnIfMissing(
        SqliteConnection connection,
        string tableName,
        string columnName,
        string columnDefinition)
    {
        using var checkCommand = connection.CreateCommand();
        checkCommand.CommandText = $"PRAGMA table_info({tableName});";

        using var reader = checkCommand.ExecuteReader();

        while (reader.Read())
        {
            if (string.Equals(
                reader["name"]?.ToString(),
                columnName,
                StringComparison.OrdinalIgnoreCase))
            {
                return;
            }
        }

        reader.Close();

        using var alterCommand = connection.CreateCommand();
        alterCommand.CommandText =
            $"ALTER TABLE {tableName} ADD COLUMN {columnName} {columnDefinition};";

        alterCommand.ExecuteNonQuery();
    }

    private static void SeedCategories(SqliteConnection connection)
    {
        string[] categories =
        {
            "Fiction",
            "Non-Fiction",
            "Science",
            "History",
            "Technology",
            "Reference"
        };

        foreach (string category in categories)
        {
            using var command = connection.CreateCommand();
            command.CommandText = """
                INSERT OR IGNORE INTO Categories (CategoryName)
                VALUES ($name);
                """;
            command.Parameters.AddWithValue("$name", category);
            command.ExecuteNonQuery();
        }
    }
}
