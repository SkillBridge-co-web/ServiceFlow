

using ServiceFlow.Business.DTOs;
using ServiceFlow.Domain.Entities;
using System.Linq;

namespace ServiceFlow.Business.Mappings
{
    public static class ServiceJobMappingExtensions
    {
        public static ServiceJobDto ToDto(this ServiceJob job)
        {
            return new ServiceJobDto
            {
                Id = job.Id,
                Title = job.Title,
                ProblemDescription = job.ProblemDescription,
                TechnicianNotes = job.TechnicianNotes,

                ScheduledDate = job.ScheduledDate,
               
                WarrantyExpirationDate =
    job.WarrantyExpirationDate,
                CompletedAt = job.CompletedAt,
                Status = job.Status,
                Priority = job.Priority,

                CustomerId = job.CustomerId,
                CustomerName = job.Customer?.Name ?? string.Empty,

                TechnicianId = job.TechnicianId,

                NetPrice = job.NetPrice,
                StockDeducted = job.StockDeducted,

                Items = job.Items.Select(item => new JobItemDto
                {
                    Id = item.Id,
                    ProductId = item.ProductId,
                    ProductName = item.Product?.Name ?? string.Empty,
                    Quantity = item.Quantity
                }).ToList()
            };
        }
    }
}
