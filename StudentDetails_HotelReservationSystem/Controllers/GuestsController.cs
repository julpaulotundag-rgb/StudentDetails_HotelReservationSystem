using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentDetails_HotelReservationSystem.Data;
using StudentDetails_HotelReservationSystem.Models;

namespace StudentDetails_HotelReservationSystem.Controllers;

// Guest management (SRS 4.2). Available to Receptionist and Administrator.
public class GuestsController : Controller
{
    private readonly AppDbContext _db;
    public GuestsController(AppDbContext db) { _db = db; }

    // GST-3: list of guests with search by name.
    public async Task<IActionResult> Index(string? search)
    {
        var query = _db.Guests.AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            string term = search.Trim();
            query = query.Where(g => g.FirstName.Contains(term) || g.LastName.Contains(term));
        }
        ViewBag.Search = search;
        return View(await query.OrderBy(g => g.LastName).ThenBy(g => g.FirstName).ToListAsync());
    }

    // GST-5: details with reservation history.
    public async Task<IActionResult> Details(int id)
    {
        var guest = await _db.Guests
            .Include(g => g.Reservations).ThenInclude(r => r.Room)
            .FirstOrDefaultAsync(g => g.GuestId == id);
        if (guest == null) return NotFound();
        return View(guest);
    }

    public IActionResult Create() => View(new Guest());

    // GST-1, GST-2: [Bind] lists the only fields accepted from the form.
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("FirstName,LastName,ContactNumber,Email,Address")] Guest guest)
    {
        if (!ModelState.IsValid) return View(guest);

        _db.Guests.Add(guest);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Guest added.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var guest = await _db.Guests.FindAsync(id);
        if (guest == null) return NotFound();
        return View(guest);
    }

    // GST-4
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("GuestId,FirstName,LastName,ContactNumber,Email,Address")] Guest guest)
    {
        if (id != guest.GuestId) return NotFound();
        if (!ModelState.IsValid) return View(guest);

        _db.Update(guest);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Guest updated.";
        return RedirectToAction(nameof(Index));
    }

    // Confirmation page before deleting (Administrator only). Shows how much will be removed.
    [Authorize(Roles = UserRoles.Administrator)]
    public async Task<IActionResult> Delete(int id)
    {
        var guest = await _db.Guests.FindAsync(id);
        if (guest == null) return NotFound();
        ViewBag.ReservationCount = await _db.Reservations.CountAsync(r => r.GuestId == id);
        ViewBag.PaymentCount = await _db.Payments.CountAsync(p => p.Reservation != null && p.Reservation.GuestId == id);
        return View(guest);
    }

    // Deletes the guest together with the reservations and payments of the guest.
    [Authorize(Roles = UserRoles.Administrator)]
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var guest = await _db.Guests.FindAsync(id);
        if (guest == null) return NotFound();

        var reservations = await _db.Reservations
            .Include(r => r.Payments)
            .Include(r => r.Room)
            .Where(r => r.GuestId == id)
            .ToListAsync();

        foreach (var r in reservations)
        {
            // A room of a guest who is still checked in becomes available again.
            if (r.Status == ReservationStatuses.CheckedIn && r.Room != null)
                r.Room.Status = RoomStatuses.Available;

            _db.Payments.RemoveRange(r.Payments);
        }
        _db.Reservations.RemoveRange(reservations);
        _db.Guests.Remove(guest);
        await _db.SaveChangesAsync();

        TempData["Success"] = "Guest deleted together with the reservations and payments of the guest.";
        return RedirectToAction(nameof(Index));
    }
}
