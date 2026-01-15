using System;

namespace GildedRoseKata.Items;

public abstract class ItemStrategy
{
    public abstract Item Update(Item item);

    protected int CalculateDecreaseSellIn(int sellIn) => sellIn - 1;

    protected int CalculateIncreaseQuality(int quality, int amount = 1)
    {
        return Math.Min(50, quality + amount);
    }

    protected int CalculateDecreaseQuality(int quality, int amount = 1)
    {
        return Math.Max(0, quality - amount);
    }
}
