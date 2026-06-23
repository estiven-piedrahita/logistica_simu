using Logistics.Domain.Entities;

namespace Logistics.Application.Common.Contracts;

public interface IDriverRepository
{
    Task<Driver?> GetByIdWithActiveShipmentsAsync(Guid id, CancellationToken cancellationToken = default);

    Task<Driver?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
}
