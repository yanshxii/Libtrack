
using Microsoft.Data.Sqlite;
using LibraryManagementApp;
using LibTrack;
using System;
using System.Collections.Generic;

public class BorrowerListItem
{
    public int BorrowerID { get; set; }
    public string FullName { get; set; } = "";
    public string ContactNumber { get; set; } = "";
    public string Address { get; set; } = "";
    public int ActiveLoans { get; set; }
}

public class BorrowingHistoryItem
{
    public int TransactionID { get; set; }
    public string BookTitle { get; set; } = "";
    public string BorrowedDate { get; set; } = "";
    public string DueDate { get; set; } = "";
    public string ReturnDate { get; set; } = "";
    public string Status { get; set; } = "";
}

public class BorrowerService
{
    public List<BorrowerListItem> GetAllBorrowers()
    {
        var borrowers = new List<BorrowerListItem>();

        using var connection = Database.GetConnection();

        string query = @"
            SELECT
                b.BorrowerID,
                b.FullName,
                b.ContactNumber,
                b.Address,
                COUNT(
                    CASE
                        WHEN bt.Status = 'Active' THEN 1
                    END
                ) AS ActiveLoans
            FROM Borrowers b
            LEFT JOIN BorrowTransactions bt
                ON b.BorrowerID = bt.BorrowerID
            GROUP BY
                b.BorrowerID,
                b.FullName,
                b.ContactNumber,
                b.Address
            ORDER BY b.FullName";

        using var command = new SqliteCommand(query, connection);
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            borrowers.Add(new BorrowerListItem
            {
                BorrowerID = Convert.ToInt32(reader["BorrowerID"]),
                FullName = reader["FullName"]?.ToString() ?? "",
                ContactNumber = reader["ContactNumber"]?.ToString() ?? "",
                Address = reader["Address"]?.ToString() ?? "",
                ActiveLoans = Convert.ToInt32(reader["ActiveLoans"])
            });
        }

        return borrowers;
    }

    public Borrower GetBorrowerByID(int borrowerID)
    {
        using var connection = Database.GetConnection();

        string query = @"
            SELECT BorrowerID, FullName, ContactNumber, Address
            FROM Borrowers
            WHERE BorrowerID = @BorrowerID";

        using var command = new SqliteCommand(query, connection);
        command.Parameters.AddWithValue("@BorrowerID", borrowerID);

        using var reader = command.ExecuteReader();

        if (!reader.Read())
            throw new Exception("Borrower not found.");

        return new Borrower(
            Convert.ToInt32(reader["BorrowerID"]),
            reader["FullName"]?.ToString() ?? "",
            reader["ContactNumber"]?.ToString() ?? "",
            reader["Address"]?.ToString() ?? ""
        );
    }

    public void SaveBorrower(Borrower borrower)
    {
        using var connection = Database.GetConnection();

        string query = @"
            INSERT INTO Borrowers
                (FullName, ContactNumber, Address)
            VALUES
                (@FullName, @ContactNumber, @Address)";

        using var command = new SqliteCommand(query, connection);

        command.Parameters.AddWithValue("@FullName", borrower.FullName);
        command.Parameters.AddWithValue("@ContactNumber",
            string.IsNullOrWhiteSpace(borrower.ContactNumber)
                ? DBNull.Value : borrower.ContactNumber);
        command.Parameters.AddWithValue("@Address",
            string.IsNullOrWhiteSpace(borrower.Address)
                ? DBNull.Value : borrower.Address);

        command.ExecuteNonQuery();
    }

    public void UpdateBorrower(Borrower borrower)
    {
        using var connection = Database.GetConnection();

        string query = @"
            UPDATE Borrowers
            SET FullName = @FullName,
                ContactNumber = @ContactNumber,
                Address = @Address
            WHERE BorrowerID = @BorrowerID";

        using var command = new SqliteCommand(query, connection);

        command.Parameters.AddWithValue("@FullName", borrower.FullName);
        command.Parameters.AddWithValue("@ContactNumber",
            string.IsNullOrWhiteSpace(borrower.ContactNumber)
                ? DBNull.Value : borrower.ContactNumber);
        command.Parameters.AddWithValue("@Address",
            string.IsNullOrWhiteSpace(borrower.Address)
                ? DBNull.Value : borrower.Address);
        command.Parameters.AddWithValue("@BorrowerID", borrower.BorrowerID);

        command.ExecuteNonQuery();
    }

    public List<BorrowingHistoryItem> GetBorrowingHistory(int borrowerID)
    {
        var history = new List<BorrowingHistoryItem>();

        using var connection = Database.GetConnection();

        string query = @"
            SELECT
                bt.TransactionID,
                b.Title AS BookTitle,
                t.TransactionDate AS BorrowedDate,
                bt.DueDate,
                bt.ReturnDate,
                bt.Status
            FROM BorrowTransactions bt
            INNER JOIN Transactions t
                ON bt.TransactionID = t.TransactionID
            INNER JOIN BookCopies bc
                ON bt.CopyID = bc.CopyID
            INNER JOIN Books b
                ON bc.BookID = b.BookID
            WHERE bt.BorrowerID = @BorrowerID
            ORDER BY bt.TransactionID DESC";

        using var command = new SqliteCommand(query, connection);
        command.Parameters.AddWithValue("@BorrowerID", borrowerID);

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            history.Add(new BorrowingHistoryItem
            {
                TransactionID = Convert.ToInt32(reader["TransactionID"]),
                BookTitle = reader["BookTitle"]?.ToString() ?? "",
                BorrowedDate = reader["BorrowedDate"]?.ToString() ?? "",
                DueDate = reader["DueDate"]?.ToString() ?? "",
                ReturnDate = reader["ReturnDate"] == DBNull.Value
                    ? "Not yet returned"
                    : reader["ReturnDate"].ToString() ?? "",
                Status = reader["Status"]?.ToString() ?? ""
            });
        }

        return history;
    }
}
