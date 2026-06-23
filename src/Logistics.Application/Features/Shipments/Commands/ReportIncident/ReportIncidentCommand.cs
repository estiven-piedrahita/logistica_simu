using Logistics.Application.Features.Shipments.Dtos;
using Logistics.Domain.Enums;
using MediatR;

namespace Logistics.Application.Features.Shipments.Commands.ReportIncident;

public sealed record ReportIncidentCommand(
    Guid ShipmentId,
    Guid ReporterUserId,
    IncidentType Type,
    IncidentSeverity Severity,
    string Description) : IRequest<ShipmentDto>;
