
namespace LibraryManagementApp
{
    public class Transaction
    {
        private int TransactionID { get; set; }
        private DateOnly TransactionDate { get; set; }
        private int TotalAmount { get; set; }

        public Transaction(int transactionID,
            DateOnly transactionDate, int totalAmount)
        {
            TransactionID = transactionID;
            TransactionDate = transactionDate;
            TotalAmount = totalAmount;
        }
        public void calculateTotal()
        {
            //int total = 0;
            // function to get values from borrow and sales transaction
            /* for (int i=0; i>Total row of values; i++)
            {
                total += value of each row;
            }
            */
        }
        public void getTransactionDetails()
        {
            // Implementation for retrieving transaction details
        }
    }
}