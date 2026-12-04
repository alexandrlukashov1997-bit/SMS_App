using System;
using System.Collections.Generic;
using System.Text;

namespace SmsService.Application.Models.Customer
{
    public class CustomerCreate
    {
        public required string CreditNumber { get; init; }
        public required string PhoneNumber { get; init; }
        public required string Name { get; init; }
        public decimal Amount { get; init; }
        public DateOnly DueDate { get; init; }
    }
}
