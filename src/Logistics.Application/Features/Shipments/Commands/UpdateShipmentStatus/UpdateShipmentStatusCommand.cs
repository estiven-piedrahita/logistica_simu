using Logistics.Application.Features.Shipments.Dtos;
using Logistics.Domain.Enums;
using MediatR;

namespace Logistics.Application.Features.Shipments.Commands.UpdateShipmentStatus;

public sealed record UpdateShipmentStatusCommand(
    Guid ShipmentId,
    Guid ResponsibleUserId,
    ShipmentStatus Status,
    string? EvidenceFileUrl = null,
    decimal? EvidenceLatitude = null,
    decimal? EvidenceLongitude = null,
    string? EvidenceNotes = null,
    IncidentType? IncidentType = null,
    string? IncidentDescription = null,
    IncidentSeverity? IncidentSeverity = null) : IRequest<ShipmentDto>;
