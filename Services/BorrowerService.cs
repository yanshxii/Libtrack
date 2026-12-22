using Microsoft.Data.Sqlite;
using LibraryManagementApp;
public class BorrowerService
{
    private readonly string connectionString =
        "Data Source=libtrack.db";

    public void SaveBorrower(Borrower borrower)
    {
        using var connection =
            new SqliteConnection(connectionString);

        connection.Open();

        string query = @"
            INSERT INTO Borrowers
            (FullName, ContactNumber, Address)
            VALUES
            (@FullName, @ContactNumber, @Address)";

        using var command = new SqliteCommand(query, connection);

        command.Parameters.AddWithValue("@FullName", borrower.FullName);
        command.Parameters.AddWithValue("@ContactNumber", borrower.ContactNumber);
        command.Parameters.AddWithValue("@Address", borrower.Address);

        command.ExecuteNonQuery();
    }

    public void UpdateBorrower(Borrower borrower)
    {
        using var connection =
            new SqliteConnection(connectionString);

        connection.Open();

        string query = @"
            UPDATE Borrowers
            SET FullName = @FullName,
                ContactNumber = @ContactNumber,
                Address = @Address
            WHERE BorrowerID = @BorrowerID";

        using var command = new SqliteCommand(query, connection);

        command.Parameters.AddWithValue("@FullName", borrower.FullName);
        command.Parameters.AddWithValue("@ContactNumber", borrower.ContactNumber);
        command.Parameters.AddWithValue("@Address", borrower.Address);
        command.Parameters.AddWithValue("@BorrowerID", borrower.BorrowerID);

        command.ExecuteNonQuery();
    }

    public void SearchBorrower(string keyword)
    {
        using var connection =
            new SqliteConnection(connectionString);

        connection.Open();

        string query = @"
            SELECT * FROM Borrowers
            WHERE FullName LIKE @Keyword";

        using var command = new SqliteCommand(query, connection);

        command.Parameters.AddWithValue("@Keyword", "%" + keyword + "%");

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            Console.WriteLine(
                $"Borrower ID: {reader["BorrowerID"]}");

            Console.WriteLine(
                $"Name: {reader["FullName"]}");

            Console.WriteLine(
                $"Contact: {reader["ContactNumber"]}");

            Console.WriteLine("--------------------");
        }
    }

    public void ViewBorrowingHistory(int borrowerID)
    {
        using var connection =
            new SqliteConnection(connectionString);

        connection.Open();

        string query = @"
            SELECT * FROM BorrowTransactions
            WHERE BorrowerID = @BorrowerID";

        using var command = new SqliteCommand(query, connection);

        command.Parameters.AddWithValue("@BorrowerID", borrowerID);

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            Console.WriteLine(
                $"Transaction ID: {reader["TransactionID"]}");

            Console.WriteLine(
                $"Due Date: {reader["DueDate"]}");

            Console.WriteLine(
                $"Status: {reader["Status"]}");

            Console.WriteLine("--------------------");
        }
    }
}