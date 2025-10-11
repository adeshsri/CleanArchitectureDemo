using MediatR;
using MyAppcoreCA.Entities;
using MyAppcoreCA.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApplicationCA.Queries
{
    public record GetAllEmployeeQuery():IRequest<IEnumerable<EmployeeEntity>>;
    public class GetAllEmployeesQueryHandler(IEmployeeRepository employeeRepository) : IRequestHandler<GetAllEmployeeQuery, IEnumerable<EmployeeEntity>>
    {
        public Task<IEnumerable<EmployeeEntity>> Handle(GetAllEmployeeQuery request, CancellationToken cancellationToken)
        {
            return employeeRepository.GetEmployeesAsync();
        }
    }
}
