using FluentValidation;
using Logistics.Application.Common.Security;
using Logistics.Application.Features.Routes.Commands.CreateRoute;
using Logistics.Application.Features.Routes.Commands.RecalculateRoute;
using Logistics.Application.Features.Shipments.Dtos;
using MediatR;

namespace Logistics.Api.Endpoints;

public static class RouteEndpoints
{
    public static IEndpointRouteBuilder MapRouteEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/routes")
            .WithTags("Routes")
            .RequireAuthorization(ApplicationRoles.Operator);

        group.MapPost("/", async (
                CreateRouteRequest request,
                IValidator<CreateRouteCommand> validator,
                ISender sender,
                CancellationToken cancellationToken) =>
            {
                var command = new CreateRouteCommand(
                    request.Origin,
                    request.Destination,
                    request.EstimatedDistanceKm,
                    request.EstimatedDeliveryTime);

                var validation = await validator.ValidateAsync(command, cancellationToken);
                if (!validation.IsValid)
                {
                    return Results.ValidationProblem(validation.ToDictionary());
                }

                var response = await sender.Send(command, cancellationToken);
                return Results.Created($"/api/routes/{response.Id}", response);
            });

        group.MapPost("/{routeId:guid}/recalculate", async (
                Guid routeId,
                RecalculateRouteRequest request,
                IValidator<RecalculateRouteCommand> validator,
                ISender sender,
                CancellationToken cancellationToken) =>
            {
                var command = new RecalculateRouteCommand(routeId, request.IncidentId);
                var validation = await validator.ValidateAsync(command, cancellationToken);
                if (!validation.IsValid)
                {
                    return Results.ValidationProblem(validation.ToDictionary());
                }

                var response = await sender.Send(command, cancellationToken);
                return Results.Ok(response);
            });

        return endpoints;
    }
}

public sealed record CreateRouteRequest(
    AddressDto Origin,
    AddressDto Destination,
    decimal EstimatedDistanceKm,
    DateTimeOffset EstimatedDeliveryTime);

public sealed record RecalculateRouteRequest(Guid IncidentId);
