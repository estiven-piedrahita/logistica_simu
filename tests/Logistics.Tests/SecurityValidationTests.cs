using Logistics.Application.Common.Security;
using Logistics.Application.Features.Auth;
using Logistics.Application.Features.Shipments.Commands.UpdateShipmentStatus;
using Logistics.Application.Features.Shipments.Commands.UploadDeliveryEvidence;
using Logistics.Domain.Enums;
using Xunit;

namespace Logistics.Tests;

public sealed class SecurityValidationTests
{
    [Theory]
    [InlineData("http://example.com/evidence.jpg")]
    [InlineData("https://localhost/evidence.jpg")]
    [InlineData("https://127.0.0.1/evidence.jpg")]
    [InlineData("https://10.0.0.5/evidence.jpg")]
    [InlineData("https://example.com/evidence.svg")]
    public void UploadDeliveryEvidenceValidator_RejectsUnsafeImageUrls(string imageUrl)
    {
        var validator = new UploadDeliveryEvidenceCommandValidator();
        var command = new UploadDeliveryEvidenceCommand(
            Guid.NewGuid(),
            Guid.NewGuid(),
            imageUrl,
            DateTimeOffset.UtcNow,
            4.7110m,
            -74.0721m,
            null);

        var result = validator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(UploadDeliveryEvidenceCommand.ImageUrl));
    }

    [Fact]
    public void UpdateShipmentStatusValidator_RequiresSecureEvidenceUrlForDeliveredStatus()
    {
        var validator = new UpdateShipmentStatusCommandValidator();
        var command = new UpdateShipmentStatusCommand(
            Guid.NewGuid(),
            Guid.NewGuid(),
            ShipmentStatus.Delivered,
            "https://example.com/evidence.png",
            4.7110m,
            -74.0721m);

        var result = validator.Validate(command);

        Assert.True(result.IsValid);
    }

    [Fact]
    public void RegisterRequestValidator_RejectsPrivilegedSelfRegistrationRole()
    {
        var validator = new RegisterRequestValidator();
        var request = new RegisterRequest(
            "user@example.com",
            "Password1",
            "Test",
            "User",
            ApplicationRoles.Admin);

        var result = validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(RegisterRequest.Role));
    }

    [Fact]
    public void ApplicationRolesNormalize_RejectsInvalidRoleWithControlledException()
    {
        var exception = Assert.Throws<ArgumentException>(() => ApplicationRoles.Normalize("SuperUser"));

        Assert.Equal("role", exception.ParamName);
        Assert.Contains("Role is invalid.", exception.Message, StringComparison.Ordinal);
    }
}
