using Microsoft.EntityFrameworkCore;
using StudentDetails_HotelReservationSystem.Models;

namespace StudentDetails_HotelReservationSystem.Data;

// The DbContext connects the application to the MySQL database.
// There is one DbSet for each table; the DbSet name is the table name.
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Guest> Guests => Set<Guest>();
    public DbSet<RoomType> RoomTypes => Set<RoomType>();
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<Reservation> Reservations => Set<Reservation>();
    public DbSet<Payment> Payments => Set<Payment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Rooms -> RoomTypes
        modelBuilder.Entity<Room>()
            .HasOne(r => r.RoomType).WithMany(t => t.Rooms)
            .HasForeignKey(r => r.RoomTypeId).OnDelete(DeleteBehavior.Restrict);

        // Reservations -> Guests, Rooms, Users (two foreign keys to Users)
        modelBuilder.Entity<Reservation>(e =>
        {
            e.HasOne(x => x.Guest).WithMany(g => g.Reservations)
                .HasForeignKey(x => x.GuestId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Room).WithMany(r => r.Reservations)
                .HasForeignKey(x => x.RoomId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.CreatedBy).WithMany()
                .HasForeignKey(x => x.CreatedByUserId).OnDelete(DeleteBehavior.SetNull);
            e.HasOne(x => x.UpdatedBy).WithMany()
                .HasForeignKey(x => x.UpdatedByUserId).OnDelete(DeleteBehavior.SetNull);
        });

        // Payments -> Reservations, Users
        modelBuilder.Entity<Payment>(e =>
        {
            e.HasOne(p => p.Reservation).WithMany(r => r.Payments)
                .HasForeignKey(p => p.ReservationId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(p => p.RecordedBy).WithMany()
                .HasForeignKey(p => p.RecordedByUserId).OnDelete(DeleteBehavior.SetNull);
        });
    }
}
