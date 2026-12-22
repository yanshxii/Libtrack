using Microsoft.Data.Sqlite;
using LibraryManagementApp;

public class BorrowingService
{
    private readonly string connectionString =
        "Data Source=libtrack.db";

    public void CreateBorrowing(BorrowTransaction borrowing, int copyID)
    {
        using var connection =
            new SqliteConnection(connectionString);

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

    public void ProcessReturn(int transactionID)
    {
        using var connection =
            new SqliteConnection(connectionString);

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