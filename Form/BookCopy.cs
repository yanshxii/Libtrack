
namespace LibraryManagementApp
{
    public class BookCopy
    {
        public int CopyID { get; set; }
        public int BookID { get; set; }
        public string Status { get; set; }
       public DateOnly AcquisitionDate { get; set; }

        public BookCopy(
            int copyID,
            int bookID,
            string status,
            string acquisitionDate)
        {
            CopyID = copyID;
            BookID = bookID;
            Status = status;
            AcquisitionDate = AcquisitionDate;
        }
    }
}
