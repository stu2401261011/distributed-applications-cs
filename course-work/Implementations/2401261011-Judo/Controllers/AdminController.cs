using FitnessManagementSystem.Data;
using FitnessManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FitnessManagementSystem.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController(UserManager<IdentityUser> users, ApplicationDbContext db, IConfiguration configuration) : Controller
{
    public async Task<IActionResult> Index(string? search)
    {
        var all = await users.Users.OrderBy(u => u.Email).ToListAsync();
        var rows = new List<UserRoleViewModel>();
        foreach (var user in all)
            rows.Add(await ToRow(user));
        ViewBag.Total = rows.Count;
        ViewBag.Admins = rows.Count(r => r.Role == "Admin");
        ViewBag.Users = rows.Count(r => r.Role == "User");
        ViewBag.Search = search;
        if (!string.IsNullOrWhiteSpace(search))
            rows = rows.Where(r => r.Email.Contains(search.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();
        return View(rows);
    }

    private async Task<UserRoleViewModel> ToRow(IdentityUser user)
    {
        var roles = await users.GetRolesAsync(user);
        return new UserRoleViewModel { Id = user.Id, Email = user.Email ?? user.UserName ?? "", Role = roles.Contains("Admin") ? "Admin" : roles.Contains("User") ? "User" : "Без роля", IsCurrentUser = user.Id == users.GetUserId(User) };
    }

    [HttpGet]
    public async Task<IActionResult> EditRole(string id)
    {
        var user = await users.FindByIdAsync(id);
        if (user == null) return NotFound();
        if (user.Id == users.GetUserId(User)) return Forbid();
        return View(await ToRow(user));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditRole(string id, string role)
    {
        var user = await users.FindByIdAsync(id);
        if (user == null) return NotFound();
        if (user.Id == users.GetUserId(User)) return Forbid();
        if (role != "User" && role != "Admin") return BadRequest();
        var row = await ToRow(user);
        // Program.cs requires the configured bootstrap account to remain an administrator.
        if (role == "User" && string.Equals(user.Email, configuration["AdminSeed:Email"], StringComparison.OrdinalIgnoreCase))
        {
            ModelState.AddModelError("", "Първоначалният администратор не може да бъде понижен, докато е конфигуриран в AdminSeed.");
            return View(row);
        }
        await using var transaction = await db.Database.BeginTransactionAsync();
        var current = await users.GetRolesAsync(user);
        var remove = current.Where(r => (r == "User" || r == "Admin") && r != role).ToArray();
        var result = IdentityResult.Success;
        if (!current.Contains(role)) result = await users.AddToRoleAsync(user, role);
        if (result.Succeeded && remove.Length > 0) result = await users.RemoveFromRolesAsync(user, remove);
        if (result.Succeeded) result = await users.UpdateSecurityStampAsync(user);
        if (!result.Succeeded)
        {
            await transaction.RollbackAsync();
            foreach (var error in result.Errors) ModelState.AddModelError("", error.Description);
            return View(row);
        }
        await transaction.CommitAsync();
        TempData["Success"] = "Ролята е обновена успешно.";
        return RedirectToAction(nameof(Index));
    }
}
