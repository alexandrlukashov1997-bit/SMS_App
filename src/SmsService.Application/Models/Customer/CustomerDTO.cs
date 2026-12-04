namespace SmsService.Application.Models.Customer
{
    public class CustomerDTO
    {
        public Guid Id { get; init; }
        public required string CreditNumber { get; set; }
        public required string PhoneNumber { get; set; }
        public required string Name { get; set; }
        public decimal Amount { get; set; }
        public DateOnly DueDate { get; set; }
    }
}
