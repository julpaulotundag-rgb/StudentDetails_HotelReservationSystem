using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using StudentDetails_HotelReservationSystem.Models;

namespace StudentDetails_HotelReservationSystem.ViewModels;

// A ViewModel holds only the data one View needs (see the Model lecture).

public class LoginViewModel
{
    [Required(ErrorMessage = "Username is required.")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;
}

public class DashboardViewModel
{
    public int TotalRooms { get; set; }
    public int AvailableRooms { get; set; }
    public int OccupiedRooms { get; set; }
    public int MaintenanceRooms { get; set; }
    public List<Reservation> Arrivals { get; set; } = new();
    public List<Reservation> Departures { get; set; } = new();
}

public class ReservationFormViewModel
{
    public int ReservationId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please select a guest.")]
    [Display(Name = "Guest")]
    public int GuestId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please select a room.")]
    [Display(Name = "Room")]
    public int RoomId { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Check-in Date")]
    public DateTime CheckInDate { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Check-out Date")]
    public DateTime CheckOutDate { get; set; }

    [Range(1, 20, ErrorMessage = "Number of guests must be at least 1.")]
    [Display(Name = "Number of Guests")]
    public int NumberOfGuests { get; set; } = 1;

    [StringLength(300, ErrorMessage = "Special requests can have at most 300 characters.")]
    [Display(Name = "Special Requests")]
    public string? SpecialRequests { get; set; }

    // Optional budget per night. Only used for the room suggestion (OPT-2); it is not saved.
    [Display(Name = "Budget per Night (optional)")]
    public decimal? Budget { get; set; }
}

public class BillingViewModel
{
    // Fields of the payment form
    public int ReservationId { get; set; }

    [Range(typeof(decimal), "0.01", "9999999", ErrorMessage = "Amount must be greater than zero.")]
    public decimal Amount { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Payment Date")]
    public DateTime PaymentDate { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "Select a payment method.")]
    public string Method { get; set; } = PaymentMethods.Cash;

    // Data shown on the page (filled by the controller, not by the form)
    [ValidateNever] public Reservation? Reservation { get; set; }
    [ValidateNever] public List<Payment> Payments { get; set; } = new();
    [ValidateNever] public decimal Paid { get; set; }
    [ValidateNever] public decimal Balance { get; set; }
}

public class UserCreateViewModel
{
    [Required(ErrorMessage = "Username is required.")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Username must be 3 to 50 characters.")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Full name is required.")]
    [StringLength(100)]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Select a role.")]
    public string Role { get; set; } = UserRoles.Receptionist;

    [Required(ErrorMessage = "Password is required.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please confirm the password.")]
    [DataType(DataType.Password)]
    [Compare("Password", ErrorMessage = "Passwords do not match.")]
    [Display(Name = "Confirm Password")]
    public string ConfirmPassword { get; set; } = string.Empty;
}

public class ErrorViewModel
{
    public string? RequestId { get; set; }
    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
}
