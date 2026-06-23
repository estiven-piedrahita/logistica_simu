using Logistics.Application.Common.Contracts;
using Logistics.Application.Features.Routes.Dtos;
using Logistics.Domain.Enums;

namespace Logistics.Infrastructure.Services;

public sealed class RouteCalculationService : IRouteCalculationService
{
    public Task<RouteCalculationResult> CalculateAsync(
        RouteCalculationRequest request,
        CancellationToken cancellationToken = default)
    {
        var impact = request.IncidentSeverity switch
        {
            IncidentSeverity.Critical => 1.35m,
            IncidentSeverity.High => 1.25m,
            IncidentSeverity.Medium => 1.15m,
            IncidentSeverity.Low => 1.05m,
            _ => 1.10m
        };

        var estimatedDistance = decimal.Round(request.CurrentDistanceKm * impact, 2);
        var delayMinutes = request.IncidentSeverity switch
        {
            IncidentSeverity.Critical => 180,
            IncidentSeverity.High => 120,
            IncidentSeverity.Medium => 60,
            IncidentSeverity.Low => 30,
            _ => 45
        };

        var estimatedDeliveryTime = request.CurrentEstimatedDeliveryTime.AddMinutes(delayMinutes);

        return Task.FromResult(new RouteCalculationResult(
            estimatedDistance,
            estimatedDeliveryTime,
            "SimulatedRouteCalculationProvider"));
    }
}
