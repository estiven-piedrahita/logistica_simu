namespace Logistics.Domain.ValueObjects;

public sealed record LicensePlate
{
    private LicensePlate()
    {
        Value = string.Empty;
    }

    private LicensePlate(string value)
    {
        Value = value;
    }

    public string Value { get; private set; }

    public static LicensePlate Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("License plate cannot be empty.", nameof(value));
        }

        return new LicensePlate(value.Trim().ToUpperInvariant());
    }

    public override string ToString()
    {
        return Value;
    }
}
