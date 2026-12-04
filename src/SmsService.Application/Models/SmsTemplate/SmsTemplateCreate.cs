using System.ComponentModel.DataAnnotations;

namespace SmsService.Application.Models.SmsTemplate
{
    public class SmsTemplateCreate
    {
        [Required]
        [StringLength(200)]
        public required string Name { get; init; }

        [Required]
        public required string Body { get; init; }
    }
}
