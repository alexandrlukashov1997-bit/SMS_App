using System.ComponentModel.DataAnnotations;

namespace SmsService.Application.Models.Customer
{
    [AttributeUsage(AttributeTargets.Property)]
    internal sealed class TwoDecimalPlacesAttribute() : ValidationAttribute("{0} must have at most two decimal places.")
    {
        public override bool IsValid(object? value)
        {
            return value is decimal amount && decimal.Round(amount, 2) == amount;
        }
    }
}
