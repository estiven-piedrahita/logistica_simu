using Logistics.Domain.Entities;

namespace Logistics.Application.Common.Contracts;

public interface IRouteRepository
{
    Task AddAsync(Route route, CancellationToken cancellationToken = default);

    Task<Route?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
