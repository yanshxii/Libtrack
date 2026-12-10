namespace LibraryManagementApp
{
    public class AttendanceRecord
    {
        private int AttendanceID { get; set; }
        private int EmployeeID { get; set; }
        private string FullName { get; set; }
        private DateOnly AttendanceDate { get; set; }
        private TimeOnly TimeIn { get; set; }
        private TimeOnly TimeOut { get; set; }
        public AttendanceRecord(int attendanceID, int employeeID, string fullName,
            DateOnly attendanceDate, TimeOnly timeIn, TimeOnly timeOut)
        {
            AttendanceID = attendanceID;
            EmployeeID = employeeID;
            FullName = fullName;
            AttendanceDate = attendanceDate;
            TimeIn = timeIn;
            TimeOut = timeOut;
        }
        public void recordTimeIn()
        {
            // Implementation for recording time in
        }
        public void recordTimeOut()
        {
            // Implementation for recording time out
        }
        public void viewAttendance()
        {
            // Implementation for viewing attendance records
        }
    }
}