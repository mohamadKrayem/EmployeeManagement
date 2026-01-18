using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.DTOs;

public class EmployeeUpdateDto
{

    [StringLength(1000, MinimumLength = 5, ErrorMessage = "Name must be between 5 and 1000 characters")]
    public string? Name { get; set; }
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Position must be between 2 and 200 characters")]
    public string? Position { get; set; }
    public decimal? Salary { get; set; }
    public string? Description { get; set; } = string.Empty;
}
