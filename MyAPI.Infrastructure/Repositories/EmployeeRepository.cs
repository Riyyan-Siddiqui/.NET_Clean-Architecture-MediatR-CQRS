using Microsoft.EntityFrameworkCore;
using MyAPI.Application.DTO;
using MyAPI.Infrastructure.Persistence;
using MyAPI.Core.Entities;
using MyAPI.Application.Interfaces;

namespace MyAPI.Infrastructure.Repositories
{
    public class EmployeeRepository(AppDBContext context) : IEmployeeRepository
    {
        public async Task<List<EmployeeDto>> GetAllEmployeesAsync()
        {
            return await context.Employees.Select(e => new EmployeeDto
            {
                Id = e.Id,
                Name = e.Name,
                Email = e.Email,
                PhoneNumber = e.PhoneNumber,
                Address = e.Address,
                Position = e.Position,
                DateOfBirth = e.DateOfBirth,
                CreatedAt = e.CreatedAt,
                ModifiedAt = e.ModifiedAt
            }).ToListAsync();
        }

        public async Task<EmployeeDto> GetEmployeeByIdAsync(int id)
        {
            var employee = await context.Employees.FindAsync(id);
            if (employee == null)
            {
                return null;
            }
            return new EmployeeDto
            {
                Id = employee.Id,
                Name = employee.Name,
                Email = employee.Email,
                PhoneNumber = employee.PhoneNumber,
                Address = employee.Address,
                Position = employee.Position,
                DateOfBirth = employee.DateOfBirth,
                CreatedAt = employee.CreatedAt,
                ModifiedAt = employee.ModifiedAt
            };
        }

        public async Task<Tuple<EmployeeDto, string>> AddEmployeeAsync(EmployeeDto employeeDto)
        {
            var employee = new Employee
            {
                Id = employeeDto.Id,
                Name = employeeDto.Name,
                Email = employeeDto.Email,
                PhoneNumber = employeeDto.PhoneNumber,
                Address = employeeDto.Address,
                Position = employeeDto.Position,
                DateOfBirth = employeeDto.DateOfBirth,
                CreatedAt = DateTime.UtcNow,
                ModifiedAt = DateTime.UtcNow
            };
            context.Employees.Add(employee);
            await context.SaveChangesAsync();
            return new Tuple<EmployeeDto, string>(employeeDto, "Employee added successfully");
        }

        public async Task<Tuple<EmployeeDto?, string>> UpdateEmployeeAsync(EmployeeDto employeeDto)
        {
            var employee = await context.Employees.FindAsync(employeeDto.Id);
            if (employee == null)
            {
                return new Tuple<EmployeeDto?, string>(null, "Employee not found");
            }
            employee.Name = string.IsNullOrWhiteSpace(employeeDto.Name) ? employee.Name : employeeDto.Name;
            employee.Email = string.IsNullOrWhiteSpace(employeeDto.Email) ? employee.Email : employeeDto.Email; ;
            employee.PhoneNumber = string.IsNullOrWhiteSpace(employeeDto.PhoneNumber) ? employee.PhoneNumber : employeeDto.PhoneNumber; ;
            employee.Address = string.IsNullOrWhiteSpace(employeeDto.Address) ? employee.Address : employeeDto.Address;
            employee.Position = string.IsNullOrWhiteSpace(employeeDto.Position) ? employee.Position : employeeDto.Position;
            employee.DateOfBirth = employeeDto.DateOfBirth ?? employee.DateOfBirth;
            employee.ModifiedAt = DateTime.UtcNow;
            context.Employees.Update(employee);
            await context.SaveChangesAsync();
            return new Tuple<EmployeeDto?, string>(new EmployeeDto
            {
                Id = employee.Id,
                Name = employee.Name,
                Email = employee.Email,
                PhoneNumber = employee.PhoneNumber,
                Address = employee.Address,
                Position = employee.Position,
                DateOfBirth = employee.DateOfBirth,
                CreatedAt = employee.CreatedAt,
                ModifiedAt = employee.ModifiedAt
            }, "Employee updated successfully");
        }

        public async Task<Tuple<bool, string>> DeleteEmployeeAsync(int id)
        {
            var employee = await context.Employees.FindAsync(id);
            if (employee == null)
            {
                return new Tuple<bool, string>(false, "Employee not found");
            }
            context.Employees.Remove(employee);
            await context.SaveChangesAsync();
            return new Tuple<bool, string>(true, "Employee deleted successfully");
        }
    }
}
