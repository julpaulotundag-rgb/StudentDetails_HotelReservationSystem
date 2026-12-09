using StudentDetails_HotelReservationSystem.Models;
using StudentDetails_HotelReservationSystem.Services;

namespace StudentDetails_HotelReservationSystem.Data;

// Runs once when the app starts. It creates the database and tables if they do not exist
// and adds sample data when the Users table is empty.
// Logins:  admin / Admin@123 (Administrator)   reception / Reception@123 (Receptionist)
public static class DbSeeder
{
    public static void Initialize(AppDbContext db)
    {
        db.Database.EnsureCreated();

        if (db.Users.Any()) return;

        db.Users.AddRange(
            new User { Username = "admin", PasswordHash = PasswordHelper.Hash("Admin@123"), FullName = "Hotel Administrator", Role = UserRoles.Administrator },
            new User { Username = "reception", PasswordHash = PasswordHelper.Hash("Reception@123"), FullName = "Front Desk Receptionist", Role = UserRoles.Receptionist });

        var standard = new RoomType { Name = "Standard", Description = "Cozy room with one double bed, air-conditioning, and TV.", Capacity = 2, RatePerNight = 1500m };
        var deluxe = new RoomType { Name = "Deluxe", Description = "Larger room with a queen bed, work desk, and city view.", Capacity = 3, RatePerNight = 2500m };
        var family = new RoomType { Name = "Family", Description = "Spacious room with two double beds for the whole family.", Capacity = 4, RatePerNight = 3500m };
        var suite = new RoomType { Name = "Suite", Description = "Premium suite with living area, king bed, and bathtub.", Capacity = 4, RatePerNight = 5500m };
        db.RoomTypes.AddRange(standard, deluxe, family, suite);

        db.Rooms.AddRange(
            new Room { RoomNumber = "101", RoomType = standard, Status = RoomStatuses.Available },
            new Room { RoomNumber = "102", RoomType = standard, Status = RoomStatuses.Available },
            new Room { RoomNumber = "103", RoomType = standard, Status = RoomStatuses.Available },
            new Room { RoomNumber = "104", RoomType = standard, Status = RoomStatuses.Maintenance },
            new Room { RoomNumber = "201", RoomType = deluxe, Status = RoomStatuses.Available },
            new Room { RoomNumber = "202", RoomType = deluxe, Status = RoomStatuses.Available },
            new Room { RoomNumber = "203", RoomType = deluxe, Status = RoomStatuses.Available },
            new Room { RoomNumber = "301", RoomType = family, Status = RoomStatuses.Available },
            new Room { RoomNumber = "302", RoomType = family, Status = RoomStatuses.Available },
            new Room { RoomNumber = "303", RoomType = family, Status = RoomStatuses.Available },
            new Room { RoomNumber = "401", RoomType = suite, Status = RoomStatuses.Available },
            new Room { RoomNumber = "402", RoomType = suite, Status = RoomStatuses.Available });

        db.Guests.AddRange(
            new Guest { FirstName = "Maria", LastName = "Santos", ContactNumber = "0917-123-4567", Email = "maria.santos@example.com", Address = "Banilad, Cebu City" },
            new Guest { FirstName = "Juan", LastName = "Dela Cruz", ContactNumber = "0918-234-5678", Email = "juan.delacruz@example.com", Address = "Lahug, Cebu City" },
            new Guest { FirstName = "Ana", LastName = "Reyes", ContactNumber = "0919-345-6789", Email = "ana.reyes@example.com", Address = "Mandaue City, Cebu" },
            new Guest { FirstName = "Pedro", LastName = "Garcia", ContactNumber = "0920-456-7890", Address = "Talisay City, Cebu" },
            new Guest { FirstName = "Liza", LastName = "Mendoza", ContactNumber = "0921-567-8901", Email = "liza.mendoza@example.com", Address = "Lapu-Lapu City, Cebu" });

        db.SaveChanges();
    }
}
