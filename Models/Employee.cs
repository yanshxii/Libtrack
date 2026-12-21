public enum Position
{
    Librarian,
    Assistant,
    Manager
}

public class Employee
{
    public int EmployeeID { get; set; }
    public string FullName { get; set; }
    public Position Position { get; set; }
    public string ContactNumber { get; set; }

    public Employee(int employeeID, string fullName,
                    Position position, string contactNumber)
    {
        EmployeeID = employeeID;
        FullName = fullName;
        Position = position;
        ContactNumber = contactNumber;
    }

    public string GetEmployeeDetails()
    {
        return $"Employee ID: {EmployeeID}\n" +
               $"Name: {FullName}\n" +
               $"Position: {Position}\n" +
               $"Contact Number: {ContactNumber}";
    }

    public void UpdateEmployeeDetails(
        string fullName, Position position, string contactNumber)
    {
        FullName = fullName;
        Position = position;
        ContactNumber = contactNumber;
    }
}