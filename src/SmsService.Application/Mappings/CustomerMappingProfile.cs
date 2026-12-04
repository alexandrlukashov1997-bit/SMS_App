using AutoMapper;
using SmsService.Application.Models.Customer;
using SmsService.Domain.Entities;

namespace SmsService.Application.Mappings
{
    public sealed class CustomerMappingProfile : Profile
    {
        public CustomerMappingProfile()
        {
            CreateMap<CustomerCreate, Customer>()
                .ForMember(customer => customer.Id, options => options.Ignore());

            CreateMap<Customer, CustomerDTO>();

            CreateMap<CustomerUpdate, Customer>()
                .ForMember(customer => customer.Id, options => options.Ignore())
                .ForMember(customer => customer.CreditNumber, options => options.Ignore());
        }
    }
}
