using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentDetails_HotelReservationSystem.Models;

// A booking of one room by one guest for a date range (table: Reservations).
public class Reservation
{
    public int ReservationId { get; set; }

    public int GuestId { get; set; }
    public Guest? Guest { get; set; }

    public int RoomId { get; set; }
    public Room? Room { get; set; }

    [Column(TypeName = "date")]
    [DataType(DataType.Date)]
    [Display(Name = "Check-in Date")]
    public DateTime CheckInDate { get; set; }

    [Column(TypeName = "date")]
    [DataType(DataType.Date)]
    [Display(Name = "Check-out Date")]
    public DateTime CheckOutDate { get; set; }

    [Display(Name = "Guests")]
    public int NumberOfGuests { get; set; } = 1;

    [StringLength(300)]
    [Display(Name = "Special Requests")]
    public string? SpecialRequests { get; set; }

    [StringLength(20)]
    public string Status { get; set; } = ReservationStatuses.Confirmed;

    [Column(TypeName = "decimal(10,2)")]
    [Display(Name = "Total Cost")]
    public decimal TotalCost { get; set; }

    [StringLength(20)]
    [Display(Name = "Payment Status")]
    public string PaymentStatus { get; set; } = PaymentStatuses.Unpaid;

    // Actual arrival and departure (recorded at check-in and check-out)
    [Display(Name = "Actual Check-in")]
    public DateTime? ActualCheckIn { get; set; }
    [Display(Name = "Actual Check-out")]
    public DateTime? ActualCheckOut { get; set; }

    // Who made the change and when (SRS 5.3)
    public int? CreatedByUserId { get; set; }
    public User? CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public int? UpdatedByUserId { get; set; }
    public User? UpdatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
