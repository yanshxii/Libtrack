using Microsoft.Data.Sqlite;

public class AttendanceService
{
    private readonly string connectionString = "Data Source=library.db";

    // Record employee time-in
    public void RecordTimeIn(int employeeID)
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        // Find today's attendance record
        string selectQuery = @"
            SELECT AttendanceID, EmployeeID, FullName,
                   AttendanceDate, TimeIn, TimeOut
            FROM AttendanceRecords
            WHERE EmployeeID = @EmployeeID
            AND AttendanceDate = @AttendanceDate";

        string today = DateOnly.FromDateTime(DateTime.Now).ToString("yyyy-MM-dd");
        TimeOnly currentTime = TimeOnly.FromDateTime(DateTime.Now);

        AttendanceRecord record;

        using (var command = new SqliteCommand(selectQuery, connection))
        {
            command.Parameters.AddWithValue("@EmployeeID", employeeID);
            command.Parameters.AddWithValue("@AttendanceDate", today);

            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                record = new AttendanceRecord(
                    Convert.ToInt32(reader["AttendanceID"]),
                    Convert.ToInt32(reader["EmployeeID"]),
                    reader["FullName"].ToString()!,
                    DateOnly.Parse(reader["AttendanceDate"].ToString()!),
                    reader["TimeIn"] == DBNull.Value
                        ? null
                        : TimeOnly.Parse(reader["TimeIn"].ToString()!),
                    reader["TimeOut"] == DBNull.Value
                        ? null
                        : TimeOnly.Parse(reader["TimeOut"].ToString()!)
                );
            }
            else
            {
                record = new AttendanceRecord(
                    0,
                    employeeID,
                    GetEmployeeName(connection, employeeID),
                    DateOnly.FromDateTime(DateTime.Now),
                    null,
                    null
                );
            }
        }

        if (!record.RecordTimeIn(currentTime))
            return;

        if (record.AttendanceID == 0)
        {
            string insertQuery = @"
                INSERT INTO AttendanceRecords
                (EmployeeID, FullName, AttendanceDate, TimeIn, TimeOut)
                VALUES
                (@EmployeeID, @FullName, @AttendanceDate, @TimeIn, NULL)";

            using var command = new SqliteCommand(insertQuery, connection);

            command.Parameters.AddWithValue("@EmployeeID", record.EmployeeID);
            command.Parameters.AddWithValue("@FullName", record.FullName);
            command.Parameters.AddWithValue("@AttendanceDate", today);
            command.Parameters.AddWithValue("@TimeIn", record.TimeIn!.Value.ToString("HH:mm:ss"));

            command.ExecuteNonQuery();
        }
        else
        {
            string updateQuery = @"
                UPDATE AttendanceRecords
                SET TimeIn = @TimeIn
                WHERE AttendanceID = @AttendanceID";

            using var command = new SqliteCommand(updateQuery, connection);

            command.Parameters.AddWithValue("@TimeIn", record.TimeIn!.Value.ToString("HH:mm:ss"));
            command.Parameters.AddWithValue("@AttendanceID", record.AttendanceID);

            command.ExecuteNonQuery();
        }
    }

    // Record employee time-out
    public void RecordTimeOut(int employeeID)
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        string today = DateOnly.FromDateTime(DateTime.Now).ToString("yyyy-MM-dd");
        TimeOnly currentTime = TimeOnly.FromDateTime(DateTime.Now);

        string query = @"
            SELECT AttendanceID, EmployeeID, FullName,
                   AttendanceDate, TimeIn, TimeOut
            FROM AttendanceRecords
            WHERE EmployeeID = @EmployeeID
            AND AttendanceDate = @AttendanceDate";

        AttendanceRecord? record = null;

        using (var command = new SqliteCommand(query, connection))
        {
            command.Parameters.AddWithValue("@EmployeeID", employeeID);
            command.Parameters.AddWithValue("@AttendanceDate", today);

            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                record = new AttendanceRecord(
                    Convert.ToInt32(reader["AttendanceID"]),
                    Convert.ToInt32(reader["EmployeeID"]),
                    reader["FullName"].ToString()!,
                    DateOnly.Parse(reader["AttendanceDate"].ToString()!),
                    reader["TimeIn"] == DBNull.Value
                        ? null
                        : TimeOnly.Parse(reader["TimeIn"].ToString()!),
                    reader["TimeOut"] == DBNull.Value
                        ? null
                        : TimeOnly.Parse(reader["TimeOut"].ToString()!)
                );
            }
        }

        if (record == null)
        {
            Console.WriteLine("No attendance record found for today.");
            return;
        }

        if (!record.RecordTimeOut(currentTime))
            return;

        string updateQuery = @"
            UPDATE AttendanceRecords
            SET TimeOut = @TimeOut
            WHERE AttendanceID = @AttendanceID";

        using var updateCommand = new SqliteCommand(updateQuery, connection);

        updateCommand.Parameters.AddWithValue(
            "@TimeOut", record.TimeOut!.Value.ToString("HH:mm:ss"));

        updateCommand.Parameters.AddWithValue("@AttendanceID", record.AttendanceID);

        updateCommand.ExecuteNonQuery();
    }

    // Get employee name from Employees table
    private string GetEmployeeName(SqliteConnection connection, int employeeID)
    {
        string query = @"
            SELECT FullName FROM Employees
            WHERE EmployeeID = @EmployeeID";

        using var command = new SqliteCommand(query, connection);
        command.Parameters.AddWithValue("@EmployeeID", employeeID);

        object? result = command.ExecuteScalar();

        if (result == null)
            throw new Exception("Employee not found.");

        return result.ToString()!;
    }

    // View attendance history
    public void ViewAttendance(int employeeID)
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        string query = @"
            SELECT AttendanceID, EmployeeID, FullName,
                   AttendanceDate, TimeIn, TimeOut
            FROM AttendanceRecords
            WHERE EmployeeID = @EmployeeID
            ORDER BY AttendanceDate DESC";

        using var command = new SqliteCommand(query, connection);
        command.Parameters.AddWithValue("@EmployeeID", employeeID);

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            Console.WriteLine("--------------------------");
            Console.WriteLine("Attendance ID: " + reader["AttendanceID"]);
            Console.WriteLine("Employee Name: " + reader["FullName"]);
            Console.WriteLine("Date: " + reader["AttendanceDate"]);
            Console.WriteLine("Time In: " + reader["TimeIn"]);
            Console.WriteLine("Time Out: " + reader["TimeOut"]);
        }
    }
}