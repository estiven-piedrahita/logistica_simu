using FluentValidation;
using Logistics.Application.Features.Shipments.Validation;

namespace Logistics.Application.Features.Shipments.Commands.UploadDeliveryEvidence;

public sealed class UploadDeliveryEvidenceCommandValidator : AbstractValidator<UploadDeliveryEvidenceCommand>
{
    public UploadDeliveryEvidenceCommandValidator()
    {
        RuleFor(command => command.ShipmentId).NotEmpty();
        RuleFor(command => command.ResponsibleUserId).NotEmpty();
        RuleFor(command => command.ImageUrl)
            .NotEmpty()
            .MaximumLength(2048)
            .Must(EvidenceImageUrlValidator.IsValid)
            .WithMessage("Evidence image URL must be an HTTPS URL ending with .jpg, .jpeg, .png, or .webp from a public host.");
        RuleFor(command => command.CapturedAt)
            .LessThanOrEqualTo(_ => DateTimeOffset.UtcNow.AddMinutes(5))
            .WithMessage("Evidence capture time cannot be in the future.");
        RuleFor(command => command.Latitude).InclusiveBetween(-90, 90);
        RuleFor(command => command.Longitude).InclusiveBetween(-180, 180);
        RuleFor(command => command.Notes).MaximumLength(1000);
    }
}
