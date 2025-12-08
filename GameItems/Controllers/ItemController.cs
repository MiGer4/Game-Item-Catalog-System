using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GameItems.Data;
using GameItems.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GameItems.Controllers
{
    public class ItemController : Controller
    {
        private readonly GameItemContext _context;

        public ItemController(GameItemContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var items = await _context.Items.Include(i => i.Rarity).ToListAsync();

            return View(items);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var item = await _context.Items.Include(i => i.Rarity).FirstOrDefaultAsync(m => m.Id == id);

            if (item == null)
            {
                return NotFound();
            }

            return View(item);
        }

        public async Task<IActionResult> Create()
        {
            var rarities = await _context.Rarities.ToListAsync();
            ViewBag.RarityId = new SelectList(rarities, "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,RarityId,Name,Description,Gold")] Item item)
        {
            if (ModelState.IsValid)
            {
                _context.Add(item);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            var rarities = await _context.Rarities.ToListAsync();
            ViewBag.RarityId = new SelectList(rarities, "Id", "Name", item.RarityId);

            return View(item);
        }

        public async Task<IActionResult> Edit(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var item = await _context.Items.FindAsync(id);
            if (item == null)
            {
                return NotFound();
            }

            var rarities = await _context.Rarities.ToListAsync();
            ViewBag.RarityId = new SelectList(rarities, "Id", "Name", item.RarityId);

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,RarityId,Name,Description,Gold")] Item item)
        {
            if (id != item.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(item);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Items.Any(e => e.Id == item.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Details), new { id = item.Id });
            }
            var rarities = await _context.Rarities.ToListAsync();
            ViewBag.RarityId = new SelectList(rarities, "Id", "Name", item.RarityId);

            return View(item);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var item = await _context.Items
                .Include(i => i.Rarity)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (item == null)
            {
                return NotFound();
            }

            return View(item);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var item = await _context.Items.FindAsync(id);
            if (item != null)
            {
                _context.Items.Remove(item);
            }
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

    }
}