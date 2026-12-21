namespace LibraryManagementApp
{
    public class BookCopy
    {
        public int CopyID { get; set; }
        public int BookID { get; set; }
        public enum BookCopyStatus
        {
            Available,
            Borrowed,
            Sold
        }
        public BookCopyStatus Status { get; set; }
        public DateOnly AcquisitionDate { get; set; }

        public BookCopy(
            int copyID,
            int bookID,
            BookCopyStatus status,
            DateOnly acquisitionDate)
        {
            CopyID = copyID;
            BookID = bookID;
            Status = status;
            AcquisitionDate = acquisitionDate;
        }

        public void UpdateStatus(BookCopyStatus status)
        {
            Status = status;
        }

        public bool CheckAvailability()
        {
            return Status == BookCopyStatus.Available;
        }
    }
}