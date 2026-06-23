using System.Security.Claims;
using FluentValidation;
using Logistics.Application.Common.Security;
using Logistics.Application.Features.Shipments.Commands.AssignDriver;
using Logistics.Application.Features.Shipments.Commands.AssignVehicle;
using Logistics.Application.Features.Shipments.Commands.CreateShipment;
using Logistics.Application.Features.Shipments.Commands.ReportIncident;
using Logistics.Application.Features.Shipments.Commands.UpdateShipmentStatus;
using Logistics.Application.Features.Shipments.Commands.UploadDeliveryEvidence;
using Logistics.Application.Features.Shipments.Dtos;
using Logistics.Application.Features.Shipments.Queries.GetMyShipments;
using Logistics.Domain.Enums;
using MediatR;

namespace Logistics.Api.Endpoints;

public static class ShipmentEndpoints
{
    public static IEndpointRouteBuilder MapShipmentEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/shipments")
            .WithTags("Shipments");

        group.MapPost("/", async (
                CreateShipmentRequest request,
                ClaimsPrincipal user,
                IValidator<CreateShipmentCommand> validator,
                ISender sender,
                CancellationToken cancellationToken) =>
            {
                var command = new CreateShipmentCommand(
                    user.GetUserId(),
                    request.Origin,
                    request.Destination,
                    request.DeliveryWindowStart,
                    request.DeliveryWindowEnd,
                    request.WeightKg);

                var validation = await validator.ValidateAsync(command, cancellationToken);
                if (!validation.IsValid)
                {
                    return Results.ValidationProblem(validation.ToDictionary());
                }

                var response = await sender.Send(command, cancellationToken);
                return Results.Created($"/api/shipments/{response.Id}", response);
            })
            .RequireAuthorization(ApplicationRoles.Customer);

        group.MapGet("/my", async (
                ClaimsPrincipal user,
                ISender sender,
                CancellationToken cancellationToken) =>
            {
                var response = await sender.Send(new GetMyShipmentsQuery(user.GetUserId()), cancellationToken);
                return Results.Ok(response);
            })
            .RequireAuthorization(ApplicationRoles.Customer);

        group.MapPost("/{shipmentId:guid}/assign-driver", async (
                Guid shipmentId,
                AssignDriverRequest request,
                ClaimsPrincipal user,
                IValidator<AssignDriverCommand> validator,
                ISender sender,
                CancellationToken cancellationToken) =>
            {
                var command = new AssignDriverCommand(shipmentId, user.GetUserId(), request.DriverId, request.RouteId);
                var validation = await validator.ValidateAsync(command, cancellationToken);
                if (!validation.IsValid)
                {
                    return Results.ValidationProblem(validation.ToDictionary());
                }

                var response = await sender.Send(command, cancellationToken);
                return Results.Ok(response);
            })
            .RequireAuthorization(ApplicationRoles.Operator);

        group.MapPost("/{shipmentId:guid}/assign-vehicle", async (
                Guid shipmentId,
                AssignVehicleRequest request,
                IValidator<AssignVehicleCommand> validator,
                ISender sender,
                CancellationToken cancellationToken) =>
            {
                var command = new AssignVehicleCommand(shipmentId, request.VehicleId);
                var validation = await validator.ValidateAsync(command, cancellationToken);
                if (!validation.IsValid)
                {
                    return Results.ValidationProblem(validation.ToDictionary());
                }

                var response = await sender.Send(command, cancellationToken);
                return Results.Ok(response);
            })
            .RequireAuthorization(ApplicationRoles.Operator);

        group.MapPatch("/{shipmentId:guid}/status", async (
                Guid shipmentId,
                UpdateShipmentStatusRequest request,
                ClaimsPrincipal user,
                IValidator<UpdateShipmentStatusCommand> validator,
                ISender sender,
                CancellationToken cancellationToken) =>
            {
                var command = new UpdateShipmentStatusCommand(
                    shipmentId,
                    user.GetUserId(),
                    request.Status,
                    request.EvidenceFileUrl,
                    request.EvidenceLatitude,
                    request.EvidenceLongitude,
                    request.EvidenceNotes,
                    request.IncidentType,
                    request.IncidentDescription,
                    request.IncidentSeverity);

                var validation = await validator.ValidateAsync(command, cancellationToken);
                if (!validation.IsValid)
                {
                    return Results.ValidationProblem(validation.ToDictionary());
                }

                var response = await sender.Send(command, cancellationToken);
                return Results.Ok(response);
            })
            .RequireAuthorization(ApplicationRoles.Operator);

        group.MapPost("/{shipmentId:guid}/delivery-evidence", async (
                Guid shipmentId,
                UploadDeliveryEvidenceRequest request,
                ClaimsPrincipal user,
                IValidator<UploadDeliveryEvidenceCommand> validator,
                ISender sender,
                CancellationToken cancellationToken) =>
            {
                var command = new UploadDeliveryEvidenceCommand(
                    shipmentId,
                    user.GetUserId(),
                    request.ImageUrl,
                    request.CapturedAt,
                    request.Latitude,
                    request.Longitude,
                    request.Notes);

                var validation = await validator.ValidateAsync(command, cancellationToken);
                if (!validation.IsValid)
                {
                    return Results.ValidationProblem(validation.ToDictionary());
                }

                var response = await sender.Send(command, cancellationToken);
                return Results.Ok(response);
            })
            .RequireAuthorization(ApplicationRoles.Driver);

        group.MapPost("/{shipmentId:guid}/incidents", async (
                Guid shipmentId,
                ReportIncidentRequest request,
                ClaimsPrincipal user,
                IValidator<ReportIncidentCommand> validator,
                ISender sender,
                CancellationToken cancellationToken) =>
            {
                var command = new ReportIncidentCommand(
                    shipmentId,
                    user.GetUserId(),
                    request.Type,
                    request.Severity,
                    request.Description);

                var validation = await validator.ValidateAsync(command, cancellationToken);
                if (!validation.IsValid)
                {
                    return Results.ValidationProblem(validation.ToDictionary());
                }

                var response = await sender.Send(command, cancellationToken);
                return Results.Ok(response);
            })
            .RequireAuthorization(ApplicationRoles.Driver);

        return endpoints;
    }

    private static Guid GetUserId(this ClaimsPrincipal user)
    {
        var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(userId, out var parsed)
            ? parsed
            : throw new UnauthorizedAccessException("Authenticated user id claim is missing or invalid.");
    }
}

public sealed record CreateShipmentRequest(
    AddressDto Origin,
    AddressDto Destination,
    DateTimeOffset DeliveryWindowStart,
    DateTimeOffset DeliveryWindowEnd,
    decimal WeightKg);

public sealed record AssignDriverRequest(Guid DriverId, Guid RouteId);

public sealed record AssignVehicleRequest(Guid VehicleId);

public sealed record UpdateShipmentStatusRequest(
    ShipmentStatus Status,
    string? EvidenceFileUrl,
    decimal? EvidenceLatitude,
    decimal? EvidenceLongitude,
    string? EvidenceNotes,
    IncidentType? IncidentType,
    string? IncidentDescription,
    IncidentSeverity? IncidentSeverity);

public sealed record UploadDeliveryEvidenceRequest(
    string ImageUrl,
    DateTimeOffset CapturedAt,
    decimal Latitude,
    decimal Longitude,
    string? Notes);

public sealed record ReportIncidentRequest(
    IncidentType Type,
    IncidentSeverity Severity,
    string Description);
