using EmployeeManagement.Models;

namespace EmployeeManagement.Repositories;

public interface IEmployeeRepository
{
    Task<IEnumerable<Employee>> GetAll();
    Task<Employee> GetById(int id);
    Task<Employee> Add (Employee entity);
    Task<bool> Update (Employee entity);
    Task<bool> DeleteById(int id);
}
