using EF_system_version_table.Dto;
using EF_system_version_table.Mapper.Interface;
using EmployeeVersionedEFCore.Data;
using EmployeeVersionedEFCore.Models;
using Microsoft.EntityFrameworkCore;

namespace EF_system_version_table.Mapper.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly AppDbContext _context;
        private readonly IEmployeeMapper _mapper;

        public EmployeeService(AppDbContext context, IEmployeeMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<EmployeeSummaryDto>> GetAllEmployeesAsync()
        {
            var employees = await _context.Employees.AsNoTracking().ToListAsync();
            return employees.Select(_mapper.ToSummaryDto);
        }

        public async Task<EmployeeDto> GetEmployeeByIdAsync(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            return employee == null ? null : _mapper.ToDto(employee);
        }

        public async Task AddEmployeeAsync(EmployeeDto dto)
        {
            var employee = _mapper.ToEntity(dto);
            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateEmployeeAsync(int id, EmployeeDto dto)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) throw new KeyNotFoundException("Employee not found.");

            if (!string.IsNullOrEmpty(dto.RowVersion))
                _context.Entry(employee).OriginalValues["RowVersion"] = Convert.FromBase64String(dto.RowVersion);

            _mapper.UpdateFromDto(employee, dto);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteEmployeeAsync(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) throw new KeyNotFoundException("Employee not found.");

            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();
        }
    }
}