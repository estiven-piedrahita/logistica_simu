using Logistics.Application.Common.Contracts;
using Logistics.Application.Features.Routes.Dtos;
using Logistics.Application.Features.Shipments;
using Logistics.Domain.Entities;
using Logistics.Domain.ValueObjects;
using MediatR;

namespace Logistics.Application.Features.Routes.Commands.CreateRoute;

public sealed class CreateRouteCommandHandler : IRequestHandler<CreateRouteCommand, RouteDto>
{
    private readonly IRouteRepository _routeRepository;

    public CreateRouteCommandHandler(IRouteRepository routeRepository)
    {
        _routeRepository = routeRepository;
    }

    public async Task<RouteDto> Handle(CreateRouteCommand request, CancellationToken cancellationToken)
    {
        var route = new Route(
            Guid.NewGuid(),
            ShipmentMapper.ToValueObject(request.Origin),
            ShipmentMapper.ToValueObject(request.Destination),
            new DateRange(DateTimeOffset.UtcNow, request.EstimatedDeliveryTime),
            request.EstimatedDistanceKm);

        await _routeRepository.AddAsync(route, cancellationToken);
        await _routeRepository.SaveChangesAsync(cancellationToken);

        return RouteMapper.ToDto(route);
    }
}
