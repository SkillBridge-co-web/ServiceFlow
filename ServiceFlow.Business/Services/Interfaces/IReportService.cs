using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ServiceFlow.Business.DTOs;
using ServiceFlow.Domain.Enums;

namespace ServiceFlow.Business.Services.Interfaces
{
    public interface IReportService
    {
        Task<ServiceJobReportDto> GetServiceJobReportAsync(
            DateTime? fromDate,
            DateTime? toDate,
            JobStatus? status,
            JobPriority? priority,
            string? technicianId,
            int? customerId,
            int? categoryId);
    }
}