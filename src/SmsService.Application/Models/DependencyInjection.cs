using Microsoft.Extensions.DependencyInjection;
using SmsService.Application.Interfaces.Services;
using SmsService.Application.Services;

namespace SmsService.Application.Models
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<ICustomerService, CustomerService>();
            services.AddScoped<ISmsTemplateService, SmsTemplateService>();
            services.AddScoped<ISmsMessageService, SmsMessageService>();
            return services;
        }
    }
}
