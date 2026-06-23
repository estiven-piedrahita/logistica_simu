namespace Logistics.Domain.ValueObjects;

public sealed record Address(
    string Line1,
    string City,
    string State,
    string Country,
    string PostalCode)
{
    public static Address Create(
        string line1,
        string city,
        string state,
        string country,
        string postalCode)
    {
        if (string.IsNullOrWhiteSpace(line1))
        {
            throw new ArgumentException("Address line cannot be empty.", nameof(line1));
        }

        if (string.IsNullOrWhiteSpace(city))
        {
            throw new ArgumentException("City cannot be empty.", nameof(city));
        }

        if (string.IsNullOrWhiteSpace(country))
        {
            throw new ArgumentException("Country cannot be empty.", nameof(country));
        }

        return new Address(
            line1.Trim(),
            city.Trim(),
            state.Trim(),
            country.Trim(),
            postalCode.Trim());
    }
}
