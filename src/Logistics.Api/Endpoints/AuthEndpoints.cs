using FluentValidation;
using Logistics.Application.Common.Contracts;
using Logistics.Application.Features.Auth;

namespace Logistics.Api.Endpoints;

public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/auth")
            .WithTags("Authentication");

        group.MapPost("/register", async (
                RegisterRequest request,
                IValidator<RegisterRequest> validator,
                IAuthService authService,
                CancellationToken cancellationToken) =>
            {
                var validation = await validator.ValidateAsync(request, cancellationToken);
                if (!validation.IsValid)
                {
                    return Results.ValidationProblem(validation.ToDictionary());
                }

                var response = await authService.RegisterAsync(request, cancellationToken);
                return Results.Created($"/api/users/{response.User.Id}", response);
            })
            .AllowAnonymous();

        group.MapPost("/login", async (
                LoginRequest request,
                IValidator<LoginRequest> validator,
                IAuthService authService,
                CancellationToken cancellationToken) =>
            {
                var validation = await validator.ValidateAsync(request, cancellationToken);
                if (!validation.IsValid)
                {
                    return Results.ValidationProblem(validation.ToDictionary());
                }

                var response = await authService.LoginAsync(request, cancellationToken);
                return Results.Ok(response);
            })
            .AllowAnonymous();

        group.MapPost("/refresh", async (
                RefreshTokenRequest request,
                IValidator<RefreshTokenRequest> validator,
                IAuthService authService,
                CancellationToken cancellationToken) =>
            {
                var validation = await validator.ValidateAsync(request, cancellationToken);
                if (!validation.IsValid)
                {
                    return Results.ValidationProblem(validation.ToDictionary());
                }

                var response = await authService.RefreshTokenAsync(request, cancellationToken);
                return Results.Ok(response);
            })
            .AllowAnonymous();

        return endpoints;
    }
}
