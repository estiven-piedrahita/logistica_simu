using Logistics.Application.Common.Contracts;
using Logistics.Application.Features.Routes.Dtos;
using Logistics.Application.Features.Shipments;
using Logistics.Domain.ValueObjects;
using MediatR;

namespace Logistics.Application.Features.Routes.Commands.RecalculateRoute;

public sealed class RecalculateRouteCommandHandler : IRequestHandler<RecalculateRouteCommand, RouteDto>
{
    private readonly IRouteRepository _routeRepository;
    private readonly IIncidentRepository _incidentRepository;
    private readonly IRouteCalculationService _routeCalculationService;

    public RecalculateRouteCommandHandler(
        IRouteRepository routeRepository,
        IIncidentRepository incidentRepository,
        IRouteCalculationService routeCalculationService)
    {
        _routeRepository = routeRepository;
        _incidentRepository = incidentRepository;
        _routeCalculationService = routeCalculationService;
    }

    public async Task<RouteDto> Handle(RecalculateRouteCommand request, CancellationToken cancellationToken)
    {
        var route = await _routeRepository.GetByIdAsync(request.RouteId, cancellationToken)
            ?? throw new InvalidOperationException("Route was not found.");
        var incident = await _incidentRepository.GetByIdAsync(request.IncidentId, cancellationToken)
            ?? throw new InvalidOperationException("Incident was not found.");

        var calculation = await _routeCalculationService.CalculateAsync(
            new RouteCalculationRequest(
                ShipmentMapper.ToDto(route.Origin),
                ShipmentMapper.ToDto(route.Destination),
                route.EstimatedDistanceKm,
                route.EstimatedWindow.End,
                incident.Id,
                incident.Severity),
            cancellationToken);

        route.Recalculate(
            calculation.EstimatedDistanceKm,
            new DateRange(DateTimeOffset.UtcNow, calculation.EstimatedDeliveryTime),
            incident.Id,
            DateTimeOffset.UtcNow);

        await _routeRepository.SaveChangesAsync(cancellationToken);

        return RouteMapper.ToDto(route);
    }
}
