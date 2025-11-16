using EF_system_version_table.Dto;

namespace EF_system_version_table.Mapper.Interface
{
    public interface IEmployeeService
    {
        Task<IEnumerable<EmployeeSummaryDto>> GetAllEmployeesAsync();
        Task<EmployeeDto> GetEmployeeByIdAsync(int id);
        Task AddEmployeeAsync(EmployeeDto employee);
        Task UpdateEmployeeAsync(int id, EmployeeDto employee);
        Task DeleteEmployeeAsync(int id);
    }
}
