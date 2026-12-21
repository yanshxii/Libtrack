
using Microsoft.Data.Sqlite;

namespace LibTrack.Models;

public class Borrower : Entity
{
    public string FullName { get; set; } = "";
    public string ContactNumber { get; set; } = "";
    public string Address { get; set; } = "";

    public void RegisterBorrower()
    {
        using var connection = Database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = @"
            INSERT INTO Borrowers
            (FullName, ContactNumber, Address)
            VALUES (@name, @contact, @address)";

        command.Parameters.AddWithValue("@name", FullName);
        command.Parameters.AddWithValue("@contact", ContactNumber);
        command.Parameters.AddWithValue("@address", Address);

        command.ExecuteNonQuery();
    }

    public void UpdateBorrower()
    {
        using var connection = Database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = @"
            UPDATE Borrowers
            SET FullName=@name,
                ContactNumber=@contact,
                Address=@address
            WHERE BorrowerID=@id";

        command.Parameters.AddWithValue("@id", Id);
        command.Parameters.AddWithValue("@name", FullName);
        command.Parameters.AddWithValue("@contact", ContactNumber);
        command.Parameters.AddWithValue("@address", Address);

        command.ExecuteNonQuery();
    }

    public void DeleteBorrower()
    {
        using var connection = Database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText =
            "DELETE FROM Borrowers WHERE BorrowerID=@id";

        command.Parameters.AddWithValue("@id", Id);
        command.ExecuteNonQuery();
    }

    public static List<Borrower> SearchBorrower(string keyword)
    {
        var borrowers = new List<Borrower>();

        using var connection = Database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = @"
            SELECT * FROM Borrowers
            WHERE FullName LIKE @keyword
            OR ContactNumber LIKE @keyword";

        command.Parameters.AddWithValue("@keyword", "%" + keyword + "%");

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            borrowers.Add(new Borrower
            {
                Id = reader.GetInt32(0),
                FullName = reader.GetString(1),
                ContactNumber = reader.IsDBNull(2) ? "" : reader.GetString(2),
                Address = reader.IsDBNull(3) ? "" : reader.GetString(3)
            });
        }

        return borrowers;
    }
}
