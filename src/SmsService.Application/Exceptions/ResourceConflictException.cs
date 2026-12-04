namespace SmsService.Application.Exceptions
{
    public sealed class ResourceConflictException(string message, Exception innerException)
        : Exception(message, innerException)
    {
    }
}
