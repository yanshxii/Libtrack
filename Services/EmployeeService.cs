using Microsoft.Data.Sqlite;

public class EmployeeService
{
    private readonly string connectionString = "Data Source=libtrack.db";

    // Add employee
    public void AddEmployee(Employee employee)
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        string query = @"
            INSERT INTO Employees
            (FullName, Position, ContactNumber)
            VALUES
            (@FullName, @Position, @ContactNumber)";

        using var command = new SqliteCommand(query, connection);

        command.Parameters.AddWithValue("@FullName", employee.FullName);
        command.Parameters.AddWithValue("@Position", employee.Position.ToString());
        command.Parameters.AddWithValue("@ContactNumber", employee.ContactNumber);

        command.ExecuteNonQuery();
    }

    // Update employee
    public void UpdateEmployee(Employee employee)
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        string query = @"
            UPDATE Employees
            SET FullName = @FullName,
                Position = @Position,
                ContactNumber = @ContactNumber
            WHERE EmployeeID = @EmployeeID";

        using var command = new SqliteCommand(query, connection);

        command.Parameters.AddWithValue("@EmployeeID", employee.EmployeeID);
        command.Parameters.AddWithValue("@FullName", employee.FullName);
        command.Parameters.AddWithValue("@Position", employee.Position.ToString());
        command.Parameters.AddWithValue("@ContactNumber", employee.ContactNumber);

        command.ExecuteNonQuery();
    }

    // Remove employee
    public void RemoveEmployee(int employeeID)
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        string query = @"
            DELETE FROM Employees
            WHERE EmployeeID = @EmployeeID";

        using var command = new SqliteCommand(query, connection);
        command.Parameters.AddWithValue("@EmployeeID", employeeID);

        command.ExecuteNonQuery();
    }

    // Search employee by ID
    public void SearchEmployee(int employeeID)
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        string query = @"
            SELECT * FROM Employees
            WHERE EmployeeID = @EmployeeID";

        using var command = new SqliteCommand(query, connection);
        command.Parameters.AddWithValue("@EmployeeID", employeeID);

        using var reader = command.ExecuteReader();

        if (reader.Read())
        {
            Console.WriteLine("Employee ID: " + reader["EmployeeID"]);
            Console.WriteLine("Name: " + reader["FullName"]);
            Console.WriteLine("Position: " + reader["Position"]);
            Console.WriteLine("Contact: " + reader["ContactNumber"]);
        }
        else
        {
            Console.WriteLine("Employee not found.");
        }
    }
}