using FluentValidation;

namespace Logistics.Application.Features.Shipments.Commands.CreateShipment;

public sealed class CreateShipmentCommandValidator : AbstractValidator<CreateShipmentCommand>
{
    public CreateShipmentCommandValidator()
    {
        RuleFor(command => command.CustomerId).NotEmpty();
        RuleFor(command => command.Origin).NotNull();
        RuleFor(command => command.Destination).NotNull();
        RuleFor(command => command.DeliveryWindowEnd)
            .GreaterThan(command => command.DeliveryWindowStart);
        RuleFor(command => command.WeightKg)
            .GreaterThan(0);
    }
}
