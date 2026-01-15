using System;
using System.Collections.Generic;
using System.IO;
using GildedRoseKata.Extensions;

namespace GildedRoseKata.Simulator;

public class GildedRoseSimulator
{
    private readonly GildedRose _app;
    private readonly IList<Item> _items;
    private readonly TextWriter? _output;

    public GildedRoseSimulator(IList<Item> items, TextWriter? output = null)
    {
        _items = items;
        _output = output;
        _app = new GildedRose(items);
    }

    public IList<Item> Run(int days)
    {
        _output?.WriteLine("OMGHAI!");

        for (var i = 0; i < days; i++)
        {
            LogDay(i);
            _app.UpdateQuality();
        }

        return _items;
    }

    private void LogDay(int day)
    {
        if (_output == null) return;

        _output.WriteLine($"-------- day {day} --------");
        _output.WriteLine("name, sellIn, quality");
        foreach (var item in _items)
        {
            _output.WriteLine(item.ToDisplayString());
        }
        _output.WriteLine("");
    }
}
