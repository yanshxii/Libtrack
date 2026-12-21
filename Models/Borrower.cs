namespace LibraryManagementApp
{
    public class Borrower
    {
        public int BorrowerID { get; set; }
        public string FullName { get; set; }
        public string ContactNumber { get; set; }
        public string Address { get; set; }

        public Borrower(
            int borrowerID,
            string fullName,
            string contactNumber,
            string address)
        {
            BorrowerID = borrowerID;
            FullName = fullName;
            ContactNumber = contactNumber;
            Address = address;
        }
        public void RegisterBorrower(
            string fullName,
            string contactNumber,
            string address)
        {
            FullName = fullName;
            ContactNumber = contactNumber;
            Address = address;
        }

        public void UpdateBorrower(
            string fullName,
            string contactNumber,
            string address)
        {
            FullName = fullName;
            ContactNumber = contactNumber;
            Address = address;
        }
    }
}