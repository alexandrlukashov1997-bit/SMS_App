namespace SmsService.Application.Models.SmsMessage
{
    public sealed record SmsMessageSendResult(bool Accepted, SmsMessageDTO Message);
}
