using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using MyAppcoreCA.Entities;
using MyAppcoreCA.Options;
using MyApplicationCA.Commands;
using MyApplicationCA.Queries;

namespace MyApiCA.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController(IMediator mediator) : ControllerBase
    {
        [HttpPost("")]
        public async Task<IActionResult> AddEmployeeAsync([FromBody] EmployeeEntity employee)
        {
            var result = await mediator.Send(new AddEmployeeCommand(employee));
            return Ok(result);
        }
        [HttpGet("")]
        public async Task<IActionResult> GetAllEmployeesAysnc()
        {
            var result = await mediator.Send(new GetAllEmployeeQuery());
            return Ok(result);

        }
        [HttpGet("{employeeId}")]
        public async Task<IActionResult> GetEmployeeByIdAysnc(Guid emplyoeeId)
        {
            var result = await mediator.Send(new GetEmployeeByIdQuery(emplyoeeId));
            return Ok(result);
        }
        [HttpPut("{employeeId}")]
        public async Task<IActionResult> UpdateEmployeeAsync([FromRoute] Guid employeeId, [FromBody] EmployeeEntity employee)
        {
            var result = await mediator.Send(new UpdateEmployeeCommand(employeeId, employee));
            return Ok(result);
        }
        [HttpDelete("{employeeId}")]
        public async Task<IActionResult> DeleteEmployeeAsync([FromRoute] Guid employeeId)
        {
            var result = await mediator.Send(new DeleteEmployeeCommand(employeeId));
            return Ok(result);
        }
    }
}
