using System.Collections.Generic;
using System.IO;
using GildedRoseKata;
using GildedRoseKata.Simulator;
using Xunit;

namespace GildedRoseTests;

public class SimulatorTest
{
    [Fact]
    public void Run_ReturnsCorrectState()
    {
        var items = new List<Item> { new Item { Name = "Standard Item", SellIn = 10, Quality = 20 } };
        var simulator = new GildedRoseSimulator(items);
        
        var result = simulator.Run(1);
        
        Assert.Equal(9, result[0].SellIn);
        Assert.Equal(19, result[0].Quality);
    }

    [Fact]
    public void Run_LogsToTextWriter()
    {
        var items = new List<Item> { new Item { Name = "Standard Item", SellIn = 10, Quality = 20 } };
        using var sw = new StringWriter();
        var simulator = new GildedRoseSimulator(items, sw);
        
        simulator.Run(1);
        
        var output = sw.ToString();
        Assert.Contains("OMGHAI!", output);
        Assert.Contains("-------- day 0 --------", output);
        Assert.Contains("Standard Item, 10, 20", output);
    }
}
