
namespace LibTrack.Models;

public abstract class Transaction : Entity
{
    public DateTime TransactionDate { get; set; }
    public decimal TotalAmount { get; set; }

    public abstract decimal CalculateTotal();

    public virtual string GetTransactionDetails()
    {
        return $"Transaction #{Id}: {TotalAmount:C}";
    }
}
