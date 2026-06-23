using Logistics.Application.Features.Routes.Dtos;
using Logistics.Application.Features.Shipments;
using Logistics.Domain.Entities;

namespace Logistics.Application.Features.Routes;

public static class RouteMapper
{
    public static RouteDto ToDto(Route route)
    {
        return new RouteDto(
            route.Id,
            ShipmentMapper.ToDto(route.Origin),
            ShipmentMapper.ToDto(route.Destination),
            route.EstimatedDistanceKm,
            route.EstimatedWindow.End,
            route.LastRecalculatedAt,
            route.LastIncidentId,
            route.IsActive);
    }
}
