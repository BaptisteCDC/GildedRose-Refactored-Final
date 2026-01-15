using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using GildedRoseKata;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Playwright;
using Microsoft.Playwright.Xunit;
using Xunit;

namespace GildedRose.Tests.E2E;

public class CustomWebApplicationFactory<TProgram> : WebApplicationFactory<TProgram> where TProgram : class
{
    private IHost? _host;

    public string ServerAddress
    {
        get
        {
            if (_host == null)
            {
                // Trigger host creation
                _ = CreateDefaultClient();
            }
            
            var addresses = _host?.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()?.Addresses;
            // Strictly pick HTTP to avoid certificate issues in E2E environments
            return addresses?.FirstOrDefault(a => a.StartsWith("http://")) ?? "http://localhost:5000";
        }
    }

    protected override IHost CreateHost(IHostBuilder builder)
    {
        var testHost = builder.Build();
        builder.ConfigureWebHost(webHostBuilder => 
        {
            // Force Kestrel to listen on HTTP only for E2E
            webHostBuilder.UseKestrel(options => options.ListenLocalhost(0)); 
        });
        _host = builder.Build();
        _host.Start();
        return testHost;
    }

    protected override void Dispose(bool disposing)
    {
        _host?.Dispose();
        base.Dispose(disposing);
    }
}

public class SimulationE2ETest : PageTest
{
    private readonly CustomWebApplicationFactory<global::Program> _factory;

    public SimulationE2ETest()
    {
        _factory = new CustomWebApplicationFactory<global::Program>();
    }

    [Fact]
    public async Task SimulationFlow_WorksCorrectly()
    {
        // Navigate to the app using strict HTTP address
        await Page.GotoAsync(_factory.ServerAddress);

        // Verify Title
        await Expect(Page.Locator("h1")).ToContainTextAsync("Gilded Rose Simulation");

        // Change days to 5
        await Page.Locator("#daysInput").FillAsync("5");

        // Click Simulate
        await Page.Locator("button").ClickAsync();

        // Verify result contains expected JSON values
        var resultText = await Page.Locator("#result").TextContentAsync();
        
        Assert.NotNull(resultText);
        Assert.Contains("\"name\": \"Aged Brie\"", resultText);
        Assert.Contains("\"quality\": 8", resultText);
    }
}
