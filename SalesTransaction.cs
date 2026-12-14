
namespace LibraryManagementApp
{
    public class SalesTransaction : Transaction
    {
        private int SalesTransactionID { get; set; }
        private int BookID { get; set; }
        private int QuantitySold { get; set; }
        private decimal UnitPrice { get; set; }

        public SalesTransaction(int transactionID, DateOnly transactionDate,
            int totalAmount, int salesTransactionID, int bookID, int quantitySold, decimal unitPrice)
            : base(transactionID, transactionDate, totalAmount)
        {
            SalesTransactionID = salesTransactionID;
            BookID = bookID;
            QuantitySold = quantitySold;
            UnitPrice = unitPrice;
        }
        public void createSale()
        {
            TransactionDate = DateOnly.FromDateTime(DateTime.Now);
            TotalAmount = (int)calculateTotal();
        }
        public override decimal calculateTotal()
        {
            return QuantitySold * UnitPrice;
        }
        public override string getTransactionDetails()
        {
            return base.getTransactionDetails() +
                     $"\nSales Transaction ID: {SalesTransactionID}" +
                     $"\nBook ID: {BookID}" +
                     $"\nQuantity Sold: {QuantitySold}" +
                     $"\nUnit Price: {UnitPrice}";
        }
    }
}