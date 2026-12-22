using Microsoft.Data.Sqlite;
using LibraryManagementApp;
public class CategoryService
{
    private readonly string connectionString =
        "Data Source=libtrack.db";

    public void AddCategory(Category category)
    {
        using var connection =
            new SqliteConnection(connectionString);

        connection.Open();

        string query = @"
            INSERT INTO Categories
            (CategoryName, Description)
            VALUES
            (@CategoryName, @Description)";

        using var command = new SqliteCommand(query, connection);

        command.Parameters.AddWithValue(
            "@CategoryName", category.CategoryName);

        command.Parameters.AddWithValue(
            "@Description", category.Description);

        command.ExecuteNonQuery();
    }

    public void UpdateCategory(Category category)
    {
        using var connection =
            new SqliteConnection(connectionString);

        connection.Open();

        string query = @"
            UPDATE Categories
            SET CategoryName = @CategoryName,
                Description = @Description
            WHERE CategoryID = @CategoryID";

        using var command = new SqliteCommand(query, connection);

        command.Parameters.AddWithValue(
            "@CategoryName", category.CategoryName);

        command.Parameters.AddWithValue(
            "@Description", category.Description);

        command.Parameters.AddWithValue(
            "@CategoryID", category.CategoryID);

        command.ExecuteNonQuery();
    }

    public void DeleteCategory(int categoryID)
    {
        using var connection =
            new SqliteConnection(connectionString);

        connection.Open();

        string query = @"
            DELETE FROM Categories
            WHERE CategoryID = @CategoryID
            AND NOT EXISTS (
                SELECT 1 FROM Books
                WHERE Books.CategoryID = Categories.CategoryID
            )";

        using var command = new SqliteCommand(query, connection);

        command.Parameters.AddWithValue("@CategoryID", categoryID);

        command.ExecuteNonQuery();
    }

    public void GetAllCategories()
    {
        using var connection =
            new SqliteConnection(connectionString);

        connection.Open();

        string query = "SELECT * FROM Categories";

        using var command = new SqliteCommand(query, connection);

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            Console.WriteLine(
                $"Category ID: {reader["CategoryID"]}");

            Console.WriteLine(
                $"Category Name: {reader["CategoryName"]}");

            Console.WriteLine(
                $"Description: {reader["Description"]}");

            Console.WriteLine("--------------------");
        }
    }
}