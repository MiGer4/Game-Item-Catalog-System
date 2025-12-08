using GameItems.Models;
using System.Linq;

namespace GameItems.Data
{
    public static class DbInitializer
    {
        public static void Initialize(GameItemContext context)
        {
            if (context.Rarities.Any())
            {
                return;
            }

            var rarities = new Rarity[]
            {
                new Rarity{Name="Common", Color="#ccccff"},
                new Rarity{Name="Rare", Color="#0077ff"},
                new Rarity{Name="Epic", Color="#aa00ff"},
                new Rarity{Name="Legendary", Color="#ffcc00"},
            };
            context.Rarities.AddRange(rarities);
            context.SaveChanges();

            var items = new Item[]
            {
                new Item{Name="Wooden Sword", Description="Simple training weapon", Gold=10, RarityId=rarities.Single(r => r.Name == "Common").Id},
                new Item{Name="Ancient Potion", Description="Restores health", Gold=150, RarityId=rarities.Single(r => r.Name == "Rare").Id},
            };
            context.Items.AddRange(items);
            context.SaveChanges();
        }
    }
}