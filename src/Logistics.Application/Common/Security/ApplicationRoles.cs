namespace Logistics.Application.Common.Security;

public static class ApplicationRoles
{
    public const string Customer = "Customer";
    public const string Driver = "Driver";
    public const string Operator = "Operator";
    public const string Admin = "Admin";

    public static readonly string[] All =
    [
        Customer,
        Driver,
        Operator,
        Admin
    ];

    public static readonly string[] SelfRegisterable =
    [
        Customer,
        Driver
    ];

    public static bool IsValid(string role)
    {
        return All.Contains(role, StringComparer.OrdinalIgnoreCase);
    }

    public static bool IsSelfRegisterable(string role)
    {
        return SelfRegisterable.Contains(role, StringComparer.OrdinalIgnoreCase);
    }

    public static string Normalize(string role)
    {
        return All.FirstOrDefault(validRole => string.Equals(validRole, role, StringComparison.OrdinalIgnoreCase))
            ?? throw new ArgumentException("Role is invalid.", nameof(role));
    }
}
