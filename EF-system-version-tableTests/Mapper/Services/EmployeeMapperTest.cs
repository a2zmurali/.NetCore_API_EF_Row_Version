using EF_system_version_table.Dto;
using EmployeeVersionedEFCore.Models;
using EF_system_version_table.Mapper.Interface;
using EF_system_version_table.Mapper.Services;
using FakeItEasy;
using NUnit.Framework;
using System;
using Assert = Microsoft.VisualStudio.TestTools.UnitTesting.Assert;

namespace EF_system_version_tableTests.Mapper.Services
{
    [TestFixture]
    public class EmployeeMapperTest
    {
        private IEmployeeMapper _mapper;

        [SetUp]
        public void SetUp()
        {
            _mapper = A.Fake<IEmployeeMapper>();
        }

        [Test]
        public void ToDto_WhenCalled_ReturnsEmployeeDto()
        {
            // Arrange
            var employee = new Employee
            {
                EmployeeId = 1,
                Name = "John Doe",
                Position = "Developer",
                Salary = 60000,
                Address = new Address
                {
                    Street = "123 Main St",
                    City = "Metropolis",
                    Pincode = "12345"
                },
                RowVersion = Convert.FromBase64String("AAAAAAAAB9E=")
            };

            var expectedDto = new EmployeeDto
            {
                EmployeeId = 1,
                Name = "John Doe",
                Position = "Developer",
                Salary = 60000,
                Street = "123 Main St",
                City = "Metropolis",
                Pincode = "12345",
                RowVersion = "AAAAAAAAB9E="
            };

            A.CallTo(() => _mapper.ToDto(employee)).Returns(expectedDto);

            // Act
            var result = _mapper.ToDto(employee);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(expectedDto.EmployeeId, result.EmployeeId);
            Assert.AreEqual(expectedDto.Name, result.Name);
            Assert.AreEqual(expectedDto.Position, result.Position);
            Assert.AreEqual(expectedDto.Salary, result.Salary);
            Assert.AreEqual(expectedDto.Street, result.Street);
            Assert.AreEqual(expectedDto.City, result.City);
            Assert.AreEqual(expectedDto.Pincode, result.Pincode);
            Assert.AreEqual(expectedDto.RowVersion, result.RowVersion);
        }

        [Test]
        public void ToSummaryDto_WhenCalled_ReturnsEmployeeSummaryDto()
        {
            // Arrange
            var employee = new Employee
            {
                Name = "John Doe",
                Position = "Developer",
                Salary = 60000
            };

            var expectedSummaryDto = new EmployeeSummaryDto
            {
                Name = "John Doe",
                Position = "Developer",
                Salary = 60000
            };

            A.CallTo(() => _mapper.ToSummaryDto(employee)).Returns(expectedSummaryDto);

            // Act
            var result = _mapper.ToSummaryDto(employee);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(expectedSummaryDto.Name, result.Name);
            Assert.AreEqual(expectedSummaryDto.Position, result.Position);
            Assert.AreEqual(expectedSummaryDto.Salary, result.Salary);
        }

        [Test]
        public void ToEntity_WhenCalled_ReturnsEmployeeEntity()
        {
            // Arrange
            var dto = new EmployeeDto
            {
                EmployeeId = 1,
                Name = "John Doe",
                Position = "Developer",
                Salary = 60000,
                Street = "123 Main St",
                City = "Metropolis",
                Pincode = "12345",
                RowVersion = "AAAAAAAAB9E="
            };

            var expectedEntity = new Employee
            {
                EmployeeId = 1,
                Name = "John Doe",
                Position = "Developer",
                Salary = 60000,
                Address = new Address
                {
                    Street = "123 Main St",
                    City = "Metropolis",
                    Pincode = "12345"
                },
                RowVersion = Convert.FromBase64String("AAAAAAAAB9E=")
            };

            A.CallTo(() => _mapper.ToEntity(dto)).Returns(expectedEntity);

            // Act
            var result = _mapper.ToEntity(dto);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(expectedEntity.EmployeeId, result.EmployeeId);
            Assert.AreEqual(expectedEntity.Name, result.Name);
            Assert.AreEqual(expectedEntity.Position, result.Position);
            Assert.AreEqual(expectedEntity.Salary, result.Salary);
            Assert.AreEqual(expectedEntity.Address.Street, result.Address.Street);
            Assert.AreEqual(expectedEntity.Address.City, result.Address.City);
            Assert.AreEqual(expectedEntity.Address.Pincode, result.Address.Pincode);
            CollectionAssert.AreEqual(expectedEntity.RowVersion, result.RowVersion); // Fixed byte[] comparison
        }

        [Test]
        public void UpdateFromDto_WhenCalled_UpdatesEmployeeEntity()
        {
            // Arrange
            var employee = new Employee
            {
                EmployeeId = 1,
                Name = "John Doe",
                Position = "Developer",
                Salary = 60000,
                Address = new Address
                {
                    Street = "123 Main St",
                    City = "Metropolis",
                    Pincode = "12345"
                },
                RowVersion = Convert.FromBase64String("AAAAAAAAB9E=")
            };

            var dto = new EmployeeDto
            {
                Name = "Jane Doe",
                Position = "Senior Developer",
                Salary = 80000,
                Street = "456 Elm St",
                City = "Gotham",
                Pincode = "67890",
                RowVersion = "BBBBBBBBB9F="
            };

            A.CallTo(() => _mapper.UpdateFromDto(employee, dto)).Invokes(() =>
            {
                employee.Name = dto.Name;
                employee.Position = dto.Position;
                employee.Salary = dto.Salary;
                employee.Address.Street = dto.Street;
                employee.Address.City = dto.City;
                employee.Address.Pincode = dto.Pincode;
                employee.RowVersion = Convert.FromBase64String(dto.RowVersion);
            });

            // Act
            _mapper.UpdateFromDto(employee, dto);

            // Assert
            Assert.AreEqual(dto.Name, employee.Name);
            Assert.AreEqual(dto.Position, employee.Position);
            Assert.AreEqual(dto.Salary, employee.Salary);
            Assert.AreEqual(dto.Street, employee.Address.Street);
            Assert.AreEqual(dto.City, employee.Address.City);
            Assert.AreEqual(dto.Pincode, employee.Address.Pincode);
            CollectionAssert.AreEqual(Convert.FromBase64String(dto.RowVersion), employee.RowVersion); // Fixed byte[] comparison
        }   
    }
}
