using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using LibraryManagementApp;
using LibTrack;
public class SalesService
{
    private readonly string connectionString =
        "Data Source=libtrack.db";

    public void CreateSale(SalesTransaction sale, int copyID)
    {
        if (sale.QuantitySold <= 0)
            throw new Exception("Quantity sold must be greater than zero.");

        using var connection = Database.GetConnection();
        using var dbTransaction = connection.BeginTransaction();

        try
        {
            // 1. Check if the selected copy is available
            // and belongs to the selected book.
            string checkQuery = @"
                SELECT COUNT(*)
                FROM BookCopies
                WHERE CopyID = @CopyID
                AND BookID = @BookID
                AND Status = 'Available'";

            using var checkCommand =
                new SqliteCommand(checkQuery, connection, dbTransaction);

            checkCommand.Parameters.AddWithValue("@CopyID", copyID);
            checkCommand.Parameters.AddWithValue("@BookID", sale.BookID);

            int selectedCopyExists =
                Convert.ToInt32(checkCommand.ExecuteScalar());

            if (selectedCopyExists == 0)
                throw new Exception("The selected book copy is not available.");

            // 2. Find enough available copies of the same book.
            // The selected copy is prioritized.
            string copiesQuery = @"
                SELECT CopyID
                FROM BookCopies
                WHERE BookID = @BookID
                AND Status = 'Available'
                ORDER BY
                    CASE WHEN CopyID = @SelectedCopyID THEN 0 ELSE 1 END,
                    CopyID
                LIMIT @QuantitySold";

            var copyIDs = new List<int>();

            using (var copiesCommand =
                new SqliteCommand(copiesQuery, connection, dbTransaction))
            {
                copiesCommand.Parameters.AddWithValue("@BookID", sale.BookID);
                copiesCommand.Parameters.AddWithValue("@SelectedCopyID", copyID);
                copiesCommand.Parameters.AddWithValue("@QuantitySold", sale.QuantitySold);

                using var reader = copiesCommand.ExecuteReader();

                while (reader.Read())
                {
                    copyIDs.Add(Convert.ToInt32(reader["CopyID"]));
                }
            }

            if (copyIDs.Count < sale.QuantitySold)
            {
                throw new Exception(
                    $"Not enough available copies. Requested: {sale.QuantitySold}, " +
                    $"Available: {copyIDs.Count}.");
            }

            // 3. Create the main transaction.
            string transactionQuery = @"
                INSERT INTO Transactions
                    (TransactionDate, TotalAmount, TransactionType)
                VALUES
                    (@TransactionDate, @TotalAmount, 'Sale')";

            using (var transactionCommand =
                new SqliteCommand(transactionQuery, connection, dbTransaction))
            {
                transactionCommand.Parameters.AddWithValue(
                    "@TransactionDate",
                    sale.TransactionDate.ToString("yyyy-MM-dd"));

                transactionCommand.Parameters.AddWithValue(
                    "@TotalAmount",
                    sale.calculateTotal());

                transactionCommand.ExecuteNonQuery();
            }

            // Get the generated TransactionID.
            int transactionID;

            using (var idCommand =
                new SqliteCommand(
                    "SELECT last_insert_rowid();",
                    connection,
                    dbTransaction))
            {
                transactionID = Convert.ToInt32(idCommand.ExecuteScalar());
            }

            // 4. Insert the sales record.
            string saleQuery = @"
                INSERT INTO SalesTransactions
                    (TransactionID, BookID, QuantitySold, UnitPrice)
                VALUES
                    (@TransactionID, @BookID, @QuantitySold, @UnitPrice)";

            using (var saleCommand =
                new SqliteCommand(saleQuery, connection, dbTransaction))
            {
                saleCommand.Parameters.AddWithValue("@TransactionID", transactionID);
                saleCommand.Parameters.AddWithValue("@BookID", sale.BookID);
                saleCommand.Parameters.AddWithValue("@QuantitySold", sale.QuantitySold);
                saleCommand.Parameters.AddWithValue("@UnitPrice", sale.UnitPrice);

                saleCommand.ExecuteNonQuery();
            }

            // 5. Mark every selected copy as Sold.
            string updateQuery = @"
                UPDATE BookCopies
                SET Status = 'Sold'
                WHERE CopyID = @CopyID
                AND Status = 'Available'";

            foreach (int selectedCopyID in copyIDs)
            {
                using var updateCommand =
                    new SqliteCommand(updateQuery, connection, dbTransaction);

                updateCommand.Parameters.AddWithValue("@CopyID", selectedCopyID);

                int rowsAffected = updateCommand.ExecuteNonQuery();

                if (rowsAffected != 1)
                    throw new Exception(
                        $"Could not update book copy ID {selectedCopyID}.");
            }

            // 6. Save everything.
            dbTransaction.Commit();
        }
        catch
        {
            dbTransaction.Rollback();
            throw;
        }
    }
}
