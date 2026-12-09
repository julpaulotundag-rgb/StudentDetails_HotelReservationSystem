using System.ComponentModel.DataAnnotations;

namespace StudentDetails_HotelReservationSystem.Models;

// A staff account used to log in (table: Users).
public class User
{
    public int UserId { get; set; }

    [Required, StringLength(50)]
    public string Username { get; set; } = string.Empty;

    // Passwords are never stored as plain text. This holds the SHA-256 hash.
    [Required, StringLength(64)]
    public string PasswordHash { get; set; } = string.Empty;

    [Required, StringLength(100)]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [Required, StringLength(20)]
    public string Role { get; set; } = UserRoles.Receptionist;
}
