using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using SmsService.Application.Exceptions;
using SmsService.Application.Interfaces.Repositories;
using SmsService.Application.Mappings;
using SmsService.Application.Models.SmsTemplate;
using SmsService.Application.Services;
using SmsService.Domain.Entities;

namespace SmsService.UnitTests
{
    public class SmsTemplateServiceTests
    {
        [Fact]
        public async Task CreateAsync_SavesTemplateAndReturnsAssignedId()
        {
            var repository = new SmsTemplateRepositoryStub(null);
            var service = CreateService(repository);
            var request = new SmsTemplateCreate { Name = "Reminder", Body = "Hello {Name}" };

            var result = await service.CreateAsync(request, default);

            var saved = Assert.IsType<SmsTemplate>(repository.StoredTemplate);
            Assert.NotEqual(Guid.Empty, result.Id);
            Assert.Equal(saved.Id, result.Id);
            Assert.Equal(request.Name, saved.Name);
            Assert.Equal(request.Body, saved.Body);
        }

        [Fact]
        public async Task GetByIdAsync_ReturnsTheRequestedTemplate()
        {
            var template = new SmsTemplate { Name = "Reminder", Body = "Hello {Name}" };
            var service = CreateService(new SmsTemplateRepositoryStub(template));

            var result = await service.GetByIdAsync(template.Id, default);

            Assert.Equal(template.Id, result.Id);
            Assert.Equal(template.Name, result.Name);
            Assert.Equal(template.Body, result.Body);
        }

        [Fact]
        public async Task UpdateAsync_SavesNameAndBodyAndReturnsUpdatedTemplate()
        {
            var template = new SmsTemplate { Name = "Reminder", Body = "Hello {Name}" };
            var repository = new SmsTemplateRepositoryStub(template);
            var service = CreateService(repository);
            var request = new SmsTemplateUpdate
            {
                Name = "Payment reminder",
                Body = "Please pay {Amount} by {DueDate}"
            };

            var result = await service.UpdateAsync(template.Id, request, default);

            Assert.Same(template, repository.UpdatedTemplate);
            Assert.Equal(template.Id, result.Id);
            Assert.Equal(request.Name, result.Name);
            Assert.Equal(request.Body, result.Body);
        }

        [Fact]
        public async Task UpdateAsync_ThrowsWithoutSavingWhenTemplateIsMissing()
        {
            var repository = new SmsTemplateRepositoryStub(null);
            var service = CreateService(repository);
            var request = new SmsTemplateUpdate { Name = "Reminder", Body = "Hello {Name}" };

            await Assert.ThrowsAsync<ResourceNotFoundException>(() =>
                service.UpdateAsync(Guid.NewGuid(), request, default));

            Assert.Null(repository.UpdatedTemplate);
        }

        [Fact]
        public async Task DeleteAsync_RemovesTheRequestedTemplate()
        {
            var template = new SmsTemplate { Name = "Reminder", Body = "Hello {Name}" };
            var repository = new SmsTemplateRepositoryStub(template);
            var service = CreateService(repository);

            await service.DeleteAsync(template.Id, default);

            Assert.Null(repository.StoredTemplate);
        }

        private static SmsTemplateService CreateService(ISmsTemplateRepository repository)
        {
            var configuration = new MapperConfiguration(
                config => config.AddProfile<SmsTemplateMappingProfile>(), NullLoggerFactory.Instance);
            return new SmsTemplateService(repository, configuration.CreateMapper());
        }

        private sealed class SmsTemplateRepositoryStub(SmsTemplate? template) : ISmsTemplateRepository
        {
            public SmsTemplate? StoredTemplate { get; private set; } = template;
            public SmsTemplate? UpdatedTemplate { get; private set; }

            public Task<SmsTemplate?> FindByIdAsync(Guid id, CancellationToken cancellationToken) =>
                Task.FromResult(StoredTemplate?.Id == id ? StoredTemplate : null);

            public Task<bool> UpdateAsync(SmsTemplate updatedTemplate, CancellationToken cancellationToken)
            {
                UpdatedTemplate = updatedTemplate;
                return Task.FromResult(true);
            }

            public Task<IReadOnlyList<SmsTemplate>> ListAsync(int offset, int limit, CancellationToken cancellationToken) =>
                throw new NotSupportedException();

            public Task<bool> CreateAsync(SmsTemplate newTemplate, CancellationToken cancellationToken)
            {
                StoredTemplate = newTemplate;
                return Task.FromResult(true);
            }

            public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
            {
                if (StoredTemplate?.Id != id)
                {
                    return Task.FromResult(false);
                }

                StoredTemplate = null;
                return Task.FromResult(true);
            }
        }
    }
}
