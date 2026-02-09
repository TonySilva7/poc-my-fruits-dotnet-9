using FluentAssertions;
using MyFruits.Application.DTOs;
using MyFruits.Application.Validators;
using Xunit;

namespace MyFruits.UnitTests.Validators;

public class CreateCustomerRequestValidatorTests
{
    private readonly CreateCustomerRequestValidator _validator = new();

    [Fact]
    public void ShouldBeValid()
    {
        var result = _validator.Validate(new CreateCustomerRequest("Valid Name", "user@example.com"));
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void ShouldInvalidateEmail()
    {
        var result = _validator.Validate(new CreateCustomerRequest("Valid Name", "invalid"));
        result.IsValid.Should().BeFalse();
    }
}
