using System;
using GildedRoseKata.Inventory;
using GildedRoseKata.Simulator;

namespace GildedRoseKata.ConsoleApp;

public class Program
{
    public static void Main(string[] args)
    {
        var items = InventoryProvider.GetStandardInventory();
        var simulator = new GildedRoseSimulator(items, Console.Out);

        var days = CalculateDays(args);
        simulator.Run(days);
    }

    private static int CalculateDays(string[] args)
    {
        if (args.Length > 0 && int.TryParse(args[0], out var parsedDays))
        {
            return parsedDays + 1;
        }
        return 2;
    }
}