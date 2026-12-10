
namespace LibraryManagementApp
{
    public class Employee
    {
        private int EmployeeID { get; set; }
        private string FullName { get; set; }
        public enum PositionTemp {
            unknown,
            a
        }
        public PositionTemp Position { get; set; }

        public Employee(int employeeID, string fullName, PositionTemp position)
        {
            EmployeeID = employeeID;
            FullName = fullName;
            Position = position;
        }
        public void addEmployee()
        {
            // Implementation for adding an employee
        }
        public void updateEmployee()
        {
            // Implementation for updating employee details
        }
        public void removeEmployee()
        {
            // Implementation for removing an employee
        }
    }
}