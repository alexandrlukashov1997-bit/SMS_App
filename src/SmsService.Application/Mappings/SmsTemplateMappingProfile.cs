using AutoMapper;
using SmsService.Application.Models.SmsTemplate;
using SmsService.Domain.Entities;

namespace SmsService.Application.Mappings
{
    public sealed class SmsTemplateMappingProfile : Profile
    {
        public SmsTemplateMappingProfile()
        {
            CreateMap<SmsTemplateCreate, SmsTemplate>()
                .ForMember(smsTemplate => smsTemplate.Id, options => options.Ignore());

            CreateMap<SmsTemplate, SmsTemplateDTO>();

            CreateMap<SmsTemplateUpdate, SmsTemplate>()
                .ForMember(smsTemplate => smsTemplate.Id, options => options.Ignore());
        }
    }
}
