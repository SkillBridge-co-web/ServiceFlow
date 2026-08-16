using ServiceFlow.Business.DTOs;

namespace ServiceFlow.Business.Services.Interfaces
{
    public interface IDashboardService
    {
        Task<DashboardDto> GetDashboardAsync();

        Task<DashboardDto> GetTechnicianDashboardAsync(
            string technicianId);
    }
}