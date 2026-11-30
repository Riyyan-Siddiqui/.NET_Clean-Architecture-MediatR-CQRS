using MediatR;
using MyAPI.Application.DTO;
using MyAPI.Application.Interfaces;

namespace MyAPI.Application.Commands.EmployeeCommands
{
    public record UpdateEmployeeCommand(EmployeeDto Dto) : IRequest<Tuple<EmployeeDto?, string>>;

    public class UpdateEmployeeCommandHandler(IEmployeeRepository repository) : IRequestHandler<UpdateEmployeeCommand, Tuple<EmployeeDto?, string>>
    {
        public Task<Tuple<EmployeeDto?, string>> Handle(UpdateEmployeeCommand request, CancellationToken cancellationToken)
        {
            return repository.UpdateEmployeeAsync(request.Dto);
        }
    }

}
