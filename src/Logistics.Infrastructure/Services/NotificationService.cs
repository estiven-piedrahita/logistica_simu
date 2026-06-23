using Logistics.Application.Common.Contracts;
using Microsoft.Extensions.Logging;

namespace Logistics.Infrastructure.Services;

public sealed class NotificationService : INotificationService
{
    private readonly ILogger<NotificationService> _logger;

    public NotificationService(ILogger<NotificationService> logger)
    {
        _logger = logger;
    }

    public Task SendEmailAsync(
        string recipient,
        string subject,
        string body,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Simulated email notification to {Recipient}. Subject: {Subject}. Body: {Body}",
            recipient,
            subject,
            body);

        return Task.CompletedTask;
    }

    public Task SendInAppAsync(
        Guid userId,
        string title,
        string message,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Simulated in-app notification to user {UserId}. Title: {Title}. Message: {Message}",
            userId,
            title,
            message);

        return Task.CompletedTask;
    }
}
