namespace SmsService.Domain.Entities
{
    public class SmsTemplate
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public required string Name { get; set; }
        public required string Body { get; set; }
    }
}
