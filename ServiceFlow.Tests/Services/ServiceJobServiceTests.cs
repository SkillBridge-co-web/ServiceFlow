using Moq;

using ServiceFlow.Business.DTOs;
using ServiceFlow.Business.Exceptions;
using ServiceFlow.Business.Interfaces.Repositories;
using ServiceFlow.Business.Services;
using ServiceFlow.Domain.Entities;
using ServiceFlow.Domain.Enums;

namespace ServiceFlow.Tests.Services
{
    public class ServiceJobServiceTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWork;
        private readonly ServiceJobService _service;

        public ServiceJobServiceTests()
        {
            // Recursive mocks allow us to mock:
            //
            // _unitOfWork.Products
            // _unitOfWork.ServiceJobs
            // _unitOfWork.JobItems
            // _unitOfWork.JobStatusHistories

            _unitOfWork =
                new Mock<IUnitOfWork>
                {
                    DefaultValue = DefaultValue.Mock
                };

            _service =
                new ServiceJobService(
                    _unitOfWork.Object);

            ConfigureTransactions();
        }

        // ============================================================
        // TEST 1
        // CREATE JOB -> STOCK SHOULD BE DEDUCTED
        // ============================================================

        [Fact]
        public async Task CreateAsync_ShouldDeductProductStock()
        {
            // Arrange

            Product product = new()
            {
                Id = 1,
                Name = "Sliding Gate Motor",
                StockQuantity = 10,
                Price = 500
            };

            ServiceJobDto dto = new()
            {
                Title = "Install Gate Motor",

                ProblemDescription =
                    "Install a new sliding gate motor.",

                CustomerId = 1,

                ScheduledDate =
                    DateTime.Now.AddDays(1),

                Priority =
                    JobPriority.High,

                NetPrice =
                    700,

                Items = new List<JobItemDto>
                {
                    new()
                    {
                        ProductId = 1,
                        Quantity = 3
                    }
                }
            };

            var productRepository =
                Mock.Get(
                    _unitOfWork.Object.Products);

            var serviceJobRepository =
                Mock.Get(
                    _unitOfWork.Object.ServiceJobs);

            productRepository
                .Setup(repository =>
                    repository.GetByIdAsync(1))
                .ReturnsAsync(product);

            serviceJobRepository
                .Setup(repository =>
                    repository.AddAsync(
                        It.IsAny<ServiceJob>()))
                .Callback<ServiceJob>(job =>
                {
                    // Normally SQL Server creates this Id.
                    // In a unit test we simulate it.
                    job.Id = 100;
                })
                .Returns(Task.CompletedTask);

            // Act

            await _service.CreateAsync(dto);

            // Assert

            Assert.Equal(
                7,
                product.StockQuantity);

            productRepository.Verify(
                repository =>
                    repository.Update(product),
                Times.Once);

            _unitOfWork.Verify(
                unitOfWork =>
                    unitOfWork.CommitTransactionAsync(),
                Times.Once);
        }

        // ============================================================
        // TEST 2
        // CREATE JOB WITH INSUFFICIENT STOCK -> ERROR
        // ============================================================

        [Fact]
        public async Task CreateAsync_WhenStockIsInsufficient_ShouldThrowBusinessException()
        {
            // Arrange

            Product product = new()
            {
                Id = 1,
                Name = "Gate Motor",
                StockQuantity = 2,
                Price = 500
            };

            ServiceJobDto dto = new()
            {
                Title =
                    "Gate Installation",

                ProblemDescription =
                    "Install gate motor.",

                CustomerId =
                    1,

                ScheduledDate =
                    DateTime.Now.AddDays(1),

                Priority =
                    JobPriority.High,

                Items = new List<JobItemDto>
                {
                    new()
                    {
                        ProductId = 1,

                        // Only 2 exist.
                        Quantity = 5
                    }
                }
            };

            var productRepository =
                Mock.Get(
                    _unitOfWork.Object.Products);

            productRepository
                .Setup(repository =>
                    repository.GetByIdAsync(1))
                .ReturnsAsync(product);

            // Act

            BusinessException exception =
                await Assert.ThrowsAsync<BusinessException>(
                    () =>
                        _service.CreateAsync(dto));

            // Assert

            Assert.Contains(
                "Insufficient stock",
                exception.Message);

            Assert.Equal(
                2,
                product.StockQuantity);

            _unitOfWork.Verify(
                unitOfWork =>
                    unitOfWork.RollbackTransactionAsync(),
                Times.Once);

            _unitOfWork.Verify(
                unitOfWork =>
                    unitOfWork.CommitTransactionAsync(),
                Times.Never);
        }

        // ============================================================
        // TEST 3
        // CANCEL JOB -> STOCK SHOULD RETURN
        // ============================================================

        [Fact]
        public async Task UpdateStatusAsync_WhenCancelled_ShouldRestoreStock()
        {
            // Arrange

            Product product = new()
            {
                Id = 1,
                Name = "Gate Motor",

                // The job previously deducted 3.
                StockQuantity = 7
            };

            JobItem jobItem = new()
            {
                Id = 1,
                ProductId = 1,
                Quantity = 3,
                Product = product
            };

            ServiceJob job = new()
            {
                Id = 10,

                Title =
                    "Gate Installation",

                ProblemDescription =
                    "Install gate.",

                ScheduledDate =
                    DateTime.Now.AddDays(1),

                CustomerId =
                    1,

                Status =
                    JobStatus.Pending,

                StockDeducted =
                    true,

                Items =
                    new List<JobItem>
                    {
                        jobItem
                    }
            };

            jobItem.ServiceJobId =
                job.Id;

            var serviceJobRepository =
                Mock.Get(
                    _unitOfWork.Object.ServiceJobs);

            serviceJobRepository
                .Setup(repository =>
                    repository.GetByIdTrackedWithDetailsAsync(10))
                .ReturnsAsync(job);

            // Act

            bool result =
                await _service.UpdateStatusAsync(
                    10,
                    JobStatus.Cancelled,
                    "admin-user-id",
                    "Customer cancelled job.");

            // Assert

            Assert.True(result);

            Assert.Equal(
                JobStatus.Cancelled,
                job.Status);

            Assert.Equal(
                10,
                product.StockQuantity);

            Assert.False(
                job.StockDeducted);

            _unitOfWork.Verify(
                unitOfWork =>
                    unitOfWork.CommitTransactionAsync(),
                Times.Once);
        }

        // ============================================================
        // TEST 4
        // DELETE JOB -> STOCK SHOULD RETURN
        // ============================================================

        [Fact]
        public async Task DeleteAsync_ShouldRestoreStockBeforeDeletingJob()
        {
            // Arrange

            Product product = new()
            {
                Id = 5,
                Name = "Remote Control",

                // Originally there were 20.
                StockQuantity = 16
            };

            JobItem item = new()
            {
                Id = 50,
                ProductId = 5,
                Product = product,
                Quantity = 4
            };

            ServiceJob job = new()
            {
                Id = 20,

                Title =
                    "Remote Installation",

                ProblemDescription =
                    "Install remotes.",

                CustomerId =
                    1,

                ScheduledDate =
                    DateTime.Now.AddDays(1),

                Status =
                    JobStatus.Pending,

                StockDeducted =
                    true,

                Items =
                    new List<JobItem>
                    {
                        item
                    }
            };

            item.ServiceJobId =
                job.Id;

            var serviceJobRepository =
                Mock.Get(
                    _unitOfWork.Object.ServiceJobs);

            serviceJobRepository
                .Setup(repository =>
                    repository.GetByIdTrackedWithDetailsAsync(20))
                .ReturnsAsync(job);

            // Act

            bool result =
                await _service.DeleteAsync(20);

            // Assert

            Assert.True(result);

            Assert.Equal(
                20,
                product.StockQuantity);

            Assert.False(
                job.StockDeducted);

            serviceJobRepository.Verify(
                repository =>
                    repository.Delete(job),
                Times.Once);

            _unitOfWork.Verify(
                unitOfWork =>
                    unitOfWork.CommitTransactionAsync(),
                Times.Once);
        }

        // ============================================================
        // TEST 5
        // COMPLETE JOB -> COMPLETED AT SHOULD BE SET
        // ============================================================

        [Fact]
        public async Task UpdateStatusAsync_WhenCompleted_ShouldSetCompletedAt()
        {
            // Arrange

            ServiceJob job = new()
            {
                Id = 30,

                Title =
                    "Maintenance",

                ProblemDescription =
                    "General maintenance.",

                CustomerId =
                    1,

                ScheduledDate =
                    DateTime.Now,

                Status =
                    JobStatus.InProgress,

                StockDeducted =
                    true,

                Items =
                    new List<JobItem>()
            };

            var serviceJobRepository =
                Mock.Get(
                    _unitOfWork.Object.ServiceJobs);

            serviceJobRepository
                .Setup(repository =>
                    repository.GetByIdTrackedWithDetailsAsync(30))
                .ReturnsAsync(job);

            // Act

            bool result =
                await _service.UpdateStatusAsync(
                    30,
                    JobStatus.Completed,
                    "technician-user-id",
                    "Job finished.");

            // Assert

            Assert.True(result);

            Assert.Equal(
                JobStatus.Completed,
                job.Status);

            Assert.NotNull(
                job.CompletedAt);

            _unitOfWork.Verify(
                unitOfWork =>
                    unitOfWork.CommitTransactionAsync(),
                Times.Once);
        }

        // ============================================================
        // TEST 6
        // CANCELLED JOB SHOULD NOT BE OVERDUE
        // ============================================================

        [Fact]
        public void ServiceJobDto_WhenCancelled_ShouldNotBeOverdue()
        {
            // Arrange

            ServiceJobDto dto = new()
            {
                ScheduledDate =
                    DateTime.Now.AddDays(-3),

                Status =
                    JobStatus.Cancelled
            };

            // Act

            bool isOverdue =
                dto.IsOverdue;

            // Assert

            Assert.False(
                isOverdue);
        }

        // ============================================================
        // TEST 7
        // COMPLETED JOB SHOULD NOT BE OVERDUE
        // ============================================================

        [Fact]
        public void ServiceJobDto_WhenCompleted_ShouldNotBeOverdue()
        {
            // Arrange

            ServiceJobDto dto = new()
            {
                ScheduledDate =
                    DateTime.Now.AddDays(-3),

                Status =
                    JobStatus.Completed
            };

            // Act

            bool isOverdue =
                dto.IsOverdue;

            // Assert

            Assert.False(
                isOverdue);
        }

        // ============================================================
        // TRANSACTION SETUP
        // ============================================================

        private void ConfigureTransactions()
        {
            _unitOfWork
                .Setup(unitOfWork =>
                    unitOfWork.BeginTransactionAsync())
                .Returns(Task.CompletedTask);

            _unitOfWork
                .Setup(unitOfWork =>
                    unitOfWork.CommitTransactionAsync())
                .Returns(Task.CompletedTask);

            _unitOfWork
                .Setup(unitOfWork =>
                    unitOfWork.RollbackTransactionAsync())
                .Returns(Task.CompletedTask);

            _unitOfWork
                .Setup(unitOfWork =>
                    unitOfWork.SaveChangesAsync())
                .ReturnsAsync(1);
        }
    }
}