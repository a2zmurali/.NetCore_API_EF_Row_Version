using EF_system_version_table.Dto;
using EmployeeVersionedEFCore.Models;

namespace EF_system_version_table.Mapper.Interface
{
    public interface IEmployeeMapper
    {
        EmployeeDto ToDto(Employee employee);
        EmployeeSummaryDto ToSummaryDto(Employee employee);
        Employee ToEntity(EmployeeDto dto);
        void UpdateFromDto(Employee employee, EmployeeDto dto);
    }
}
