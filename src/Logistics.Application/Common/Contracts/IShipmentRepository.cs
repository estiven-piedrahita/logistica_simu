using Logistics.Domain.Entities;

namespace Logistics.Application.Common.Contracts;

public interface IShipmentRepository
{
    Task AddAsync(Shipment shipment, CancellationToken cancellationToken = default);

    Task<Shipment?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<Shipment>> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken = default);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
