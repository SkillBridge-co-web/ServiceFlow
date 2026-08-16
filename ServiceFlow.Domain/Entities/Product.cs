using System.ComponentModel.DataAnnotations.Schema;
using ServiceFlow.Domain.Common;

namespace ServiceFlow.Domain.Entities
{
    public class Product : BaseEntity
    {
        public string Name { get; set; } = string.Empty;

        public string? Model { get; set; }
        public string? SerialNumber { get; set; }

      

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        public int StockQuantity { get; set; }

        public string? ImagePath { get; set; }

        public int CategoryId { get; set; }

        public Category Category { get; set; } = null!;

        public ICollection<JobItem> JobItems { get; set; }
            = new List<JobItem>();
    }
}