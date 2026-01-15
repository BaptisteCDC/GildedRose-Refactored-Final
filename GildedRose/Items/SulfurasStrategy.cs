namespace GildedRoseKata.Items;

public class SulfurasStrategy : ItemStrategy
{
    public override Item Update(Item item)
    {
        return new Item
        {
            Name = item.Name,
            SellIn = item.SellIn,
            Quality = item.Quality
        };
    }
}
