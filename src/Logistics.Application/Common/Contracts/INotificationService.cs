namespace Logistics.Application.Common.Contracts;

public interface INotificationService
{
    Task SendEmailAsync(
        string recipient,
        string subject,
        string body,
        CancellationToken cancellationToken = default);

    Task SendInAppAsync(
        Guid userId,
        string title,
        string message,
        CancellationToken cancellationToken = default);
}
