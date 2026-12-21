namespace LibraryManagementApp
{
    public class BorrowTransaction : Transaction
    {
        public int BorrowerID { get; set; }
        public DateOnly DueDate { get; set; }
        public DateOnly? ReturnDate { get; set; }
        public decimal BorrowingFee { get; set; }
        public enum BorrowingStatus
        {
            Active,
            Returned,
            Overdue
        }
        public BorrowingStatus Status { get; set; }

        public BorrowTransaction(
            int transactionID,
            DateOnly borrowingDate,
            decimal totalAmount,
            int borrowerID,
            DateOnly dueDate,
            DateOnly? returnDate,
            decimal borrowingFee,
            BorrowingStatus status)
            : base(transactionID, borrowingDate, totalAmount)
        {
            BorrowerID = borrowerID;
            DueDate = dueDate;
            ReturnDate = returnDate;
            BorrowingFee = borrowingFee;
            Status = status;
        }

        public void CreateBorrowing()
        {
            Status = BorrowingStatus.Active;
            ReturnDate = null;
            TotalAmount = calculateTotal();
        }

        public void ProcessReturn()
        {
            ReturnDate = DateOnly.FromDateTime(DateTime.Now);
            Status = BorrowingStatus.Returned;
        }

        public override decimal calculateTotal()
        {
            return BorrowingFee;
        }

        public override string getTransactionDetails()
        {
            return base.getTransactionDetails() +
                $"\nBorrower ID: {BorrowerID}" +
                $"\nDue Date: {DueDate}" +
                $"\nBorrowing Fee: {BorrowingFee}" +
                $"\nStatus: {Status}";
        }
    }
}