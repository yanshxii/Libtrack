using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using LibraryManagementApp;
using LibTrack;
public class BorrowerOption
{
    public int BorrowerID { get; set; }
    public string FullName { get; set; } = "";
}

public class BorrowableCopyOption
{
    public int CopyID { get; set; }
    public int BookID { get; set; }
    public string BookTitle { get; set; } = "";

    public string DisplayText => $"{BookTitle} - Copy #{CopyID}";
}

public class BorrowingListItem
{
    public int TransactionID { get; set; }
    public string BorrowerName { get; set; } = "";
    public string BookTitle { get; set; } = "";
    public int CopyID { get; set; }
    public DateOnly BorrowedDate { get; set; }
    public DateOnly DueDate { get; set; }
    public string Status { get; set; } = "";
    public decimal BorrowingFee { get; set; }
}
public class BorrowingService
{
    private readonly string connectionString =
        Database.ConnectionString;

    public void CreateBorrowing(BorrowTransaction borrowing, int copyID)
    {
        using var connection = Database.GetConnection();

        if (connection.State != System.Data.ConnectionState.Open)
            connection.Open();

        using var dbTransaction = connection.BeginTransaction();

        try
        {
            string checkQuery = @"
                SELECT Status FROM BookCopies
                WHERE CopyID = @CopyID";

            using var checkCommand =
                new SqliteCommand(checkQuery, connection, dbTransaction);

            checkCommand.Parameters.AddWithValue("@CopyID", copyID);

            object result = checkCommand.ExecuteScalar();

            if (result == null ||
                result.ToString() != "Available")
            {
                throw new Exception("Book copy is not available.");
            }

            string transactionQuery = @"
                INSERT INTO Transactions
                (TransactionDate, TotalAmount, TransactionType)
                VALUES
                (@TransactionDate, @TotalAmount, 'Borrowing');

                SELECT last_insert_rowid();";

            using var transactionCommand =
                new SqliteCommand(transactionQuery, connection, dbTransaction);

            transactionCommand.Parameters.AddWithValue(
                "@TransactionDate",
                borrowing.TransactionDate.ToString("yyyy-MM-dd"));

            transactionCommand.Parameters.AddWithValue(
                "@TotalAmount",
                borrowing.calculateTotal());

            int transactionID =
                Convert.ToInt32(transactionCommand.ExecuteScalar());

            string borrowingQuery = @"
                INSERT INTO BorrowTransactions
                (TransactionID, BorrowerID, DueDate,
                 ReturnDate, BorrowingFee, Status, CopyID)
                VALUES
                (@TransactionID, @BorrowerID, @DueDate,
                 NULL, @BorrowingFee, @Status, @CopyID)";

            using var borrowingCommand =
                new SqliteCommand(borrowingQuery, connection, dbTransaction);

            borrowingCommand.Parameters.AddWithValue("@TransactionID", transactionID);
            borrowingCommand.Parameters.AddWithValue("@BorrowerID", borrowing.BorrowerID);
            borrowingCommand.Parameters.AddWithValue("@DueDate", borrowing.DueDate.ToString("yyyy-MM-dd"));
            borrowingCommand.Parameters.AddWithValue("@BorrowingFee", borrowing.BorrowingFee);
            borrowingCommand.Parameters.AddWithValue("@Status", "Active");
            borrowingCommand.Parameters.AddWithValue("@CopyID", copyID);

            borrowingCommand.ExecuteNonQuery();

            string updateQuery = @"
                UPDATE BookCopies
                SET Status = 'Borrowed'
                WHERE CopyID = @CopyID";

            using var updateCommand =
                new SqliteCommand(updateQuery, connection, dbTransaction);

            updateCommand.Parameters.AddWithValue("@CopyID", copyID);
            updateCommand.ExecuteNonQuery();

            dbTransaction.Commit();
        }
        catch
        {
            dbTransaction.Rollback();
            throw;
        }
    }
    public List<BorrowerOption> GetBorrowers()
    {
        var borrowers = new List<BorrowerOption>();

        using var connection = Database.GetConnection();

        string query = @"
            SELECT BorrowerID, FullName
            FROM Borrowers
            ORDER BY FullName";

        using var command = new SqliteCommand(query, connection);
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            borrowers.Add(new BorrowerOption
            {
                BorrowerID = Convert.ToInt32(reader["BorrowerID"]),
                FullName = reader["FullName"].ToString() ?? ""
            });
        }

        return borrowers;
    }
    public List<BorrowableCopyOption> GetAvailableCopies()
    {
        var copies = new List<BorrowableCopyOption>();

        using var connection = Database.GetConnection();

        string query = @"
            SELECT
            bc.CopyID,
            bc.BookID,
            b.Title
        FROM BookCopies bc
        INNER JOIN Books b ON bc.BookID = b.BookID
        WHERE bc.Status = 'Available'
        AND b.IsDeleted = 0
        ORDER BY b.Title;";

        using var command = new SqliteCommand(query, connection);
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            copies.Add(new BorrowableCopyOption
            {
                CopyID = Convert.ToInt32(reader["CopyID"]),
                BookID = Convert.ToInt32(reader["BookID"]),
                BookTitle = reader["Title"].ToString() ?? ""
            });
        }

        return copies;
    }
    public List<BorrowingListItem> GetAllBorrowings()
    {
        var borrowings = new List<BorrowingListItem>();

        using var connection = Database.GetConnection();

        string query = @"
            SELECT
                t.TransactionID,
                br.FullName,
                b.Title,
                bc.CopyID,
                t.TransactionDate,
                bt.DueDate,
                bt.Status,
                bt.BorrowingFee
            FROM BorrowTransactions bt
            INNER JOIN Transactions t
                ON bt.TransactionID = t.TransactionID
            INNER JOIN Borrowers br
                ON bt.BorrowerID = br.BorrowerID
            INNER JOIN BookCopies bc
                ON bt.CopyID = bc.CopyID
            INNER JOIN Books b
                ON bc.BookID = b.BookID
            ORDER BY t.TransactionID DESC";

        using var command = new SqliteCommand(query, connection);
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            DateOnly dueDate = DateOnly.Parse(
                reader["DueDate"].ToString()!);

            string status = reader["Status"].ToString() ?? "Active";

            // Display overdue when an active borrowing passes its due date.
            if (status == "Active" &&
                dueDate < DateOnly.FromDateTime(DateTime.Today))
            {
                status = "Overdue";
            }

            borrowings.Add(new BorrowingListItem
            {
                TransactionID = Convert.ToInt32(reader["TransactionID"]),
                BorrowerName = reader["FullName"].ToString() ?? "",
                BookTitle = reader["Title"].ToString() ?? "",
                CopyID = Convert.ToInt32(reader["CopyID"]),
                BorrowedDate = DateOnly.Parse(
                    reader["TransactionDate"].ToString()!),
                DueDate = dueDate,
                Status = status,
                BorrowingFee = Convert.ToDecimal(reader["BorrowingFee"])
            });
        }

        return borrowings;
    }

    public void ProcessReturn(int transactionID)
    {
        using var connection = Database.GetConnection();

        if (connection.State != System.Data.ConnectionState.Open)
            connection.Open();

        using var dbTransaction = connection.BeginTransaction();

        try
        {
            string query = @"
                SELECT CopyID FROM BorrowTransactions
                WHERE TransactionID = @TransactionID
                AND Status = 'Active'";

            using var command =
                new SqliteCommand(query, connection, dbTransaction);

            command.Parameters.AddWithValue("@TransactionID", transactionID);

            object result = command.ExecuteScalar();

            if (result == null)
                throw new Exception("Active borrowing transaction not found.");

            int copyID = Convert.ToInt32(result);

            string returnQuery = @"
                UPDATE BorrowTransactions
                SET ReturnDate = @ReturnDate,
                    Status = 'Returned'
                WHERE TransactionID = @TransactionID";

            using var returnCommand =
                new SqliteCommand(returnQuery, connection, dbTransaction);

            returnCommand.Parameters.AddWithValue(
                "@ReturnDate",
                DateOnly.FromDateTime(DateTime.Now).ToString("yyyy-MM-dd"));

            returnCommand.Parameters.AddWithValue("@TransactionID", transactionID);

            returnCommand.ExecuteNonQuery();

            string copyQuery = @"
                UPDATE BookCopies
                SET Status = 'Available'
                WHERE CopyID = @CopyID";

            using var copyCommand =
                new SqliteCommand(copyQuery, connection, dbTransaction);

            copyCommand.Parameters.AddWithValue("@CopyID", copyID);
            copyCommand.ExecuteNonQuery();

            dbTransaction.Commit();
        }
        catch
        {
            dbTransaction.Rollback();
            throw;
        }
    }
}