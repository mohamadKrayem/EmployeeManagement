namespace EmployeeManagement.Models;

public class Employee
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Description { get; set; }
    public required string Position { get; set; }
    public required decimal Salary { get; set; }
    public required DateTime CreatedDate { get; set; } = DateTime.Now;
}
