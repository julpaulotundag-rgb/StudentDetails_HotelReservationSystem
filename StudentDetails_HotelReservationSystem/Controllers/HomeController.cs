using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentDetails_HotelReservationSystem.Data;
using StudentDetails_HotelReservationSystem.Models;
using StudentDetails_HotelReservationSystem.ViewModels;

namespace StudentDetails_HotelReservationSystem.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _db;
    public HomeController(AppDbContext db) { _db = db; }

    // GEN-1 / CIO-6: summary of rooms and today's arrivals and departures.
    public async Task<IActionResult> Index()
    {
        DateTime today = DateTime.Today;

        var vm = new DashboardViewModel
        {
            TotalRooms = await _db.Rooms.CountAsync(),
            AvailableRooms = await _db.Rooms.CountAsync(r => r.Status == RoomStatuses.Available),
            OccupiedRooms = await _db.Rooms.CountAsync(r => r.Status == RoomStatuses.Occupied),
            MaintenanceRooms = await _db.Rooms.CountAsync(r => r.Status == RoomStatuses.Maintenance),
            Arrivals = await _db.Reservations.Include(r => r.Guest).Include(r => r.Room)
                .Where(r => r.Status == ReservationStatuses.Confirmed && r.CheckInDate == today)
                .OrderBy(r => r.ReservationId).ToListAsync(),
            Departures = await _db.Reservations.Include(r => r.Guest).Include(r => r.Room)
                .Where(r => r.Status == ReservationStatuses.CheckedIn && r.CheckOutDate <= today)
                .OrderBy(r => r.ReservationId).ToListAsync()
        };
        return View(vm);
    }

    // GEN-2
    public IActionResult About() => View();

    // GEN-3
    public IActionResult Contact() => View();

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
