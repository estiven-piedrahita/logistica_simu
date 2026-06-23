using FluentValidation;

namespace Logistics.Application.Features.Shipments.Commands.AssignDriver;

public sealed class AssignDriverCommandValidator : AbstractValidator<AssignDriverCommand>
{
    public AssignDriverCommandValidator()
    {
        RuleFor(command => command.ShipmentId).NotEmpty();
        RuleFor(command => command.ResponsibleUserId).NotEmpty();
        RuleFor(command => command.DriverId).NotEmpty();
        RuleFor(command => command.RouteId)
            .NotEmpty()
            .WithMessage("Route is required when assigning a driver.");
    }
}
