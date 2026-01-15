using System.Collections.Generic;
using System.Net.Http.Json;
using System.Threading.Tasks;
using GildedRoseKata;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace GildedRoseTests;

public class ApiTest : IClassFixture<WebApplicationFactory<global::Program>>
{
    private readonly WebApplicationFactory<global::Program> _factory;

    public ApiTest(WebApplicationFactory<global::Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task PostSimulate_ReturnsCorrectState()
    {
        // Arrange
        var client = _factory.CreateClient();
        var request = new
        {
            Items = new List<Item> { new Item { Name = "Standard Item", SellIn = 10, Quality = 20 } },
            Days = 1
        };

        // Act
        var response = await client.PostAsJsonAsync("/api/simulate", request);
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<List<Item>>();

        // Assert
        Assert.NotNull(result);
        Assert.Single(result);
        Assert.Equal(9, result[0].SellIn);
        Assert.Equal(19, result[0].Quality);
    }
}
