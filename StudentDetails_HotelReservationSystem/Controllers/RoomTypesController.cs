using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentDetails_HotelReservationSystem.Data;
using StudentDetails_HotelReservationSystem.Models;

namespace StudentDetails_HotelReservationSystem.Controllers;

// Room type management (SRS 4.3). Everyone logged in can view; only the Administrator can change (RMT-7, BR-12).
public class RoomTypesController : Controller
{
    private readonly AppDbContext _db;
    public RoomTypesController(AppDbContext db) { _db = db; }

    public async Task<IActionResult> Index()
    {
        return View(await _db.RoomTypes.Include(t => t.Rooms).OrderBy(t => t.Name).ToListAsync());
    }

    [Authorize(Roles = UserRoles.Administrator)]
    public IActionResult Create() => View(new RoomType());

    [Authorize(Roles = UserRoles.Administrator)]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,Description,Capacity,RatePerNight")] RoomType roomType)
    {
        if (await _db.RoomTypes.AnyAsync(t => t.Name == roomType.Name))
            ModelState.AddModelError(nameof(roomType.Name), "A room type with this name already exists.");
        if (!ModelState.IsValid) return View(roomType);

        _db.RoomTypes.Add(roomType);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Room type added.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = UserRoles.Administrator)]
    public async Task<IActionResult> Edit(int id)
    {
        var roomType = await _db.RoomTypes.FindAsync(id);
        if (roomType == null) return NotFound();
        return View(roomType);
    }

    [Authorize(Roles = UserRoles.Administrator)]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("RoomTypeId,Name,Description,Capacity,RatePerNight")] RoomType roomType)
    {
        if (id != roomType.RoomTypeId) return NotFound();
        if (await _db.RoomTypes.AnyAsync(t => t.Name == roomType.Name && t.RoomTypeId != id))
            ModelState.AddModelError(nameof(roomType.Name), "A room type with this name already exists.");
        if (!ModelState.IsValid) return View(roomType);

        _db.Update(roomType);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Room type updated.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = UserRoles.Administrator)]
    public async Task<IActionResult> Delete(int id)
    {
        var roomType = await _db.RoomTypes.FindAsync(id);
        if (roomType == null) return NotFound();
        ViewBag.RoomCount = await _db.Rooms.CountAsync(r => r.RoomTypeId == id);
        return View(roomType);
    }

    [Authorize(Roles = UserRoles.Administrator)]
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var roomType = await _db.RoomTypes.FindAsync(id);
        if (roomType == null) return NotFound();

        // RMT-6: a room type that has rooms cannot be deleted.
        if (await _db.Rooms.AnyAsync(r => r.RoomTypeId == id))
        {
            TempData["Error"] = "This room type is used by rooms and cannot be deleted.";
            return RedirectToAction(nameof(Index));
        }

        _db.RoomTypes.Remove(roomType);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Room type deleted.";
        return RedirectToAction(nameof(Index));
    }
}
