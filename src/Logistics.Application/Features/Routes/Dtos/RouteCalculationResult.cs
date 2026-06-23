namespace Logistics.Application.Features.Routes.Dtos;

public sealed record RouteCalculationResult(
    decimal EstimatedDistanceKm,
    DateTimeOffset EstimatedDeliveryTime,
    string Provider);
