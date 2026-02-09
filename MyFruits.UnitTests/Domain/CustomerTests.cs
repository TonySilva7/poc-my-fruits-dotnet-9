using FluentAssertions;
using MyFruits.Domain.Entities;
using MyFruits.Domain.Exceptions;
using MyFruits.Domain.ValueObjects;
using Xunit;

namespace MyFruits.UnitTests.Domain;

public class CustomerTests
{
    [Fact]
    public void Create_ShouldRaiseDomainEvent()
    {
        var customer = new Customer("Tony Stark", Email.From("tony@stark.com"));

        customer.DomainEvents.Should().NotBeEmpty();
    }

    [Fact]
    public void UpdateName_ShouldUpdateAndSetUpdatedAt()
    {
        var customer = new Customer("Old", Email.From("old@demo.com"));
        var previousUpdatedAt = customer.UpdatedAtUtc;

        customer.UpdateName("New Name");

        customer.Name.Should().Be("New Name");
        customer.UpdatedAtUtc.Should().BeAfter(previousUpdatedAt);
    }

    [Fact]
    public void UpdateEmail_ShouldThrowWhenNull()
    {
        var customer = new Customer("Name", Email.From("a@a.com"));

        var act = () => customer.UpdateEmail(null!);

        act.Should().Throw<DomainException>();
    }
}
