using Logistics.Application.Common.Contracts;
using Logistics.Domain.Entities;
using Logistics.Domain.Enums;
using Logistics.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Logistics.Infrastructure.Repositories;

public sealed class DriverRepository : IDriverRepository
{
    private readonly AppDbContext _dbContext;

    public DriverRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Driver?> GetByIdWithActiveShipmentsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Drivers
            .Include(driver => driver.Shipments.Where(shipment =>
                shipment.Status != ShipmentStatus.Delivered &&
                shipment.Status != ShipmentStatus.Cancelled))
            .SingleOrDefaultAsync(driver => driver.Id == id, cancellationToken);
    }

    public async Task<Driver?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Drivers
            .SingleOrDefaultAsync(driver => driver.UserId == userId, cancellationToken);
    }
}
