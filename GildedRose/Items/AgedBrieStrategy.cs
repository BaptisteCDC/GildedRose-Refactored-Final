namespace GildedRoseKata.Items;

public class AgedBrieStrategy : ItemStrategy
{
    public override Item Update(Item item)
    {
        var nextSellIn = CalculateDecreaseSellIn(item.SellIn);
        var qualityIncrease = nextSellIn < 0 ? 2 : 1;
        var nextQuality = CalculateIncreaseQuality(item.Quality, qualityIncrease);

        return new Item
        {
            Name = item.Name,
            SellIn = nextSellIn,
            Quality = nextQuality
        };
    }
}
