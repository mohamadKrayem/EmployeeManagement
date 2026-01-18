using EmployeeManagement.Data;
using EmployeeManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Repositories;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly AppDbContext _context;

    public EmployeeRepository(AppDbContext context) 
    {
        this._context = context;
    }


    public async Task<IEnumerable<Employee>> GetAll()
    {
        return await _context.Employees.ToListAsync();
    }

    public async Task<Employee> GetById(int id)
    {
        return await _context.Employees.FindAsync(id);
    }

    public async Task<Employee> Add(Employee entity)
    {
        var result = await _context.Employees.AddAsync(entity);
        await _context.SaveChangesAsync();
        return result.Entity;
    }

    public async Task<bool> Update(Employee entity)
    {
        if (!_context.Employees.Any(e=> e.Id == entity.Id))
        {
            return false;
        }

        _context.Employees.Update(entity);

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteById(int id)
    {
        var existingEmployee = await GetById(id);
        if (existingEmployee == null)
        {
            return false;
        }
        _context.Employees.Remove(existingEmployee);
        await _context.SaveChangesAsync();
        return true;
    }
}
