using Logistics.Application.Features.Routes.Dtos;

namespace Logistics.Application.Common.Contracts;

public interface IRouteCalculationService
{
    Task<RouteCalculationResult> CalculateAsync(
        RouteCalculationRequest request,
        CancellationToken cancellationToken = default);
}
