using Microsoft.EntityFrameworkCore;
using SmsService.Domain.Entities;

namespace SmsService.Infrastructure.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<SmsTemplate> SmsTemplates => Set<SmsTemplate>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            var customers = modelBuilder.Entity<Customer>();

            customers.Property(customer => customer.CreditNumber)
                .HasMaxLength(64);

            customers.Property(customer => customer.Name)
                .HasMaxLength(200);

            customers.Property(customer => customer.PhoneNumber)
                .HasMaxLength(16)
                .IsUnicode(false);

            customers.Property(customer => customer.Amount)
                .HasPrecision(18, 2);

            customers.HasIndex(customer => customer.CreditNumber)
                .IsUnique();

            customers.ToTable(table =>
            {
                table.HasCheckConstraint("CK_Customers_Amount_NonNegative", "[Amount] >= 0");
                table.HasCheckConstraint("CK_Customers_DueDate_Valid", "[DueDate] > DATEFROMPARTS(1, 1, 1)");
            });

            modelBuilder.Entity<SmsTemplate>()
                .Property(template => template.Name)
                .HasMaxLength(200);
        }
    }
}
