namespace GameItems.Models;

public class Rarity
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Color { get; set; }

    public ICollection<Item> Items { get; set; } = new List<Item>();
}