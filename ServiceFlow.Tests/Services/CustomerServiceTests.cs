using FluentAssertions;
using Moq;

using ServiceFlow.Business.DTOs;
using ServiceFlow.Business.Interfaces.Repositories;
using ServiceFlow.Business.Services;
using ServiceFlow.Domain.Entities;

namespace ServiceFlow.Tests.Services
{
    public class CustomerServiceTests
    {
        private readonly Mock<IUnitOfWork>
            _unitOfWorkMock;

        private readonly Mock<ICustomerRepository>
            _customerRepositoryMock;

        private readonly Mock<IServiceJobRepository>
            _serviceJobRepositoryMock;

        private readonly CustomerService
            _customerService;

        public CustomerServiceTests()
        {
            _unitOfWorkMock =
                new Mock<IUnitOfWork>();

            _customerRepositoryMock =
                new Mock<ICustomerRepository>();

            _serviceJobRepositoryMock =
                new Mock<IServiceJobRepository>();

            _unitOfWorkMock
                .Setup(unit => unit.Customers)
                .Returns(
                    _customerRepositoryMock.Object);

            _unitOfWorkMock
                .Setup(unit => unit.ServiceJobs)
                .Returns(
                    _serviceJobRepositoryMock.Object);

            _customerService =
                new CustomerService(
                    _unitOfWorkMock.Object);
        }


        // ============================================================
        // GET ALL
        // ============================================================

        [Fact]
        public async Task
            GetAllAsync_ShouldReturnCustomersOrderedByName()
        {
            // Arrange
            List<Customer> customers = new()
            {
                new Customer
                {
                    Id = 1,
                    Name = "Zeinab",
                    PhoneNumber = "111",
                    Address = "Beirut"
                },

                new Customer
                {
                    Id = 2,
                    Name = "Ali",
                    PhoneNumber = "222",
                    Address = "Tripoli"
                }
            };

            _customerRepositoryMock
                .Setup(repository =>
                    repository.GetAllAsync())
                .ReturnsAsync(customers);


            // Act
            List<CustomerDto> result =
                await _customerService
                    .GetAllAsync();


            // Assert
            result.Should()
                .HaveCount(2);

            result[0].Name
                .Should()
                .Be("Ali");

            result[1].Name
                .Should()
                .Be("Zeinab");

            _customerRepositoryMock.Verify(
                repository =>
                    repository.GetAllAsync(),
                Times.Once);
        }


        // ============================================================
        // GET BY ID - EXISTS
        // ============================================================

        [Fact]
        public async Task
            GetByIdAsync_WhenCustomerExists_ShouldReturnDto()
        {
            // Arrange
            Customer customer = new()
            {
                Id = 5,
                Name = "Hassan",
                PhoneNumber = "70123456",
                Email = "hassan@example.com",
                Address = "Saida",
                Notes = "Important customer"
            };

            _customerRepositoryMock
                .Setup(repository =>
                    repository.GetByIdAsync(5))
                .ReturnsAsync(customer);


            // Act
            CustomerDto? result =
                await _customerService
                    .GetByIdAsync(5);


            // Assert
            result.Should()
                .NotBeNull();

            result!.Id
                .Should()
                .Be(5);

            result.Name
                .Should()
                .Be("Hassan");

            result.Notes
                .Should()
                .Be("Important customer");
        }


        // ============================================================
        // GET BY ID - NOT FOUND
        // ============================================================

        [Fact]
        public async Task
            GetByIdAsync_WhenCustomerDoesNotExist_ShouldReturnNull()
        {
            // Arrange
            _customerRepositoryMock
                .Setup(repository =>
                    repository.GetByIdAsync(99))
                .ReturnsAsync(
                    (Customer?)null);


            // Act
            CustomerDto? result =
                await _customerService
                    .GetByIdAsync(99);


            // Assert
            result.Should()
                .BeNull();
        }


        // ============================================================
        // CREATE
        // ============================================================

        [Fact]
        public async Task
            CreateAsync_ShouldAddCustomerAndSaveChanges()
        {
            // Arrange
            CustomerDto dto = new()
            {
                Name = "  Hawraa Mansour  ",
                PhoneNumber = "  70111222  ",
                Email = "  hawraa@example.com  ",
                Address = "  Beirut  ",
                Notes = "  New customer  "
            };

            _unitOfWorkMock
                .Setup(unit =>
                    unit.SaveChangesAsync())
                .ReturnsAsync(1);


            // Act
            CustomerDto created =
                await _customerService
                    .CreateAsync(dto);


            // Assert
            _customerRepositoryMock.Verify(
                repository =>
                    repository.AddAsync(
                        It.Is<Customer>(
                            customer =>
                                customer.Name ==
                                "Hawraa Mansour" &&

                                customer.PhoneNumber ==
                                "70111222" &&

                                customer.Email ==
                                "hawraa@example.com" &&

                                customer.Address ==
                                "Beirut" &&

                                customer.Notes ==
                                "New customer")),
                Times.Once);

            _unitOfWorkMock.Verify(
                unit =>
                    unit.SaveChangesAsync(),
                Times.Once);

            created.Name
                .Should()
                .Be("Hawraa Mansour");
        }


        // ============================================================
        // UPDATE - EXISTS
        // ============================================================

        [Fact]
        public async Task
            UpdateAsync_WhenCustomerExists_ShouldUpdateAndSave()
        {
            // Arrange
            Customer customer = new()
            {
                Id = 10,
                Name = "Old Name",
                PhoneNumber = "111",
                Address = "Old Address"
            };

            CustomerDto dto = new()
            {
                Id = 10,
                Name = "New Name",
                PhoneNumber = "222",
                Email = "new@example.com",
                Address = "New Address",
                Notes = "Updated"
            };

            _customerRepositoryMock
                .Setup(repository =>
                    repository.GetByIdAsync(10))
                .ReturnsAsync(customer);

            _unitOfWorkMock
                .Setup(unit =>
                    unit.SaveChangesAsync())
                .ReturnsAsync(1);


            // Act
            bool result =
                await _customerService
                    .UpdateAsync(dto);


            // Assert
            result.Should()
                .BeTrue();

            customer.Name
                .Should()
                .Be("New Name");

            customer.PhoneNumber
                .Should()
                .Be("222");

            customer.Email
                .Should()
                .Be("new@example.com");

            customer.Address
                .Should()
                .Be("New Address");

            customer.Notes
                .Should()
                .Be("Updated");

            _customerRepositoryMock.Verify(
                repository =>
                    repository.Update(customer),
                Times.Once);

            _unitOfWorkMock.Verify(
                unit =>
                    unit.SaveChangesAsync(),
                Times.Once);
        }


        // ============================================================
        // UPDATE - NOT FOUND
        // ============================================================

        [Fact]
        public async Task
            UpdateAsync_WhenCustomerDoesNotExist_ShouldReturnFalse()
        {
            // Arrange
            CustomerDto dto = new()
            {
                Id = 50,
                Name = "Missing Customer",
                PhoneNumber = "123",
                Address = "Unknown"
            };

            _customerRepositoryMock
                .Setup(repository =>
                    repository.GetByIdAsync(50))
                .ReturnsAsync(
                    (Customer?)null);


            // Act
            bool result =
                await _customerService
                    .UpdateAsync(dto);


            // Assert
            result.Should()
                .BeFalse();

            _customerRepositoryMock.Verify(
                repository =>
                    repository.Update(
                        It.IsAny<Customer>()),
                Times.Never);

            _unitOfWorkMock.Verify(
                unit =>
                    unit.SaveChangesAsync(),
                Times.Never);
        }


        // ============================================================
        // DELETE - NO RELATIONS
        // ============================================================

        [Fact]
        public async Task
            DeleteAsync_WhenCustomerHasNoRelations_ShouldDelete()
        {
            // Arrange
            Customer customer = new()
            {
                Id = 8,
                Name = "Customer",
                PhoneNumber = "123",
                Address = "Beirut"
            };

            _customerRepositoryMock
                .Setup(repository =>
                    repository.GetByIdAsync(8))
                .ReturnsAsync(customer);

            _serviceJobRepositoryMock
                .Setup(repository =>
                    repository.ExistsAsync(
                        It.IsAny<
                            System.Linq.Expressions.Expression<
                                Func<ServiceJob, bool>>>()))
                .ReturnsAsync(false);

            _unitOfWorkMock
                .Setup(unit =>
                    unit.SaveChangesAsync())
                .ReturnsAsync(1);


            // Act
            bool result =
                await _customerService
                    .DeleteAsync(8);


            // Assert
            result.Should()
                .BeTrue();

            _customerRepositoryMock.Verify(
                repository =>
                    repository.Delete(customer),
                Times.Once);

            _serviceJobRepositoryMock.Verify(
                repository =>
                    repository.ExistsAsync(
                        It.IsAny<
                            System.Linq.Expressions.Expression<
                                Func<ServiceJob, bool>>>()),
                Times.Once);

            _unitOfWorkMock.Verify(
                unit =>
                    unit.SaveChangesAsync(),
                Times.Once);
        }
    }
}