using Logistics.Application.Common.Contracts;
using Logistics.Application.Features.Shipments.Dtos;
using Logistics.Domain.Entities;

namespace Logistics.Tests;

internal sealed class FakeShipmentRepository : IShipmentRepository
{
    private readonly Dictionary<Guid, Shipment> _shipments = [];

    public int SaveChangesCalls { get; private set; }

    public Shipment? AddedShipment { get; private set; }

    public void Seed(Shipment shipment)
    {
        _shipments[shipment.Id] = shipment;
    }

    public Task AddAsync(Shipment shipment, CancellationToken cancellationToken = default)
    {
        AddedShipment = shipment;
        Seed(shipment);
        return Task.CompletedTask;
    }

    public Task<Shipment?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        _shipments.TryGetValue(id, out var shipment);
        return Task.FromResult(shipment);
    }

    public Task<IReadOnlyCollection<Shipment>> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken = default)
    {
        var shipments = _shipments.Values
            .Where(shipment => shipment.CustomerId == customerId)
            .ToArray();

        return Task.FromResult<IReadOnlyCollection<Shipment>>(shipments);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        SaveChangesCalls++;
        return Task.CompletedTask;
    }
}

internal sealed class FakeDriverRepository : IDriverRepository
{
    private readonly Dictionary<Guid, Driver> _driversById = [];
    private readonly Dictionary<Guid, Driver> _driversByUserId = [];

    public void Seed(Driver driver)
    {
        _driversById[driver.Id] = driver;
        _driversByUserId[driver.UserId] = driver;
    }

    public Task<Driver?> GetByIdWithActiveShipmentsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        _driversById.TryGetValue(id, out var driver);
        return Task.FromResult(driver);
    }

    public Task<Driver?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        _driversByUserId.TryGetValue(userId, out var driver);
        return Task.FromResult(driver);
    }
}

internal sealed class FakeRouteRepository : IRouteRepository
{
    private readonly Dictionary<Guid, Route> _routes = [];

    public void Seed(Route route)
    {
        _routes[route.Id] = route;
    }

    public Task AddAsync(Route route, CancellationToken cancellationToken = default)
    {
        Seed(route);
        return Task.CompletedTask;
    }

    public Task<Route?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        _routes.TryGetValue(id, out var route);
        return Task.FromResult(route);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }
}

internal sealed class FakeVehicleRepository : IVehicleRepository
{
    private readonly Dictionary<Guid, Vehicle> _vehicles = [];

    public void Seed(Vehicle vehicle)
    {
        _vehicles[vehicle.Id] = vehicle;
    }

    public Task<Vehicle?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        _vehicles.TryGetValue(id, out var vehicle);
        return Task.FromResult(vehicle);
    }
}

internal sealed class FakeValidationService : IAValidationService
{
    public DeliveryEvidenceValidationResult Result { get; set; } = new(
        Logistics.Domain.Enums.DeliveryEvidenceValidationStatus.Approved,
        "Receiver",
        "123",
        string.Empty,
        "Validated");

    public DeliveryEvidenceValidationRequest? LastRequest { get; private set; }

    public Task<DeliveryEvidenceValidationResult> ValidateDeliveryEvidenceAsync(
        DeliveryEvidenceValidationRequest request,
        CancellationToken cancellationToken = default)
    {
        LastRequest = request;
        return Task.FromResult(Result with { TrackingNumber = string.IsNullOrWhiteSpace(Result.TrackingNumber) ? request.ExpectedTrackingNumber : Result.TrackingNumber });
    }
}

internal sealed class FakeAuditLogger : IAuditLogger
{
    public List<(Guid UserId, string Action, object AffectedData)> Entries { get; } = [];

    public Task LogAsync(
        Guid userId,
        string action,
        object affectedData,
        CancellationToken cancellationToken = default)
    {
        Entries.Add((userId, action, affectedData));
        return Task.CompletedTask;
    }
}
