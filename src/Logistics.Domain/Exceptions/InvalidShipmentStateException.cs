namespace Logistics.Domain.Exceptions;

public sealed class InvalidShipmentStateException : DomainException
{
    public InvalidShipmentStateException(string message)
        : base(message)
    {
    }
}
