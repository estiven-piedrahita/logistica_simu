using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Logistics.Application.Common.Contracts;
using Logistics.Application.Common.Security;
using Logistics.Application.Features.Auth;
using Logistics.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Logistics.Infrastructure.Identity;

public sealed class AuthService : IAuthService
{
    private readonly UserManager<AppUser> _userManager;
    private readonly RoleManager<IdentityRole<Guid>> _roleManager;
    private readonly AppDbContext _dbContext;
    private readonly JwtSettings _jwtSettings;

    public AuthService(
        UserManager<AppUser> userManager,
        RoleManager<IdentityRole<Guid>> roleManager,
        AppDbContext dbContext,
        IOptions<JwtSettings> jwtOptions)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _dbContext = dbContext;
        _jwtSettings = jwtOptions.Value;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
    {
        var role = ApplicationRoles.Normalize(request.Role);
        if (!ApplicationRoles.IsSelfRegisterable(role))
        {
            throw new InvalidOperationException("Public registration only allows Customer or Driver roles.");
        }

        await EnsureRoleExistsAsync(role);

        var existingUser = await _userManager.FindByEmailAsync(request.Email);
        if (existingUser is not null)
        {
            throw new InvalidOperationException("A user with this email already exists.");
        }

        var user = new AppUser
        {
            Id = Guid.NewGuid(),
            UserName = request.Email.Trim().ToLowerInvariant(),
            Email = request.Email.Trim().ToLowerInvariant(),
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            EmailConfirmed = true
        };

        var result = await _userManager.CreateAsync(user, request.Password);
        ThrowIfIdentityFailed(result, "User registration failed.");

        result = await _userManager.AddToRoleAsync(user, role);
        ThrowIfIdentityFailed(result, "Role assignment failed.");

        return await CreateAuthResponseAsync(user, cancellationToken);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user is null || !await _userManager.CheckPasswordAsync(user, request.Password))
        {
            throw new UnauthorizedAccessException("Invalid email or password.");
        }

        return await CreateAuthResponseAsync(user, cancellationToken);
    }

    public async Task<AuthResponse> RefreshTokenAsync(RefreshTokenRequest request, CancellationToken cancellationToken = default)
    {
        var utcNow = DateTimeOffset.UtcNow;
        var tokenHash = HashToken(request.RefreshToken);

        var refreshToken = await _dbContext.RefreshTokens
            .Include(token => token.User)
            .SingleOrDefaultAsync(token => token.TokenHash == tokenHash, cancellationToken);

        if (refreshToken is null || !refreshToken.IsActive(utcNow))
        {
            throw new UnauthorizedAccessException("Refresh token is invalid or expired.");
        }

        var newRefreshToken = GenerateRefreshToken(refreshToken.UserId, utcNow);
        refreshToken.Revoke(utcNow, newRefreshToken.TokenHash);

        _dbContext.RefreshTokens.Add(newRefreshToken.Entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return await CreateAuthResponseAsync(refreshToken.User, newRefreshToken.RawToken, newRefreshToken.Entity, cancellationToken);
    }

    private async Task<AuthResponse> CreateAuthResponseAsync(
        AppUser user,
        CancellationToken cancellationToken)
    {
        var utcNow = DateTimeOffset.UtcNow;
        var refreshToken = GenerateRefreshToken(user.Id, utcNow);

        _dbContext.RefreshTokens.Add(refreshToken.Entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return await CreateAuthResponseAsync(user, refreshToken.RawToken, refreshToken.Entity, cancellationToken);
    }

    private async Task<AuthResponse> CreateAuthResponseAsync(
        AppUser user,
        string rawRefreshToken,
        RefreshToken refreshToken,
        CancellationToken cancellationToken)
    {
        var roles = await _userManager.GetRolesAsync(user);
        var accessTokenExpiresAt = DateTimeOffset.UtcNow.AddMinutes(_jwtSettings.AccessTokenMinutes);
        var accessToken = GenerateAccessToken(user, roles, accessTokenExpiresAt);

        return new AuthResponse(
            accessToken,
            rawRefreshToken,
            accessTokenExpiresAt,
            refreshToken.ExpiresAt,
            new AuthUserResponse(
                user.Id,
                user.Email ?? string.Empty,
                user.FirstName,
                user.LastName,
                roles.ToArray()));
    }

    private string GenerateAccessToken(AppUser user, IEnumerable<string> roles, DateTimeOffset expiresAt)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Email, user.Email ?? string.Empty),
            new(ClaimTypes.Name, user.Email ?? string.Empty)
        };

        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Secret));
        var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: claims,
            expires: expiresAt.UtcDateTime,
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private GeneratedRefreshToken GenerateRefreshToken(Guid userId, DateTimeOffset utcNow)
    {
        var rawToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        var tokenHash = HashToken(rawToken);
        var entity = new RefreshToken(
            Guid.NewGuid(),
            userId,
            tokenHash,
            utcNow.AddDays(_jwtSettings.RefreshTokenDays),
            utcNow);

        return new GeneratedRefreshToken(rawToken, tokenHash, entity);
    }

    private async Task EnsureRoleExistsAsync(string role)
    {
        if (await _roleManager.RoleExistsAsync(role))
        {
            return;
        }

        var result = await _roleManager.CreateAsync(new IdentityRole<Guid>(role));
        ThrowIfIdentityFailed(result, $"Role '{role}' could not be created.");
    }

    private static string HashToken(string token)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(token));
        return Convert.ToBase64String(hash);
    }

    private static void ThrowIfIdentityFailed(IdentityResult result, string message)
    {
        if (result.Succeeded)
        {
            return;
        }

        var errors = string.Join("; ", result.Errors.Select(error => error.Description));
        throw new InvalidOperationException($"{message} {errors}");
    }

    private sealed record GeneratedRefreshToken(string RawToken, string TokenHash, RefreshToken Entity);
}
