using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using StudentDetails_HotelReservationSystem.Data;

var builder = WebApplication.CreateBuilder(args);

// MVC (Controllers + Razor Views)
builder.Services.AddControllersWithViews();

// Database: MySQL through Entity Framework Core (connection string is in appsettings.json)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options => options.UseMySQL(connectionString!));

// Login: cookie authentication. The session expires after 30 minutes of inactivity (SRS 5.3).
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
        options.SlidingExpiration = true;
    });

// Every page requires login unless it is marked [AllowAnonymous] (only the Login page, SRS ACC-1).
builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();
});

var app = builder.Build();

// Create the database, tables and sample data on first run (see Data/DbSeeder.cs).
using (var scope = app.Services.CreateScope())
{
    DbSeeder.Initialize(scope.ServiceProvider.GetRequiredService<AppDbContext>());
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error"); // friendly error page (SRS 5.2)
    app.UseHsts();
}

app.UseHttpsRedirection();   // HTTP -> HTTPS (SRS 5.3)
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
