 
namespace LibraryManagementApp
{
    public class Book
    {
        private int BookID { get; set; }
        private string Title { get; set; }
        private string Author { get; set; }
        private int CategoryID { get; set; }
        private string Description { get; set; }

        public Book(int bookID, string title,
            string author, int categoryID,
            string description)
        {
            BookID = bookID;
            Title = title;
            Author = author;
            CategoryID = categoryID;
            Description = description;
        }
    }
}
