using AutoMapper;
using FluentAssertions;
using MyFruits.Application.DTOs;
using MyFruits.Application.Mappings;
using MyFruits.Domain.Entities;
using MyFruits.Domain.ValueObjects;
using Xunit;

namespace MyFruits.UnitTests.Mappings;

public class CustomerProfileTests
{
    private readonly IMapper _mapper;

    public CustomerProfileTests()
    {
        var configuration = new MapperConfiguration(cfg => cfg.AddProfile<CustomerProfile>());
        _mapper = configuration.CreateMapper();
    }

    [Fact]
    public void ShouldMapCustomerToDto()
    {
        var customer = new Customer("Name", Email.From("name@example.com"));

        var dto = _mapper.Map<CustomerDto>(customer);

        dto.Email.Should().Be(customer.Email.Address);
    }
}
