using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using MyFruits.Domain.Entities;
using MyFruits.Domain.ValueObjects;
using MyFruits.Infrastructure.Data.Contexts;
using MyFruits.Infrastructure.Repositories;
using Xunit;

namespace MyFruits.IntegrationTests;

public class InMemoryEfTests
{
    [Fact]
    public async Task Repository_ShouldWorkWithInMemory()
    {
        var options = new DbContextOptionsBuilder<SqlServerDbContext>()
            .UseInMemoryDatabase("inmemory-repo")
            .Options;

        await using var ctx = new SqlServerDbContext(options);
        var repo = new SqlServerCustomerRepository(ctx);

        var customer = new Customer("Name", Email.From("x@y.com"));
        await repo.AddAsync(customer);
        await ctx.SaveChangesAsync();

        var fetched = await repo.GetByIdAsync(customer.Id);
        fetched.Should().NotBeNull();
    }
}
