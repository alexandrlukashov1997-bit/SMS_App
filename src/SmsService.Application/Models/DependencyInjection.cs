using Microsoft.Extensions.DependencyInjection;
using SmsService.Application.Interfaces.Services;
using SmsService.Application.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmsService.Application.Models
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<ICustomerService, CustomerService>();
            return services;
        }
    }
}
