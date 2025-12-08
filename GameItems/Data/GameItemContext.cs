using GameItems.Models;
using Microsoft.EntityFrameworkCore;

namespace GameItems.Data
{
    public class GameItemContext : DbContext
    {
        public GameItemContext(DbContextOptions<GameItemContext> options)
            : base(options)
        { }
        
        public DbSet<Item> Items {get; set;}
        public DbSet<Rarity> Rarities {get; set;}
    }
}