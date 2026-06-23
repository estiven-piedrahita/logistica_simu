using Logistics.Domain.Common;
using Logistics.Domain.ValueObjects;

namespace Logistics.Domain.Entities;

public sealed class User : Entity
{
    private User()
    {
        Email = null!;
    }

    public User(Guid id, string firstName, string lastName, Email email)
        : base(id)
    {
        Rename(firstName, lastName);
        Email = email;
        IsActive = true;
    }

    public string FirstName { get; private set; } = string.Empty;

    public string LastName { get; private set; } = string.Empty;

    public Email Email { get; private set; }

    public bool IsActive { get; private set; }

    public string FullName => $"{FirstName} {LastName}";

    public void Rename(string firstName, string lastName)
    {
        if (string.IsNullOrWhiteSpace(firstName))
        {
            throw new ArgumentException("First name cannot be empty.", nameof(firstName));
        }

        if (string.IsNullOrWhiteSpace(lastName))
        {
            throw new ArgumentException("Last name cannot be empty.", nameof(lastName));
        }

        FirstName = firstName.Trim();
        LastName = lastName.Trim();
    }

    public void ChangeEmail(Email email)
    {
        Email = email;
    }

    public void Deactivate()
    {
        IsActive = false;
    }
}
