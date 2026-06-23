using Logistics.Domain.Entities;

namespace Logistics.Application.Common.Contracts;

public interface IIncidentRepository
{
    Task<Incident?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
