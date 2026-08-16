using ServiceFlow.Domain.Entities;

namespace ServiceFlow.Business.Interfaces.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        ICustomerRepository Customers { get; }

        ICategoryRepository Categories { get; }

        IProductRepository Products { get; }

        IServiceJobRepository ServiceJobs { get; }

        IGenericRepository<JobStatusHistory>
            JobStatusHistories
        { get; }

        IGenericRepository<JobItem>
            JobItems
        { get; }

        Task<int> SaveChangesAsync();

        Task BeginTransactionAsync();

        Task CommitTransactionAsync();

        Task RollbackTransactionAsync();
    }
}
