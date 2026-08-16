using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

using ServiceFlow.Data.Identity;
using ServiceFlow.Domain.Entities;

namespace ServiceFlow.Data.Data
{
    public class ApplicationDbContext
        : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Customer> Customers { get; set; } = null!;
        public DbSet<Category> Categories { get; set; } = null!;
        public DbSet<Product> Products { get; set; } = null!;
        public DbSet<ServiceJob> ServiceJobs { get; set; } = null!;
        public DbSet<JobItem> JobItems { get; set; } = null!;
        public DbSet<JobStatusHistory> JobStatusHistories { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            
         

            // Customer has many service jobs.
            builder.Entity<ServiceJob>()
                .HasOne(job => job.Customer)
                .WithMany(customer => customer.ServiceJobs)
                .HasForeignKey(job => job.CustomerId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<JobItem>()
     .HasOne(item => item.ServiceJob)
     .WithMany(job => job.Items)
     .HasForeignKey(item => item.ServiceJobId)
     .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<JobItem>()
                .HasOne(item => item.Product)
                .WithMany(product => product.JobItems)
                .HasForeignKey(item => item.ProductId)
                .OnDelete(DeleteBehavior.NoAction);

            // Technician can have many assigned jobs.
            builder.Entity<ServiceJob>()
                .HasOne<ApplicationUser>()
                .WithMany(user => user.AssignedJobs)
                .HasForeignKey(job => job.TechnicianId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.Entity<Category>()
                .HasIndex(category => category.Name)
                .IsUnique();

            builder.Entity<Product>()
                .HasIndex(product => product.SerialNumber)
                .IsUnique()
                .HasFilter("[SerialNumber] IS NOT NULL");

            builder.Entity<Customer>()
                .HasIndex(customer => customer.PhoneNumber);
        }
    }
}