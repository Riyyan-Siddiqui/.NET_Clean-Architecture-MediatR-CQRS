using MediatR;
using Microsoft.AspNetCore.Mvc;
using MyAPI.Application.Commands.EmployeeCommands;
using MyAPI.Application.DTO;
using MyAPI.Application.Queries.EmployeeQueries;

namespace MyAPI.API.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class EmployeeController(IMediator mediator) : ControllerBase
    {
        [HttpGet("employees")]
        public async Task<IActionResult> GetAllEmployees()
        {
            var result = await mediator.Send(new GetAllEmployeeQuery());
            return Ok(result);
        }

        [HttpGet("employees/{id}")]
        public async Task<IActionResult> GetEmployeeById([FromRoute] int id)
        {
            var result = await mediator.Send(new GetEmployeeByIdQuery(id));
            return Ok(result);
        }

        [HttpPost("employees")]
        public async Task<IActionResult> AddEmployee([FromBody] EmployeeDto employee)
        {
            var result = await mediator.Send(new AddEmployeeCommand(employee));
            return Ok(result);
        }

        [HttpPut("employees")]
        public async Task<IActionResult> UpdateEmployee([FromBody] EmployeeDto employee)
        {
            var result = await mediator.Send(new UpdateEmployeeCommand(employee));
            return Ok(result);
        }

        [HttpDelete("employees/{id}")]
        public async Task<IActionResult> DeleteEmployee([FromRoute] int id)
        {
            var result = await mediator.Send(new DeleteEmployeeCommand(id));
            return Ok(result);
        }
    }
}
