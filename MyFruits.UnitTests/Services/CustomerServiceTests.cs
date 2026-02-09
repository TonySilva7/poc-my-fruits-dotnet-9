using AutoMapper;
using FluentAssertions;
using MyFruits.Application.DTOs;
using MyFruits.Application.Exceptions;
using MyFruits.Application.Mappings;
using MyFruits.Application.Services;
using MyFruits.Domain.Entities;
using MyFruits.Domain.Repositories;
using MyFruits.Domain.ValueObjects;
using NSubstitute;
using Xunit;

namespace MyFruits.UnitTests.Services;

public class CustomerServiceTests
{
    private readonly ICustomerRepository _customerRepo = Substitute.For<ICustomerRepository>();
    private readonly IUnitOfWork _uow = Substitute.For<IUnitOfWork>();
    private readonly IMapper _mapper;
    private readonly CustomerService _service;

    public CustomerServiceTests()
    {
        var config = new MapperConfiguration(cfg => cfg.AddProfile<CustomerProfile>());
        _mapper = config.CreateMapper();
        _service = new CustomerService(_customerRepo, _uow, _mapper);
    }

    [Fact]
    public async Task Create_ShouldPersistAndReturnDto()
    {
        _customerRepo.ExistsByEmailAsync(Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns(false);

        var dto = await _service.CreateAsync(new CreateCustomerRequest("Name", "a@a.com"));

        await _customerRepo.Received(1).AddAsync(Arg.Any<Customer>(), Arg.Any<CancellationToken>());
        await _uow.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        dto.Email.Should().Be("a@a.com");
    }

    [Fact]
    public async Task Create_ShouldThrowWhenEmailExists()
    {
        _customerRepo.ExistsByEmailAsync(Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns(true);

        var act = () => _service.CreateAsync(new CreateCustomerRequest("Name", "dup@dup.com"));

        await act.Should().ThrowAsync<ValidationException>();
    }

    [Fact]
    public async Task Update_ShouldThrowWhenNotFound()
    {
        _customerRepo.GetByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>())
            .Returns((Customer?)null);

        var act = () => _service.UpdateAsync(new UpdateCustomerRequest(Guid.NewGuid(), "Name", "a@a.com"));

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
