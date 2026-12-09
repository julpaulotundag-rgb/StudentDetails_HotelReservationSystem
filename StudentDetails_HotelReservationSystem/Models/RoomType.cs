using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentDetails_HotelReservationSystem.Models;

// A category of rooms that share a rate and a capacity (table: RoomTypes).
public class RoomType
{
    public int RoomTypeId { get; set; }

    [Required(ErrorMessage = "Room type name is required.")]
    [StringLength(50, ErrorMessage = "Name can have at most 50 characters.")]
    public string Name { get; set; } = string.Empty;

    [StringLength(255, ErrorMessage = "Description can have at most 255 characters.")]
    public string? Description { get; set; }

    [Range(1, 20, ErrorMessage = "Capacity must be at least 1.")]
    public int Capacity { get; set; } = 2;

    [Column(TypeName = "decimal(10,2)")]
    [Range(typeof(decimal), "0.01", "1000000", ErrorMessage = "Rate per night must be greater than zero.")]
    [Display(Name = "Rate per Night")]
    public decimal RatePerNight { get; set; }

    public ICollection<Room> Rooms { get; set; } = new List<Room>();
}
