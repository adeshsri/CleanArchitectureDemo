using Microsoft.EntityFrameworkCore;
using MyAppcoreCA.Entities;
using MyAppcoreCA.Interfaces;
using MyInfrastructureCA.Data;
using System.Reflection.Metadata.Ecma335;

namespace MyInfrastructureCA.Repositories
{
    public class EmployeeRepository(AppDbContext dbContext) : IEmployeeRepository
    {
        public async Task<IEnumerable<EmployeeEntity>> GetEmployeesAsync()
        {
            return await dbContext.Employees.ToListAsync();
        }

        public async Task<EmployeeEntity> GetEmployeeByIdAsync(Guid Id)
        {
            return await dbContext.Employees.FirstOrDefaultAsync(e => e.Id ==Id);
        }

        public async Task<EmployeeEntity> AddEmployeeAsync(EmployeeEntity entity)
        {
            entity.Id=Guid.NewGuid();
            await dbContext.Employees.AddAsync(entity);
            await dbContext.SaveChangesAsync();
            return entity;
        }
        public async Task<EmployeeEntity> UpdateEmployeeAsync(Guid employeeId, EmployeeEntity entity)
        {
            var employee = await dbContext.Employees.FirstOrDefaultAsync(e => e.Id==employeeId);

            if (employee is not null)
            {
                employee.Name= entity.Name;
                employee.Email= entity.Email;
                employee.Phone=entity.Phone;

                await dbContext.SaveChangesAsync();
                return employee;
            }

            return entity;
        }
        public async Task<bool> DeleteEmployeeAsync(Guid employeeId)
        {
            var employee = await dbContext.Employees.FirstOrDefaultAsync(e => e.Id==employeeId);

            if (employee is not null)
            {
                dbContext.Employees.Remove(employee);
                return await dbContext.SaveChangesAsync()>0;

            }

            return false;
        }
    }
}
