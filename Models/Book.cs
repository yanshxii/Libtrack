
using Microsoft.Data.Sqlite;

namespace LibTrack.Models;

public class Book : Entity
{
    public string Title { get; set; } = "";
    public string Author { get; set; } = "";
    public int CategoryID { get; set; }
    public string Description { get; set; } = "";

    public void AddBook()
    {
        using var connection = Database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = @"
            INSERT INTO Books
            (Title, Author, CategoryID, Description)
            VALUES (@title, @author, @category, @description)";

        command.Parameters.AddWithValue("@title", Title);
        command.Parameters.AddWithValue("@author", Author);
        command.Parameters.AddWithValue("@category",
            CategoryID == 0 ? DBNull.Value : CategoryID);
        command.Parameters.AddWithValue("@description", Description);

        command.ExecuteNonQuery();
    }

    public void UpdateBook()
    {
        using var connection = Database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = @"
            UPDATE Books
            SET Title=@title,
                Author=@author,
                CategoryID=@category,
                Description=@description
            WHERE BookID=@id";

        command.Parameters.AddWithValue("@id", Id);
        command.Parameters.AddWithValue("@title", Title);
        command.Parameters.AddWithValue("@author", Author);
        command.Parameters.AddWithValue("@category",
            CategoryID == 0 ? DBNull.Value : CategoryID);
        command.Parameters.AddWithValue("@description", Description);

        command.ExecuteNonQuery();
    }

    public void DeleteBook()
    {
        using var connection = Database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = "DELETE FROM Books WHERE BookID=@id";

        command.Parameters.AddWithValue("@id", Id);
        command.ExecuteNonQuery();
    }

    public static List<Book> SearchBook(string keyword)
    {
        var books = new List<Book>();

        using var connection = Database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = @"
            SELECT * FROM Books
            WHERE Title LIKE @keyword OR Author LIKE @keyword";

        command.Parameters.AddWithValue("@keyword", "%" + keyword + "%");

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            books.Add(new Book
            {
                Id = reader.GetInt32(0),
                Title = reader.GetString(1),
                Author = reader.GetString(2),
                CategoryID = reader.IsDBNull(3) ? 0 : reader.GetInt32(3),
                Description = reader.IsDBNull(4) ? "" : reader.GetString(4)
            });
        }

        return books;
    }
}
