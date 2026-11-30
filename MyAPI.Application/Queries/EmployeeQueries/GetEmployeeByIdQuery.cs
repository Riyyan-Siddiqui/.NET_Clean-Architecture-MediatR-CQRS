using MediatR;
using MyAPI.Application.DTO;
using MyAPI.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyAPI.Application.Queries.EmployeeQueries
{
    public record GetEmployeeByIdQuery(int Id) : IRequest<EmployeeDto>;

    public class GetEmployeeByIdQueryHandler(IEmployeeRepository repository) : IRequestHandler<GetEmployeeByIdQuery, EmployeeDto>
    {
        public Task<EmployeeDto> Handle(GetEmployeeByIdQuery request, CancellationToken cancellationToken)
        {
            return repository.GetEmployeeByIdAsync(request.Id);
        }
    }

}
