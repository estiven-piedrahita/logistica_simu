using FluentValidation;
using Logistics.Application.Common.Security;
using Logistics.Application.Features.Reports.Queries.ExportShipmentsReport;
using MediatR;

namespace Logistics.Api.Endpoints;

public static class ReportEndpoints
{
    public static IEndpointRouteBuilder MapReportEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/reports")
            .WithTags("Reports")
            .RequireAuthorization(ApplicationRoles.Operator);

        group.MapGet("/shipments/export", async (
                DateTimeOffset? from,
                DateTimeOffset? to,
                Guid? driverId,
                Guid? vehicleId,
                Guid? customerId,
                IValidator<ExportShipmentsReportQuery> validator,
                ISender sender,
                CancellationToken cancellationToken) =>
            {
                var query = new ExportShipmentsReportQuery(from, to, driverId, vehicleId, customerId);
                var validation = await validator.ValidateAsync(query, cancellationToken);
                if (!validation.IsValid)
                {
                    return Results.ValidationProblem(validation.ToDictionary());
                }

                var report = await sender.Send(query, cancellationToken);

                return Results.File(report.Content, report.ContentType, report.FileName);
            });

        return endpoints;
    }
}
