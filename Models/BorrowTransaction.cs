
using Microsoft.Data.Sqlite;

namespace LibTrack.Models;

public class BorrowTransaction : Transaction
{
    public int TransactionID { get; set; }
    public int BorrowerID { get; set; }
    public int BookCopyID { get; set; }

    public DateTime BorrowingDate { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime? ReturnDate { get; set; }

    public decimal BorrowingFee { get; set; }
    public string Status { get; set; } = "Borrowed";

    public override decimal CalculateTotal()
    {
        return BorrowingFee;
    }

    // CREATE BORROWING
    public void CreateBorrowing()
    {
        using var connection = Database.GetConnection();
        using var transaction = connection.BeginTransaction();

        try
        {
            // Check book availability
            using var check = connection.CreateCommand();
            check.Transaction = transaction;
            check.CommandText = @"
                SELECT Status FROM BookCopies
                WHERE CopyID=@copyID";

            check.Parameters.AddWithValue("@copyID", BookCopyID);

            object? status = check.ExecuteScalar();

            if (status?.ToString() != "Available")
                throw new InvalidOperationException(
                    "Book copy is not available.");

            // Create main transaction
            using var main = connection.CreateCommand();
            main.Transaction = transaction;

            main.CommandText = @"
                INSERT INTO Transactions
                (TransactionType, TransactionDate, TotalAmount)
                VALUES ('Borrowing', @date, @amount);

                SELECT last_insert_rowid();";

            main.Parameters.AddWithValue(
                "@date", BorrowingDate.ToString("O"));

            main.Parameters.AddWithValue(
                "@amount", CalculateTotal());

            TransactionID = Convert.ToInt32(main.ExecuteScalar());

            // Create borrowing record
            using var borrow = connection.CreateCommand();
            borrow.Transaction = transaction;

            borrow.CommandText = @"
                INSERT INTO BorrowTransactions
                (TransactionID, BorrowerID, BookCopyID,
                 BorrowingDate, DueDate, ReturnDate,
                 BorrowingFee, Status)
                VALUES
                (@transactionID, @borrowerID, @copyID,
                 @borrowingDate, @dueDate, NULL, @fee, 'Borrowed');

                SELECT last_insert_rowid();";

            borrow.Parameters.AddWithValue("@transactionID", TransactionID);
            borrow.Parameters.AddWithValue("@borrowerID", BorrowerID);
            borrow.Parameters.AddWithValue("@copyID", BookCopyID);
            borrow.Parameters.AddWithValue(
                "@borrowingDate", BorrowingDate.ToString("O"));
            borrow.Parameters.AddWithValue(
                "@dueDate", DueDate.ToString("O"));
            borrow.Parameters.AddWithValue("@fee", BorrowingFee);

            Id = Convert.ToInt32(borrow.ExecuteScalar());

            // Update copy status
            using var update = connection.CreateCommand();
            update.Transaction = transaction;

            update.CommandText = @"
                UPDATE BookCopies
                SET Status='Borrowed'
                WHERE CopyID=@copyID";

            update.Parameters.AddWithValue("@copyID", BookCopyID);
            update.ExecuteNonQuery();

            transaction.Commit();

            Status = "Borrowed";
            TotalAmount = CalculateTotal();
            TransactionDate = BorrowingDate;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    // PROCESS RETURN
    public void ProcessReturn()
    {
        using var connection = Database.GetConnection();
        using var transaction = connection.BeginTransaction();

        try
        {
            using var updateBorrow = connection.CreateCommand();
            updateBorrow.Transaction = transaction;

            updateBorrow.CommandText = @"
                UPDATE BorrowTransactions
                SET ReturnDate=@date, Status='Returned'
                WHERE BorrowTransactionID=@id
                AND Status='Borrowed'";

            updateBorrow.Parameters.AddWithValue(
                "@date", DateTime.Now.ToString("O"));
            updateBorrow.Parameters.AddWithValue("@id", Id);

            int affected = updateBorrow.ExecuteNonQuery();

            if (affected == 0)
                throw new InvalidOperationException(
                    "Borrowing record not found or already returned.");

            using var updateCopy = connection.CreateCommand();
            updateCopy.Transaction = transaction;

            updateCopy.CommandText = @"
                UPDATE BookCopies
                SET Status='Available'
                WHERE CopyID=@copyID AND Status='Borrowed'";

            updateCopy.Parameters.AddWithValue("@copyID", BookCopyID);

            if (updateCopy.ExecuteNonQuery() == 0)
                throw new InvalidOperationException(
                    "Book copy status could not be updated.");

            transaction.Commit();

            ReturnDate = DateTime.Now;
            Status = "Returned";
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }
}
