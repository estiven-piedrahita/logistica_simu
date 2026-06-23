using Logistics.Domain.Common;

namespace Logistics.Domain.Entities;

public sealed class AuditLog : Entity
{
    private AuditLog()
    {
        Action = string.Empty;
        AffectedData = string.Empty;
    }

    public AuditLog(
        Guid id,
        Guid userId,
        string action,
        DateTimeOffset timestamp,
        string affectedData)
        : base(id)
    {
        if (userId == Guid.Empty)
        {
            throw new ArgumentException("User id cannot be empty.", nameof(userId));
        }

        if (string.IsNullOrWhiteSpace(action))
        {
            throw new ArgumentException("Audit action cannot be empty.", nameof(action));
        }

        if (string.IsNullOrWhiteSpace(affectedData))
        {
            throw new ArgumentException("Affected data cannot be empty.", nameof(affectedData));
        }

        UserId = userId;
        Action = action.Trim();
        Timestamp = timestamp;
        AffectedData = affectedData.Trim();
    }

    public Guid UserId { get; private set; }

    public string Action { get; private set; }

    public DateTimeOffset Timestamp { get; private set; }

    public string AffectedData { get; private set; }
}
