using Microsoft.AspNetCore.Diagnostics;
using SmsService.Application.Exceptions;

namespace SmsService.Api.Errors
{
    public sealed class ApiExceptionHandler : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            int? statusCode = exception switch
            {
                ResourceNotFoundException => StatusCodes.Status404NotFound,
                ResourceConflictException => StatusCodes.Status409Conflict,
                _ => null
            };

            if (statusCode is null)
            {
                return false;
            }

            await Results.Problem(statusCode: statusCode, detail: exception.Message).ExecuteAsync(httpContext);
            return true;
        }
    }
}
