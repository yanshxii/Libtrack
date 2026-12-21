
using Microsoft.Data.Sqlite;

namespace LibTrack.Models;

// SALES TRANSACTION
public class SalesTransaction : Transaction
{
    public string CustomerName { get; set; } = "";
    public DateTime SaleDate { get; set; }

    public override decimal CalculateTotal()
    {
        return TotalAmount;
    }
}

// PAYMENT
public class Payment : Entity
{
    public int TransactionID { get; set; }
    public decimal Amount { get; set; }
    public DateTime PaymentDate { get; set; }
    public string PaymentMethod { get; set; } = "";

    public void RecordPayment()
    {
        using var connection = Database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = @"
            INSERT INTO Payments
            (TransactionID, Amount, PaymentDate, PaymentMethod)
            VALUES (@transactionID, @amount, @date, @method)";

        command.Parameters.AddWithValue("@transactionID", TransactionID);
        command.Parameters.AddWithValue("@amount", Amount);
        command.Parameters.AddWithValue("@date", PaymentDate.ToString("O"));
        command.Parameters.AddWithValue("@method", PaymentMethod);

        command.ExecuteNonQuery();
    }

    public bool VerifyPayment()
    {
        return Amount >= 0 && !string.IsNullOrWhiteSpace(PaymentMethod);
    }
}
