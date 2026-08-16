using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ServiceFlow.Business.DTOs;
using ServiceFlow.Business.Interfaces.Repositories;
using ServiceFlow.Business.Mappings;
using ServiceFlow.Business.Services.Interfaces;
using ServiceFlow.Domain.Entities;
using ServiceFlow.Domain.Enums;

namespace ServiceFlow.Business.Services
{
    public class ReportService : IReportService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ReportService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ServiceJobReportDto>
            GetServiceJobReportAsync(
                DateTime? fromDate,
                DateTime? toDate,
                JobStatus? status,
                JobPriority? priority,
                string? technicianId,
                int? customerId,
                int? categoryId)
        {
            List<ServiceJob> jobs =
                await _unitOfWork.ServiceJobs.GetReportAsync(
                    fromDate,
                    toDate,
                    status,
                    priority,
                    technicianId,
                    customerId,
                    categoryId);

            DateTime now = DateTime.Now;

            List<ServiceJobDto> jobDtos = jobs
                .Select(job => job.ToDto())
                .ToList();

            return new ServiceJobReportDto
            {
                FromDate = fromDate,
                ToDate = toDate,
                Status = status,
                Priority = priority,
                TechnicianId = technicianId,
                CustomerId = customerId,
                CategoryId = categoryId,

                TotalJobs = jobs.Count,

                CompletedJobs = jobs.Count(job =>
                    job.Status == JobStatus.Completed),
                CancelledJobs = jobs.Count(job =>
    job.Status == JobStatus.Cancelled),

                TotalJobValue = jobs
    .Where(job => job.Status != JobStatus.Cancelled)
    .Sum(job => job.NetPrice),

                OpenJobs = jobs.Count(job =>
                    job.Status != JobStatus.Completed &&
                    job.Status != JobStatus.Cancelled),

                OverdueJobs = jobs.Count(job =>
                    job.ScheduledDate < now &&
                    job.Status != JobStatus.Completed &&
                    job.Status != JobStatus.Cancelled),

                Jobs = jobDtos
            };
        }
    }
}