namespace Logistics.Application.Common.Contracts;

public interface IAuditLogger
{
    Task LogAsync(
        Guid userId,
        string action,
        object affectedData,
        CancellationToken cancellationToken = default);
}
