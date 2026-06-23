using Logistics.Application.Features.Shipments.Dtos;

namespace Logistics.Application.Features.Routes.Dtos;

public sealed record RouteDto(
    Guid Id,
    AddressDto Origin,
    AddressDto Destination,
    decimal EstimatedDistanceKm,
    DateTimeOffset EstimatedDeliveryTime,
    DateTimeOffset? LastRecalculatedAt,
    Guid? LastIncidentId,
    bool IsActive);
