using ServiceFlow.Business.DTOs;
using ServiceFlow.Business.Interfaces.Repositories;
using ServiceFlow.Business.Mappings;
using ServiceFlow.Business.Services.Interfaces;
using ServiceFlow.Domain.Entities;
using ServiceFlow.Domain.Enums;

namespace ServiceFlow.Business.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly IUnitOfWork _unitOfWork;

        public DashboardService(
            IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // ============================================================
        // ADMIN / SALES DASHBOARD
        // ============================================================

        public async Task<DashboardDto> GetDashboardAsync()
        {
            List<Customer> customers =
                await _unitOfWork.Customers
                    .GetAllAsync();

            List<Product> products =
                await _unitOfWork.Products
                    .GetAllWithDetailsAsync();

            List<ServiceJob> jobs =
                await _unitOfWork.ServiceJobs
                    .GetAllWithDetailsAsync();

            DateTime now =
                DateTime.Now;

            DateTime today =
                DateTime.Today;

            DateTime tomorrow =
                today.AddDays(1);

            DateTime warrantyLimit =
                today.AddDays(30);

            // ========================================================
            // JOB COUNTS
            // ========================================================

            int pendingCount =
                jobs.Count(job =>
                    job.Status ==
                    JobStatus.Pending);

            int inProgressCount =
                jobs.Count(job =>
                    job.Status ==
                    JobStatus.InProgress);

            int completedCount =
                jobs.Count(job =>
                    job.Status ==
                    JobStatus.Completed);

            int cancelledCount =
                jobs.Count(job =>
                    job.Status ==
                    JobStatus.Cancelled);

            int openCount =
                jobs.Count(job =>
                    job.Status !=
                    JobStatus.Completed &&
                    job.Status !=
                    JobStatus.Cancelled);

            int overdueCount =
                jobs.Count(job =>
                    job.ScheduledDate < now &&
                    job.Status !=
                    JobStatus.Completed &&
                    job.Status !=
                    JobStatus.Cancelled);

            int todayCount =
                jobs.Count(job =>
                    job.ScheduledDate >= today &&
                    job.ScheduledDate < tomorrow &&
                    job.Status !=
                    JobStatus.Cancelled);

            int upcomingCount =
                jobs.Count(job =>
                    job.ScheduledDate >= tomorrow &&
                    job.Status !=
                    JobStatus.Completed &&
                    job.Status !=
                    JobStatus.Cancelled);

            // ========================================================
            // INVENTORY
            // ========================================================

            int outOfStockCount =
                products.Count(product =>
                    product.StockQuantity == 0);

            int lowStockCount =
                products.Count(product =>
                    product.StockQuantity > 0 &&
                    product.StockQuantity <= 5);

            // ========================================================
            // SERVICE JOB WARRANTIES
            // ========================================================

            int expiredWarrantyCount =
                jobs.Count(job =>
                    job.WarrantyExpirationDate.HasValue &&
                    job.WarrantyExpirationDate.Value.Date < today);

            int expiringSoonWarrantyCount =
                jobs.Count(job =>
                    job.WarrantyExpirationDate.HasValue &&
                    job.WarrantyExpirationDate.Value.Date >= today &&
                    job.WarrantyExpirationDate.Value.Date <= warrantyLimit);

            // ========================================================
            // JOB VALUE
            // ========================================================

            decimal totalJobValue =
                jobs
                    .Where(job =>
                        job.Status !=
                        JobStatus.Cancelled)
                    .Sum(job =>
                        job.NetPrice);

            // ========================================================
            // CREATE DTO
            // ========================================================

            DashboardDto dto = new()
            {
                CustomerCount =
                    customers.Count,

                ProductCount =
                    products.Count,

                ServiceJobCount =
                    jobs.Count,

                OpenJobCount =
                    openCount,

                PendingJobCount =
                    pendingCount,

                InProgressJobCount =
                    inProgressCount,

                CompletedJobCount =
                    completedCount,

                CancelledJobCount =
                    cancelledCount,

                OverdueJobCount =
                    overdueCount,

                TodayJobCount =
                    todayCount,

                UpcomingJobCount =
                    upcomingCount,

                LowStockProductCount =
                    lowStockCount,

                OutOfStockProductCount =
                    outOfStockCount,

                ExpiredWarrantyCount =
    expiredWarrantyCount,

                ExpiringSoonWarrantyCount =
    expiringSoonWarrantyCount,
                TotalJobValue =
                    totalJobValue,

                JobsByStatus =
                    jobs
                        .GroupBy(job =>
                            job.Status.ToString())
                        .ToDictionary(
                            group => group.Key,
                            group => group.Count()),

                JobsByPriority =
                    jobs
                        .GroupBy(job =>
                            job.Priority.ToString())
                        .ToDictionary(
                            group => group.Key,
                            group => group.Count()),

                RecentJobs =
                    jobs
                        .OrderByDescending(job =>
                            job.CreatedAt)
                        .Take(5)
                        .Select(job =>
                            job.ToDto())
                        .ToList()
            };

            return dto;
        }

        // ============================================================
        // TECHNICIAN DASHBOARD
        // ============================================================

        public async Task<DashboardDto>
            GetTechnicianDashboardAsync(
                string technicianId)
        {
            List<ServiceJob> jobs =
                await _unitOfWork.ServiceJobs
                    .GetByTechnicianAsync(
                        technicianId);

            DateTime now =
                DateTime.Now;

            DateTime today =
                DateTime.Today;

            DateTime tomorrow =
                today.AddDays(1);

            int pendingCount =
                jobs.Count(job =>
                    job.Status ==
                    JobStatus.Pending);

            int inProgressCount =
                jobs.Count(job =>
                    job.Status ==
                    JobStatus.InProgress);

            int completedCount =
                jobs.Count(job =>
                    job.Status ==
                    JobStatus.Completed);

            int cancelledCount =
                jobs.Count(job =>
                    job.Status ==
                    JobStatus.Cancelled);

            int overdueCount =
                jobs.Count(job =>
                    job.ScheduledDate < now &&
                    job.Status !=
                    JobStatus.Completed &&
                    job.Status !=
                    JobStatus.Cancelled);

            int todayCount =
                jobs.Count(job =>
                    job.ScheduledDate >= today &&
                    job.ScheduledDate < tomorrow &&
                    job.Status !=
                    JobStatus.Cancelled);

            int upcomingCount =
                jobs.Count(job =>
                    job.ScheduledDate >= tomorrow &&
                    job.Status !=
                    JobStatus.Completed &&
                    job.Status !=
                    JobStatus.Cancelled);

            DashboardDto dto = new()
            {
                ServiceJobCount =
                    jobs.Count,

                OpenJobCount =
                    jobs.Count(job =>
                        job.Status !=
                        JobStatus.Completed &&
                        job.Status !=
                        JobStatus.Cancelled),

                PendingJobCount =
                    pendingCount,

                InProgressJobCount =
                    inProgressCount,

                CompletedJobCount =
                    completedCount,

                CancelledJobCount =
                    cancelledCount,

                OverdueJobCount =
                    overdueCount,

                TodayJobCount =
                    todayCount,

                UpcomingJobCount =
                    upcomingCount,

                JobsByStatus =
                    jobs
                        .GroupBy(job =>
                            job.Status.ToString())
                        .ToDictionary(
                            group => group.Key,
                            group => group.Count()),

                JobsByPriority =
                    jobs
                        .GroupBy(job =>
                            job.Priority.ToString())
                        .ToDictionary(
                            group => group.Key,
                            group => group.Count()),

                RecentJobs =
                    jobs
                        .Where(job =>
                            job.Status !=
                            JobStatus.Cancelled)
                        .OrderBy(job =>
                            job.ScheduledDate)
                        .Take(5)
                        .Select(job =>
                            job.ToDto())
                        .ToList()
            };

            return dto;
        }
    }
}