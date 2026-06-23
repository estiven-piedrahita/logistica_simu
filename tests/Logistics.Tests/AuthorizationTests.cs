using Logistics.Application.Common.Security;
using Xunit;

namespace Logistics.Tests;

public sealed class AuthorizationTests
{
    [Theory]
    [InlineData("MapPost(\"/\"", ApplicationRoles.Customer)]
    [InlineData("MapGet(\"/my\"", ApplicationRoles.Customer)]
    [InlineData("MapPost(\"/{shipmentId:guid}/assign-driver\"", ApplicationRoles.Operator)]
    [InlineData("MapPost(\"/{shipmentId:guid}/assign-vehicle\"", ApplicationRoles.Operator)]
    [InlineData("MapPatch(\"/{shipmentId:guid}/status\"", ApplicationRoles.Operator)]
    [InlineData("MapPost(\"/{shipmentId:guid}/delivery-evidence\"", ApplicationRoles.Driver)]
    [InlineData("MapPost(\"/{shipmentId:guid}/incidents\"", ApplicationRoles.Driver)]
    public void ShipmentEndpoints_RequireExpectedAuthorizationPolicy(string mappingExpression, string expectedPolicy)
    {
        var source = ReadSourceFile("ShipmentEndpoints.cs");
        var mappingIndex = source.IndexOf(mappingExpression, StringComparison.Ordinal);

        Assert.True(mappingIndex >= 0, $"Could not find endpoint mapping '{mappingExpression}'.");
        var endpointBlock = source[mappingIndex..Math.Min(source.Length, mappingIndex + 1_500)];

        Assert.Contains($".RequireAuthorization(ApplicationRoles.{expectedPolicy})", endpointBlock, StringComparison.Ordinal);
    }

    [Fact]
    public void ReportExportEndpoint_RequiresOperatorAuthorizationPolicy()
    {
        var source = ReadSourceFile("ReportEndpoints.cs");

        Assert.Contains("MapGet(\"/shipments/export\"", source, StringComparison.Ordinal);
        Assert.Contains($".RequireAuthorization(ApplicationRoles.{ApplicationRoles.Operator})", source, StringComparison.Ordinal);
    }

    private static string ReadSourceFile(string fileName)
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);

        while (directory is not null)
        {
            var path = Path.Combine(directory.FullName, "src", "Logistics.Api", "Endpoints", fileName);

            if (File.Exists(path))
            {
                return File.ReadAllText(path);
            }

            directory = directory.Parent;
        }

        throw new FileNotFoundException($"Could not locate {fileName} from {AppContext.BaseDirectory}.");
    }
}
