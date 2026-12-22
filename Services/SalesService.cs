using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using LibraryManagementApp;
using LibTrack;
public class AvailableCopyOption
{
    public int CopyID { get; set; }
    public int BookID { get; set; }
    public string BookTitle { get; set; } = "";

    public string DisplayText => $"Copy #{CopyID} - {BookTitle}";
}

public class SalesListItem
{
    public int SalesTransactionID { get; set; }
    public DateTime SaleDate { get; set; }
    public string BookTitle { get; set; } = "";
    public int CopyID { get; set; }
    public int QuantitySold { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Total => QuantitySold * UnitPrice;
}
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
            int salesTransactionID;

            using (var idCommand = new SqliteCommand(
                "SELECT last_insert_rowid();", connection, dbTransaction))
            {
                salesTransactionID = Convert.ToInt32(idCommand.ExecuteScalar());
            }

            // Link every sold copy to this sales transaction.
            string linkQuery = @"
                INSERT INTO SalesTransactionCopies
                    (SalesTransactionID, CopyID)
                VALUES
                    (@SalesTransactionID, @CopyID)";

            foreach (int selectedCopyID in copyIDs)
            {
                using var linkCommand =
                    new SqliteCommand(linkQuery, connection, dbTransaction);

                linkCommand.Parameters.AddWithValue(
                    "@SalesTransactionID", salesTransactionID);

                linkCommand.Parameters.AddWithValue("@CopyID", selectedCopyID);

                linkCommand.ExecuteNonQuery();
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
    public List<AvailableCopyOption> GetAvailableCopies()
    {
        var copies = new List<AvailableCopyOption>();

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
            copies.Add(new AvailableCopyOption
            {
                CopyID = Convert.ToInt32(reader["CopyID"]),
                BookID = Convert.ToInt32(reader["BookID"]),
                BookTitle = reader["Title"].ToString() ?? ""
            });
        }

        return copies;
    }
    public List<SalesListItem> GetAllSales()
    {
        var sales = new List<SalesListItem>();

        using var connection = Database.GetConnection();

        string query = @"
            SELECT
                st.SalesTransactionID,
                t.TransactionDate,
                b.Title,
                stc.CopyID,
                st.QuantitySold,
                st.UnitPrice
            FROM SalesTransactions st
            INNER JOIN Transactions t
                ON st.TransactionID = t.TransactionID
            INNER JOIN Books b
                ON st.BookID = b.BookID
            LEFT JOIN SalesTransactionCopies stc
                ON st.SalesTransactionID = stc.SalesTransactionID
            ORDER BY st.SalesTransactionID DESC, stc.CopyID";

        using var command = new SqliteCommand(query, connection);
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            sales.Add(new SalesListItem
            {
                SalesTransactionID = Convert.ToInt32(reader["SalesTransactionID"]),
                SaleDate = Convert.ToDateTime(reader["TransactionDate"]),
                BookTitle = reader["Title"].ToString() ?? "",
                CopyID = reader["CopyID"] == DBNull.Value
                    ? 0
                    : Convert.ToInt32(reader["CopyID"]),
                QuantitySold = Convert.ToInt32(reader["QuantitySold"]),
                UnitPrice = Convert.ToDecimal(reader["UnitPrice"])
            });
        }

        return sales;
    }

}
