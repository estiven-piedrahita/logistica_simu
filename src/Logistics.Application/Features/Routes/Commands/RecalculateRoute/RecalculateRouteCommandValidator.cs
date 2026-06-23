using FluentValidation;

namespace Logistics.Application.Features.Routes.Commands.RecalculateRoute;

public sealed class RecalculateRouteCommandValidator : AbstractValidator<RecalculateRouteCommand>
{
    public RecalculateRouteCommandValidator()
    {
        RuleFor(command => command.RouteId).NotEmpty();
        RuleFor(command => command.IncidentId)
            .NotEmpty()
            .WithMessage("Incident is required to recalculate a route.");
    }
}
