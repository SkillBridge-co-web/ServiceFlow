using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ServiceFlow.Domain.Enums;

namespace ServiceFlow.Business.DTOs
{
    public class ServiceJobReportDto
    {
        public DateTime? FromDate { get; set; }

        public DateTime? ToDate { get; set; }

        public JobStatus? Status { get; set; }

        public JobPriority? Priority { get; set; }

        public string? TechnicianId { get; set; }

        public int? CustomerId { get; set; }

        public int? CategoryId { get; set; }

        public int TotalJobs { get; set; }
        public int CancelledJobs { get; set; }

        public decimal TotalJobValue { get; set; }
        public int CompletedJobs { get; set; }

        public int OpenJobs { get; set; }

        public int OverdueJobs { get; set; }

        public List<ServiceJobDto> Jobs { get; set; } = new();
    }
}