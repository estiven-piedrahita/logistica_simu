using FluentValidation;

namespace Logistics.Application.Features.Routes.Commands.CreateRoute;

public sealed class CreateRouteCommandValidator : AbstractValidator<CreateRouteCommand>
{
    public CreateRouteCommandValidator()
    {
        RuleFor(command => command.Origin).NotNull();
        RuleFor(command => command.Destination).NotNull();
        RuleFor(command => command.EstimatedDistanceKm).GreaterThan(0);
        RuleFor(command => command.EstimatedDeliveryTime)
            .GreaterThan(_ => DateTimeOffset.UtcNow)
            .WithMessage("Estimated delivery time must be in the future.");
    }
}
