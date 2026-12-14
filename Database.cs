
using Microsoft.Data.Sqlite;

namespace LibTrack;

public static class Database
{
    public static string ConnectionString =
        $"Data Source={Path.Combine(AppContext.BaseDirectory, "libtrack.db")}";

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
        using var connection = GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = @"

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
    FOREIGN KEY(CategoryID)
        REFERENCES Categories(CategoryID)
);

CREATE TABLE IF NOT EXISTS BookCopies (
    CopyID INTEGER PRIMARY KEY AUTOINCREMENT,
    BookID INTEGER NOT NULL,
    Status TEXT NOT NULL DEFAULT 'Available',
    AcquisitionDate TEXT,
    FOREIGN KEY(BookID)
        REFERENCES Books(BookID)
);

CREATE TABLE IF NOT EXISTS Borrowers (
    BorrowerID INTEGER PRIMARY KEY AUTOINCREMENT,
    FullName TEXT NOT NULL,
    ContactNumber TEXT,
    Address TEXT
);

CREATE TABLE IF NOT EXISTS Transactions (
    TransactionID INTEGER PRIMARY KEY AUTOINCREMENT,
    TransactionType TEXT NOT NULL,
    TransactionDate TEXT NOT NULL,
    TotalAmount REAL NOT NULL DEFAULT 0
);

CREATE TABLE IF NOT EXISTS BorrowTransactions (
    BorrowTransactionID INTEGER PRIMARY KEY AUTOINCREMENT,
    TransactionID INTEGER NOT NULL UNIQUE,
    BorrowerID INTEGER NOT NULL,
    BookCopyID INTEGER NOT NULL,
    BorrowingDate TEXT NOT NULL,
    DueDate TEXT NOT NULL,
    ReturnDate TEXT,
    BorrowingFee REAL NOT NULL DEFAULT 0,
    Status TEXT NOT NULL DEFAULT 'Borrowed',

    FOREIGN KEY(TransactionID)
        REFERENCES Transactions(TransactionID),

    FOREIGN KEY(BorrowerID)
        REFERENCES Borrowers(BorrowerID),

    FOREIGN KEY(BookCopyID)
        REFERENCES BookCopies(CopyID)
);

CREATE TABLE IF NOT EXISTS SalesTransactions (
    SalesTransactionID INTEGER PRIMARY KEY AUTOINCREMENT,
    TransactionID INTEGER NOT NULL UNIQUE,
    CustomerName TEXT NOT NULL,
    SaleDate TEXT NOT NULL,

    FOREIGN KEY(TransactionID)
        REFERENCES Transactions(TransactionID)
);

CREATE TABLE IF NOT EXISTS SalesTransactionCopies (
    SalesTransactionID INTEGER NOT NULL,
    BookCopyID INTEGER NOT NULL UNIQUE,

    PRIMARY KEY(SalesTransactionID, BookCopyID),

    FOREIGN KEY(SalesTransactionID)
        REFERENCES SalesTransactions(SalesTransactionID),

    FOREIGN KEY(BookCopyID)
        REFERENCES BookCopies(CopyID)
);

CREATE TABLE IF NOT EXISTS Employees (
    EmployeeID INTEGER PRIMARY KEY AUTOINCREMENT,
    FullName TEXT NOT NULL,
    Position TEXT,
    ContactNumber TEXT
);

CREATE TABLE IF NOT EXISTS AttendanceRecords (
    AttendanceID INTEGER PRIMARY KEY AUTOINCREMENT,
    EmployeeID INTEGER NOT NULL,
    Date TEXT NOT NULL,
    TimeIn TEXT,
    TimeOut TEXT,

    FOREIGN KEY(EmployeeID)
        REFERENCES Employees(EmployeeID)
);

CREATE TABLE Payments (
    PaymentId INTEGER PRIMARY KEY AUTOINCREMENT,
    TransactionId INTEGER NOT NULL UNIQUE,
    PaymentDate TEXT NOT NULL,
    PaymentMethod TEXT NOT NULL,
    PaymentStatus TEXT NOT NULL,

    FOREIGN KEY (TransactionId)
        REFERENCES Transactions(TransactionId)
);

";

        command.ExecuteNonQuery();

        // Default book categories
        command.CommandText = @"
INSERT OR IGNORE INTO Categories
(CategoryName, Description)
VALUES
('Fiction', 'Fiction books'),
('Non-Fiction', 'Non-fiction books'),
('Science', 'Science books'),
('History', 'History books'),
('Reference', 'Reference books');
";

        command.ExecuteNonQuery();
    }
}
