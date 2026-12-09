using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentDetails_HotelReservationSystem.Data;
using StudentDetails_HotelReservationSystem.Models;
using StudentDetails_HotelReservationSystem.Services;
using StudentDetails_HotelReservationSystem.ViewModels;

namespace StudentDetails_HotelReservationSystem.Controllers;

// Reports page: income, balances and reservation counts. Administrator only.
[Authorize(Roles = UserRoles.Administrator)]
public class ReportsController : Controller
{
    private readonly AppDbContext _db;
    public ReportsController(AppDbContext db) { _db = db; }

    public async Task<IActionResult> Index()
    {
        var vm = new ReportViewModel();
        var firstOfThisMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);

        // Income per month for the last 6 months (sum of the payments made in that month).
        for (int i = 5; i >= 0; i--)
        {
            var start = firstOfThisMonth.AddMonths(-i);
            var end = start.AddMonths(1);
            decimal sum = await _db.Payments
                .Where(p => p.PaymentDate >= start && p.PaymentDate < end)
                .SumAsync(p => (decimal?)p.Amount) ?? 0m;
            vm.Months.Add(new MonthIncome { Month = start.ToString("MMM yyyy"), Income = sum });
        }
        vm.IncomeThisMonth = vm.Months.Last().Income;
        vm.TotalIncome = await _db.Payments.SumAsync(p => (decimal?)p.Amount) ?? 0m;

        // Outstanding balance = total cost minus payments, for reservations that are not cancelled.
        var active = await _db.Reservations
            .Include(r => r.Payments)
            .Where(r => r.Status != ReservationStatuses.Cancelled)
            .ToListAsync();
        vm.OutstandingBalance = active.Sum(r => BillingService.CalculateBalance(r.TotalCost, r.Payments.Sum(p => p.Amount)));

        // Number of reservations in each status.
        vm.Statuses = await _db.Reservations
            .GroupBy(r => r.Status)
            .Select(g => new StatusCount { Status = g.Key, Count = g.Count() })
            .ToListAsync();

        // Latest cancelled reservations.
        vm.Cancelled = await _db.Reservations
            .Include(r => r.Guest)
            .Include(r => r.Room)
            .Where(r => r.Status == ReservationStatuses.Cancelled)
            .OrderByDescending(r => r.ReservationId)
            .Take(10)
            .ToListAsync();

        return View(vm);
    }
}