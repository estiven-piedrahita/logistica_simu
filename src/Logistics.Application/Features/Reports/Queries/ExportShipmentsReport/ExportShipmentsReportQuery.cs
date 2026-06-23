using Logistics.Application.Features.Reports.Dtos;
using MediatR;

namespace Logistics.Application.Features.Reports.Queries.ExportShipmentsReport;

public sealed record ExportShipmentsReportQuery(
    DateTimeOffset? From,
    DateTimeOffset? To,
    Guid? DriverId,
    Guid? VehicleId,
    Guid? CustomerId) : IRequest<ShipmentReportFile>
{
    public ShipmentReportFilters ToFilters()
    {
        return new ShipmentReportFilters(From, To, DriverId, VehicleId, CustomerId);
    }
}
