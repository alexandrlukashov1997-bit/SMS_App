namespace SmsService.Application.Models.SmsMessage
{
    public class SmsMessageRequest
    {
        public required Guid CustomerId { get; init; }
        public required Guid SmsTemplateId { get; init; }
    }
}
