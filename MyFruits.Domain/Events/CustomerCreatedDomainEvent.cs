using MyFruits.Domain.Entities;

namespace MyFruits.Domain.Events;

public sealed class CustomerCreatedDomainEvent : DomainEvent
{
    public Customer Customer { get; }

    public CustomerCreatedDomainEvent(Customer customer)
    {
        Customer = customer;
    }
}
