using EF_system_version_table.Dto;
using EF_system_version_table.Mapper.Interface;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeVersionedEFCore.Controllers
{
    /// <summary>
    /// Controller for managing employee-related operations.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;

        /// <summary>
        /// Initializes a new instance of the <see cref="EmployeeController"/> class.
        /// </summary>
        /// <param name="employeeService">The employee service to handle business logic.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="employeeService"/> is null.</exception>
        public EmployeeController(IEmployeeService employeeService)
        {
            _employeeService = employeeService ?? throw new ArgumentNullException(nameof(employeeService));
        }

        /// <summary>
        /// Retrieves all employees.
        /// </summary>
        /// <returns>A list of employees or a 404 status if no employees are found.</returns>
        [HttpGet]
        public async Task<IActionResult> GetAllEmployees()
        {
            var employees = await _employeeService.GetAllEmployeesAsync();
            if (employees == null || !employees.Any())
            {
                return NotFound("No employees found.");
            }

            return Ok(employees);
        }

        /// <summary>
        /// Retrieves an employee by their ID.
        /// </summary>
        /// <param name="id">The ID of the employee to retrieve.</param>
        /// <returns>The employee details or a 404 status if not found.</returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmployeeById(int id)
        {
            if (id <= 0)
            {
                return BadRequest("Invalid employee ID.");
            }

            var employee = await _employeeService.GetEmployeeByIdAsync(id);
            if (employee == null)
            {
                return NotFound($"Employee with ID {id} not found.");
            }

            return Ok(employee);
        }

        /// <summary>
        /// Adds a new employee.
        /// </summary>
        /// <param name="employee">The employee data to add.</param>
        /// <returns>A success message or a 400 status if the data is invalid.</returns>
        [HttpPost]
        public async Task<IActionResult> AddEmployee([FromBody] EmployeeDto employee)
        {
            if (employee == null)
            {
                return BadRequest("Employee data is required.");
            }

            if (string.IsNullOrWhiteSpace(employee.Name) || string.IsNullOrWhiteSpace(employee.Position) || employee.Salary <= 0)
            {
                return BadRequest("Invalid employee data. Name, Position, and Salary are required.");
            }

            await _employeeService.AddEmployeeAsync(employee);
            return Ok("Employee Added successfully.");
        }

        /// <summary>
        /// Updates an existing employee.
        /// </summary>
        /// <param name="id">The ID of the employee to update.</param>
        /// <param name="employee">The updated employee data.</param>
        /// <returns>A success message or a 400/404 status if the data is invalid or the employee is not found.</returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmployee(int id, [FromBody] EmployeeDto employee)
        {
            if (id <= 0)
            {
                return BadRequest("Invalid employee ID.");
            }

            if (employee == null)
            {
                return BadRequest("Employee data is required.");
            }

            if (string.IsNullOrWhiteSpace(employee.Name) || string.IsNullOrWhiteSpace(employee.Position) || employee.Salary <= 0)
            {
                return BadRequest("Invalid employee data. Name, Position, and Salary are required.");
            }

            await _employeeService.UpdateEmployeeAsync(id, employee);
            return Ok("Employee updated successfully.");
        }

        /// <summary>
        /// Deletes an employee by their ID.
        /// </summary>
        /// <param name="id">The ID of the employee to delete.</param>
        /// <returns>A 204 status if successful, or a 400/404 status if the ID is invalid or the employee is not found.</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            if (id <= 0)
            {
                return BadRequest("Invalid employee ID.");
            }
            var employee = await _employeeService.GetEmployeeByIdAsync(id);
            if (employee == null)
            {
                return NotFound($"Employee with ID {id} not found.");
            }
            await _employeeService.DeleteEmployeeAsync(id);
            return NoContent();
        }
    }
}
