using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.DTOs;
public class EmployeeCreateDto
{
    [Required(ErrorMessage = "Name is required")]
    [StringLength(1000, MinimumLength = 5, ErrorMessage = "Name must be between 5 and 1000 characters")]
    public required string Name { get; set; }
    [Required(ErrorMessage = "Position is required")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Position must be between 2 and 200 characters")]
    public required string Position { get; set; }
    [Required(ErrorMessage = "Salary is required")]
    public required decimal Salary { get; set; }
    public string Description { get; set; } = string.Empty;
}