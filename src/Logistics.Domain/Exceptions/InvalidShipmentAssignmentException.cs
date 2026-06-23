namespace Logistics.Domain.Exceptions;

public sealed class InvalidShipmentAssignmentException : DomainException
{
    public InvalidShipmentAssignmentException(string message)
        : base(message)
    {
    }
}
