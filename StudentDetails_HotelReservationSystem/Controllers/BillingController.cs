using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentDetails_HotelReservationSystem.Data;
using StudentDetails_HotelReservationSystem.Models;
using StudentDetails_HotelReservationSystem.Services;
using StudentDetails_HotelReservationSystem.ViewModels;

namespace StudentDetails_HotelReservationSystem.Controllers;

// Billing and payments (SRS 4.7).
public class BillingController : Controller
{
    private readonly AppDbContext _db;
    public BillingController(AppDbContext db) { _db = db; }

    // List of reservations with total, paid, and balance.
    public async Task<IActionResult> Index()
    {
        var list = await _db.Reservations
            .Include(r => r.Guest).Include(r => r.Room).Include(r => r.Payments)
            .Where(r => r.Status != ReservationStatuses.Cancelled)
            .OrderByDescending(r => r.ReservationId)
            .ToListAsync();
        return View(list);
    }

    // BIL-6: total cost, amount paid, balance, and payment history of one reservation.
    public async Task<IActionResult> Details(int id)
    {
        var reservation = await LoadAsync(id);
        if (reservation == null) return NotFound();

        var vm = new BillingViewModel { ReservationId = id };
        Fill(vm, reservation);
        vm.Amount = vm.Balance;     // suggest paying the whole balance
        return View(vm);
    }

    // BIL-3, BIL-4: record a payment.
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddPayment(BillingViewModel vm)
    {
        var reservation = await LoadAsync(vm.ReservationId);
        if (reservation == null) return NotFound();

        decimal paid = reservation.Payments.Sum(p => p.Amount);
        decimal balance = BillingService.CalculateBalance(reservation.TotalCost, paid);

        if (reservation.Status == ReservationStatuses.Cancelled)
            ModelState.AddModelError(string.Empty, "Payments cannot be recorded for a cancelled reservation.");

        // BR-9: a payment cannot be more than the remaining balance.
        if (vm.Amount > balance)
            ModelState.AddModelError(nameof(vm.Amount), $"Payment cannot be more than the remaining balance of PHP {balance:N2}.");

        if (!PaymentMethods.All.Contains(vm.Method))
            ModelState.AddModelError(nameof(vm.Method), "Select a valid payment method.");

        if (!ModelState.IsValid)
        {
            Fill(vm, reservation);
            return View("Details", vm);
        }

        var payment = new Payment
        {
            ReservationId = reservation.ReservationId,
            Amount = vm.Amount,
            PaymentDate = vm.PaymentDate.Date,
            Method = vm.Method,
            RecordedByUserId = User.GetUserId(),
            RecordedAt = DateTime.Now
        };
        _db.Payments.Add(payment);

        // BIL-5: update the payment status of the reservation.
        reservation.PaymentStatus = BillingService.GetPaymentStatus(reservation.TotalCost, paid + vm.Amount);
        reservation.UpdatedByUserId = User.GetUserId();
        reservation.UpdatedAt = DateTime.Now;

        // The payment and the reservation are saved together in ONE SaveChanges call (SRS 5.2).
        await _db.SaveChangesAsync();

        TempData["Success"] = $"Payment of PHP {vm.Amount:N2} recorded. Status: {reservation.PaymentStatus}.";
        return RedirectToAction(nameof(Details), new { id = reservation.ReservationId });
    }

    private async Task<Reservation?> LoadAsync(int id)
    {
        return await _db.Reservations
            .Include(r => r.Guest)
            .Include(r => r.Room).ThenInclude(rm => rm!.RoomType)
            .Include(r => r.Payments)
            .FirstOrDefaultAsync(r => r.ReservationId == id);
    }

    private static void Fill(BillingViewModel vm, Reservation reservation)
    {
        vm.Reservation = reservation;
        vm.Payments = reservation.Payments.OrderByDescending(p => p.PaymentDate).ThenByDescending(p => p.PaymentId).ToList();
        vm.Paid = reservation.Payments.Sum(p => p.Amount);
        vm.Balance = BillingService.CalculateBalance(reservation.TotalCost, vm.Paid);
    }
}
