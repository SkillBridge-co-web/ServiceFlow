using ServiceFlow.Business.DTOs;
using ServiceFlow.Domain.Enums;

namespace ServiceFlow.Business.Services.Interfaces
{
    public interface IServiceJobService
    {
        Task<List<ServiceJobDto>> GetAllAsync();

        Task<ServiceJobDto?> GetByIdAsync(int id);

        Task<List<ServiceJobDto>> SearchAsync(
            string? keyword,
            JobStatus? status,
            JobPriority? priority,
            string? technicianId);

        Task<List<ServiceJobDto>> GetTechnicianJobsAsync(
            string technicianId);

        Task<PagedResult<ServiceJobDto>> GetPagedAsync(
            string? keyword,
            JobStatus? status,
            JobPriority? priority,
            string? technicianId,
            string? sortBy,
            bool descending,
            int pageNumber,
            int pageSize);

        Task CreateAsync(ServiceJobDto dto);

        Task<bool> UpdateAsync(ServiceJobDto dto);

        Task<bool> UpdateStatusAsync(
            int id,
            JobStatus newStatus,
            string changedByUserId,
            string? notes);

        Task<bool> DeleteAsync(int id);
    }
}