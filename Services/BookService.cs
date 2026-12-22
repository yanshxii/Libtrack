using System;
using Microsoft.Data.Sqlite;
using LibraryManagementApp;
using LibTrack;

public class BookListItem
{
    public int BookID { get; set; }
    public string Title { get; set; } = "";
    public string Author { get; set; } = "";
    public string Category { get; set; } = "";
    public int TotalCopies { get; set; }
    public int Available { get; set; }
    public int Borrowed { get; set; }
}

public class BookService
{
    // GET ALL BOOKS, INCLUDING CATEGORY AND COPY COUNTS
    public List<BookListItem> GetAllBooks()
    {
        var books = new List<BookListItem>();

        using var connection = Database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = @"
            SELECT
                b.BookID,
                b.Title,
                b.Author,
                COALESCE(c.CategoryName, 'Uncategorized') AS Category,
                COUNT(bc.CopyID) AS TotalCopies,
                SUM(CASE WHEN bc.Status = 'Available' THEN 1 ELSE 0 END) AS Available,
                SUM(CASE WHEN bc.Status = 'Borrowed' THEN 1 ELSE 0 END) AS Borrowed
            FROM Books b
            LEFT JOIN Categories c
                ON b.CategoryID = c.CategoryID
            LEFT JOIN BookCopies bc
                ON b.BookID = bc.BookID
            GROUP BY
                b.BookID, b.Title, b.Author, c.CategoryName
            ORDER BY b.Title ASC;";

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            books.Add(new BookListItem
            {
                BookID = Convert.ToInt32(reader["BookID"]),
                Title = reader["Title"].ToString() ?? "",
                Author = reader["Author"].ToString() ?? "",
                Category = reader["Category"].ToString() ?? "Uncategorized",
                TotalCopies = Convert.ToInt32(reader["TotalCopies"]),
                Available = Convert.ToInt32(reader["Available"]),
                Borrowed = Convert.ToInt32(reader["Borrowed"])
            });
        }

        return books;
    }

    // GET CATEGORIES FOR THE ADD/EDIT BOOK WINDOW
    public List<CategoryOption> GetCategories()
    {
        var categories = new List<CategoryOption>();

        using var connection = Database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = @"
            SELECT CategoryID, CategoryName
            FROM Categories
            ORDER BY CategoryName;";

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            categories.Add(new CategoryOption
            {
                CategoryID = Convert.ToInt32(reader["CategoryID"]),
                CategoryName = reader["CategoryName"].ToString() ?? ""
            });
        }

        return categories;
    }

    // ADD BOOK
    public void AddBook(Book book)
    {
        using var connection = Database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = @"
            INSERT INTO Books
                (Title, Author, CategoryID, Description)
            VALUES
                (@Title, @Author, @CategoryID, @Description);";

        command.Parameters.AddWithValue("@Title", book.Title);
        command.Parameters.AddWithValue("@Author", book.Author);
        command.Parameters.AddWithValue("@CategoryID", book.CategoryID);
        command.Parameters.AddWithValue("@Description",
            string.IsNullOrWhiteSpace(book.Description)
                ? DBNull.Value
                : book.Description);

        command.ExecuteNonQuery();
    }

    // UPDATE BOOK
    public void UpdateBook(Book book)
    {
        using var connection = Database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = @"
            UPDATE Books
            SET Title = @Title,
                Author = @Author,
                CategoryID = @CategoryID,
                Description = @Description
            WHERE BookID = @BookID;";

        command.Parameters.AddWithValue("@BookID", book.BookID);
        command.Parameters.AddWithValue("@Title", book.Title);
        command.Parameters.AddWithValue("@Author", book.Author);
        command.Parameters.AddWithValue("@CategoryID", book.CategoryID);
        command.Parameters.AddWithValue("@Description",
            string.IsNullOrWhiteSpace(book.Description)
                ? DBNull.Value
                : book.Description);

        command.ExecuteNonQuery();
    }

    // DELETE BOOK
    public void DeleteBook(int bookID)
    {
        using var connection = Database.GetConnection();
        using var command = connection.CreateCommand();

        // Do not delete a book that still has physical copies.
        command.CommandText = @"
            SELECT COUNT(*)
            FROM BookCopies
            WHERE BookID = @BookID;";

        command.Parameters.AddWithValue("@BookID", bookID);

        int copyCount = Convert.ToInt32(command.ExecuteScalar());

        if (copyCount > 0)
        {
            throw new Exception(
                "This book cannot be deleted because it still has book copies. " +
                "Remove or resolve its copies first.");
        }

        command.CommandText = @"
            DELETE FROM Books
            WHERE BookID = @BookID;";

        command.ExecuteNonQuery();
    }

    // GET ONE BOOK FOR EDITING
    public Book? GetBookByID(int bookID)
    {
        using var connection = Database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = @"
            SELECT BookID, Title, Author, CategoryID, Description
            FROM Books
            WHERE BookID = @BookID;";

        command.Parameters.AddWithValue("@BookID", bookID);

        using var reader = command.ExecuteReader();

        if (!reader.Read())
            return null;

        return new Book(
            Convert.ToInt32(reader["BookID"]),
            reader["Title"].ToString() ?? "",
            reader["Author"].ToString() ?? "",
            Convert.ToInt32(reader["CategoryID"]),
            reader["Description"] == DBNull.Value
                ? ""
                : reader["Description"].ToString() ?? ""
        );
    }
    public void AddCopies(int bookID, int quantity)
    {
        if (quantity <= 0)
            throw new Exception("Quantity must be greater than zero.");

        using var connection = Database.GetConnection();
        using var transaction = connection.BeginTransaction();

        try
        {
            string checkQuery = @"
                SELECT COUNT(*)
                FROM Books
                WHERE BookID = @BookID";

            using (var checkCommand =
                new SqliteCommand(checkQuery, connection, transaction))
            {
                checkCommand.Parameters.AddWithValue("@BookID", bookID);

                int exists = Convert.ToInt32(checkCommand.ExecuteScalar());

                if (exists == 0)
                    throw new Exception("Book not found.");
            }

            string insertQuery = @"
                INSERT INTO BookCopies
                    (BookID, Status, AcquisitionDate)
                VALUES
                    (@BookID, 'Available', @AcquisitionDate)";

            for (int i = 0; i < quantity; i++)
            {
                using var insertCommand =
                    new SqliteCommand(insertQuery, connection, transaction);

                insertCommand.Parameters.AddWithValue("@BookID", bookID);

                insertCommand.Parameters.AddWithValue(
                    "@AcquisitionDate",
                    DateTime.Today.ToString("yyyy-MM-dd"));

                insertCommand.ExecuteNonQuery();
            }

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }
}

public class CategoryOption
{
    public int CategoryID { get; set; }
    public string CategoryName { get; set; } = "";

    public override string ToString()
    {
        return CategoryName;
    }
}