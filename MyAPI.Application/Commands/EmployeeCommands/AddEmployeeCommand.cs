using MediatR;
using MyAPI.Application.DTO;
using MyAPI.Application.Interfaces;

namespace MyAPI.Application.Commands.EmployeeCommands
{
    public record AddEmployeeCommand(EmployeeDto Dto) : IRequest<Tuple<EmployeeDto, string>>;

    public class AddEmployeeCommandHandler(IEmployeeRepository repository) : IRequestHandler<AddEmployeeCommand, Tuple<EmployeeDto, string>>
    {
        public Task<Tuple<EmployeeDto, string>> Handle(AddEmployeeCommand request, CancellationToken cancellationToken)
        {
            return repository.AddEmployeeAsync(request.Dto);
        }
    }
}
