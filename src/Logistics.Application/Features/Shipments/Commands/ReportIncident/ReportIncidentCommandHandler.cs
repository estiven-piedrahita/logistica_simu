using Logistics.Application.Common.Contracts;
using Logistics.Application.Features.Shipments.Dtos;
using Logistics.Domain.Entities;
using MediatR;

namespace Logistics.Application.Features.Shipments.Commands.ReportIncident;

public sealed class ReportIncidentCommandHandler : IRequestHandler<ReportIncidentCommand, ShipmentDto>
{
    private readonly IShipmentRepository _shipmentRepository;
    private readonly IDriverRepository _driverRepository;

    public ReportIncidentCommandHandler(
        IShipmentRepository shipmentRepository,
        IDriverRepository driverRepository)
    {
        _shipmentRepository = shipmentRepository;
        _driverRepository = driverRepository;
    }

    public async Task<ShipmentDto> Handle(ReportIncidentCommand request, CancellationToken cancellationToken)
    {
        var shipment = await _shipmentRepository.GetByIdAsync(request.ShipmentId, cancellationToken)
            ?? throw new InvalidOperationException("Shipment was not found.");
        var driver = await _driverRepository.GetByUserIdAsync(request.ReporterUserId, cancellationToken)
            ?? throw new InvalidOperationException("Reporter is not a driver.");

        if (shipment.DriverId != driver.Id)
        {
            throw new UnauthorizedAccessException("Driver is not assigned to this shipment.");
        }

        var incident = new Incident(
            Guid.NewGuid(),
            shipment.Id,
            request.Type,
            request.Description,
            request.Severity,
            DateTimeOffset.UtcNow);

        shipment.MarkPendingReview(incident);
        await _shipmentRepository.SaveChangesAsync(cancellationToken);

        return ShipmentMapper.ToDto(shipment);
    }
}
