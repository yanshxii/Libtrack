
using Microsoft.Data.Sqlite;

namespace LibTrack.Models;

public class Employee : Entity
{
    public string FullName { get; set; } = "";
    public string Position { get; set; } = "";
    public string ContactNumber { get; set; } = "";

    public void AddEmployee()
    {
        using var connection = Database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = @"
            INSERT INTO Employees
            (FullName, Position, ContactNumber)
            VALUES (@name, @position, @contact)";

        command.Parameters.AddWithValue("@name", FullName);
        command.Parameters.AddWithValue("@position", Position);
        command.Parameters.AddWithValue("@contact", ContactNumber);

        command.ExecuteNonQuery();
    }

    public void UpdateEmployee()
    {
        using var connection = Database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = @"
            UPDATE Employees
            SET FullName=@name,
                Position=@position,
                ContactNumber=@contact
            WHERE EmployeeID=@id";

        command.Parameters.AddWithValue("@id", Id);
        command.Parameters.AddWithValue("@name", FullName);
        command.Parameters.AddWithValue("@position", Position);
        command.Parameters.AddWithValue("@contact", ContactNumber);

        command.ExecuteNonQuery();
    }

    public void RemoveEmployee()
    {
        using var connection = Database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText =
            "DELETE FROM Employees WHERE EmployeeID=@id";

        command.Parameters.AddWithValue("@id", Id);
        command.ExecuteNonQuery();
    }

    public static List<Employee> SearchEmployee(string keyword)
    {
        var employees = new List<Employee>();

        using var connection = Database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = @"
            SELECT * FROM Employees
            WHERE FullName LIKE @keyword
            OR Position LIKE @keyword";

        command.Parameters.AddWithValue("@keyword", "%" + keyword + "%");

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            employees.Add(new Employee
            {
                Id = reader.GetInt32(0),
                FullName = reader.GetString(1),
                Position = reader.IsDBNull(2) ? "" : reader.GetString(2),
                ContactNumber = reader.IsDBNull(3) ? "" : reader.GetString(3)
            });
        }

        return employees;
    }
}
