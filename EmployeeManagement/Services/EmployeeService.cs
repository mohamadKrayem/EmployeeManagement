using EmployeeManagement.Repositories;
using EmployeeManagement.DTOs;
using EmployeeManagement.Models;
using AutoMapper;

namespace EmployeeManagement.Services;

public class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _repository;
    private readonly IMapper _mapper;
    public EmployeeService(IEmployeeRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<EmployeeReadDto?>> GetAllEmployeesAsync()
    {
        return _mapper.Map<IEnumerable<EmployeeReadDto?>>(await _repository.GetAll());
    }

    public async Task<EmployeeReadDto?> GetEmployeeByIdAsync(int id)
    {
        var employee = await _repository.GetById(id);
        return _mapper.Map<EmployeeReadDto?>(employee);
    }

    public async Task<EmployeeReadDto> CreateEmployeeAsync(EmployeeCreateDto employeeCreateDto)
    {
        var employeeModel = _mapper.Map<Employee>(employeeCreateDto);
        var createdEmployee = await _repository.Add(employeeModel);
        return _mapper.Map<EmployeeReadDto>(createdEmployee);
    }

    public async Task<bool> UpdateEmployeeAsync(int id, EmployeeUpdateDto employeeUpdateDto)
    {
        var employeeModel = _mapper.Map<Employee>(employeeUpdateDto);
        employeeModel.Id = id;
        return await _repository.Update(employeeModel);
    }

    public async Task<bool> DeleteEmployeeAsync(int id)
    {
        return await _repository.DeleteById(id);
    }
}
