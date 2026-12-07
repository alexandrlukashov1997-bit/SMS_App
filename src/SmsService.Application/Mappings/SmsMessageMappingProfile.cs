using System.Text.Json;
using AutoMapper;
using SmsService.Application.Interfaces.Services;
using SmsService.Application.Models.SmsMessage;
using SmsService.Domain.Entities;

namespace SmsService.Application.Mappings
{
    public sealed class SmsMessageMappingProfile : Profile
    {
        public SmsMessageMappingProfile()
        {
            CreateMap<SmsMessage, SmsMessageDTO>()
                .ForMember(dto => dto.ProviderResponse, options => options.MapFrom(message =>
                    message.ProviderResponseJson == null
                        ? null
                        : (JsonElement?)JsonSerializer.Deserialize<JsonElement>(
                            message.ProviderResponseJson, (JsonSerializerOptions?)null)));

            CreateMap<SmsGatewayResponse, SmsMessage>()
                .ForMember(message => message.Id, options => options.Ignore())
                .ForMember(message => message.CustomerId, options => options.Ignore())
                .ForMember(message => message.SmsTemplateId, options => options.Ignore())
                .ForMember(message => message.RecipientPhoneNumber, options => options.Ignore())
                .ForMember(message => message.Body, options => options.Ignore())
                .ForMember(message => message.CreatedAt, options => options.Ignore())
                .ForMember(message => message.ProviderMessageId, options => options.MapFrom(response => response.MessageId))
                .ForMember(message => message.ProviderStatus, options => options.MapFrom(response => response.Status))
                .ForMember(message => message.ProviderStatusReason, options => options.MapFrom(response => response.StatusReason))
                .ForMember(message => message.ProviderStatusErrorCode, options => options.MapFrom(response => response.StatusErrorCode))
                .ForMember(message => message.ProviderStatusAt, options => options.MapFrom(response => response.StatusAt))
                .ForMember(message => message.ProviderHttpStatusCode, options => options.MapFrom(response => response.HttpStatusCode))
                .ForMember(message => message.ProviderResponseJson, options => options.MapFrom(response => response.ResponseJson));
        }
    }
}
