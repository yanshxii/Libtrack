using Microsoft.Data.Sqlite;
using LibTrack;

public class EmployeeService
{
    // GET ALL EMPLOYEES
    public List<Employee> GetAllEmployees()
    {
        var employees = new List<Employee>();

        using var connection = Database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = @"
            SELECT EmployeeID, FullName, Position, ContactNumber
            FROM Employees
            ORDER BY FullName ASC";

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            employees.Add(new Employee(
                Convert.ToInt32(reader["EmployeeID"]),
                reader["FullName"].ToString() ?? "",
                Enum.Parse<Position>(reader["Position"].ToString()!),
                reader["ContactNumber"] == DBNull.Value
                    ? ""
                    : reader["ContactNumber"].ToString() ?? ""
            ));
        }

        return employees;
    }

    // ADD EMPLOYEE
    public void AddEmployee(Employee employee)
    {
        using var connection = Database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = @"
            INSERT INTO Employees
                (FullName, Position, ContactNumber)
            VALUES
                (@FullName, @Position, @ContactNumber)";

        command.Parameters.AddWithValue("@FullName", employee.FullName);
        command.Parameters.AddWithValue("@Position", employee.Position.ToString());
        command.Parameters.AddWithValue("@ContactNumber",
            string.IsNullOrWhiteSpace(employee.ContactNumber)
                ? DBNull.Value
                : employee.ContactNumber);

        command.ExecuteNonQuery();
    }

    // GET EMPLOYEE BY ID
    public Employee? GetEmployeeByID(int employeeID)
    {
        using var connection = Database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = @"
            SELECT EmployeeID, FullName, Position, ContactNumber
            FROM Employees
            WHERE EmployeeID = @EmployeeID";

        command.Parameters.AddWithValue("@EmployeeID", employeeID);

        using var reader = command.ExecuteReader();

        if (!reader.Read())
            return null;

        return new Employee(
            Convert.ToInt32(reader["EmployeeID"]),
            reader["FullName"].ToString() ?? "",
            Enum.Parse<Position>(reader["Position"].ToString()!),
            reader["ContactNumber"] == DBNull.Value
                ? ""
                : reader["ContactNumber"].ToString() ?? ""
        );
    }

    // UPDATE EMPLOYEE
    public void UpdateEmployee(Employee employee)
    {
        using var connection = Database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = @"
            UPDATE Employees
            SET FullName = @FullName,
                Position = @Position,
                ContactNumber = @ContactNumber
            WHERE EmployeeID = @EmployeeID";

        command.Parameters.AddWithValue("@EmployeeID", employee.EmployeeID);
        command.Parameters.AddWithValue("@FullName", employee.FullName);
        command.Parameters.AddWithValue("@Position", employee.Position.ToString());
        command.Parameters.AddWithValue("@ContactNumber",
            string.IsNullOrWhiteSpace(employee.ContactNumber)
                ? DBNull.Value
                : employee.ContactNumber);

        command.ExecuteNonQuery();
    }

    // REMOVE EMPLOYEE
    public void RemoveEmployee(int employeeID)
    {
        using var connection = Database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = @"
            SELECT COUNT(*)
            FROM AttendanceRecords
            WHERE EmployeeID = @EmployeeID";

        command.Parameters.AddWithValue("@EmployeeID", employeeID);

        int attendanceCount = Convert.ToInt32(command.ExecuteScalar());

        if (attendanceCount > 0)
        {
            throw new Exception(
                "This employee cannot be removed because attendance records exist for them.");
        }

        command.CommandText = @"
            DELETE FROM Employees
            WHERE EmployeeID = @EmployeeID";

        command.ExecuteNonQuery();
    }
}