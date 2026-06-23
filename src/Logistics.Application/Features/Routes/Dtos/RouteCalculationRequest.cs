using Logistics.Application.Features.Shipments.Dtos;
using Logistics.Domain.Enums;

namespace Logistics.Application.Features.Routes.Dtos;

public sealed record RouteCalculationRequest(
    AddressDto Origin,
    AddressDto Destination,
    decimal CurrentDistanceKm,
    DateTimeOffset CurrentEstimatedDeliveryTime,
    Guid? IncidentId,
    IncidentSeverity? IncidentSeverity);
