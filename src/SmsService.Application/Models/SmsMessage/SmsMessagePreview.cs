namespace SmsService.Application.Models.SmsMessage
{
    public sealed record SmsMessagePreview(string RecipientPhoneNumber, string Body);
}
