namespace StudentDetails_HotelReservationSystem.Models;

// Fixed lists of values used by the system. Constants avoid typing the same text in many places.

public static class UserRoles
{
    public const string Administrator = "Administrator";
    public const string Receptionist = "Receptionist";
    public static readonly string[] All = { Administrator, Receptionist };
}

public static class RoomStatuses
{
    public const string Available = "Available";
    public const string Occupied = "Occupied";
    public const string Maintenance = "Maintenance";
    public static readonly string[] All = { Available, Occupied, Maintenance };
}

public static class ReservationStatuses
{
    public const string Confirmed = "Confirmed";
    public const string CheckedIn = "Checked-in";
    public const string CheckedOut = "Checked-out";
    public const string Cancelled = "Cancelled";
    public static readonly string[] All = { Confirmed, CheckedIn, CheckedOut, Cancelled };
}

public static class PaymentStatuses
{
    public const string Unpaid = "Unpaid";
    public const string Partial = "Partial";
    public const string Paid = "Paid";
}

public static class PaymentMethods
{
    public const string Cash = "Cash";
    public const string Card = "Card";
    public const string OnlineTransfer = "Online Transfer";
    public static readonly string[] All = { Cash, Card, OnlineTransfer };
}
