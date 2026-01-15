namespace GildedRoseKata.Extensions;

public static class ItemExtensions
{
    public static string ToDisplayString(this Item item)
    {
        return $"{item.Name}, {item.SellIn}, {item.Quality}";
    }
}
