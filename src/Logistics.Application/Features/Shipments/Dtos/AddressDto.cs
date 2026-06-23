namespace Logistics.Application.Features.Shipments.Dtos;

public sealed record AddressDto(
    string Line1,
    string City,
    string State,
    string Country,
    string PostalCode);
