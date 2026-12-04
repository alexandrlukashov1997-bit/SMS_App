using AutoMapper;
using SmsService.Application.Exceptions;
using SmsService.Application.Interfaces.Repositories;
using SmsService.Application.Interfaces.Services;
using SmsService.Application.Models;
using SmsService.Application.Models.SmsTemplate;
using SmsService.Domain.Entities;

namespace SmsService.Application.Services
{
    public class SmsTemplateService(ISmsTemplateRepository repository, IMapper mapper) : ISmsTemplateService
    {
        public async Task<SmsTemplateDTO> CreateAsync(SmsTemplateCreate request, CancellationToken cancellationToken)
        {
            var smsTemplate = mapper.Map<SmsTemplate>(request);

            var created = await repository.CreateAsync(smsTemplate, cancellationToken);
            if (!created)
            {
                throw new InvalidOperationException("SMS template was not created.");
            }

            return mapper.Map<SmsTemplateDTO>(smsTemplate);
        }

        public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
        {
            if (!await repository.DeleteAsync(id, cancellationToken))
            {
                throw new ResourceNotFoundException("SMS template was not found.");
            }
        }

        public async Task<SmsTemplateDTO> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            var smsTemplate = await repository.FindByIdAsync(id, cancellationToken);
            if (smsTemplate is null)
            {
                throw new ResourceNotFoundException("SMS template was not found.");
            }

            return mapper.Map<SmsTemplateDTO>(smsTemplate);
        }

        public async Task<PagedResult<SmsTemplateDTO>> ListAsync(int page, int pageSize, CancellationToken cancellationToken)
        {
            var smsTemplates = await repository.ListAsync((page - 1) * pageSize, pageSize + 1, cancellationToken);

            return new PagedResult<SmsTemplateDTO>
            {
                Items = mapper.Map<SmsTemplateDTO[]>(smsTemplates.Take(pageSize)),
                Page = page,
                PageSize = pageSize,
                HasNextPage = smsTemplates.Count > pageSize
            };
        }

        public async Task<SmsTemplateDTO> UpdateAsync(Guid id, SmsTemplateUpdate request, CancellationToken cancellationToken)
        {
            var smsTemplate = await repository.FindByIdAsync(id, cancellationToken);
            if (smsTemplate is null)
            {
                throw new ResourceNotFoundException("SMS template was not found.");
            }

            mapper.Map(request, smsTemplate);

            var updated = await repository.UpdateAsync(smsTemplate, cancellationToken);
            if (!updated)
            {
                throw new ResourceNotFoundException("SMS template was not found.");
            }

            return mapper.Map<SmsTemplateDTO>(smsTemplate);
        }
    }
}
