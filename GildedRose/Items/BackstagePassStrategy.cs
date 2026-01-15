namespace GildedRoseKata.Items;

public class BackstagePassStrategy : ItemStrategy
{
    public override Item Update(Item item)
    {
        var nextSellIn = CalculateDecreaseSellIn(item.SellIn);
        
        if (nextSellIn < 0)
        {
            return new Item { Name = item.Name, SellIn = nextSellIn, Quality = 0 };
        }

        var qualityIncrease = 1;
        if (item.SellIn < 11) qualityIncrease = 2;
        if (item.SellIn < 6) qualityIncrease = 3;

        return new Item
        {
            Name = item.Name,
            SellIn = nextSellIn,
            Quality = CalculateIncreaseQuality(item.Quality, qualityIncrease)
        };
    }
}
