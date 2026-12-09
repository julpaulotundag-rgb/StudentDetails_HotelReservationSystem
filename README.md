# Hotel Reservation and Room Management System (HRRMS)
StudentDetails - ASP.NET Core MVC (.NET 10) + MySQL + Bootstrap

## 1. Setup (5 steps)
1. Install **MySQL 8** (and MySQL Workbench) and **Visual Studio** with the *ASP.NET and web development* workload and the **.NET 10 SDK**.
2. Create the database. Use ONE of these two ways:
   - **Script:** open `Database/hrrms_database.sql` in MySQL Workbench and click **Execute** (run the whole script with Ctrl+Shift+Enter). It creates `hrrms_db`, the 6 tables, and the sample data. Terminal alternative: `mysql -u root -p < Database/hrrms_database.sql`
   - **Automatic:** skip the script. When the app starts for the first time it creates `hrrms_db`, the tables, and basic sample data (2 logins, 4 room types, 12 rooms, 5 guests) by itself (`Data/DbSeeder.cs`).
3. Open `StudentDetails_HotelReservationSystem.slnx` in Visual Studio.
4. In `StudentDetails_HotelReservationSystem/appsettings.json`, change `Password=YOUR_MYSQL_PASSWORD` (and `User=` if you do not use `root`).
5. Set `StudentDetails_HotelReservationSystem` as the startup project and press **F5**. Visual Studio restores the NuGet packages (internet needed) and opens the Login page.

| Login | Password | Role |
|---|---|---|
| `admin` | `Admin@123` | Administrator |
| `reception` | `Reception@123` | Receptionist |

The **Client page** needs no login. Click *Search available rooms* on the Login page.

## 2. Who can do what
| Feature | Administrator | Receptionist | Client (no login) |
|---|---|---|---|
| Guests: add, edit, search, view | Yes | Yes | No |
| Guests: delete (with their reservations and payments) | Yes | No | No |
| Reservations, availability, check-in/out, billing | Yes | Yes | No |
| Rooms and room types: view | Yes | Yes (read only) | No |
| Rooms and room types: add, edit, delete | Yes | No | No |
| Users: create, delete | Yes | No | No |
| Reports (income, unpaid balance, reservations by status) | Yes | No | No |
| See room types, rates, and free rooms; search free rooms by date | Yes | Yes | Yes |
| Make a reservation or pay | Staff only | Staff only | No (done at the front desk) |

## 3. Folder structure
```
Database/hrrms_database.sql                 create DB + sample data (one script)
StudentDetails_HotelReservationSystem/
  Controllers/   Account, Home, Client, Guests, RoomTypes, Rooms, Reservations, Billing, Reports, Users
  Models/        User, Guest, RoomType, Room, Reservation, Payment, Lookups (status lists)
  ViewModels/    LoginViewModel, DashboardViewModel, ReservationFormViewModel, BillingViewModel, UserCreateViewModel, ReportViewModel
  Data/          AppDbContext.cs (one DbSet per table), DbSeeder.cs (creates the database and sample data on first run)
  Services/      BillingService (nights, total, payment status), AvailabilityService (overlap check), PasswordHelper
  Views/         one folder per controller + Shared (_Layout, _Alerts, _StatusBadge, _EmptyState, _ReservationSummary, _ValidationScriptsPartial)
  wwwroot/       css/site.css, js/reservation-form.js (AJAX)
StudentDetails_HotelReservationSystem/  NUnit tests for the Services
```

## 4. Which SRS requirement is where
| SRS section | Where it is done |
|---|---|
| 4.1 Login (ACC-1..6) | `AccountController`, `UsersController`, cookie login in `Program.cs` (every page needs login except Login and Client) |
| 4.2 Guests (GST-1..7) | `GuestsController`, `Models/Guest.cs` (Data Annotations), `Views/Guests` |
| 4.3 Rooms and room types (RMT-1..7) | `RoomsController`, `RoomTypesController` (create/edit/delete = Administrator only) |
| 4.4 Reservations (RSV-1..9) | `ReservationsController` (`ValidateAsync` holds the business rules) |
| 4.5 Availability (AVL-1..6) | `AvailabilityService`, `Reservations/Availability`, `AvailableRooms` (JSON), `ClientController` (public search) |
| 4.6 Check-in / check-out (CIO-1..6) | `CheckIn`, `CheckOut`, `Today` actions; reservation + room saved in ONE `SaveChanges` |
| 4.7 Billing and reports (BIL-1..9) | `BillingService`, `BillingController`, `ReportsController` (Administrator only) |
| 4.8 Home / About / Contact (GEN-1..4) | `HomeController`, `_Layout.cshtml` |
| 4.9 Optional (OPT-1, OPT-2) | AJAX in `wwwroot/js/reservation-form.js`; room suggestion in `AvailableRooms` |
| 5.x Non-functional | HTTPS redirect, 30-minute session, anti-forgery on all POST forms, hashed passwords, confirmation pages before delete, friendly error page |

## 5. Run the unit tests
Visual Studio: **Test > Run All Tests**, or in a terminal: `dotnet test`.
The manual test cases are in the separate Test Case Document.

## 6. Things to know
- **Passwords** are stored as a SHA-256 hash (SQL: `SHA2(...,256)`, C#: `PasswordHelper.Hash`). This is simple and matches the course level; a real hotel system would add a salt (ASP.NET Identity does this).
- **Room suggestion (OPT-2)** is rule-based: it marks the available room with enough capacity, within the budget, with the smallest capacity then the lowest rate. It does not call an AI service.
- **Deleting a guest** (Administrator only) also deletes that guest's reservations and payments, so the Reports income goes down. It cannot be undone.
- **Check-in dates in the past** are not accepted on the reservation form or on the Client page.
- **Bootstrap, jQuery, jQuery Validation and the Inter font** load from a CDN (internet needed). To work offline, put the files in `wwwroot/lib` and change the links in `_Layout.cshtml` and `_ValidationScriptsPartial.cshtml`.
- **Payment status** is also saved on the `Reservations` table (`PaymentStatus`) so lists can show it without adding up payments each time.
- **MySQL provider:** `MySql.EntityFrameworkCore` (Oracle's official provider) is used because it supports EF Core 10. If your existing project uses Pomelo, keep it and change `UseMySQL(...)` to `UseMySql(connectionString, ServerVersion.AutoDetect(connectionString))` in `Program.cs`.
- Fill in the hotel and author email/phone placeholders in `Views/Home/Contact.cshtml`.