using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using ServiceFlow.Domain.Common;
using ServiceFlow.Domain.Enums;

namespace ServiceFlow.Domain.Entities
{
    public class JobStatusHistory : BaseEntity
    {
        public int ServiceJobId { get; set; }

        public ServiceJob ServiceJob { get; set; } = null!;

        public JobStatus OldStatus { get; set; }

        public JobStatus NewStatus { get; set; }

        public DateTime ChangedAt { get; set; } = DateTime.UtcNow;

        [StringLength(450)]
        public string? ChangedByUserId { get; set; }

        [StringLength(500)]
        public string? Notes { get; set; }
    }
}