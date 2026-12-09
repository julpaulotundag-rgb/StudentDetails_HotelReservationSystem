using StudentDetails_HotelReservationSystem.Models;

namespace StudentDetails_HotelReservationSystem.ViewModels;

public class MonthIncome
{
    public string Month { get; set; } = "";
    public decimal Income { get; set; }
}

public class StatusCount
{
    public string Status { get; set; } = "";
    public int Count { get; set; }
}

// Data shown on the Reports page (Administrator only).
public class ReportViewModel
{
    public decimal TotalIncome { get; set; }
    public decimal IncomeThisMonth { get; set; }
    public decimal OutstandingBalance { get; set; }
    public List<MonthIncome> Months { get; set; } = new();
    public List<StatusCount> Statuses { get; set; } = new();
    public List<Reservation> Cancelled { get; set; } = new();
}