
using System;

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
    public string FullName { get; set; } = string.Empty;
    public DateOnly AttendanceDate { get; set; }

    public TimeOnly? MorningTimeIn { get; set; }
    public TimeOnly? MorningTimeOut { get; set; }

    public TimeOnly? AfternoonTimeIn { get; set; }
    public TimeOnly? AfternoonTimeOut { get; set; }

    public AttendanceStatus? MorningStatus
    {
        get
        {
            if (!MorningTimeIn.HasValue)
                return null;

            return MorningTimeIn.Value <= new TimeOnly(8, 4, 59)
                ? AttendanceStatus.MorningPresent
                : AttendanceStatus.MorningLate;
        }
    }

    public AttendanceStatus? AfternoonStatus
    {
        get
        {
            if (!AfternoonTimeIn.HasValue)
                return null;

            return AfternoonTimeIn.Value <= new TimeOnly(12, 59, 59)
                ? AttendanceStatus.AfternoonPresent
                : AttendanceStatus.AfternoonLate;
        }
    }

    public bool RecordMorningTimeIn(TimeOnly time)
    {
        if (time < new TimeOnly(7, 30) ||
            time > new TimeOnly(11, 59, 59))
            return false;

        if (MorningTimeIn.HasValue)
            return false;

        MorningTimeIn = time;
        return true;
    }

    public bool RecordMorningTimeOut(TimeOnly time)
    {
        if (time < new TimeOnly(12, 0) ||
            time > new TimeOnly(12, 15))
            return false;

        if (!MorningTimeIn.HasValue || MorningTimeOut.HasValue)
            return false;

        MorningTimeOut = time;
        return true;
    }

    public bool RecordAfternoonTimeIn(TimeOnly time)
    {
        if (time < new TimeOnly(12, 45) ||
            time > new TimeOnly(16, 59, 59))
            return false;

        if (AfternoonTimeIn.HasValue)
            return false;

        AfternoonTimeIn = time;
        return true;
    }

    public bool RecordAfternoonTimeOut(TimeOnly time)
    {
        if (time < new TimeOnly(17, 0) ||
            time > new TimeOnly(17, 30))
            return false;

        if (!AfternoonTimeIn.HasValue || AfternoonTimeOut.HasValue)
            return false;

        AfternoonTimeOut = time;
        return true;
    }

    public string GetAttendanceDetails()
    {
        return
            $"Employee: {FullName}\n" +
            $"Date: {AttendanceDate:yyyy-MM-dd}\n" +
            $"Morning In: {FormatTime(MorningTimeIn)}\n" +
            $"Morning Out: {FormatTime(MorningTimeOut)}\n" +
            $"Morning Status: {MorningStatus?.ToString() ?? "Not recorded"}\n" +
            $"Afternoon In: {FormatTime(AfternoonTimeIn)}\n" +
            $"Afternoon Out: {FormatTime(AfternoonTimeOut)}\n" +
            $"Afternoon Status: {AfternoonStatus?.ToString() ?? "Not recorded"}";
    }

    private static string FormatTime(TimeOnly? time)
    {
        return time?.ToString("hh:mm tt") ?? "Not recorded";
    }
}
