using StudentDetails_HotelReservationSystem.Models;

namespace StudentDetails_HotelReservationSystem.Services;

// Billing rules written as small static methods so they are easy to read and to unit test (NUnit).
public static class BillingService
{
    // BIL-2: number of nights = days between check-in and check-out, minimum of one.
    public static int CountNights(DateTime checkIn, DateTime checkOut)
    {
        int nights = (checkOut.Date - checkIn.Date).Days;
        return nights < 1 ? 1 : nights;
    }

    // BIL-1 / BR-5: total cost = nights x rate per night.
    public static decimal CalculateTotal(DateTime checkIn, DateTime checkOut, decimal ratePerNight)
    {
        return CountNights(checkIn, checkOut) * ratePerNight;
    }

    // Balance = total - paid (never below zero).
    public static decimal CalculateBalance(decimal total, decimal paid)
    {
        decimal balance = total - paid;
        return balance < 0 ? 0 : balance;
    }

    // BIL-5 / BR-10: Unpaid (nothing paid), Paid (fully paid), otherwise Partial.
    public static string GetPaymentStatus(decimal total, decimal paid)
    {
        if (paid <= 0) return PaymentStatuses.Unpaid;
        if (paid >= total) return PaymentStatuses.Paid;
        return PaymentStatuses.Partial;
    }
}
