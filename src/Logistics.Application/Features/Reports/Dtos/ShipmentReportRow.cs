using Logistics.Domain.Enums;

namespace Logistics.Application.Features.Reports.Dtos;

public sealed record ShipmentReportRow(
    string TrackingNumber,
    string Customer,
    string Driver,
    string Vehicle,
    string Route,
    DateTimeOffset? DeliveryDate,
    ShipmentStatus Status,
    decimal? Costs);
