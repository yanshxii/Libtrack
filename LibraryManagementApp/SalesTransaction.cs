
namespace LibraryManagementApp
{
    public class SalesTransaction : Transaction
    {
        private int SalesTransactionID { get; set; }
        private int BookID { get; set; }
        private int QuantitySold { get; set; }

        public SalesTransaction(int transactionID, DateOnly transactionDate,
            int totalAmount, int salesTransactionID, int bookID, int quantitySold)
            : base(transactionID, transactionDate, totalAmount)
        {
            SalesTransactionID = salesTransactionID;
            BookID = bookID;
            QuantitySold = quantitySold;
        }
        public void createSale()
        {
            // Implementation for creating a sales transaction
        }
    }
}