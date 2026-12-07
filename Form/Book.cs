 
namespace LibraryManagementApp
{
    public class Book
    {
        public int BookID { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string Category { get; set; }
        public string Description { get; set; }

        public Book(int bookID, string title,
            string author, string category,
            string description)
        {
            BookID = bookID;
            Title = title;
            Author = author;
            Category = category;
            Description = description;
        }
    }
}
