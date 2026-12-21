public enum AttendanceStatus
{
    MorningPresent,
    MorningLate,
    MorningDone,
    AfternoonPresent,
    AfternoonLate,
    AfternoonDone
}

public class AttendanceRecord
{
    public int AttendanceID { get; set; }
    public int EmployeeID { get; set; }
    public string FullName { get; set; }
    public DateOnly AttendanceDate { get; set; }
    public TimeOnly? TimeIn { get; set; }
    public TimeOnly? TimeOut { get; set; }

    public AttendanceRecord(
        int attendanceID,
        int employeeID,
        string fullName,
        DateOnly attendanceDate,
        TimeOnly? timeIn,
        TimeOnly? timeOut)
    {
        AttendanceID = attendanceID;
        EmployeeID = employeeID;
        FullName = fullName;
        AttendanceDate = attendanceDate;
        TimeIn = timeIn;
        TimeOut = timeOut;
    }

    // Validate and record time-in
    public bool RecordTimeIn(TimeOnly currentTime)
    {
        if (TimeIn != null)
        {
            Console.WriteLine("Time-in has already been recorded.");
            return false;
        }

        if (currentTime >= new TimeOnly(7, 30) &&
            currentTime < new TimeOnly(12, 0))
        {
            TimeIn = currentTime;

            if (currentTime < new TimeOnly(8, 5))
                Console.WriteLine("Morning Present");
            else
                Console.WriteLine("Morning Late");

            return true;
        }

        if (currentTime >= new TimeOnly(12, 45) &&
            currentTime < new TimeOnly(17, 0))
        {
            TimeIn = currentTime;

            if (currentTime < new TimeOnly(13, 0))
                Console.WriteLine("Afternoon Present");
            else
                Console.WriteLine("Afternoon Late");

            return true;
        }

        Console.WriteLine("Time-in is not allowed at this time.");
        return false;
    }

    // Validate and record time-out
    public bool RecordTimeOut(TimeOnly currentTime)
    {
        if (TimeIn == null)
        {
            Console.WriteLine("You must record time-in first.");
            return false;
        }

        if (TimeOut != null)
        {
            Console.WriteLine("Time-out has already been recorded.");
            return false;
        }

        if (currentTime >= new TimeOnly(12, 0) &&
            currentTime <= new TimeOnly(12, 15))
        {
            TimeOut = currentTime;
            Console.WriteLine("Morning Done");
            return true;
        }

        if (currentTime >= new TimeOnly(17, 0) &&
            currentTime <= new TimeOnly(17, 30))
        {
            TimeOut = currentTime;
            Console.WriteLine("Afternoon Done");
            return true;
        }

        Console.WriteLine("Time-out is not allowed at this time.");
        return false;
    }

    public string GetAttendanceDetails()
    {
        return $"Attendance ID: {AttendanceID}\n" +
               $"Employee ID: {EmployeeID}\n" +
               $"Name: {FullName}\n" +
               $"Date: {AttendanceDate}\n" +
               $"Time In: {TimeIn}\n" +
               $"Time Out: {TimeOut}";
    }
}