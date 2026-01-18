using EmployeeManagement.DTOs;
namespace EmployeeManagement.Services;

public interface IEmployeeService
{
    Task<IEnumerable<EmployeeReadDto?>> GetAllEmployeesAsync();
    Task<EmployeeReadDto?> GetEmployeeByIdAsync(int id);
    Task<EmployeeReadDto> CreateEmployeeAsync(EmployeeCreateDto employeeCreateDto);
    Task<bool> UpdateEmployeeAsync(int id, EmployeeUpdateDto employeeUpdateDto);
    Task<bool> DeleteEmployeeAsync(int id);
}
