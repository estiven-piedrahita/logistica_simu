using ClosedXML.Excel;
using Logistics.Application.Common.Contracts;
using Logistics.Application.Features.Reports.Dtos;

namespace Logistics.Infrastructure.Reports;

public sealed class ClosedXmlShipmentReportExporter : IShipmentReportExporter
{
    private const string ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

    public ShipmentReportFile ExportShipments(
        IReadOnlyCollection<ShipmentReportRow> rows,
        ShipmentReportFilters filters)
    {
        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Shipments");

        AddMetadata(worksheet, filters);
        AddHeader(worksheet);
        AddRows(worksheet, rows);

        worksheet.Columns().AdjustToContents();
        worksheet.SheetView.FreezeRows(4);

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);

        return new ShipmentReportFile(
            $"shipments-report-{DateTimeOffset.UtcNow:yyyyMMddHHmmss}.xlsx",
            ContentType,
            stream.ToArray());
    }

    private static void AddMetadata(IXLWorksheet worksheet, ShipmentReportFilters filters)
    {
        worksheet.Cell(1, 1).Value = "Shipments Report";
        worksheet.Cell(1, 1).Style.Font.Bold = true;
        worksheet.Cell(1, 1).Style.Font.FontSize = 16;

        worksheet.Cell(2, 1).Value = "Generated At";
        worksheet.Cell(2, 2).Value = DateTimeOffset.UtcNow.UtcDateTime;
        worksheet.Cell(2, 2).Style.DateFormat.Format = "yyyy-mm-dd hh:mm";

        worksheet.Cell(3, 1).Value = "Date Range";
        worksheet.Cell(3, 2).Value = FormatDateRange(filters);
    }

    private static void AddHeader(IXLWorksheet worksheet)
    {
        var headers = new[]
        {
            "Tracking Number",
            "Customer",
            "Driver",
            "Vehicle",
            "Route",
            "Delivery Date",
            "Status",
            "Costs"
        };

        for (var column = 0; column < headers.Length; column++)
        {
            worksheet.Cell(5, column + 1).Value = headers[column];
        }

        var headerRange = worksheet.Range(5, 1, 5, headers.Length);
        headerRange.Style.Font.Bold = true;
        headerRange.Style.Fill.BackgroundColor = XLColor.FromHtml("#1F4E78");
        headerRange.Style.Font.FontColor = XLColor.White;
    }

    private static void AddRows(IXLWorksheet worksheet, IReadOnlyCollection<ShipmentReportRow> rows)
    {
        var rowNumber = 6;

        foreach (var row in rows)
        {
            worksheet.Cell(rowNumber, 1).Value = row.TrackingNumber;
            worksheet.Cell(rowNumber, 2).Value = row.Customer;
            worksheet.Cell(rowNumber, 3).Value = row.Driver;
            worksheet.Cell(rowNumber, 4).Value = row.Vehicle;
            worksheet.Cell(rowNumber, 5).Value = row.Route;

            if (row.DeliveryDate.HasValue)
            {
                worksheet.Cell(rowNumber, 6).Value = row.DeliveryDate.Value.UtcDateTime;
                worksheet.Cell(rowNumber, 6).Style.DateFormat.Format = "yyyy-mm-dd hh:mm";
            }

            worksheet.Cell(rowNumber, 7).Value = row.Status.ToString();

            if (row.Costs.HasValue)
            {
                worksheet.Cell(rowNumber, 8).Value = row.Costs.Value;
                worksheet.Cell(rowNumber, 8).Style.NumberFormat.Format = "$#,##0.00";
            }

            rowNumber++;
        }

        if (rows.Count > 0)
        {
            var dataRange = worksheet.Range(5, 1, rowNumber - 1, 8);
            dataRange.SetAutoFilter();
        }
    }

    private static string FormatDateRange(ShipmentReportFilters filters)
    {
        var from = filters.From?.ToString("yyyy-MM-dd") ?? "Any";
        var to = filters.To?.ToString("yyyy-MM-dd") ?? "Any";

        return $"{from} - {to}";
    }
}
