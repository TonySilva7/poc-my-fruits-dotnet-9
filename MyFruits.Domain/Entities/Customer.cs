using MyFruits.Domain.Events;
using MyFruits.Domain.Exceptions;
using MyFruits.Domain.ValueObjects;

namespace MyFruits.Domain.Entities;

public class Customer
{
    private readonly List<DomainEvent> _domainEvents = new();

    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Name { get; private set; } = string.Empty;
    public Email Email { get; private set; } = Email.From("undefined@example.com");
    public DateTime CreatedAtUtc { get; private set; } = DateTime.UtcNow;
    public DateTime UpdatedAtUtc { get; private set; } = DateTime.UtcNow;

    protected Customer()
    {
    }

    public Customer(string name, Email email)
    {
        UpdateName(name);
        Email = email;
        CreatedAtUtc = DateTime.UtcNow;
        UpdatedAtUtc = CreatedAtUtc;

        AddDomainEvent(new CustomerCreatedDomainEvent(this));
    }

    public void UpdateEmail(Email email)
    {
        Email = email ?? throw new DomainException("Email cannot be null", "invalid_email");
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void UpdateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Customer name cannot be empty", "invalid_name");
        }

        Name = name.Trim();
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public IReadOnlyCollection<DomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    public void ClearDomainEvents() => _domainEvents.Clear();

    public void AddDomainEvent(DomainEvent domainEvent)
    {
        _domainEvents.Add(domainEvent);
    }
}
