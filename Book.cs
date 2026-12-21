namespace LibraryManagementApp
{
    public class Book
    {
        public int BookID { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public int CategoryID { get; set; }
        public string Description { get; set; }

        public Book(
            int bookID,
            string title,
            string author,
            int categoryID,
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