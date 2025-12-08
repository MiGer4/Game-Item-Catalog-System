using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using Microsoft.AspNetCore.Mvc;
using GameItems.Controllers;
using GameItems.Data;
using GameItems.Models;
using Microsoft.EntityFrameworkCore;

// Async-query helpers and MockDbSet extensions removed — tests use InMemory DbContext now.
public class ItemControllerTests
{
    private readonly List<Item> _items = new List<Item>
    {
        new Item { Id = 1, Name = "Test Sword", RarityId = 1, Description = "Test desc 1", Rarity = new Rarity { Id = 1, Name = "Common", Color = "#cccccc" } },
        new Item { Id = 2, Name = "Test Shield", RarityId = 2, Description = "Test desc 2", Rarity = new Rarity { Id = 2, Name = "Rare", Color = "#0077ff" } }
    };

    [Fact]
    public async Task Index_ReturnsAViewResult_WithListOfItems()
    {
        var options = new DbContextOptionsBuilder<GameItemContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        using (var context = new GameItemContext(options))
        {
            // seed rarities and items
            context.Rarities.AddRange(new Rarity { Id = 1, Name = "Common", Color = "#cccccc" },
                                        new Rarity { Id = 2, Name = "Rare", Color = "#0077ff" });
            var itemsForSeed = _items.Select(i => new Item
            {
                Id = i.Id,
                Name = i.Name,
                RarityId = i.RarityId,
                Description = i.Description,
                Gold = i.Gold
            }).ToList();
            context.Items.AddRange(itemsForSeed);
            await context.SaveChangesAsync();

            var controller = new ItemController(context);

            var result = await controller.Index();

            var viewResult = Assert.IsType<ViewResult>(result);

            var model = Assert.IsAssignableFrom<IEnumerable<Item>>(viewResult.ViewData.Model);

            Assert.Equal(2, model.Count());
            Assert.Equal("Test Sword", model.First().Name);
        }
    }

    [Fact]
    public async Task Details_ReturnsNotFound_WhenIdIsNull()
    {
        var options = new DbContextOptionsBuilder<GameItemContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        using (var context = new GameItemContext(options))
        {
            var controller = new ItemController(context);

            var result = await controller.Details(null);

            Assert.IsType<NotFoundResult>(result);
        }
    }

}