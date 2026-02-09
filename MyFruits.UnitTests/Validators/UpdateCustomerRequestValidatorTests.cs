using FluentAssertions;
using MyFruits.Application.DTOs;
using MyFruits.Application.Validators;
using Xunit;

namespace MyFruits.UnitTests.Validators;

public class UpdateCustomerRequestValidatorTests
{
    private readonly UpdateCustomerRequestValidator _validator = new();

    [Fact]
    public void ShouldRequireId()
    {
        var result = _validator.Validate(new UpdateCustomerRequest(Guid.Empty, "Name", "test@example.com"));
        result.IsValid.Should().BeFalse();
    }
}
