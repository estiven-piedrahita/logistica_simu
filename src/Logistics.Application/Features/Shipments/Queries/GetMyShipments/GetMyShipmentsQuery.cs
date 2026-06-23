using Logistics.Application.Features.Shipments.Dtos;
using MediatR;

namespace Logistics.Application.Features.Shipments.Queries.GetMyShipments;

public sealed record GetMyShipmentsQuery(Guid CustomerId) : IRequest<IReadOnlyCollection<ShipmentDto>>;
