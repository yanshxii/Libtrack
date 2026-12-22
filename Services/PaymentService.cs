using LibraryManagementApp;
using Microsoft.Data.Sqlite;
using LibTrack;

public class PaymentListItem
{
    public int PaymentId { get; set; }
    public int TransactionId { get; set; }
    public DateOnly PaymentDate { get; set; }
    public string PaymentMethod { get; set; } = "";
    public decimal Amount { get; set; }
    public string PaymentStatus { get; set; } = "";
}

public class PaymentTransactionOption
{
    public int TransactionId { get; set; }
    public decimal Amount { get; set; }
    public string TransactionType { get; set; } = "";

    public string DisplayText =>
        $"Transaction #{TransactionId} - {TransactionType} - ₱{Amount:N2}";
}

public class PaymentService
{
    // GET ALL PAYMENTS
    public List<PaymentListItem> GetAllPayments()
    {
        var payments = new List<PaymentListItem>();

        using var connection = Database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = @"
            SELECT
                p.PaymentId,
                p.TransactionId,
                p.PaymentDate,
                p.PaymentMethod,
                p.PaymentStatus,
                t.TotalAmount
            FROM Payments p
            INNER JOIN Transactions t
                ON p.TransactionId = t.TransactionID
            ORDER BY p.PaymentId DESC";

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            payments.Add(new PaymentListItem
            {
                PaymentId = Convert.ToInt32(reader["PaymentId"]),
                TransactionId = Convert.ToInt32(reader["TransactionId"]),
                PaymentDate = DateOnly.Parse(
                    reader["PaymentDate"].ToString()!),
                PaymentMethod = reader["PaymentMethod"].ToString() ?? "",
                PaymentStatus = reader["PaymentStatus"].ToString() ?? "",
                Amount = Convert.ToDecimal(reader["TotalAmount"])
            });
        }

        return payments;
    }

    // GET TRANSACTIONS THAT HAVE NOT BEEN PAID
    public List<PaymentTransactionOption> GetUnpaidTransactions()
    {
        var transactions = new List<PaymentTransactionOption>();

        using var connection = Database.GetConnection();

        string query = @"
            SELECT
                t.TransactionID,
                t.TotalAmount,
                t.TransactionType
            FROM Transactions t
            LEFT JOIN Payments p
                ON t.TransactionID = p.TransactionID
            WHERE p.TransactionID IS NULL
            AND t.TotalAmount > 0
            AND t.TransactionType IN ('Borrowing', 'Sale')
            ORDER BY t.TransactionID DESC";

        using var command = new SqliteCommand(query, connection);
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            transactions.Add(new PaymentTransactionOption
            {
                TransactionId = Convert.ToInt32(reader["TransactionID"]),
                Amount = Convert.ToDecimal(reader["TotalAmount"]),
                TransactionType = reader["TransactionType"].ToString() ?? ""
            });
        }

        return transactions;
    }

    // SAVE PAYMENT
    public void SavePayment(Payment payment)
    {
        if (!payment.VerifyPayment())
            throw new Exception("Invalid payment information.");

        payment.RecordPayment();

        if (payment.PaymentStatus != "Paid")
            throw new Exception("Payment could not be verified.");

        using var connection = Database.GetConnection();
        using var dbTransaction = connection.BeginTransaction();

        try
        {
            // Check whether the transaction exists.
            using var checkCommand = connection.CreateCommand();
            checkCommand.Transaction = dbTransaction;

            checkCommand.CommandText = @"
                SELECT COUNT(*)
                FROM Transactions
                WHERE TransactionID = @TransactionId";

            checkCommand.Parameters.AddWithValue(
                "@TransactionId", payment.TransactionId);

            int transactionExists =
                Convert.ToInt32(checkCommand.ExecuteScalar());

            if (transactionExists == 0)
                throw new Exception("Transaction does not exist.");

            // Check whether this transaction already has a payment.
            using var duplicateCommand = connection.CreateCommand();
            duplicateCommand.Transaction = dbTransaction;

            duplicateCommand.CommandText = @"
                SELECT COUNT(*)
                FROM Payments
                WHERE TransactionId = @TransactionId";

            duplicateCommand.Parameters.AddWithValue(
                "@TransactionId", payment.TransactionId);

            int alreadyPaid =
                Convert.ToInt32(duplicateCommand.ExecuteScalar());

            if (alreadyPaid > 0)
                throw new Exception(
                    "This transaction already has a payment record.");

            // Insert payment.
            using var command = connection.CreateCommand();
            command.Transaction = dbTransaction;

            command.CommandText = @"
                INSERT INTO Payments
                    (TransactionId, PaymentDate, PaymentMethod, PaymentStatus)
                VALUES
                    (@TransactionId, @PaymentDate, @PaymentMethod, @PaymentStatus)";

            command.Parameters.AddWithValue(
                "@TransactionId", payment.TransactionId);

            command.Parameters.AddWithValue(
                "@PaymentDate",
                payment.PaymentDate.ToString("yyyy-MM-dd"));

            command.Parameters.AddWithValue(
                "@PaymentMethod", payment.PaymentMethod);

            command.Parameters.AddWithValue(
                "@PaymentStatus", payment.PaymentStatus);

            command.ExecuteNonQuery();

            dbTransaction.Commit();
        }
        catch
        {
            dbTransaction.Rollback();
            throw;
        }
    }
}