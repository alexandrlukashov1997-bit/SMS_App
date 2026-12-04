using System;
using System.ComponentModel.DataAnnotations;

namespace SmsService.Application.Models.Customer
{
    public class CustomerCreate
    {
        [Required]
        [StringLength(64)]
        public required string CreditNumber { get; init; }

        [Required]
        [RegularExpression(@"^\+[1-9][0-9]{1,14}$", ErrorMessage = "Phone number must be in international format.")]
        public required string PhoneNumber { get; init; }

        [Required]
        [StringLength(200)]
        public required string Name { get; init; }

        [Range(typeof(decimal), "0", "9999999999999999.99", ParseLimitsInInvariantCulture = true,
            ConvertValueInInvariantCulture = true)]
        [TwoDecimalPlaces]
        public required decimal Amount { get; init; }

        [Range(typeof(DateOnly), "0001-01-02", "9999-12-31", ParseLimitsInInvariantCulture = true,
            ConvertValueInInvariantCulture = true, ErrorMessage = "A valid due date is required.")]
        public required DateOnly DueDate { get; init; }
    }
}
