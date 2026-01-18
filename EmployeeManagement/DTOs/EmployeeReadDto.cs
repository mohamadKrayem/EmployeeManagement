using EmployeeManagement.Models;

namespace EmployeeManagement.DTOs
{
    public class EmployeeReadDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Salary { get; set; }
        public string? Position { get; set; }
        public string? CreatedDate { get; set; }
    }
}
