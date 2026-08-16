using Microsoft.EntityFrameworkCore.Storage;
using ServiceFlow.Business.Interfaces.Repositories;
using ServiceFlow.Data.Data;
using ServiceFlow.Data.Repositories;
using ServiceFlow.Domain.Entities;

namespace ServiceFlow.Data.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        private IDbContextTransaction? _transaction;

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;

            Customers =
                new CustomerRepository(_context);

            Categories =
                new CategoryRepository(_context);

            Products =
                new ProductRepository(_context);

            ServiceJobs =
                new ServiceJobRepository(_context);

            JobStatusHistories =
                new GenericRepository<JobStatusHistory>(
                    _context);

            JobItems =
                new GenericRepository<JobItem>(
                    _context);
        }

        public ICustomerRepository
            Customers
        { get; }

        public ICategoryRepository
            Categories
        { get; }

        public IProductRepository
            Products
        { get; }

        public IServiceJobRepository
            ServiceJobs
        { get; }

        public IGenericRepository<JobStatusHistory>
            JobStatusHistories
        { get; }

        public IGenericRepository<JobItem>
            JobItems
        { get; }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public async Task BeginTransactionAsync()
        {
            if (_transaction is not null)
            {
                return;
            }

            _transaction =
                await _context.Database
                    .BeginTransactionAsync();
        }

        public async Task CommitTransactionAsync()
        {
            if (_transaction is null)
            {
                return;
            }

            try
            {
                await _transaction.CommitAsync();
            }
            finally
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public async Task RollbackTransactionAsync()
        {
            if (_transaction is null)
            {
                return;
            }

            try
            {
                await _transaction.RollbackAsync();
            }
            finally
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public void Dispose()
        {
            _transaction?.Dispose();
            _context.Dispose();
        }
    }
}
