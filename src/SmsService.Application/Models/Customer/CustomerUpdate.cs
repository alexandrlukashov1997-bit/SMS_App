using System;
using System.Collections.Generic;
using System.Text;

namespace SmsService.Application.Models.Customer
{
    public class CustomerUpdate
    {
        public required string PhoneNumber { get; init; }
        public required string Name { get; init; }
        public required decimal Amount { get; init; }
        public required DateOnly DueDate { get; init; }
    }
}
