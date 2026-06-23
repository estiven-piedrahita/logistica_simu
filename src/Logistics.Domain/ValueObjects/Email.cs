using System.Text.RegularExpressions;

namespace Logistics.Domain.ValueObjects;

public sealed partial record Email
{
    private Email(string value)
    {
        Value = value;
    }

    public string Value { get; }

    public static Email Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || !EmailRegex().IsMatch(value))
        {
            throw new ArgumentException("Email is not valid.", nameof(value));
        }

        return new Email(value.Trim().ToLowerInvariant());
    }

    public override string ToString()
    {
        return Value;
    }

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
    private static partial Regex EmailRegex();
}
