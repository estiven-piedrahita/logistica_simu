using Logistics.Application.Common.Contracts;
using Logistics.Application.Features.Reports.Dtos;
using Logistics.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Logistics.Infrastructure.Reports;

public sealed class ShipmentReportDataSource : IShipmentReportDataSource
{
    private readonly AppDbContext _dbContext;

    public ShipmentReportDataSource(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyCollection<ShipmentReportRow>> GetShipmentRowsAsync(
        ShipmentReportFilters filters,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Shipments.AsNoTracking();

        if (filters.From.HasValue)
        {
            query = query.Where(shipment =>
                (shipment.DeliveredAt ?? shipment.DeliveryWindow.End) >= filters.From.Value);
        }

        if (filters.To.HasValue)
        {
            query = query.Where(shipment =>
                (shipment.DeliveredAt ?? shipment.DeliveryWindow.End) <= filters.To.Value);
        }

        if (filters.DriverId.HasValue)
        {
            query = query.Where(shipment => shipment.DriverId == filters.DriverId.Value);
        }

        if (filters.VehicleId.HasValue)
        {
            query = query.Where(shipment => shipment.VehicleId == filters.VehicleId.Value);
        }

        if (filters.CustomerId.HasValue)
        {
            query = query.Where(shipment => shipment.CustomerId == filters.CustomerId.Value);
        }

        var rows = await (
            from shipment in query
            join customer in _dbContext.Users.AsNoTracking()
                on shipment.CustomerId equals customer.Id
            join driver in _dbContext.Drivers.AsNoTracking()
                on shipment.DriverId equals driver.Id into driverGroup
            from driver in driverGroup.DefaultIfEmpty()
            join driverUser in _dbContext.Users.AsNoTracking()
                on driver.UserId equals driverUser.Id into driverUserGroup
            from driverUser in driverUserGroup.DefaultIfEmpty()
            join vehicle in _dbContext.Vehicles.AsNoTracking()
                on shipment.VehicleId equals vehicle.Id into vehicleGroup
            from vehicle in vehicleGroup.DefaultIfEmpty()
            join route in _dbContext.Routes.AsNoTracking()
                on shipment.RouteId equals route.Id into routeGroup
            from route in routeGroup.DefaultIfEmpty()
            orderby shipment.DeliveredAt ?? shipment.DeliveryWindow.End descending,
                shipment.TrackingNumber
            select new
            {
                shipment.TrackingNumber,
                CustomerFirstName = customer.FirstName,
                CustomerLastName = customer.LastName,
                CustomerEmail = customer.Email,
                DriverFirstName = driverUser == null ? null : driverUser.FirstName,
                DriverLastName = driverUser == null ? null : driverUser.LastName,
                DriverEmail = driverUser == null ? null : driverUser.Email,
                Vehicle = vehicle == null ? null : vehicle.LicensePlate.Value,
                RouteOriginLine1 = route == null ? null : route.Origin.Line1,
                RouteOriginCity = route == null ? null : route.Origin.City,
                RouteDestinationLine1 = route == null ? null : route.Destination.Line1,
                RouteDestinationCity = route == null ? null : route.Destination.City,
                DeliveryDate = shipment.DeliveredAt,
                shipment.Status
            })
            .ToArrayAsync(cancellationToken);

        return rows
            .Select(row => new ShipmentReportRow(
                row.TrackingNumber,
                FormatPerson(row.CustomerFirstName, row.CustomerLastName, row.CustomerEmail),
                FormatPerson(row.DriverFirstName, row.DriverLastName, row.DriverEmail),
                row.Vehicle ?? string.Empty,
                FormatRoute(row.RouteOriginLine1, row.RouteOriginCity, row.RouteDestinationLine1, row.RouteDestinationCity),
                row.DeliveryDate,
                row.Status,
                Costs: null))
            .ToArray();
    }

    private static string FormatPerson(string? firstName, string? lastName, string? email)
    {
        var fullName = string.Join(
            ' ',
            new[] { firstName, lastName }.Where(value => !string.IsNullOrWhiteSpace(value)));

        return !string.IsNullOrWhiteSpace(fullName)
            ? fullName
            : email ?? string.Empty;
    }

    private static string FormatRoute(
        string? originLine1,
        string? originCity,
        string? destinationLine1,
        string? destinationCity)
    {
        var origin = FormatPlace(originLine1, originCity);
        var destination = FormatPlace(destinationLine1, destinationCity);

        if (string.IsNullOrWhiteSpace(origin) && string.IsNullOrWhiteSpace(destination))
        {
            return string.Empty;
        }

        return $"{origin} -> {destination}";
    }

    private static string FormatPlace(string? line1, string? city)
    {
        return string.Join(
            ", ",
            new[] { line1, city }.Where(value => !string.IsNullOrWhiteSpace(value)));
    }
}
