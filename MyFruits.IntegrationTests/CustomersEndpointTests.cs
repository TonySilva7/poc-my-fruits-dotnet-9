using System.Net.Http.Json;
using FluentAssertions;
using MyFruits.Application.DTOs;
using Xunit;
using Xunit.Abstractions;

namespace MyFruits.IntegrationTests;

public class CustomersEndpointTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;
    private readonly ITestOutputHelper _output;

    public CustomersEndpointTests(CustomWebApplicationFactory factory, ITestOutputHelper output)
    {
        _client = factory.CreateClient();
        _output = output;
    }

    [Fact]
    public async Task GetCustomers_ShouldReturnSuccess()
    {
        var response = await _client.GetAsync("/api/v1/customers");
        var content = await response.Content.ReadAsStringAsync();
        _output.WriteLine(content);
        response.IsSuccessStatusCode.Should().BeTrue();
        var result = await response.Content.ReadFromJsonAsync<IEnumerable<CustomerDto>>();
        result.Should().NotBeNull();
    }
}
