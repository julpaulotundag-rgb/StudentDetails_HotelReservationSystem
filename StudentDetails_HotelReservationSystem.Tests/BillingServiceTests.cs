using StudentDetails_HotelReservationSystem.Models;
using StudentDetails_HotelReservationSystem.Services;

namespace StudentDetails_HotelReservationSystem.Tests;

// Unit tests for the billing rules (SRS BIL-1, BIL-2, BIL-5, BR-5, BR-10).
public class BillingServiceTests
{
    [Test]
    public void CountNights_ThreeDays_ReturnsThree()
    {
        Assert.That(BillingService.CountNights(new DateTime(2026, 12, 1), new DateTime(2026, 12, 4)), Is.EqualTo(3));
    }

    [Test]
    public void CountNights_SameDay_ReturnsMinimumOfOne()
    {
        Assert.That(BillingService.CountNights(new DateTime(2026, 12, 1), new DateTime(2026, 12, 1)), Is.EqualTo(1));
    }

    [Test]
    public void CountNights_IgnoresTimeOfDay()
    {
        Assert.That(BillingService.CountNights(new DateTime(2026, 12, 1, 15, 0, 0), new DateTime(2026, 12, 2, 9, 0, 0)), Is.EqualTo(1));
    }

    [Test]
    public void CalculateTotal_NightsTimesRate()
    {
        decimal total = BillingService.CalculateTotal(new DateTime(2026, 12, 1), new DateTime(2026, 12, 4), 1500m);
        Assert.That(total, Is.EqualTo(4500m));
    }

    [TestCase(1500, 0, 1500)]
    [TestCase(1500, 500, 1000)]
    [TestCase(1500, 1500, 0)]
    [TestCase(1500, 2000, 0)]   // never below zero
    public void CalculateBalance_ReturnsRemaining(decimal total, decimal paid, decimal expected)
    {
        Assert.That(BillingService.CalculateBalance(total, paid), Is.EqualTo(expected));
    }

    [Test]
    public void GetPaymentStatus_NothingPaid_IsUnpaid()
    {
        Assert.That(BillingService.GetPaymentStatus(3000m, 0m), Is.EqualTo(PaymentStatuses.Unpaid));
    }

    [Test]
    public void GetPaymentStatus_SomePaid_IsPartial()
    {
        Assert.That(BillingService.GetPaymentStatus(3000m, 1000m), Is.EqualTo(PaymentStatuses.Partial));
    }

    [Test]
    public void GetPaymentStatus_FullyPaid_IsPaid()
    {
        Assert.That(BillingService.GetPaymentStatus(3000m, 3000m), Is.EqualTo(PaymentStatuses.Paid));
    }
}
