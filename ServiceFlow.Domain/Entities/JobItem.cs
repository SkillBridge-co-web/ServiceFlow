using ServiceFlow.Domain.Common;

namespace ServiceFlow.Domain.Entities
{
    public class JobItem : BaseEntity
    {
        public int ServiceJobId { get; set; }

        public ServiceJob ServiceJob { get; set; } = null!;

        public int ProductId { get; set; }

        public Product Product { get; set; } = null!;

        public int Quantity { get; set; }
    }
}