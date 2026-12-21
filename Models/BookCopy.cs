
using Microsoft.Data.Sqlite;

namespace LibTrack.Models;

public class BookCopy : Entity
{
    public int BookID { get; set; }
    public string Status { get; set; } = "Available";
    public DateTime AcquisitionDate { get; set; }

    public void AddBookCopy()
    {
        using var connection = Database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = @"
            INSERT INTO BookCopies
            (BookID, Status, AcquisitionDate)
            VALUES (@bookID, @status, @date)";

        command.Parameters.AddWithValue("@bookID", BookID);
        command.Parameters.AddWithValue("@status", Status);
        command.Parameters.AddWithValue(
            "@date", AcquisitionDate.ToString("O"));

        command.ExecuteNonQuery();
    }

    public void UpdateStatus(string newStatus)
    {
        string[] validStatuses =
            { "Available", "Borrowed", "Damaged", "Lost" };

        if (!validStatuses.Contains(newStatus))
            throw new ArgumentException("Invalid book copy status.");

        using var connection = Database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = @"
            UPDATE BookCopies
            SET Status=@status
            WHERE CopyID=@id";

        command.Parameters.AddWithValue("@status", newStatus);
        command.Parameters.AddWithValue("@id", Id);

        command.ExecuteNonQuery();

        Status = newStatus;
    }

    public void DeleteBookCopy()
    {
        using var connection = Database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText =
            "DELETE FROM BookCopies WHERE CopyID=@id";

        command.Parameters.AddWithValue("@id", Id);
        command.ExecuteNonQuery();
    }

    public bool CheckAvailability()
    {
        using var connection = Database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText =
            "SELECT Status FROM BookCopies WHERE CopyID=@id";

        command.Parameters.AddWithValue("@id", Id);

        object? result = command.ExecuteScalar();

        return result?.ToString() == "Available";
    }
}
