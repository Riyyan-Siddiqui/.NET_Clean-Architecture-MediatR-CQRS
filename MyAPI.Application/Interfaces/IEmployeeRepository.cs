using MyAPI.Application.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyAPI.Application.Interfaces
{
    public interface IEmployeeRepository
    {
        Task<List<EmployeeDto>> GetAllEmployeesAsync();
        Task<EmployeeDto> GetEmployeeByIdAsync(int id);
        Task<Tuple<EmployeeDto, string>> AddEmployeeAsync(EmployeeDto employeeDto);
        Task<Tuple<EmployeeDto?, string>> UpdateEmployeeAsync(EmployeeDto employeeDto);
        Task<Tuple<bool, string>> DeleteEmployeeAsync(int id);

    }
}
