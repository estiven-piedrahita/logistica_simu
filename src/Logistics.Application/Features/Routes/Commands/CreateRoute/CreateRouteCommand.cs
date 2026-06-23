using Logistics.Application.Features.Routes.Dtos;
using Logistics.Application.Features.Shipments.Dtos;
using MediatR;

namespace Logistics.Application.Features.Routes.Commands.CreateRoute;

public sealed record CreateRouteCommand(
    AddressDto Origin,
    AddressDto Destination,
    decimal EstimatedDistanceKm,
    DateTimeOffset EstimatedDeliveryTime) : IRequest<RouteDto>;
