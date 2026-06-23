using FluentValidation;

namespace Logistics.Application.Features.Reports.Queries.ExportShipmentsReport;

public sealed class ExportShipmentsReportQueryValidator : AbstractValidator<ExportShipmentsReportQuery>
{
    public ExportShipmentsReportQueryValidator()
    {
        RuleFor(query => query)
            .Must(query => !query.From.HasValue || !query.To.HasValue || query.From <= query.To)
            .WithMessage("'from' must be earlier than or equal to 'to'.");
    }
}
