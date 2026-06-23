namespace Logistics.Application.Features.Reports.Dtos;

public sealed record ShipmentReportFilters(
    DateTimeOffset? From,
    DateTimeOffset? To,
    Guid? DriverId,
    Guid? VehicleId,
    Guid? CustomerId);
