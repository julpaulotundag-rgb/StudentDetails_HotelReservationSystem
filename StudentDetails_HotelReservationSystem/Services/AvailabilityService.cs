using Microsoft.EntityFrameworkCore;
using StudentDetails_HotelReservationSystem.Data;
using StudentDetails_HotelReservationSystem.Models;

namespace StudentDetails_HotelReservationSystem.Services;

// Room availability rules (SRS 4.5).
public static class AvailabilityService
{
    // AVL-2: two stays overlap when the existing check-in is before the new check-out
    // AND the existing check-out is after the new check-in.
    // Using < and > (not <= and >=) allows same-day turnover (AVL-6):
    // one guest checks out on the day another guest checks in.
    public static bool DatesOverlap(DateTime existingCheckIn, DateTime existingCheckOut,
                                    DateTime newCheckIn, DateTime newCheckOut)
    {
        return existingCheckIn.Date < newCheckOut.Date && existingCheckOut.Date > newCheckIn.Date;
    }

    // AVL-5: only Confirmed and Checked-in reservations block a room.
    public static bool BlocksRoom(string status)
    {
        return status == ReservationStatuses.Confirmed || status == ReservationStatuses.CheckedIn;
    }

    // AVL-1, AVL-3: rooms that are free for the dates and not under maintenance.
    // ignoreReservationId lets an edited reservation ignore itself (RSV-6).
    public static async Task<List<Room>> GetAvailableRoomsAsync(
        AppDbContext db, DateTime checkIn, DateTime checkOut, int ignoreReservationId = 0)
    {
        DateTime ci = checkIn.Date;
        DateTime co = checkOut.Date;

        return await db.Rooms
            .Include(r => r.RoomType)
            .Where(r => r.Status != RoomStatuses.Maintenance)
            .Where(r => !r.Reservations.Any(x =>
                x.ReservationId != ignoreReservationId &&
                (x.Status == ReservationStatuses.Confirmed || x.Status == ReservationStatuses.CheckedIn) &&
                x.CheckInDate < co && x.CheckOutDate > ci))
            .OrderBy(r => r.RoomNumber)
            .ToListAsync();
    }

    // AVL-4: the same check, repeated on the server for one room when a reservation is saved.
    public static async Task<bool> IsRoomAvailableAsync(
        AppDbContext db, int roomId, DateTime checkIn, DateTime checkOut, int ignoreReservationId = 0)
    {
        DateTime ci = checkIn.Date;
        DateTime co = checkOut.Date;

        bool conflict = await db.Reservations.AnyAsync(x =>
            x.RoomId == roomId &&
            x.ReservationId != ignoreReservationId &&
            (x.Status == ReservationStatuses.Confirmed || x.Status == ReservationStatuses.CheckedIn) &&
            x.CheckInDate < co && x.CheckOutDate > ci);

        return !conflict;
    }
}
