using Logistics.Application.Features.Routes.Dtos;
using MediatR;

namespace Logistics.Application.Features.Routes.Commands.RecalculateRoute;

public sealed record RecalculateRouteCommand(
    Guid RouteId,
    Guid IncidentId) : IRequest<RouteDto>;
