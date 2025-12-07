using RedisImplementation.Entity;

namespace RedisImplementation.Service;

public interface IEmployeeService
{
    Task<List<Employee>?> GetAllEmployeesAsync();
    Task<Employee?> GetEmployeeByIdAsync(Guid id);
    Task UpdateEmployeeAsync(Employee employee);
}