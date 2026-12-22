using LibraryManagementApp;
using Microsoft.Data.Sqlite;

public class PaymentService
{
    private readonly string connectionString =
        "Data Source=libtrack.db";

    public void SavePayment(Payment payment)
    {
        if (!payment.VerifyPayment())
        {
            throw new Exception("Invalid payment information.");
        }

        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        string query = @"
            INSERT INTO Payments
            (TransactionId, PaymentDate, PaymentMethod)
            VALUES
            (@TransactionId, @PaymentDate, @PaymentMethod)";

        using var command = new SqliteCommand(query, connection);

        command.Parameters.AddWithValue("@TransactionId", payment.TransactionId);
        command.Parameters.AddWithValue("@PaymentDate", payment.PaymentDate.ToString("yyyy-MM-dd"));
        command.Parameters.AddWithValue("@PaymentMethod", payment.PaymentMethod);

        command.ExecuteNonQuery();
    }
}