using GildedRoseKata;
using GildedRoseKata.Simulator;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/api", () => "Gilded Rose Simulation API");

app.MapPost("/api/simulate", ([FromBody] SimulationRequest request) =>
{
    var simulator = new GildedRoseSimulator(request.Items);
    var result = simulator.Run(request.Days);
    return Results.Ok(result);
});

app.Run();

public record SimulationRequest(List<Item> Items, int Days);

public partial class Program { }
