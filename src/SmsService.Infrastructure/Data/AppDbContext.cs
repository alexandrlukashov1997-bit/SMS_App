using Microsoft.EntityFrameworkCore;
using SmsService.Domain.Entities;

namespace SmsService.Infrastructure.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<Customer> Customers => Set<Customer>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Customer>()
                .Property(customer => customer.Amount)
                .HasPrecision(18, 2);
        }
    }
}
