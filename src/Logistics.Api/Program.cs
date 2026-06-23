using Logistics.Application;
using Logistics.Api.Middleware;
using Logistics.Api.Endpoints;
using Logistics.Application.Common.Security;
using Logistics.Infrastructure;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddProblemDetails();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme.",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });

});

var app = builder.Build();

app.UseMiddleware<GlobalExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapAuthEndpoints();
app.MapShipmentEndpoints();
app.MapRouteEndpoints();
app.MapReportEndpoints();
app.MapHealthChecks("/health");
app.MapGet("/api/admin/health", () => Results.Ok(new { status = "Admin access granted" }))
    .RequireAuthorization(ApplicationRoles.Admin)
    .WithTags("Authorization");

app.Run();
