using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentDetails_HotelReservationSystem.Data;
using StudentDetails_HotelReservationSystem.Models;
using StudentDetails_HotelReservationSystem.Services;
using StudentDetails_HotelReservationSystem.ViewModels;

namespace StudentDetails_HotelReservationSystem.Controllers;

// ACC-6 / BR-12: only the Administrator can create and delete user accounts.
[Authorize(Roles = UserRoles.Administrator)]
public class UsersController : Controller
{
    private readonly AppDbContext _db;
    public UsersController(AppDbContext db) { _db = db; }

    public async Task<IActionResult> Index()
    {
        return View(await _db.Users.OrderBy(u => u.Username).ToListAsync());
    }

    public IActionResult Create()
    {
        ViewBag.Roles = new SelectList(UserRoles.All);
        return View(new UserCreateViewModel());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(UserCreateViewModel vm)
    {
        if (await _db.Users.AnyAsync(u => u.Username == vm.Username))
            ModelState.AddModelError(nameof(vm.Username), "This username is already taken.");
        if (!UserRoles.All.Contains(vm.Role))
            ModelState.AddModelError(nameof(vm.Role), "Select a valid role.");
        if (!ModelState.IsValid)
        {
            ViewBag.Roles = new SelectList(UserRoles.All, vm.Role);
            return View(vm);
        }

        var user = new User
        {
            Username = vm.Username.Trim(),
            FullName = vm.FullName.Trim(),
            Role = vm.Role,
            PasswordHash = PasswordHelper.Hash(vm.Password)   // store the hash only
        };
        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        TempData["Success"] = "User created.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var user = await _db.Users.FindAsync(id);
        if (user == null) return NotFound();
        return View(user);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var user = await _db.Users.FindAsync(id);
        if (user == null) return NotFound();

        // The administrator cannot delete the account he or she is using.
        if (user.UserId == User.GetUserId())
        {
            TempData["Error"] = "You cannot delete your own account.";
            return RedirectToAction(nameof(Index));
        }

        // Keep at least one administrator.
        if (user.Role == UserRoles.Administrator &&
            await _db.Users.CountAsync(u => u.Role == UserRoles.Administrator) <= 1)
        {
            TempData["Error"] = "The last administrator account cannot be deleted.";
            return RedirectToAction(nameof(Index));
        }

        _db.Users.Remove(user);
        await _db.SaveChangesAsync();
        TempData["Success"] = "User deleted.";
        return RedirectToAction(nameof(Index));
    }
}
