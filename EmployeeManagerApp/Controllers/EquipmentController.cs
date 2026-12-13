using EmployeeManagerApp.Data;
using EmployeeManagerApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagerApp.Controllers;

public class EquipmentController(ApplicationDbContext context) : Controller
{
    // GET: Equipment
    public async Task<IActionResult> Index()
    {
        var items = await context.Equipment
            .AsNoTracking()
            .OrderBy(e => e.ItemName)
            .ToListAsync();

        return View(items);
    }

    // GET: Equipment/Create
    public IActionResult Create() => View();

    // POST: Equipment/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("ItemName,Category,Price")] Equipment equipment)
    {
        if (!ModelState.IsValid)
            return View(equipment);

        context.Equipment.Add(equipment);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // GET: Equipment/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
            return NotFound();

        var equipment = await context.Equipment.FindAsync(id);
        return equipment is null ? NotFound() : View(equipment);
    }

    // POST: Equipment/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id, [Bind("Id,ItemName,Category,Price")] Equipment equipment)
    {
        if (id != equipment.Id)
            return NotFound();

        if (!ModelState.IsValid)
            return View(equipment);

        try
        {
            context.Equipment.Update(equipment);
            await context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await context.Equipment.AnyAsync(e => e.Id == id))
                return NotFound();

            throw;
        }

        return RedirectToAction(nameof(Index));
    }

    // GET: Equipment/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
            return NotFound();

        var equipment = await context.Equipment
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == id);

        return equipment is null ? NotFound() : View(equipment);
    }

    // POST: Equipment/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var equipment = await context.Equipment.FindAsync(id);

        if (equipment is not null)
        {
            context.Equipment.Remove(equipment);
            await context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }
}
