using FluentValidation;
using Logistics.Application.Features.Shipments.Validation;
using Logistics.Domain.Enums;

namespace Logistics.Application.Features.Shipments.Commands.UpdateShipmentStatus;

public sealed class UpdateShipmentStatusCommandValidator : AbstractValidator<UpdateShipmentStatusCommand>
{
    public UpdateShipmentStatusCommandValidator()
    {
        RuleFor(command => command.ShipmentId).NotEmpty();
        RuleFor(command => command.ResponsibleUserId).NotEmpty();
        RuleFor(command => command.Status)
            .Must(status => status is ShipmentStatus.InTransit or ShipmentStatus.Delivered or ShipmentStatus.Cancelled or ShipmentStatus.PendingReview)
            .WithMessage("Only InTransit, Delivered, Cancelled, or PendingReview status updates are supported.");

        When(command => command.Status == ShipmentStatus.Delivered, () =>
        {
            RuleFor(command => command.EvidenceFileUrl)
                .NotEmpty()
                .MaximumLength(2048)
                .Must(EvidenceImageUrlValidator.IsValid)
                .WithMessage("Evidence image URL must be an HTTPS URL ending with .jpg, .jpeg, .png, or .webp from a public host.");
            RuleFor(command => command.EvidenceLatitude).NotNull();
            RuleFor(command => command.EvidenceLongitude).NotNull();
        });

        RuleFor(command => command.EvidenceLatitude)
            .InclusiveBetween(-90, 90)
            .When(command => command.EvidenceLatitude.HasValue);
        RuleFor(command => command.EvidenceLongitude)
            .InclusiveBetween(-180, 180)
            .When(command => command.EvidenceLongitude.HasValue);
        RuleFor(command => command.EvidenceNotes).MaximumLength(1000);

        When(command => command.Status == ShipmentStatus.PendingReview, () =>
        {
            RuleFor(command => command.IncidentType).NotNull();
            RuleFor(command => command.IncidentDescription).NotEmpty().MaximumLength(2000);
            RuleFor(command => command.IncidentSeverity).NotNull();
        });
    }
}
