using Microsoft.EntityFrameworkCore;
using RedisImplementation.Data;
using RedisImplementation.Entity;

namespace RedisImplementation.Service;

public class EmployeeService(
    IHybridCachingService hybridCachingService,
    ApplicationDbContext applicationDbContext,
    ILogger<EmployeeService> logger) : IEmployeeService
{
    public async Task<List<Employee>?> GetAllEmployeesAsync()
    {
        return await hybridCachingService.GetOrSetAsync(key: "employees:all", async () =>
            {
                logger.LogInformation("cache miss, fetching from the database");

                return await applicationDbContext.Employees.ToListAsync();
            },
            expiration: TimeSpan.FromMinutes(15)
        );
    }

    public async Task<Employee?> GetEmployeeByIdAsync(Guid id)
    {
        return await hybridCachingService.GetOrSetAsync(
            key: $"employees:{id}",
            async () =>
            {
                logger.LogInformation("Cache MISS → Fetching from DB");

                return await applicationDbContext.Employees.FirstOrDefaultAsync(e => e.Id == id);
            },
            expiration: TimeSpan.FromMinutes(30)
        );
    }

    public async Task UpdateEmployeeAsync(Employee employee)
    {
        applicationDbContext.Employees.Update(employee);
        
        await applicationDbContext.SaveChangesAsync();

        await hybridCachingService.RemoveAsync($"employees:{employee.Id}");
        
        await hybridCachingService.RemoveAsync("employees:all");
    }
}