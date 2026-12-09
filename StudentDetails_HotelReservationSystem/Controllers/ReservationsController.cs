using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentDetails_HotelReservationSystem.Data;
using StudentDetails_HotelReservationSystem.Models;
using StudentDetails_HotelReservationSystem.Services;
using StudentDetails_HotelReservationSystem.ViewModels;

namespace StudentDetails_HotelReservationSystem.Controllers;

// Reservations, availability, check-in and check-out (SRS 4.4, 4.5, 4.6).
public class ReservationsController : Controller
{
    private readonly AppDbContext _db;
    public ReservationsController(AppDbContext db) { _db = db; }

    // RSV-8: list of reservations, can be filtered by status.
    public async Task<IActionResult> Index(string? status)
    {
        var query = _db.Reservations
            .Include(r => r.Guest)
            .Include(r => r.Room)
            .AsQueryable();

        if (!string.IsNullOrEmpty(status))
            query = query.Where(r => r.Status == status);

        ViewBag.Statuses = new SelectList(ReservationStatuses.All, status);
        var list = await query.OrderByDescending(r => r.CheckInDate)
                              .ThenByDescending(r => r.ReservationId)
                              .ToListAsync();
        return View(list);
    }

    // RSV-9: details of a reservation.
    public async Task<IActionResult> Details(int id)
    {
        var reservation = await LoadFullAsync(id);
        if (reservation == null) return NotFound();
        return View(reservation);
    }

    // ---------------------------------------------------------------- Create
    public async Task<IActionResult> Create(int? guestId, int? roomId, DateTime? checkIn, DateTime? checkOut)
    {
        var vm = new ReservationFormViewModel
        {
            GuestId = guestId ?? 0,
            RoomId = roomId ?? 0,
            CheckInDate = checkIn ?? DateTime.Today,
            CheckOutDate = checkOut ?? DateTime.Today.AddDays(1),
            NumberOfGuests = 1
        };
        await LoadListsAsync(vm.GuestId, vm.RoomId);
        return View(vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ReservationFormViewModel vm)
    {
        // Server-side checks (RSV-2, RSV-3, AVL-2, AVL-4, BR-1 to BR-4).
        Room? room = await ValidateAsync(vm, null, 0);

        if (!ModelState.IsValid || room == null || room.RoomType == null)
        {
            await LoadListsAsync(vm.GuestId, vm.RoomId);
            return View(vm);
        }

        var reservation = new Reservation
        {
            GuestId = vm.GuestId,
            RoomId = vm.RoomId,
            CheckInDate = vm.CheckInDate.Date,
            CheckOutDate = vm.CheckOutDate.Date,
            NumberOfGuests = vm.NumberOfGuests,
            SpecialRequests = vm.SpecialRequests,
            Status = ReservationStatuses.Confirmed,                 // RSV-5
            PaymentStatus = PaymentStatuses.Unpaid,
            // RSV-4: total cost is computed when the reservation is saved.
            TotalCost = BillingService.CalculateTotal(vm.CheckInDate, vm.CheckOutDate, room.RoomType.RatePerNight),
            CreatedByUserId = User.GetUserId(),
            CreatedAt = DateTime.Now
        };

        _db.Reservations.Add(reservation);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Reservation saved. Status: Confirmed.";
        return RedirectToAction(nameof(Details), new { id = reservation.ReservationId });
    }

    // ---------------------------------------------------------------- Edit
    public async Task<IActionResult> Edit(int id)
    {
        var reservation = await _db.Reservations.FindAsync(id);
        if (reservation == null) return NotFound();

        // RSV-6: only a Confirmed reservation can be updated.
        if (reservation.Status != ReservationStatuses.Confirmed)
        {
            TempData["Error"] = "Only a Confirmed reservation can be edited.";
            return RedirectToAction(nameof(Details), new { id });
        }

        var vm = new ReservationFormViewModel
        {
            ReservationId = reservation.ReservationId,
            GuestId = reservation.GuestId,
            RoomId = reservation.RoomId,
            CheckInDate = reservation.CheckInDate,
            CheckOutDate = reservation.CheckOutDate,
            NumberOfGuests = reservation.NumberOfGuests,
            SpecialRequests = reservation.SpecialRequests
        };
        await LoadListsAsync(vm.GuestId, vm.RoomId);
        return View(vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ReservationFormViewModel vm)
    {
        vm.ReservationId = id;
        var reservation = await _db.Reservations.Include(r => r.Payments).FirstOrDefaultAsync(r => r.ReservationId == id);
        if (reservation == null) return NotFound();

        if (reservation.Status != ReservationStatuses.Confirmed)
        {
            TempData["Error"] = "Only a Confirmed reservation can be edited.";
            return RedirectToAction(nameof(Details), new { id });
        }

        // The availability check ignores this reservation itself (RSV-6).
        Room? room = await ValidateAsync(vm, reservation.CheckInDate, id);

        decimal newTotal = 0;
        decimal paid = reservation.Payments.Sum(p => p.Amount);
        if (room?.RoomType != null)
        {
            newTotal = BillingService.CalculateTotal(vm.CheckInDate, vm.CheckOutDate, room.RoomType.RatePerNight);
            if (newTotal < paid)
                ModelState.AddModelError(string.Empty, "The new total cost is lower than the amount already paid.");
        }

        if (!ModelState.IsValid || room == null || room.RoomType == null)
        {
            await LoadListsAsync(vm.GuestId, vm.RoomId);
            return View(vm);
        }

        reservation.GuestId = vm.GuestId;
        reservation.RoomId = vm.RoomId;
        reservation.CheckInDate = vm.CheckInDate.Date;
        reservation.CheckOutDate = vm.CheckOutDate.Date;
        reservation.NumberOfGuests = vm.NumberOfGuests;
        reservation.SpecialRequests = vm.SpecialRequests;
        reservation.TotalCost = newTotal;
        reservation.PaymentStatus = BillingService.GetPaymentStatus(newTotal, paid);
        reservation.UpdatedByUserId = User.GetUserId();
        reservation.UpdatedAt = DateTime.Now;

        await _db.SaveChangesAsync();
        TempData["Success"] = "Reservation updated.";
        return RedirectToAction(nameof(Details), new { id });
    }

    // ---------------------------------------------------------------- Cancel
    public async Task<IActionResult> Cancel(int id)
    {
        var reservation = await LoadFullAsync(id);
        if (reservation == null) return NotFound();

        if (reservation.Status != ReservationStatuses.Confirmed)   // BR-8
        {
            TempData["Error"] = "Only a Confirmed reservation can be cancelled.";
            return RedirectToAction(nameof(Details), new { id });
        }
        return View(reservation);
    }

    [HttpPost, ActionName("Cancel"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelConfirmed(int id)
    {
        var reservation = await _db.Reservations.FindAsync(id);
        if (reservation == null) return NotFound();

        if (reservation.Status != ReservationStatuses.Confirmed)
        {
            TempData["Error"] = "Only a Confirmed reservation can be cancelled.";
            return RedirectToAction(nameof(Details), new { id });
        }

        // RSV-7: the record is kept; only the status changes.
        reservation.Status = ReservationStatuses.Cancelled;
        reservation.UpdatedByUserId = User.GetUserId();
        reservation.UpdatedAt = DateTime.Now;
        await _db.SaveChangesAsync();

        TempData["Success"] = "Reservation cancelled.";
        return RedirectToAction(nameof(Details), new { id });
    }

    // ---------------------------------------------------------------- Check-in / Check-out
    // Page with the arrivals and departures of the day (CIO-6).
    public async Task<IActionResult> Today()
    {
        DateTime today = DateTime.Today;
        var vm = new DashboardViewModel
        {
            Arrivals = await _db.Reservations.Include(r => r.Guest).Include(r => r.Room)
                .Where(r => r.Status == ReservationStatuses.Confirmed && r.CheckInDate == today)
                .OrderBy(r => r.ReservationId).ToListAsync(),
            Departures = await _db.Reservations.Include(r => r.Guest).Include(r => r.Room)
                .Where(r => r.Status == ReservationStatuses.CheckedIn && r.CheckOutDate <= today)
                .OrderBy(r => r.ReservationId).ToListAsync()
        };
        return View(vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CheckIn(int id, string? returnTo)
    {
        var reservation = await _db.Reservations.Include(r => r.Room).FirstOrDefaultAsync(r => r.ReservationId == id);
        if (reservation == null || reservation.Room == null) return NotFound();

        // CIO-1 / BR-7: only a Confirmed reservation can be checked in.
        if (reservation.Status != ReservationStatuses.Confirmed)
        {
            TempData["Error"] = "Only a Confirmed reservation can be checked in.";
        }
        else if (reservation.CheckInDate.Date > DateTime.Today)
        {
            TempData["Error"] = $"This guest arrives on {reservation.CheckInDate:MMM dd, yyyy}. Check-in is not allowed yet.";
        }
        else if (reservation.Room.Status != RoomStatuses.Available)
        {
            TempData["Error"] = $"Room {reservation.Room.RoomNumber} is {reservation.Room.Status} and cannot be used for check-in.";
        }
        else
        {
            // CIO-2: the reservation and the room are changed and saved together in ONE SaveChanges call.
            reservation.Status = ReservationStatuses.CheckedIn;
            reservation.ActualCheckIn = DateTime.Now;
            reservation.UpdatedByUserId = User.GetUserId();
            reservation.UpdatedAt = DateTime.Now;
            reservation.Room.Status = RoomStatuses.Occupied;
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Checked in. Room {reservation.Room.RoomNumber} is now Occupied.";
        }

        if (returnTo == "today") return RedirectToAction(nameof(Today));
        return RedirectToAction(nameof(Details), new { id });
    }

    // Check-out page: shows the bill and warns about an unpaid balance (CIO-5).
    public async Task<IActionResult> CheckOut(int id)
    {
        var reservation = await LoadFullAsync(id);
        if (reservation == null) return NotFound();

        if (reservation.Status != ReservationStatuses.CheckedIn)   // CIO-3
        {
            TempData["Error"] = "Only a Checked-in reservation can be checked out.";
            return RedirectToAction(nameof(Details), new { id });
        }
        return View(reservation);
    }

    [HttpPost, ActionName("CheckOut"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CheckOutConfirmed(int id)
    {
        var reservation = await _db.Reservations.Include(r => r.Room).FirstOrDefaultAsync(r => r.ReservationId == id);
        if (reservation == null || reservation.Room == null) return NotFound();

        if (reservation.Status != ReservationStatuses.CheckedIn)
        {
            TempData["Error"] = "Only a Checked-in reservation can be checked out.";
            return RedirectToAction(nameof(Details), new { id });
        }

        // CIO-4: reservation and room are saved together in ONE SaveChanges call.
        reservation.Status = ReservationStatuses.CheckedOut;
        reservation.ActualCheckOut = DateTime.Now;
        reservation.UpdatedByUserId = User.GetUserId();
        reservation.UpdatedAt = DateTime.Now;
        reservation.Room.Status = RoomStatuses.Available;
        await _db.SaveChangesAsync();

        TempData["Success"] = $"Checked out. Room {reservation.Room.RoomNumber} is now Available.";
        return RedirectToAction(nameof(Details), new { id });
    }

    // ---------------------------------------------------------------- Availability
    // Page "Check Availability" (AVL-1): lists the rooms free for the selected dates.
    public async Task<IActionResult> Availability(DateTime? checkIn, DateTime? checkOut)
    {
        ViewBag.CheckIn = (checkIn ?? DateTime.Today).ToString("yyyy-MM-dd");
        ViewBag.CheckOut = (checkOut ?? DateTime.Today.AddDays(1)).ToString("yyyy-MM-dd");
        ViewBag.Searched = false;
        var rooms = new List<Room>();

        if (checkIn.HasValue && checkOut.HasValue)
        {
            if (checkOut.Value.Date <= checkIn.Value.Date)
                ViewBag.Error = "Check-out date must be later than the check-in date.";
            else if (checkIn.Value.Date < DateTime.Today)
                ViewBag.Error = "Check-in date cannot be in the past.";
            else
            {
                rooms = await AvailabilityService.GetAvailableRoomsAsync(_db, checkIn.Value, checkOut.Value);
                ViewBag.Searched = true;
                ViewBag.Nights = BillingService.CountNights(checkIn.Value, checkOut.Value);
            }
        }
        return View(rooms);
    }

    // AJAX endpoint (OPT-1): returns the free rooms as JSON so the form can update without reloading.
    // OPT-2: the first room that fits the number of guests and the budget is marked as the suggestion.
    [HttpGet]
    public async Task<IActionResult> AvailableRooms(DateTime checkIn, DateTime checkOut,
        int numberOfGuests = 1, decimal? budget = null, int ignoreId = 0)
    {
        if (checkOut.Date <= checkIn.Date)
            return BadRequest(new { message = "Check-out date must be later than the check-in date." });

        var rooms = await AvailabilityService.GetAvailableRoomsAsync(_db, checkIn, checkOut, ignoreId);

        // Best match = enough capacity, within budget, smallest capacity first, then the lowest rate.
        var best = rooms
            .Where(r => r.RoomType != null && r.RoomType.Capacity >= numberOfGuests
                        && (budget == null || r.RoomType.RatePerNight <= budget))
            .OrderBy(r => r.RoomType!.Capacity).ThenBy(r => r.RoomType!.RatePerNight)
            .FirstOrDefault();

        var result = rooms.Select(r => new
        {
            roomId = r.RoomId,
            roomNumber = r.RoomNumber,
            typeName = r.RoomType?.Name,
            capacity = r.RoomType?.Capacity ?? 0,
            rate = r.RoomType?.RatePerNight ?? 0,
            suggested = best != null && best.RoomId == r.RoomId
        });
        return Json(result);
    }

    // ---------------------------------------------------------------- Helpers
    private async Task<Reservation?> LoadFullAsync(int id)
    {
        return await _db.Reservations
            .Include(r => r.Guest)
            .Include(r => r.Room).ThenInclude(rm => rm!.RoomType)
            .Include(r => r.Payments)
            .Include(r => r.CreatedBy)
            .FirstOrDefaultAsync(r => r.ReservationId == id);
    }

    // Fills the drop-down lists used by the form (ViewBag).
    private async Task LoadListsAsync(int guestId, int roomId)
    {
        var guests = await _db.Guests.OrderBy(g => g.LastName).ThenBy(g => g.FirstName).ToListAsync();
        ViewBag.Guests = new SelectList(guests, "GuestId", "FullName", guestId);

        // Rooms under maintenance cannot be reserved (BR-3).
        ViewBag.Rooms = await _db.Rooms.Include(r => r.RoomType)
            .Where(r => r.Status != RoomStatuses.Maintenance)
            .OrderBy(r => r.RoomNumber).ToListAsync();
    }

    // Business rule checks before saving a reservation. Adds messages to ModelState.
    // originalCheckIn = the saved check-in date when editing (null when creating).
    private async Task<Room?> ValidateAsync(ReservationFormViewModel vm, DateTime? originalCheckIn, int ignoreId)
    {
        bool datesOk = true;

        // BR-1 / RSV-2
        if (vm.CheckOutDate.Date <= vm.CheckInDate.Date)
        {
            ModelState.AddModelError(nameof(vm.CheckOutDate), "Check-out date must be later than the check-in date.");
            datesOk = false;
        }

        // RSV-2: the check-in date must not be in the past (only checked when it is new or changed).
        bool checkInChanged = originalCheckIn == null || originalCheckIn.Value.Date != vm.CheckInDate.Date;
        if (checkInChanged && vm.CheckInDate.Date < DateTime.Today)
        {
            ModelState.AddModelError(nameof(vm.CheckInDate), "Check-in date cannot be in the past.");
            datesOk = false;
        }

        if (vm.GuestId > 0 && !await _db.Guests.AnyAsync(g => g.GuestId == vm.GuestId))
            ModelState.AddModelError(nameof(vm.GuestId), "The selected guest does not exist.");

        Room? room = null;
        if (vm.RoomId > 0)
        {
            room = await _db.Rooms.Include(r => r.RoomType).FirstOrDefaultAsync(r => r.RoomId == vm.RoomId);
            if (room == null)
            {
                ModelState.AddModelError(nameof(vm.RoomId), "The selected room does not exist.");
            }
            else
            {
                // BR-3
                if (room.Status == RoomStatuses.Maintenance)
                    ModelState.AddModelError(nameof(vm.RoomId), "This room is under maintenance and cannot be reserved.");

                // BR-4 / RSV-3
                if (room.RoomType != null && vm.NumberOfGuests > room.RoomType.Capacity)
                    ModelState.AddModelError(nameof(vm.NumberOfGuests),
                        $"This room type holds at most {room.RoomType.Capacity} guest(s).");

                // BR-2 / AVL-4: repeat the overlap check on the server.
                if (datesOk && !await AvailabilityService.IsRoomAvailableAsync(_db, room.RoomId, vm.CheckInDate, vm.CheckOutDate, ignoreId))
                    ModelState.AddModelError(nameof(vm.RoomId), "This room is already booked for the selected dates.");
            }
        }
        return room;
    }
}
