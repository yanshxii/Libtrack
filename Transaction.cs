
namespace LibraryManagementApp
{
    public class Transaction
    {
        public int TransactionID { get; set; }
        public DateOnly TransactionDate { get; set; }
        public int TotalAmount { get; set; }

        public Transaction(int transactionID,
            DateOnly transactionDate, int totalAmount)
        {
            TransactionID = transactionID;
            TransactionDate = transactionDate;
            TotalAmount = totalAmount;
        }
        public virtual decimal calculateTotal()
        {
            return TotalAmount;
        }
        public virtual string getTransactionDetails()
        {
            return $"Transaction ID: {TransactionID}\n" + $"Date: {TransactionDate}\n" + $"Total: {TotalAmount}";
        }
    }
}