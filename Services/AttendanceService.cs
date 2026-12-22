using System;
using System.Collections.Generic;
using LibTrack;
using Microsoft.Data.Sqlite;
using System.Globalization;

public class AttendanceService
{
    public bool RecordMorningTimeIn(int employeeID, TimeOnly time)
    {
        return RecordAttendance(employeeID, time, "MorningTimeIn");
    }

    public bool RecordMorningTimeOut(int employeeID, TimeOnly time)
    {
        return RecordAttendance(employeeID, time, "MorningTimeOut");
    }

    public bool RecordAfternoonTimeIn(int employeeID, TimeOnly time)
    {
        return RecordAttendance(employeeID, time, "AfternoonTimeIn");
    }

    public bool RecordAfternoonTimeOut(int employeeID, TimeOnly time)
    {
        return RecordAttendance(employeeID, time, "AfternoonTimeOut");
    }

    private static TimeOnly? ReadTime(object value)
    {
        if (value == DBNull.Value)
            return null;

        return TimeOnly.Parse(value.ToString()!);
    }
    private bool RecordAttendance(
        int employeeID,
        TimeOnly time,
        string attendanceColumn)
    {
        using var connection = Database.GetConnection();

        using var command = connection.CreateCommand();

        command.CommandText = $"""
            SELECT AttendanceID,
                   MorningTimeIn, MorningTimeOut,
                   AfternoonTimeIn, AfternoonTimeOut
            FROM AttendanceRecords
            WHERE EmployeeID = $employeeID
              AND AttendanceDate = $date;
            """;

        command.Parameters.AddWithValue("$employeeID", employeeID);
        command.Parameters.AddWithValue(
            "$date",
            DateOnly.FromDateTime(DateTime.Today).ToString("yyyy-MM-dd"));

        int attendanceID = 0;
        AttendanceRecord record = new AttendanceRecord();

        using (var reader = command.ExecuteReader())
        {
            if (reader.Read())
            {
                attendanceID = reader.GetInt32(0);

                record.MorningTimeIn = ReadTime(reader, 1);
                record.MorningTimeOut = ReadTime(reader, 2);
                record.AfternoonTimeIn = ReadTime(reader, 3);
                record.AfternoonTimeOut = ReadTime(reader, 4);
            }
        }

        bool accepted = attendanceColumn switch
        {
            "MorningTimeIn" => record.RecordMorningTimeIn(time),
            "MorningTimeOut" => record.RecordMorningTimeOut(time),
            "AfternoonTimeIn" => record.RecordAfternoonTimeIn(time),
            "AfternoonTimeOut" => record.RecordAfternoonTimeOut(time),
            _ => false
        };

        if (!accepted)
            return false;

        if (attendanceID == 0)
        {
            using var insert = connection.CreateCommand();

            insert.CommandText = """
                INSERT INTO AttendanceRecords
                (
                    EmployeeID,
                    FullName,
                    AttendanceDate,
                    MorningTimeIn,
                    MorningTimeOut,
                    AfternoonTimeIn,
                    AfternoonTimeOut
                )
                VALUES
                (
                    $employeeID,
                    $fullName,
                    $date,
                    $morningIn,
                    $morningOut,
                    $afternoonIn,
                    $afternoonOut
                );
                """;

            insert.Parameters.AddWithValue("$employeeID", employeeID);
            insert.Parameters.AddWithValue("$fullName", GetEmployeeName(connection, employeeID));
            insert.Parameters.AddWithValue("$date",
                DateOnly.FromDateTime(DateTime.Today).ToString("yyyy-MM-dd"));

            AddTimeParameter(insert, "$morningIn", record.MorningTimeIn);
            AddTimeParameter(insert, "$morningOut", record.MorningTimeOut);
            AddTimeParameter(insert, "$afternoonIn", record.AfternoonTimeIn);
            AddTimeParameter(insert, "$afternoonOut", record.AfternoonTimeOut);

            insert.ExecuteNonQuery();
        }
        else
        {
            using var update = connection.CreateCommand();

            update.CommandText = $"""
                UPDATE AttendanceRecords
                SET {attendanceColumn} = $time
                WHERE AttendanceID = $attendanceID;
                """;

            update.Parameters.AddWithValue("$time", time.ToString("HH:mm:ss"));
            update.Parameters.AddWithValue("$attendanceID", attendanceID);

            update.ExecuteNonQuery();
        }

        return true;
    }

    public List<AttendanceRecord> ViewAttendance()
    {
        var records = new List<AttendanceRecord>();

        using var connection = Database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = """
            SELECT
                AttendanceID,
                EmployeeID,
                FullName,
                AttendanceDate,
                MorningTimeIn,
                MorningTimeOut,
                AfternoonTimeIn,
                AfternoonTimeOut
            FROM AttendanceRecords
            ORDER BY AttendanceDate DESC, FullName;
            """;

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            records.Add(new AttendanceRecord
            {
                AttendanceID = reader.GetInt32(0),
                EmployeeID = reader.GetInt32(1),
                FullName = reader.GetString(2),
                AttendanceDate = DateOnly.ParseExact(
                    reader.GetString(3), "yyyy-MM-dd"),

                MorningTimeIn = ReadTime(reader, 4),
                MorningTimeOut = ReadTime(reader, 5),
                AfternoonTimeIn = ReadTime(reader, 6),
                AfternoonTimeOut = ReadTime(reader, 7)
            });
        }

        return records;
    }

    private static TimeOnly? ReadTime(
        SqliteDataReader reader,
        int column)
    {
        if (reader.IsDBNull(column))
            return null;

        return TimeOnly.Parse(
            reader.GetString(column),
            CultureInfo.InvariantCulture);
    }

    private static void AddTimeParameter(
        SqliteCommand command,
        string parameterName,
        TimeOnly? time)
    {
        command.Parameters.AddWithValue(
            parameterName,
            time.HasValue
                ? time.Value.ToString("HH:mm:ss")
                : DBNull.Value);
    }

    private static string GetEmployeeName(
        SqliteConnection connection,
        int employeeID)
    {
        using var command = connection.CreateCommand();

        command.CommandText = """
            SELECT FullName
            FROM Employees
            WHERE EmployeeID = $employeeID;
            """;

        command.Parameters.AddWithValue("$employeeID", employeeID);

        return command.ExecuteScalar()?.ToString()
            ?? throw new InvalidOperationException(
                "Employee was not found.");
    }
    public List<EmployeeAttendanceOption> GetEmployeesForAttendance()
    {
        var employees = new List<EmployeeAttendanceOption>();

        using var connection = Database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = @"
            SELECT EmployeeID, FullName
            FROM Employees
            ORDER BY FullName ASC";

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            employees.Add(new EmployeeAttendanceOption
            {
                EmployeeID = Convert.ToInt32(reader["EmployeeID"]),
                FullName = reader["FullName"].ToString()!
            });
        }

        return employees;
    }
    public List<AttendanceRecord> GetAllAttendance()
    {
        var records = new List<AttendanceRecord>();

        using var connection = Database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = @"
            SELECT AttendanceID, EmployeeID, FullName,
                AttendanceDate,
                MorningTimeIn, MorningTimeOut,
                AfternoonTimeIn, AfternoonTimeOut
            FROM AttendanceRecords
            ORDER BY AttendanceDate DESC, FullName ASC";

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            records.Add(new AttendanceRecord
            {
                AttendanceID = Convert.ToInt32(reader["AttendanceID"]),
                EmployeeID = Convert.ToInt32(reader["EmployeeID"]),
                FullName = reader["FullName"].ToString()!,

                AttendanceDate = DateOnly.Parse(
                    reader["AttendanceDate"].ToString()!),

                MorningTimeIn = ReadTime(reader["MorningTimeIn"]),
                MorningTimeOut = ReadTime(reader["MorningTimeOut"]),
                AfternoonTimeIn = ReadTime(reader["AfternoonTimeIn"]),
                AfternoonTimeOut = ReadTime(reader["AfternoonTimeOut"])
            });
        }

        return records;
    }
}
