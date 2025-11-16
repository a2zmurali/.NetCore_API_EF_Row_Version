using EF_system_version_table.Dto;
using EF_system_version_table.Mapper.Interface;
using EmployeeVersionedEFCore.Controllers;
using FakeItEasy;
using Microsoft.AspNetCore.Mvc;
using NUnit.Framework;
using System.Buffers.Text;
using System.Collections.Generic;
using System.Threading.Tasks;
using static Microsoft.ApplicationInsights.MetricDimensionNames.TelemetryContext;
using Assert = Microsoft.VisualStudio.TestTools.UnitTesting.Assert;

namespace EF_system_version_tableTests.Controllers
{
    /// <summary>
    /// Unit tests for the EmployeeController class.
    /// </summary>
    [TestFixture]
    public class EmployeeControllerTests
    {
        private IEmployeeService fakeEmployeeService;

        /// <summary>
        /// Sets up the test environment by initializing the fake IEmployeeService.
        /// </summary>
        [SetUp]
        public void SetUp()
        {
            this.fakeEmployeeService = A.Fake<IEmployeeService>();
        }

        /// <summary>
        /// Creates an instance of EmployeeController with a mocked IEmployeeService.
        /// </summary>
        /// <returns>An instance of EmployeeController.</returns>
        private EmployeeController CreateEmployeeController()
        {
            return new EmployeeController(this.fakeEmployeeService);
        }

        /// <summary>
        /// Tests that GetAllEmployees returns an OkObjectResult with a list of employees when employees exist.
        /// </summary>
        [Test]
        public async Task GetAllEmployees_WhenEmployeesExist_ReturnsOkWithEmployees()
        {
            // Arrange
            var employeeController = this.CreateEmployeeController();
            var fakeEmployees = new List<EmployeeSummaryDto>
            {
                new EmployeeSummaryDto { Name = "John Doe", Position = "Developer", Salary = 60000 },
                new EmployeeSummaryDto { Name = "Jane Smith", Position = "Manager", Salary = 80000 }
            };
            A.CallTo(() => fakeEmployeeService.GetAllEmployeesAsync()).Returns(Task.FromResult((IEnumerable<EmployeeSummaryDto>)fakeEmployees));

            // Act
            var result = await employeeController.GetAllEmployees();

            // Assert
            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult);
            Assert.AreEqual(200, okResult.StatusCode);
            Assert.AreEqual(fakeEmployees, okResult.Value);
        }

        /// <summary>
        /// Tests that GetAllEmployees returns a NotFoundObjectResult when no employees exist.
        /// </summary>
        [Test]
        public async Task GetAllEmployees_WhenNoEmployeesExist_ReturnsNotFound()
        {
            // Arrange
            var employeeController = this.CreateEmployeeController();
            A.CallTo(() => fakeEmployeeService.GetAllEmployeesAsync()).Returns(Task.FromResult<IEnumerable<EmployeeSummaryDto>>(new List<EmployeeSummaryDto>()));

            // Act
            var result = await employeeController.GetAllEmployees();

            // Assert
            var notFoundResult = result as NotFoundObjectResult;
            Assert.IsNotNull(notFoundResult);
            Assert.AreEqual(404, notFoundResult.StatusCode);
        }

        /// <summary>
        /// Tests that GetEmployeeById returns an OkObjectResult with the employee when the employee exists.
        /// </summary>
        [Test]
        public async Task GetEmployeeById_WhenEmployeeExists_ReturnsOkWithEmployee()
        {
            // Arrange
            var employeeController = this.CreateEmployeeController();
            var fakeEmployee = new EmployeeDto { EmployeeId = 1, Name = "John Doe", Position = "Developer", Salary = 60000 };
            A.CallTo(() => fakeEmployeeService.GetEmployeeByIdAsync(1)).Returns(Task.FromResult(fakeEmployee));

            // Act
            var result = await employeeController.GetEmployeeById(1);

            // Assert
            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult);
            Assert.AreEqual(200, okResult.StatusCode);
            Assert.AreEqual(fakeEmployee, okResult.Value);
        }

        /// <summary>
        /// Tests that GetEmployeeById returns a NotFoundObjectResult when the employee does not exist.
        /// </summary>
        [Test]
        public async Task GetEmployeeById_WhenEmployeeDoesNotExist_ReturnsNotFound()
        {
            // Arrange
            var employeeController = this.CreateEmployeeController();
            A.CallTo(() => fakeEmployeeService.GetEmployeeByIdAsync(1)).Returns(Task.FromResult<EmployeeDto>(null));

            // Act
            var result = await employeeController.GetEmployeeById(1);

            // Assert
            var notFoundResult = result as NotFoundObjectResult;
            Assert.IsNotNull(notFoundResult);
            Assert.AreEqual(404, notFoundResult.StatusCode);
        }

        /// <summary>
        /// Tests that AddEmployee returns an OkObjectResult with a success message when the employee is valid.
        /// </summary>
        [Test]
        public async Task AddEmployee_WhenEmployeeIsValid_ReturnsOkWithMessage()
        {
            // Arrange
            var employeeController = this.CreateEmployeeController();   
            var newEmployee = new EmployeeDto
            {
                EmployeeId = 1,
                Name = "John Doe",
                Position = "Developer",
                Salary = 60000
            };

            // Configure the fake method to simulate adding the employee
            //Since this method is Task - based and returns void, 
            //   DoesNothing() is used to indicate no specific behavior.

            //  A.CallTo(() => fakeEmployeeService.AddEmployeeAsync(newEmployee))
             //   .DoesNothing(); // Simulates a void method with no return value
            


            // Act
            var result = await employeeController.AddEmployee(newEmployee);

            // Assert
            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult);
            Assert.AreEqual(200, okResult.StatusCode);
            Assert.AreEqual("Employee Added successfully.", okResult.Value);
        }

        /// <summary>
        /// Tests that UpdateEmployee returns an OkObjectResult with a success message when the employee is valid.
        /// </summary>
        [Test]
        public async Task UpdateEmployee_WhenEmployeeIsValid_ReturnsOkWithMessage()
        {
            // Arrange
            var employeeController = this.CreateEmployeeController();
            var updatedEmployee = new EmployeeDto
            {
                EmployeeId = 1,
                Name = "John Doe",
                Position = "Senior Developer",
                Salary = 70000
            };

            // Act
            var result = await employeeController.UpdateEmployee(1, updatedEmployee);

            // Assert
            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult);
            Assert.AreEqual(200, okResult.StatusCode);
            Assert.AreEqual("Employee updated successfully.", okResult.Value);
        }

        /// <summary>
        /// Tests that DeleteEmployee returns a NoContentResult when the employee exists.
        /// </summary>
        [Test]
        public async Task DeleteEmployee_WhenEmployeeExists_ReturnsNoContent()
        {
            // Arrange
            var employeeController = this.CreateEmployeeController();
            A.CallTo(() => fakeEmployeeService.GetEmployeeByIdAsync(1)).Returns(Task.FromResult(new EmployeeDto()));

            // Act
            var result = await employeeController.DeleteEmployee(1);

            // Assert
            var noContentResult = result as NoContentResult;
            Assert.IsNotNull(noContentResult);
            Assert.AreEqual(204, noContentResult.StatusCode);
        }

        /// <summary>
        /// Tests that DeleteEmployee returns a NotFoundObjectResult when the employee does not exist.
        /// </summary>
        [Test]
        public async Task DeleteEmployee_WhenEmployeeDoesNotExist_ReturnsNotFound()
        {
            // Arrange
            var employeeController = this.CreateEmployeeController();
            A.CallTo(() => fakeEmployeeService.GetEmployeeByIdAsync(1)).Returns(Task.FromResult<EmployeeDto>(null));

            // Act
            var result = await employeeController.DeleteEmployee(1);

            // Assert
            var notFoundResult = result as NotFoundObjectResult;
            Assert.IsNotNull(notFoundResult);
            Assert.AreEqual(404, notFoundResult.StatusCode);
        }
    }
}
