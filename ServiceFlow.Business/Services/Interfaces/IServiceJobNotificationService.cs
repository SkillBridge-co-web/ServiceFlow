using ServiceFlow.Business.DTOs;

namespace ServiceFlow.Business.Services.Interfaces
{
    public interface IServiceJobNotificationService
    {
        Task NotifyJobAssignedAsync(
            ServiceJobDto job);

        Task NotifyTechnicianChangedAsync(
            ServiceJobDto oldJob,
            ServiceJobDto newJob);

        Task NotifyScheduleChangedAsync(
            ServiceJobDto job,
            DateTime oldScheduledDate);

        Task NotifyJobCancelledAsync(
            ServiceJobDto job);
    }
}