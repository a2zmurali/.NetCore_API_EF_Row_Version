
using EF_system_version_table.Dto;
using EF_system_version_table.Mapper.Interface;
using EmployeeVersionedEFCore.Models;

public class EmployeeMapper : IEmployeeMapper
{
    public EmployeeDto ToDto(Employee employee) =>
        new EmployeeDto
        {
            EmployeeId = employee.EmployeeId,
            Name = employee.Name,
            Position = employee.Position,
            Salary = employee.Salary,
            Street = employee.Address?.Street,
            City = employee.Address?.City,
            Pincode = employee.Address?.Pincode,
            RowVersion = Convert.ToBase64String(employee.RowVersion)
        };

    public EmployeeSummaryDto ToSummaryDto(Employee employee) =>
        new EmployeeSummaryDto
        {
            Name = employee.Name,
            Position = employee.Position,
            Salary = employee.Salary
        };

    public Employee ToEntity(EmployeeDto dto) =>
        new Employee
        {
            EmployeeId = dto.EmployeeId ?? 0,
            Name = dto.Name ?? string.Empty,
            Position = dto.Position ?? string.Empty,
            Salary = dto.Salary,
            Address = new Address
            {
                Street = dto.Street ?? string.Empty,
                City = dto.City ?? string.Empty,
                Pincode = dto.Pincode ?? string.Empty
            },
            RowVersion = string.IsNullOrEmpty(dto.RowVersion)
                ? null
                : Convert.FromBase64String(dto.RowVersion)
        };

    public void UpdateFromDto(Employee employee, EmployeeDto dto)
    {
        employee.Name = dto.Name ?? employee.Name;
        employee.Position = dto.Position ?? employee.Position;
        employee.Salary = dto.Salary;

        employee.Address ??= new Address();
        employee.Address.Street = dto.Street ?? employee.Address.Street;
        employee.Address.City = dto.City ?? employee.Address.City;
        employee.Address.Pincode = dto.Pincode ?? employee.Address.Pincode;

        if (!string.IsNullOrEmpty(dto.RowVersion))
            employee.RowVersion = Convert.FromBase64String(dto.RowVersion);
    }
}
