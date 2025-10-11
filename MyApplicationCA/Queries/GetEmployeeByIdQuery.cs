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
    public record GetEmployeeByIdQuery(Guid employeeId):IRequest<EmployeeEntity>;
    public class GetEmployeeByIdQueryHadler(IEmployeeRepository employeeRepository) : IRequestHandler<GetEmployeeByIdQuery, EmployeeEntity>
    {
        public Task<EmployeeEntity> Handle(GetEmployeeByIdQuery request, CancellationToken cancellationToken)
        {
            return employeeRepository.GetEmployeeByIdAsync(request.employeeId);
        }
    }
}
