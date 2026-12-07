using System.Text.Json;

namespace SmsService.Application.Models.SmsMessage
{
    public class SmsMessageDTO
    {
        public Guid Id { get; init; }
        public Guid CustomerId { get; init; }
        public Guid? SmsTemplateId { get; init; }
        public required string RecipientPhoneNumber { get; init; }
        public required string Body { get; init; }
        public DateTimeOffset CreatedAt { get; init; }
        public string? ProviderMessageId { get; init; }
        public string? ProviderStatus { get; init; }
        public string? ProviderStatusReason { get; init; }
        public int? ProviderStatusErrorCode { get; init; }
        public DateTimeOffset? ProviderStatusAt { get; init; }
        public int? ProviderHttpStatusCode { get; init; }
        public JsonElement? ProviderResponse { get; init; }
    }
}
