namespace GameItems.Models;

public class Item
{
    public int Id { get; set; }
    public int RarityId { get; set; }
    public required string Name { get; set; }
    public required string Description { get; set; }
    public int Gold { get; set; }

    public Rarity? Rarity { get; set; }
}
