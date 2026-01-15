namespace GildedRoseKata.Items;

public static class ItemStrategyFactory
{
    public static ItemStrategy Create(Item item)
    {
        return item.Name switch
        {
            "Aged Brie" => new AgedBrieStrategy(),
            "Backstage passes to a TAFKAL80ETC concert" => new BackstagePassStrategy(),
            "Sulfuras, Hand of Ragnaros" => new SulfurasStrategy(),
            "Conjured Mana Cake" => new ConjuredItemStrategy(),
            _ => new StandardItemStrategy()
        };
    }
}
