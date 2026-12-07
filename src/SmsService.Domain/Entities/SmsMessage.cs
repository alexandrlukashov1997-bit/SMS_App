namespace SmsService.Domain.Entities
{
    public class SmsMessage
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public required Guid CustomerId { get; init; }
        public Guid? SmsTemplateId { get; init; }
        public required string RecipientPhoneNumber { get; init; }
        public required string Body { get; init; }
        public DateTimeOffset CreatedAt { get; private set; } = DateTimeOffset.UtcNow;
        public string? ProviderMessageId { get; set; }
        public string? ProviderStatus { get; set; }
        public string? ProviderStatusReason { get; set; }
        public int? ProviderStatusErrorCode { get; set; }
        public DateTimeOffset? ProviderStatusAt { get; set; }
        public int? ProviderHttpStatusCode { get; set; }
        public string? ProviderResponseJson { get; set; }
    }
}
