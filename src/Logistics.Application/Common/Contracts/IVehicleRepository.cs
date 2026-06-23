using Logistics.Domain.Entities;

namespace Logistics.Application.Common.Contracts;

public interface IVehicleRepository
{
    Task<Vehicle?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
