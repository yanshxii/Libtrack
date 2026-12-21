using Microsoft.Data.Sqlite;
using LibraryManagementApp;

public class SalesService
{
    private readonly string connectionString =
        "Data Source=library.db";

    public void CreateSale(SalesTransaction sale, int copyID)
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

            if (result == null || result.ToString() != "Available")
                throw new Exception("Book copy is not available for sale.");

            string transactionQuery = @"
                INSERT INTO Transactions
                (TransactionDate, TotalAmount, TransactionType)
                VALUES
                (@TransactionDate, @TotalAmount, 'Sale');

                SELECT last_insert_rowid();";

            using var transactionCommand =
                new SqliteCommand(transactionQuery, connection, dbTransaction);

            transactionCommand.Parameters.AddWithValue(
                "@TransactionDate",
                sale.TransactionDate.ToString("yyyy-MM-dd"));

            transactionCommand.Parameters.AddWithValue(
                "@TotalAmount",
                sale.calculateTotal());

            int transactionID =
                Convert.ToInt32(transactionCommand.ExecuteScalar());

            string saleQuery = @"
                INSERT INTO SalesTransactions
                (TransactionID, SalesTransactionID, BookID, QuantitySold, UnitPrice)
                VALUES
                (@TransactionID, @SalesTransactionID, @BookID, @QuantitySold, @UnitPrice)";

            using var saleCommand =
                new SqliteCommand(saleQuery, connection, dbTransaction);

            saleCommand.Parameters.AddWithValue("@TransactionID", transactionID);
            saleCommand.Parameters.AddWithValue("@SalesTransactionID", sale.SalesTransactionID);
            saleCommand.Parameters.AddWithValue("@BookID", sale.BookID);
            saleCommand.Parameters.AddWithValue("@QuantitySold", sale.QuantitySold);
            saleCommand.Parameters.AddWithValue("@UnitPrice", sale.UnitPrice);

            saleCommand.ExecuteNonQuery();

            string updateQuery = @"
                UPDATE BookCopies
                SET Status = 'Sold'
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
}
