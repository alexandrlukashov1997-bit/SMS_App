using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SmsService.Application.Interfaces.Repositories;
using SmsService.Infrastructure.Data;
using SmsService.Infrastructure.Repositories;

namespace SmsService.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("SmsService");
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException("Configure the 'ConnectionStrings:SmsService' connection string.");
            }

            services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));
            services.AddScoped<ICustomerRepository, CustomerRepository>();
            services.AddScoped<ISmsTemplateRepository, SmsTemplateRepository>();
            services.AddScoped<ISmsMessageRepository, SmsMessageRepository>();
            return services;
        }
    }
}
