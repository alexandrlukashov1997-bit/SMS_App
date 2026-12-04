using System;
using System.Collections.Generic;
using System.Text;

namespace SmsService.Domain.Entities
{
    public class Customer
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public required string CreditNumber { get; set; }
        public required string PhoneNumber { get; set; }
        public required string Name { get; set; }
        public decimal Amount { get; set; }
        public DateOnly DueDate { get; set; }

    }
}
