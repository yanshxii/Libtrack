
using Microsoft.Data.Sqlite;

namespace LibTrack.Models;

public class AttendanceRecord : Entity
{
    public int EmployeeID { get; set; }
    public DateTime Date { get; set; }

    public DateTime? TimeIn { get; set; }
    public DateTime? TimeOut { get; set; }

    // RECORD TIME-IN
    public void RecordTimeIn()
    {
        using var connection = Database.GetConnection();
        using var command = connection.CreateCommand();

        // Prevent duplicate time-in on the same day
        command.CommandText = @"
            SELECT COUNT(*) FROM AttendanceRecords
            WHERE EmployeeID=@employeeID
            AND Date=@date";

        command.Parameters.AddWithValue("@employeeID", EmployeeID);
        command.Parameters.AddWithValue("@date", DateTime.Today.ToString("yyyy-MM-dd"));

        if (Convert.ToInt32(command.ExecuteScalar()) > 0)
            throw new InvalidOperationException(
                "Employee already has an attendance record today.");

        command.Parameters.Clear();

        command.CommandText = @"
            INSERT INTO AttendanceRecords
            (EmployeeID, Date, TimeIn, TimeOut)
            VALUES (@employeeID, @date, @timeIn, NULL)";

        Date = DateTime.Today;
        TimeIn = DateTime.Now;

        command.Parameters.AddWithValue("@employeeID", EmployeeID);
        command.Parameters.AddWithValue("@date", Date.ToString("yyyy-MM-dd"));
        command.Parameters.AddWithValue("@timeIn", TimeIn.Value.ToString("O"));

        command.ExecuteNonQuery();
    }

    // RECORD TIME-OUT
    public void RecordTimeOut()
    {
        using var connection = Database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = @"
            UPDATE AttendanceRecords
            SET TimeOut=@timeOut
            WHERE AttendanceID=@id
            AND TimeOut IS NULL";

        TimeOut = DateTime.Now;

        command.Parameters.AddWithValue("@timeOut", TimeOut.Value.ToString("O"));
        command.Parameters.AddWithValue("@id", Id);

        int affected = command.ExecuteNonQuery();

        if (affected == 0)
            throw new InvalidOperationException(
                "Attendance record not found or already timed out.");
    }

    // CALCULATE WORKING HOURS
    public double CalculateWorkingHours()
    {
        if (TimeIn == null || TimeOut == null)
            return 0;

        return (TimeOut.Value - TimeIn.Value).TotalHours;
    }

    // VIEW ATTENDANCE HISTORY
    public static List<AttendanceRecord> ViewAttendance(int employeeID)
    {
        var records = new List<AttendanceRecord>();

        using var connection = Database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = @"
            SELECT * FROM AttendanceRecords
            WHERE EmployeeID=@employeeID
            ORDER BY Date DESC";

        command.Parameters.AddWithValue("@employeeID", employeeID);

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            records.Add(new AttendanceRecord
            {
                Id = reader.GetInt32(0),
                EmployeeID = reader.GetInt32(1),
                Date = DateTime.Parse(reader.GetString(2)),
                TimeIn = reader.IsDBNull(3)
                    ? null : DateTime.Parse(reader.GetString(3)),
                TimeOut = reader.IsDBNull(4)
                    ? null : DateTime.Parse(reader.GetString(4))
            });
        }

        return records;
    }
}
