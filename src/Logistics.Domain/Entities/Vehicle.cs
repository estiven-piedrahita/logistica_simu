using Logistics.Domain.Common;
using Logistics.Domain.ValueObjects;

namespace Logistics.Domain.Entities;

public sealed class Vehicle : Entity
{
    private Vehicle()
    {
        LicensePlate = null!;
    }

    public Vehicle(Guid id, LicensePlate licensePlate, decimal capacityKg)
        : base(id)
    {
        if (capacityKg <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(capacityKg), "Vehicle capacity must be greater than zero.");
        }

        LicensePlate = licensePlate;
        CapacityKg = capacityKg;
        IsActive = true;
    }

    public LicensePlate LicensePlate { get; private set; }

    public decimal CapacityKg { get; private set; }

    public bool IsActive { get; private set; }

    public void Deactivate()
    {
        IsActive = false;
    }
}
