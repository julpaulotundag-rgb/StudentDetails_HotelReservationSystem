using StudentDetails_HotelReservationSystem.Models;
using StudentDetails_HotelReservationSystem.Services;

namespace StudentDetails_HotelReservationSystem.Tests;

// Unit tests for the overlap rule (SRS AVL-2, AVL-5, AVL-6, BR-2).
public class AvailabilityServiceTests
{
    private static DateTime D(int day) => new DateTime(2026, 12, day);

    [Test]
    public void DatesOverlap_PartialOverlap_ReturnsTrue()
    {
        // existing Dec 5-10, new Dec 8-12
        Assert.That(AvailabilityService.DatesOverlap(D(5), D(10), D(8), D(12)), Is.True);
    }

    [Test]
    public void DatesOverlap_NewStayInsideExisting_ReturnsTrue()
    {
        Assert.That(AvailabilityService.DatesOverlap(D(5), D(15), D(8), D(10)), Is.True);
    }

    [Test]
    public void DatesOverlap_NewStayCoversExisting_ReturnsTrue()
    {
        Assert.That(AvailabilityService.DatesOverlap(D(8), D(10), D(5), D(15)), Is.True);
    }

    [Test]
    public void DatesOverlap_SameDates_ReturnsTrue()
    {
        Assert.That(AvailabilityService.DatesOverlap(D(5), D(10), D(5), D(10)), Is.True);
    }

    [Test]
    public void DatesOverlap_NewCheckInOnExistingCheckOut_ReturnsFalse()
    {
        // same-day turnover is allowed (AVL-6)
        Assert.That(AvailabilityService.DatesOverlap(D(5), D(10), D(10), D(12)), Is.False);
    }

    [Test]
    public void DatesOverlap_NewCheckOutOnExistingCheckIn_ReturnsFalse()
    {
        Assert.That(AvailabilityService.DatesOverlap(D(10), D(12), D(8), D(10)), Is.False);
    }

    [Test]
    public void DatesOverlap_FarApart_ReturnsFalse()
    {
        Assert.That(AvailabilityService.DatesOverlap(D(1), D(3), D(20), D(25)), Is.False);
    }

    [TestCase(ReservationStatuses.Confirmed, true)]
    [TestCase(ReservationStatuses.CheckedIn, true)]
    [TestCase(ReservationStatuses.CheckedOut, false)]
    [TestCase(ReservationStatuses.Cancelled, false)]
    public void BlocksRoom_OnlyConfirmedAndCheckedIn(string status, bool expected)
    {
        Assert.That(AvailabilityService.BlocksRoom(status), Is.EqualTo(expected));
    }
}
