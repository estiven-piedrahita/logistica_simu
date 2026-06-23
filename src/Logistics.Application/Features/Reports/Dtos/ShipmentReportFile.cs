namespace Logistics.Application.Features.Reports.Dtos;

public sealed record ShipmentReportFile(
    string FileName,
    string ContentType,
    byte[] Content);
