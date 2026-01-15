namespace GildedRoseKata.Items;

public class StandardItemStrategy : ItemStrategy
{
    public override Item Update(Item item)
    {
        var nextSellIn = CalculateDecreaseSellIn(item.SellIn);
        var qualityDecrease = nextSellIn < 0 ? 2 : 1;
        var nextQuality = CalculateDecreaseQuality(item.Quality, qualityDecrease);

        return new Item
        {
            Name = item.Name,
            SellIn = nextSellIn,
            Quality = nextQuality
        };
    }
}
