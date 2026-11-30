using MediatR;
using MyAPI.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyAPI.Application.Commands.EmployeeCommands
{
    public record DeleteEmployeeCommand(int Id): IRequest<Tuple<bool, string>>;

    public class DeleteEmployeeCommandHandler(IEmployeeRepository repository): IRequestHandler<DeleteEmployeeCommand, Tuple<bool, string>>
    {
        public Task<Tuple<bool, string>> Handle(DeleteEmployeeCommand request, CancellationToken cancellationToken)
        {
            return repository.DeleteEmployeeAsync(request.Id);
        }
    }
}
