namespace SmsService.Application.Models.SmsTemplate
{
    public class SmsTemplateDTO
    {
        public Guid Id { get; init; }
        public required string Name { get; set; }
        public required string Body { get; set; }
    }
}
