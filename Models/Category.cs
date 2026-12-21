
using Microsoft.Data.Sqlite;

namespace LibTrack.Models;

public class Category : Entity
{
    public string CategoryName { get; set; } = "";
    public string Description { get; set; } = "";

    public void AddCategory()
    {
        using var connection = Database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = @"
            INSERT INTO Categories (CategoryName, Description)
            VALUES (@name, @description)";

        command.Parameters.AddWithValue("@name", CategoryName);
        command.Parameters.AddWithValue("@description", Description);

        command.ExecuteNonQuery();
    }

    public void UpdateCategory()
    {
        using var connection = Database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = @"
            UPDATE Categories
            SET CategoryName=@name, Description=@description
            WHERE CategoryID=@id";

        command.Parameters.AddWithValue("@id", Id);
        command.Parameters.AddWithValue("@name", CategoryName);
        command.Parameters.AddWithValue("@description", Description);

        command.ExecuteNonQuery();
    }

    public void DeleteCategory()
    {
        using var connection = Database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText =
            "DELETE FROM Categories WHERE CategoryID=@id";

        command.Parameters.AddWithValue("@id", Id);
        command.ExecuteNonQuery();
    }

    public static List<Category> SearchCategory(string keyword)
    {
        var result = new List<Category>();

        using var connection = Database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = @"
            SELECT * FROM Categories
            WHERE CategoryName LIKE @keyword";

        command.Parameters.AddWithValue("@keyword", "%" + keyword + "%");

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            result.Add(new Category
            {
                Id = reader.GetInt32(0),
                CategoryName = reader.GetString(1),
                Description = reader.IsDBNull(2) ? "" : reader.GetString(2)
            });
        }

        return result;
    }
}
