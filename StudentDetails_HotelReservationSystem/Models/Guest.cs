using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentDetails_HotelReservationSystem.Models;

// A person who stays at the hotel (table: Guests).
public class Guest
{
    public int GuestId { get; set; }

    [Required(ErrorMessage = "First name is required.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "First name must be 2 to 50 characters.")]
    [Display(Name = "First Name")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Last name is required.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Last name must be 2 to 50 characters.")]
    [Display(Name = "Last Name")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Contact number is required.")]
    [RegularExpression(@"^[0-9+\-\s()]{7,20}$", ErrorMessage = "Enter a valid contact number (7 to 20 digits).")]
    [Display(Name = "Contact Number")]
    public string ContactNumber { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    [StringLength(100)]
    public string? Email { get; set; }

    [StringLength(200, ErrorMessage = "Address can have at most 200 characters.")]
    public string? Address { get; set; }

    [NotMapped]
    [Display(Name = "Guest")]
    public string FullName => $"{LastName}, {FirstName}";

    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}
