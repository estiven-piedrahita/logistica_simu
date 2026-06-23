using Logistics.Application.Common.Contracts;
using Logistics.Application.Features.Reports.Dtos;
using MediatR;

namespace Logistics.Application.Features.Reports.Queries.ExportShipmentsReport;

public sealed class ExportShipmentsReportQueryHandler : IRequestHandler<ExportShipmentsReportQuery, ShipmentReportFile>
{
    private readonly IShipmentReportDataSource _dataSource;
    private readonly IShipmentReportExporter _exporter;

    public ExportShipmentsReportQueryHandler(
        IShipmentReportDataSource dataSource,
        IShipmentReportExporter exporter)
    {
        _dataSource = dataSource;
        _exporter = exporter;
    }

    public async Task<ShipmentReportFile> Handle(
        ExportShipmentsReportQuery request,
        CancellationToken cancellationToken)
    {
        var filters = request.ToFilters();
        var rows = await _dataSource.GetShipmentRowsAsync(filters, cancellationToken);

        return _exporter.ExportShipments(rows, filters);
    }
}
