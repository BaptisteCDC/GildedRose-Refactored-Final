using System.Collections.Generic;
using GildedRoseKata;
using Xunit;

namespace GildedRoseTests;

public class GildedRoseTest
{
    private Item UpdateQuality(Item item)
    {
        var items = new List<Item> { item };
        var app = new GildedRose(items);
        app.UpdateQuality();
        return items[0];
    }

    [Fact]
    public void UpdateQuality_StandardItem_DecaysCorrectly()
    {
        var item = new Item { Name = "Standard Item", SellIn = 10, Quality = 20 };
        item = UpdateQuality(item);
        Assert.Equal(9, item.SellIn);
        Assert.Equal(19, item.Quality);
    }

    [Fact]
    public void UpdateQuality_StandardItem_DecaysTwiceAsFastAfterSellIn()
    {
        var item = new Item { Name = "Standard Item", SellIn = 0, Quality = 20 };
        item = UpdateQuality(item);
        Assert.Equal(-1, item.SellIn);
        Assert.Equal(18, item.Quality);
    }

    [Fact]
    public void UpdateQuality_StandardItem_QualityIsNeverNegative()
    {
        var item = new Item { Name = "Standard Item", SellIn = 10, Quality = 0 };
        item = UpdateQuality(item);
        Assert.Equal(0, item.Quality);
    }

    [Fact]
    public void UpdateQuality_AgedBrie_IncreasesQuality()
    {
        var item = new Item { Name = "Aged Brie", SellIn = 10, Quality = 20 };
        item = UpdateQuality(item);
        Assert.Equal(21, item.Quality);
    }

    [Fact]
    public void UpdateQuality_AgedBrie_QualityDoesNotExceedFifty()
    {
        var item = new Item { Name = "Aged Brie", SellIn = 10, Quality = 50 };
        item = UpdateQuality(item);
        Assert.Equal(50, item.Quality);
    }

    [Fact]
    public void UpdateQuality_AgedBrie_IncreasesQualityTwiceAsFastAfterSellIn()
    {
        var item = new Item { Name = "Aged Brie", SellIn = 0, Quality = 20 };
        item = UpdateQuality(item);
        Assert.Equal(22, item.Quality);
    }

    [Fact]
    public void UpdateQuality_Sulfuras_NeverChanges()
    {
        var item = new Item { Name = "Sulfuras, Hand of Ragnaros", SellIn = 10, Quality = 80 };
        item = UpdateQuality(item);
        Assert.Equal(10, item.SellIn);
        Assert.Equal(80, item.Quality);
    }

    [Theory]
    [InlineData(11, 21)]
    [InlineData(10, 22)]
    [InlineData(6, 22)]
    [InlineData(5, 23)]
    [InlineData(1, 23)]
    public void UpdateQuality_BackstagePass_IncreasesQualityCorrectly(int sellIn, int expectedQuality)
    {
        var item = new Item { Name = "Backstage passes to a TAFKAL80ETC concert", SellIn = sellIn, Quality = 20 };
        item = UpdateQuality(item);
        Assert.Equal(expectedQuality, item.Quality);
    }

    [Fact]
    public void UpdateQuality_BackstagePass_QualityDropsToZeroAfterSellIn()
    {
        var item = new Item { Name = "Backstage passes to a TAFKAL80ETC concert", SellIn = 0, Quality = 20 };
        item = UpdateQuality(item);
        Assert.Equal(0, item.Quality);
    }

    [Fact]
    public void UpdateQuality_BackstagePass_QualityDoesNotExceedFifty()
    {
        var item = new Item { Name = "Backstage passes to a TAFKAL80ETC concert", SellIn = 5, Quality = 49 };
        item = UpdateQuality(item);
        Assert.Equal(50, item.Quality);
    }

    [Fact]
    public void UpdateQuality_ConjuredItem_CurrentlyBehavesLikeStandardItem()
    {
        var item = new Item { Name = "Conjured Mana Cake", SellIn = 3, Quality = 6 };
        item = UpdateQuality(item);
        Assert.Equal(2, item.SellIn);
        Assert.Equal(5, item.Quality);
    }
}