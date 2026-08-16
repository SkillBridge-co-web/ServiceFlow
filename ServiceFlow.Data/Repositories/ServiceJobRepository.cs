using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using ServiceFlow.Business.Interfaces.Repositories;
using ServiceFlow.Data.Data;
using ServiceFlow.Domain.Entities;
using ServiceFlow.Domain.Enums;

namespace ServiceFlow.Data.Repositories
{
    public class ServiceJobRepository
        : GenericRepository<ServiceJob>, IServiceJobRepository
    {
        public ServiceJobRepository(ApplicationDbContext context)
            : base(context)
        {
        }

        public async Task<List<ServiceJob>> GetAllWithDetailsAsync()
        {
            return await Context.ServiceJobs
                .AsNoTracking()
                .Include(job => job.Customer)
                .Include(job => job.Items)
                    .ThenInclude(item => item.Product)
                .Include(job => job.StatusHistory)
                .OrderByDescending(job => job.CreatedAt)
                .ToListAsync();
        }

        public async Task<ServiceJob?> GetByIdWithDetailsAsync(int id)
        {
            return await Context.ServiceJobs
                .AsNoTracking()
                .Include(job => job.Customer)
                .Include(job => job.Items)
                    .ThenInclude(item => item.Product)
                .Include(job => job.StatusHistory)
                .FirstOrDefaultAsync(job => job.Id == id);
        }

        public async Task<List<ServiceJob>> SearchWithDetailsAsync(
            string? keyword,
            JobStatus? status,
            JobPriority? priority,
            string? technicianId)
        {
            IQueryable<ServiceJob> query = Context.ServiceJobs
                .AsNoTracking()
                .Include(job => job.Customer)
                .Include(job => job.Items)
                    .ThenInclude(item => item.Product);

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                string searchText = keyword.Trim().ToLower();

                query = query.Where(job =>
                    job.Title.ToLower().Contains(searchText) ||
                    job.ProblemDescription.ToLower().Contains(searchText) ||
                    (job.Customer != null && job.Customer.Name != null && job.Customer.Name.ToLower().Contains(searchText)) ||
                    job.Items.Any(item => item.Product != null && item.Product.Name != null && item.Product.Name.ToLower().Contains(searchText)));
            }

            if (status.HasValue)
            {
                query = query.Where(job =>
                    job.Status == status.Value);
            }

            if (priority.HasValue)
            {
                query = query.Where(job =>
                    job.Priority == priority.Value);
            }

            if (!string.IsNullOrWhiteSpace(technicianId))
            {
                query = query.Where(job =>
                    job.TechnicianId == technicianId);
            }

            return await query
                .OrderByDescending(job => job.ScheduledDate)
                .ToListAsync();
        }

        public async Task<List<ServiceJob>> GetByTechnicianAsync(
            string technicianId)
        {
            return await Context.ServiceJobs
                .AsNoTracking()
                .Include(job => job.Customer)
                .Include(job => job.Items)
                    .ThenInclude(item => item.Product)
                .Where(job => job.TechnicianId == technicianId)
                .OrderBy(job => job.ScheduledDate)
                .ToListAsync();
        }

        public async Task<ServiceJob?> GetByIdTrackedWithDetailsAsync(int id)
        {
            return await Context.ServiceJobs
                .Include(job => job.Customer)
                .Include(job => job.Items)
                    .ThenInclude(item => item.Product)
                .Include(job => job.StatusHistory)
                .FirstOrDefaultAsync(job => job.Id == id);
        }

        public async Task<List<ServiceJob>> GetReportAsync(
            DateTime? fromDate,
            DateTime? toDate,
            JobStatus? status,
            JobPriority? priority,
            string? technicianId,
            int? customerId,
            int? categoryId)
        {
            IQueryable<ServiceJob> query = Context.ServiceJobs
                .AsNoTracking()
                .Include(job => job.Customer)
                .Include(job => job.Items)
                    .ThenInclude(item => item.Product)
                        .ThenInclude(product => product.Category);

            if (fromDate.HasValue)
            {
                DateTime start = fromDate.Value.Date;

                query = query.Where(job =>
                    job.ScheduledDate >= start);
            }

            if (toDate.HasValue)
            {
                DateTime endExclusive =
                    toDate.Value.Date.AddDays(1);

                query = query.Where(job =>
                    job.ScheduledDate < endExclusive);
            }

            if (status.HasValue)
            {
                query = query.Where(job =>
                    job.Status == status.Value);
            }

            if (priority.HasValue)
            {
                query = query.Where(job =>
                    job.Priority == priority.Value);
            }

            if (!string.IsNullOrWhiteSpace(technicianId))
            {
                query = query.Where(job =>
                    job.TechnicianId == technicianId);
            }

            if (customerId.HasValue)
            {
                query = query.Where(job =>
                    job.CustomerId == customerId.Value);
            }

            if (categoryId.HasValue)
            {
                query = query.Where(job =>
                    job.Items.Any(item => item.Product.CategoryId == categoryId.Value));
            }

            return await query
                .OrderByDescending(job => job.ScheduledDate)
                .ToListAsync();
        }

        public async Task<(List<ServiceJob> Items, int TotalCount)>
            GetPagedWithDetailsAsync(
                string? keyword,
                JobStatus? status,
                JobPriority? priority,
                string? technicianId,
                string? sortBy,
                bool descending,
                int pageNumber,
                int pageSize)
        {
            IQueryable<ServiceJob> query = Context.ServiceJobs
                .AsNoTracking()
                .Include(job => job.Customer)
                .Include(job => job.Items)
                    .ThenInclude(item => item.Product);

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                string searchText =
                    keyword.Trim().ToLower();

                query = query.Where(job =>
                    job.Title.ToLower().Contains(searchText) ||
                    job.ProblemDescription.ToLower().Contains(searchText) ||
                    (job.Customer != null &&
                     job.Customer.Name != null &&
                     job.Customer.Name.ToLower().Contains(searchText)) ||
                    job.Items.Any(item =>
                        item.Product != null &&
                        item.Product.Name != null &&
                        item.Product.Name.ToLower().Contains(searchText)));
            }

            if (status.HasValue)
            {
                query = query.Where(job =>
                    job.Status == status.Value);
            }

            if (priority.HasValue)
            {
                query = query.Where(job =>
                    job.Priority == priority.Value);
            }

            if (!string.IsNullOrWhiteSpace(technicianId))
            {
                query = query.Where(job =>
                    job.TechnicianId == technicianId);
            }

            int totalCount =
                await query.CountAsync();

            query =
                sortBy?.ToLower() switch
                {
                    "customer" => descending
                        ? query.OrderByDescending(job => job.Customer.Name)
                               .ThenByDescending(job => job.Id)
                        : query.OrderBy(job => job.Customer.Name)
                               .ThenBy(job => job.Id),

                    "scheduled" => descending
                        ? query.OrderByDescending(job => job.ScheduledDate)
                               .ThenByDescending(job => job.Id)
                        : query.OrderBy(job => job.ScheduledDate)
                               .ThenBy(job => job.Id),

                    "status" => descending
                        ? query.OrderByDescending(job => job.Status)
                               .ThenByDescending(job => job.Id)
                        : query.OrderBy(job => job.Status)
                               .ThenBy(job => job.Id),

                    "priority" => descending
                        ? query.OrderByDescending(job => job.Priority)
                               .ThenByDescending(job => job.Id)
                        : query.OrderBy(job => job.Priority)
                               .ThenBy(job => job.Id),

                    "netprice" => descending
                        ? query.OrderByDescending(job => job.NetPrice)
                               .ThenByDescending(job => job.Id)
                        : query.OrderBy(job => job.NetPrice)
                               .ThenBy(job => job.Id),

                    _ => descending
                        ? query.OrderByDescending(job => job.Title)
                               .ThenByDescending(job => job.Id)
                        : query.OrderBy(job => job.Title)
                               .ThenBy(job => job.Id)
                };

            List<ServiceJob> items =
                await query
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

            return (items, totalCount);
        }

        public async Task<(
            int OverdueJobs,
            int ExpiredWarranties,
            int ExpiringSoonWarranties)>
            GetBackgroundStatisticsAsync(
                DateTime now,
                DateTime today,
                DateTime warrantyLimit)
        {
            IQueryable<ServiceJob> query =
                Context.ServiceJobs
                    .AsNoTracking();

            int overdueJobs =
                await query.CountAsync(job =>
                    job.ScheduledDate < now &&
                    job.Status != JobStatus.Completed &&
                    job.Status != JobStatus.Cancelled);

            int expiredWarranties =
                await query.CountAsync(job =>
                    job.WarrantyExpirationDate.HasValue &&
                    job.WarrantyExpirationDate.Value < today);

            DateTime warrantyLimitExclusive =
                warrantyLimit.AddDays(1);

            int expiringSoonWarranties =
                await query.CountAsync(job =>
                    job.WarrantyExpirationDate.HasValue &&
                    job.WarrantyExpirationDate.Value >= today &&
                    job.WarrantyExpirationDate.Value < warrantyLimitExclusive);

            return (
                overdueJobs,
                expiredWarranties,
                expiringSoonWarranties);
        }
    }
}