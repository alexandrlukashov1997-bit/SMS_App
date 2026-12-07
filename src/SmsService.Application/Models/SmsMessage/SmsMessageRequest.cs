using System.ComponentModel.DataAnnotations;

namespace SmsService.Application.Models.SmsMessage
{
    public class SmsMessageRequest
    {
        [Required]
        [StringLength(64)]
        public required string CreditNumber { get; init; }

        public required Guid SmsTemplateId { get; init; }
    }
}
