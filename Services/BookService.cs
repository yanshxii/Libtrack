using Microsoft.Data.Sqlite;
using LibraryManagementApp;
public class BookService
{
    private readonly string connectionString =
        "Data Source=libtrack.db";

    public void AddBook(Book book)
    {
        using var connection =
            new SqliteConnection(connectionString);

        connection.Open();

        string query = @"
            INSERT INTO Books
            (Title, Author, CategoryID, Description)
            VALUES
            (@Title, @Author, @CategoryID, @Description)";

        using var command = new SqliteCommand(query, connection);

        command.Parameters.AddWithValue("@Title", book.Title);
        command.Parameters.AddWithValue("@Author", book.Author);
        command.Parameters.AddWithValue("@CategoryID", book.CategoryID);
        command.Parameters.AddWithValue("@Description", book.Description);

        command.ExecuteNonQuery();
    }
}