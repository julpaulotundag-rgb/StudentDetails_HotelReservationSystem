using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace StudentDetails_HotelReservationSystem.Services;

// Passwords are stored as a SHA-256 hash (hex text), never as plain text.
// The SQL script uses MySQL's SHA2(password, 256) which gives the same value.
public static class PasswordHelper
{
    public static string Hash(string password)
    {
        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}

public static class UserExtensions
{
    // Id of the logged-in user (saved as a claim when the user logs in).
    public static int? GetUserId(this ClaimsPrincipal user)
    {
        string? value = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.TryParse(value, out int id) ? id : null;
    }
}
