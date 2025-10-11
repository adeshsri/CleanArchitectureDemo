using MediatR;
using MyAppcoreCA.Entities;
using MyAppcoreCA.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApplicationCA.Commands
{
    public record DeleteEmployeeCommand(Guid employeeId):IRequest<bool>;
    public class DeleteEmployeeCommandhandler(IEmployeeRepository employeeRepository) : IRequestHandler<DeleteEmployeeCommand, bool>
    {
        public async Task<bool> Handle(DeleteEmployeeCommand request, CancellationToken cancellationToken)
        {
            return await employeeRepository.DeleteEmployeeAsync(request.employeeId);
        }
    }
}
