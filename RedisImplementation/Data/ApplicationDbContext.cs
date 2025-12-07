using Microsoft.EntityFrameworkCore;
using RedisImplementation.Entity;

namespace RedisImplementation.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext>  options) : DbContext(options)
{
    public DbSet<Employee> Employees { get; set; }
}