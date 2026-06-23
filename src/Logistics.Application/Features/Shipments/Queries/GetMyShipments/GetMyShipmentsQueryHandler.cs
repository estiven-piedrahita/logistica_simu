using Logistics.Application.Common.Contracts;
using Logistics.Application.Features.Shipments.Dtos;
using MediatR;

namespace Logistics.Application.Features.Shipments.Queries.GetMyShipments;

public sealed class GetMyShipmentsQueryHandler : IRequestHandler<GetMyShipmentsQuery, IReadOnlyCollection<ShipmentDto>>
{
    private readonly IShipmentRepository _shipmentRepository;

    public GetMyShipmentsQueryHandler(IShipmentRepository shipmentRepository)
    {
        _shipmentRepository = shipmentRepository;
    }

    public async Task<IReadOnlyCollection<ShipmentDto>> Handle(GetMyShipmentsQuery request, CancellationToken cancellationToken)
    {
        var shipments = await _shipmentRepository.GetByCustomerIdAsync(request.CustomerId, cancellationToken);
        return shipments.Select(ShipmentMapper.ToDto).ToArray();
    }
}
