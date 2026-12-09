using System.ComponentModel.DataAnnotations;

namespace StudentDetails_HotelReservationSystem.Models;

// A physical hotel room (table: Rooms).
public class Room
{
    public int RoomId { get; set; }

    [Required(ErrorMessage = "Room number is required.")]
    [StringLength(10, ErrorMessage = "Room number can have at most 10 characters.")]
    [Display(Name = "Room Number")]
    public string RoomNumber { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Please select a room type.")]
    [Display(Name = "Room Type")]
    public int RoomTypeId { get; set; }
    public RoomType? RoomType { get; set; }

    [Required(ErrorMessage = "Status is required.")]
    [StringLength(20)]
    public string Status { get; set; } = RoomStatuses.Available;

    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}
