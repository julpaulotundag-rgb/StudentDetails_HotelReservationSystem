using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentDetails_HotelReservationSystem.Models;

// A payment made for a reservation (table: Payments).
public class Payment
{
    public int PaymentId { get; set; }

    public int ReservationId { get; set; }
    public Reservation? Reservation { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal Amount { get; set; }

    [Column(TypeName = "date")]
    [DataType(DataType.Date)]
    [Display(Name = "Payment Date")]
    public DateTime PaymentDate { get; set; }

    [Required, StringLength(20)]
    public string Method { get; set; } = PaymentMethods.Cash;

    public int? RecordedByUserId { get; set; }
    public User? RecordedBy { get; set; }
    public DateTime RecordedAt { get; set; }
}
