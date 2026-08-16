using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ServiceFlow.Domain.Entities;
using ServiceFlow.Domain.Enums;

namespace ServiceFlow.Business.Interfaces.Repositories
{
    public interface IServiceJobRepository
        : IGenericRepository<ServiceJob>
    {
        Task<List<ServiceJob>> GetAllWithDetailsAsync();

        Task<ServiceJob?> GetByIdWithDetailsAsync(int id);

        Task<ServiceJob?> GetByIdTrackedWithDetailsAsync(int id);

        Task<List<ServiceJob>> SearchWithDetailsAsync(
            string? keyword,
            JobStatus? status,
            JobPriority? priority,
            string? technicianId);

        Task<List<ServiceJob>> GetByTechnicianAsync(
            string technicianId);

        Task<List<ServiceJob>> GetReportAsync(
            DateTime? fromDate,
            DateTime? toDate,
            JobStatus? status,
            JobPriority? priority,
            string? technicianId,
            int? customerId,
            int? categoryId);

        Task<(List<ServiceJob> Items, int TotalCount)>
            GetPagedWithDetailsAsync(
                string? keyword,
                JobStatus? status,
                JobPriority? priority,
                string? technicianId,
                string? sortBy,
                bool descending,
                int pageNumber,
                int pageSize);

        Task<(
            int OverdueJobs,
            int ExpiredWarranties,
            int ExpiringSoonWarranties)>
            GetBackgroundStatisticsAsync(
                DateTime now,
                DateTime today,
                DateTime warrantyLimit);
    }
}