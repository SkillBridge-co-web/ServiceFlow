using Microsoft.EntityFrameworkCore;
using ServiceFlow.Business.Interfaces.Repositories;
using ServiceFlow.Data.Data;
using ServiceFlow.Domain.Common;
using System.Linq.Expressions;

namespace ServiceFlow.Data.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T>
        where T : BaseEntity
    {
        protected readonly ApplicationDbContext Context;
        protected readonly DbSet<T> DbSet;

        public GenericRepository(ApplicationDbContext context)
        {
            Context = context;
            DbSet = context.Set<T>();
        }

        public async Task<List<T>> GetAllAsync()
        {
            return await DbSet
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<T?> GetByIdAsync(int id)
        {
            return await DbSet.FindAsync(id);
        }

        public async Task<List<T>> FindAsync(
            Expression<Func<T, bool>> condition)
        {
            return await DbSet
                .AsNoTracking()
                .Where(condition)
                .ToListAsync();
        }

        public async Task<bool> ExistsAsync(
            Expression<Func<T, bool>> condition)
        {
            return await DbSet
                .AsNoTracking()
                .AnyAsync(condition);
        }

        public async Task AddAsync(T entity)
        {
            await DbSet.AddAsync(entity);
        }

        public void Update(T entity)
        {
            DbSet.Update(entity);
        }

        public void Delete(T entity)
        {
            DbSet.Remove(entity);
        }

        public async Task<(List<T> Items, int TotalCount)>
            GetPagedAsync(
                int pageNumber,
                int pageSize,
                Expression<Func<T, bool>>? condition = null)
        {
            IQueryable<T> query =
                DbSet.AsNoTracking();

            if (condition is not null)
            {
                query =
                    query.Where(condition);
            }

            int totalCount =
                await query.CountAsync();

            List<T> items =
                await query
                    .OrderBy(entity => entity.Id)
                    .Skip(
                        (pageNumber - 1) *
                        pageSize)
                    .Take(pageSize)
                    .ToListAsync();

            return (
                items,
                totalCount);
        }
    }
}
