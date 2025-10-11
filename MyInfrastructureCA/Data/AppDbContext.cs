using Microsoft.EntityFrameworkCore;
using MyAppcoreCA.Entities;

namespace MyInfrastructureCA.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<EmployeeEntity> Employees{get;set;}
    }
}
