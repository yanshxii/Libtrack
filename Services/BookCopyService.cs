using Microsoft.Data.Sqlite;
using LibraryManagementApp;
public class BookCopyService
{
    public enum BookCopyStatus
    {
        Available,
        Borrowed,
        Sold
    }
    private readonly string connectionString =
        "Data Source=libtrack.db";

    public void AddBookCopy(BookCopy copy)
    {
        using var connection =
            new SqliteConnection(connectionString);

        connection.Open();

        string query = @"
            INSERT INTO BookCopies
            (BookID, Status, AcquisitionDate)
            VALUES
            (@BookID, @Status, @AcquisitionDate)";

        using var command = new SqliteCommand(query, connection);

        command.Parameters.AddWithValue("@BookID", copy.BookID);
        command.Parameters.AddWithValue("@Status", copy.Status.ToString());
        command.Parameters.AddWithValue(
            "@AcquisitionDate",
            copy.AcquisitionDate.ToString("yyyy-MM-dd"));

        command.ExecuteNonQuery();
    }

    public void UpdateStatus(int copyID, BookCopyStatus status)
    {
        using var connection =
            new SqliteConnection(connectionString);

        connection.Open();

        string query = @"
            UPDATE BookCopies
            SET Status = @Status
            WHERE CopyID = @CopyID";

        using var command = new SqliteCommand(query, connection);

        command.Parameters.AddWithValue("@Status", status.ToString());
        command.Parameters.AddWithValue("@CopyID", copyID);

        command.ExecuteNonQuery();
    }

    public bool CheckAvailability(int copyID)
    {
        using var connection =
            new SqliteConnection(connectionString);

        connection.Open();

        string query = @"
            SELECT Status
            FROM BookCopies
            WHERE CopyID = @CopyID";

        using var command = new SqliteCommand(query, connection);

        command.Parameters.AddWithValue("@CopyID", copyID);

        object result = command.ExecuteScalar();

        return result != null &&
            result.ToString() == BookCopyStatus.Available.ToString();
    }

    public void GetBookCopies(int bookID)
    {
        using var connection =
            new SqliteConnection(connectionString);

        connection.Open();

        string query = @"
            SELECT * FROM BookCopies
            WHERE BookID = @BookID";

        using var command = new SqliteCommand(query, connection);

        command.Parameters.AddWithValue("@BookID", bookID);

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            Console.WriteLine(
                $"Copy ID: {reader["CopyID"]}");

            Console.WriteLine(
                $"Status: {reader["Status"]}");

            Console.WriteLine(
                $"Acquisition Date: {reader["AcquisitionDate"]}");

            Console.WriteLine("--------------------");
        }
    }
}