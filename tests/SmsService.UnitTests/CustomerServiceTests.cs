using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using SmsService.Application.Exceptions;
using SmsService.Application.Interfaces.Repositories;
using SmsService.Application.Mappings;
using SmsService.Application.Models.Customer;
using SmsService.Application.Services;
using SmsService.Domain.Entities;

namespace SmsService.UnitTests
{
    public class CustomerServiceTests
    {
        [Fact]
        public async Task CreateAsync_SavesCustomerAndReturnsAssignedId()
        {
            var repository = new CustomerRepositoryStub(null);
            var service = CreateService(repository);
            var request = new CustomerCreate
            {
                CreditNumber = "C-42",
                PhoneNumber = "+491234567890",
                Name = "Anna",
                Amount = 123.45m,
                DueDate = new DateOnly(2027, 1, 5)
            };

            var result = await service.CreateAsync(request, default);

            var saved = Assert.IsType<Customer>(repository.StoredCustomer);
            Assert.NotEqual(Guid.Empty, result.Id);
            Assert.Equal(saved.Id, result.Id);
            Assert.Equal(request.CreditNumber, saved.CreditNumber);
            Assert.Equal(request.PhoneNumber, saved.PhoneNumber);
            Assert.Equal(request.Name, saved.Name);
            Assert.Equal(request.Amount, saved.Amount);
            Assert.Equal(request.DueDate, saved.DueDate);
        }

        [Fact]
        public async Task GetByIdAsync_ReturnsTheRequestedCustomer()
        {
            var customer = new Customer { CreditNumber = "C-42", PhoneNumber = "+491234567890", Name = "Anna" };
            var service = CreateService(new CustomerRepositoryStub(customer));

            var result = await service.GetByIdAsync(customer.Id, default);

            Assert.Equal(customer.Id, result.Id);
            Assert.Equal(customer.CreditNumber, result.CreditNumber);
            Assert.Equal(customer.Name, result.Name);
        }

        [Fact]
        public async Task UpdateAsync_UpdatesCustomerDetailsAndPreservesCreditNumber()
        {
            var customer = new Customer
            {
                CreditNumber = "C-42",
                PhoneNumber = "+491234567890",
                Name = "Anna"
            };
            var repository = new CustomerRepositoryStub(customer);
            var service = CreateService(repository);
            var request = new CustomerUpdate
            {
                PhoneNumber = "+491234567891",
                Name = "Anna Schmidt",
                Amount = 123.45m,
                DueDate = new DateOnly(2027, 1, 5)
            };

            var result = await service.UpdateAsync(customer.Id, request, default);

            Assert.Same(customer, repository.UpdatedCustomer);
            Assert.Equal(customer.Id, result.Id);
            Assert.Equal("C-42", result.CreditNumber);
            Assert.Equal(request.Name, result.Name);
            Assert.Equal(request.PhoneNumber, result.PhoneNumber);
            Assert.Equal(request.Amount, result.Amount);
            Assert.Equal(request.DueDate, result.DueDate);
        }

        [Fact]
        public async Task GetByCreditNumberAsync_ThrowsWhenCustomerIsMissing()
        {
            var service = CreateService(new CustomerRepositoryStub(null));

            await Assert.ThrowsAsync<ResourceNotFoundException>(() =>
                service.GetByCreditNumberAsync("missing", default));
        }

        [Fact]
        public async Task DeleteAsync_RemovesTheRequestedCustomer()
        {
            var customer = new Customer { CreditNumber = "C-42", PhoneNumber = "+491234567890", Name = "Anna" };
            var repository = new CustomerRepositoryStub(customer);
            var service = CreateService(repository);

            await service.DeleteAsync(customer.Id, default);

            Assert.Null(repository.StoredCustomer);
        }

        private static CustomerService CreateService(ICustomerRepository repository)
        {
            var configuration = new MapperConfiguration(
                config => config.AddProfile<CustomerMappingProfile>(), NullLoggerFactory.Instance);
            return new CustomerService(repository, configuration.CreateMapper());
        }

        private sealed class CustomerRepositoryStub(Customer? customer) : ICustomerRepository
        {
            public Customer? StoredCustomer { get; private set; } = customer;
            public Customer? UpdatedCustomer { get; private set; }

            public Task<Customer?> FindByIdAsync(Guid id, CancellationToken cancellationToken) =>
                Task.FromResult(StoredCustomer?.Id == id ? StoredCustomer : null);

            public Task<Customer?> FindByCreditNumberAsync(string creditNumber, CancellationToken cancellationToken) =>
                Task.FromResult(StoredCustomer?.CreditNumber == creditNumber ? StoredCustomer : null);

            public Task<bool> UpdateAsync(Customer updatedCustomer, CancellationToken cancellationToken)
            {
                UpdatedCustomer = updatedCustomer;
                return Task.FromResult(true);
            }

            public Task<IReadOnlyList<Customer>> ListAsync(int offset, int limit, CancellationToken cancellationToken) =>
                throw new NotSupportedException();

            public Task<bool> CreateAsync(Customer newCustomer, CancellationToken cancellationToken)
            {
                StoredCustomer = newCustomer;
                return Task.FromResult(true);
            }

            public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
            {
                if (StoredCustomer?.Id != id)
                {
                    return Task.FromResult(false);
                }

                StoredCustomer = null;
                return Task.FromResult(true);
            }
        }
    }
}
