using FluentValidation;

namespace Logistics.Application.Features.Shipments.Commands.AssignVehicle;

public sealed class AssignVehicleCommandValidator : AbstractValidator<AssignVehicleCommand>
{
    public AssignVehicleCommandValidator()
    {
        RuleFor(command => command.ShipmentId).NotEmpty();
        RuleFor(command => command.VehicleId).NotEmpty();
    }
}
