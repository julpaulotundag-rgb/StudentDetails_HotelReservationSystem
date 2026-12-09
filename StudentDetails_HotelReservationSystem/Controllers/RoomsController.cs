using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentDetails_HotelReservationSystem.Data;
using StudentDetails_HotelReservationSystem.Models;

namespace StudentDetails_HotelReservationSystem.Controllers;

// Room management (SRS 4.3). Everyone logged in can view; only the Administrator can change.
public class RoomsController : Controller
{
    private readonly AppDbContext _db;
    public RoomsController(AppDbContext db) { _db = db; }

    // RMT-5: rooms with type, rate, and status.
    public async Task<IActionResult> Index()
    {
        var rooms = await _db.Rooms.Include(r => r.RoomType).OrderBy(r => r.RoomNumber).ToListAsync();
        return View(rooms);
    }

    // Fills the drop-down lists of the form (ViewBag is taught in the lecture).
    private async Task LoadListsAsync(int? roomTypeId = null, string? status = null)
    {
        var types = await _db.RoomTypes.OrderBy(t => t.Name).ToListAsync();
        ViewBag.RoomTypes = new SelectList(types, "RoomTypeId", "Name", roomTypeId);
        ViewBag.Statuses = new SelectList(RoomStatuses.All, status);
    }

    [Authorize(Roles = UserRoles.Administrator)]
    public async Task<IActionResult> Create()
    {
        await LoadListsAsync();
        return View(new Room());
    }

    [Authorize(Roles = UserRoles.Administrator)]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("RoomNumber,RoomTypeId,Status")] Room room)
    {
        // RMT-3: unique room number.
        if (await _db.Rooms.AnyAsync(r => r.RoomNumber == room.RoomNumber))
            ModelState.AddModelError(nameof(room.RoomNumber), "This room number already exists.");
        if (!ModelState.IsValid)
        {
            await LoadListsAsync(room.RoomTypeId, room.Status);
            return View(room);
        }

        _db.Rooms.Add(room);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Room added.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = UserRoles.Administrator)]
    public async Task<IActionResult> Edit(int id)
    {
        var room = await _db.Rooms.FindAsync(id);
        if (room == null) return NotFound();
        await LoadListsAsync(room.RoomTypeId, room.Status);
        return View(room);
    }

    [Authorize(Roles = UserRoles.Administrator)]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("RoomId,RoomNumber,RoomTypeId,Status")] Room room)
    {
        if (id != room.RoomId) return NotFound();
        if (await _db.Rooms.AnyAsync(r => r.RoomNumber == room.RoomNumber && r.RoomId != id))
            ModelState.AddModelError(nameof(room.RoomNumber), "This room number already exists.");
        if (!ModelState.IsValid)
        {
            await LoadListsAsync(room.RoomTypeId, room.Status);
            return View(room);
        }

        _db.Update(room);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Room updated.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = UserRoles.Administrator)]
    public async Task<IActionResult> Delete(int id)
    {
        var room = await _db.Rooms.Include(r => r.RoomType).FirstOrDefaultAsync(r => r.RoomId == id);
        if (room == null) return NotFound();
        ViewBag.HasReservations = await _db.Reservations.AnyAsync(r => r.RoomId == id);
        return View(room);
    }

    [Authorize(Roles = UserRoles.Administrator)]
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var room = await _db.Rooms.FindAsync(id);
        if (room == null) return NotFound();

        // RMT-6 / BR-11: a room used in reservations cannot be deleted.
        if (await _db.Reservations.AnyAsync(r => r.RoomId == id))
        {
            TempData["Error"] = "This room is used in reservations and cannot be deleted.";
            return RedirectToAction(nameof(Index));
        }

        _db.Rooms.Remove(room);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Room deleted.";
        return RedirectToAction(nameof(Index));
    }
}
