using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentDetails_HotelReservationSystem.Data;
using StudentDetails_HotelReservationSystem.Models;
using StudentDetails_HotelReservationSystem.Services;

namespace StudentDetails_HotelReservationSystem.Controllers;

// Public page for clients: search free rooms and see the rates. No login needed.
[AllowAnonymous]
public class ClientController : Controller
{
    private readonly AppDbContext _db;
    public ClientController(AppDbContext db) { _db = db; }

    public async Task<IActionResult> Index(DateTime? checkIn, DateTime? checkOut, int guests = 1)
    {
        // Room types with their rooms, shown at the top of the page (rates and free rooms).
        ViewBag.RoomTypes = await _db.RoomTypes
            .Include(t => t.Rooms)
            .OrderBy(t => t.RatePerNight)
            .ToListAsync();

        ViewBag.CheckIn = checkIn?.ToString("yyyy-MM-dd");
        ViewBag.CheckOut = checkOut?.ToString("yyyy-MM-dd");
        ViewBag.Guests = guests;

        var none = new List<Room>();

        // First visit: show only the form.
        if (checkIn == null && checkOut == null) return View(none);

        if (checkIn == null || checkOut == null)
        {
            ViewBag.Error = "Please enter both the check-in and check-out dates.";
            return View(none);
        }
        if (checkIn.Value.Date < DateTime.Today)
        {
            ViewBag.Error = "Check-in date cannot be in the past.";
            return View(none);
        }
        if (checkOut.Value.Date <= checkIn.Value.Date)
        {
            ViewBag.Error = "Check-out date must be after the check-in date.";
            return View(none);
        }
        if (guests < 1)
        {
            ViewBag.Error = "Number of guests must be at least 1.";
            return View(none);
        }

        ViewBag.Searched = true;
        ViewBag.Nights = (checkOut.Value.Date - checkIn.Value.Date).Days;

        var rooms = await AvailabilityService.GetAvailableRoomsAsync(_db, checkIn.Value, checkOut.Value);
        rooms = rooms.Where(r => r.RoomType != null && r.RoomType.Capacity >= guests).ToList();
        return View(rooms);
    }
}
