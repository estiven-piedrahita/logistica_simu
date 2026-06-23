using System.Text.Json;
using System.Text.Json.Serialization;
using Logistics.Application.Common.Contracts;
using Logistics.Domain.Entities;
using Logistics.Infrastructure.Persistence;

namespace Logistics.Infrastructure.Services;

public sealed class AuditLogger : IAuditLogger
{
    private static readonly JsonSerializerOptions SerializerOptions = CreateSerializerOptions();

    private readonly AppDbContext _dbContext;

    public AuditLogger(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task LogAsync(
        Guid userId,
        string action,
        object affectedData,
        CancellationToken cancellationToken = default)
    {
        var auditLog = new AuditLog(
            Guid.NewGuid(),
            userId,
            action,
            DateTimeOffset.UtcNow,
            JsonSerializer.Serialize(affectedData, SerializerOptions));

        await _dbContext.AuditLogs.AddAsync(auditLog, cancellationToken);
    }

    private static JsonSerializerOptions CreateSerializerOptions()
    {
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        options.Converters.Add(new JsonStringEnumConverter());

        return options;
    }
}
