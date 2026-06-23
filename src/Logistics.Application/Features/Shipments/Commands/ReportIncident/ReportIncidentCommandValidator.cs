using FluentValidation;

namespace Logistics.Application.Features.Shipments.Commands.ReportIncident;

public sealed class ReportIncidentCommandValidator : AbstractValidator<ReportIncidentCommand>
{
    public ReportIncidentCommandValidator()
    {
        RuleFor(command => command.ShipmentId).NotEmpty();
        RuleFor(command => command.ReporterUserId).NotEmpty();
        RuleFor(command => command.Type).IsInEnum();
        RuleFor(command => command.Severity).IsInEnum();
        RuleFor(command => command.Description).NotEmpty().MaximumLength(2000);
    }
}
