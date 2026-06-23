using Logistics.Application.Features.Reports.Dtos;

namespace Logistics.Application.Common.Contracts;

public interface IShipmentReportDataSource
{
    Task<IReadOnlyCollection<ShipmentReportRow>> GetShipmentRowsAsync(
        ShipmentReportFilters filters,
        CancellationToken cancellationToken = default);
}
