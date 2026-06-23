using Logistics.Application.Features.Reports.Dtos;

namespace Logistics.Application.Common.Contracts;

public interface IShipmentReportExporter
{
    ShipmentReportFile ExportShipments(
        IReadOnlyCollection<ShipmentReportRow> rows,
        ShipmentReportFilters filters);
}
