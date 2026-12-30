using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SmartSociety.Data;
using SmartSociety.Models;
using SmartSociety.Services;
using SmartSociety.ViewModels;
namespace SmartSociety.Controllers;

[Authorize(Roles = Roles.Admin)]
public class AdminController(AppDb db, UserManager<AppUser> users, AccessService access) : Controller
{
    public async Task<IActionResult> Users()
    {
        ViewBag.Roles = await (from ur in db.UserRoles join r in db.Roles on ur.RoleId equals r.Id select new { ur.UserId, r.Name }).ToDictionaryAsync(x => x.UserId, x => x.Name);
        return View(await db.Users.OrderBy(u => u.FullName).ToListAsync());
    }

    IActionResult UserForm(UserInput i)
    {
        ViewData["Role"] = new SelectList(new[] { Roles.Resident, Roles.Tenant, Roles.Guard });
        return View("Form", i);
    }
    [HttpGet]
    public async Task<IActionResult> EditUser(string? id)
    {
        if (id is null) return UserForm(new());
        var u = await users.FindByIdAsync(id);
        if (u is null) return NotFound();
        return UserForm(new() { FullName = u.FullName, Email = u.Email!, Mobile = u.PhoneNumber ?? "", Role = (await users.GetRolesAsync(u)).First() });
    }
    [HttpPost]
    public async Task<IActionResult> EditUser(string? id, UserInput i)
    {
        if (id is null && i.Password is null) ModelState.AddModelError("Password", "Password is required.");
        if (id is null && i.Role is not (Roles.Resident or Roles.Tenant or Roles.Guard)) ModelState.AddModelError("Role", "Choose a role.");
        if (!ModelState.IsValid) return UserForm(i);
        var u = id is null ? new AppUser() : await users.FindByIdAsync(id);
        if (u is null) return NotFound();
        (u.FullName, u.Email, u.UserName, u.PhoneNumber) = (i.FullName, i.Email, i.Email, i.Mobile);
        var result = id is null ? await users.CreateAsync(u, i.Password!) : await users.UpdateAsync(u);
        if (result.Succeeded && id is null) result = await users.AddToRoleAsync(u, i.Role);
        else if (result.Succeeded && i.Password is not null)
            result = await users.ResetPasswordAsync(u, await users.GeneratePasswordResetTokenAsync(u), i.Password);
        if (result.Succeeded) return RedirectToAction(nameof(Users));
        foreach (var e in result.Errors) ModelState.AddModelError("", e.Description);
        return UserForm(i);
    }
    [HttpPost]
    public async Task<IActionResult> Toggle(string id)
    {
        var u = await users.FindByIdAsync(id);
        if (u is null || id == AccessService.Id(User)) return BadRequest();
        u.IsActive = !u.IsActive;
        u.LockoutEnd = u.IsActive ? null : DateTimeOffset.MaxValue;
        await users.UpdateAsync(u);
        await users.UpdateSecurityStampAsync(u); // signs the user out within a minute
        return RedirectToAction(nameof(Users));
    }

    public async Task<IActionResult> Flats()
    {
        ViewBag.Tenants = (await users.GetUsersInRoleAsync(Roles.Tenant)).Where(u => u.IsActive).ToList();
        return View(await db.Occupancies.Include(o => o.User).Include(o => o.Flat).ThenInclude(f => f.Owner)
            .OrderBy(o => o.Flat.Wing).ThenBy(o => o.Flat.Number).ThenByDescending(o => o.StartDate).ToListAsync());
    }
    async Task<IActionResult> FlatForm(FlatInput i)
    {
        ViewData["OwnerId"] = new SelectList((await users.GetUsersInRoleAsync(Roles.Resident)).Where(u => u.IsActive), "Id", "FullName");
        return View("Form", i);
    }
    [HttpGet]
    public async Task<IActionResult> EditFlat(int? id)
    {
        if (id is null) return await FlatForm(new());
        var f = await db.Flats.FindAsync(id);
        return f is null ? NotFound() : await FlatForm(new() { Wing = f.Wing, Number = f.Number, Floor = f.Floor, OwnerId = f.OwnerId });
    }
    [HttpPost]
    public async Task<IActionResult> EditFlat(int? id, FlatInput i)
    {
        if (!(await users.GetUsersInRoleAsync(Roles.Resident)).Any(u => u.Id == i.OwnerId && u.IsActive)) ModelState.AddModelError("OwnerId", "Choose an active resident.");
        if (await db.Flats.AnyAsync(f => f.Wing == i.Wing && f.Number == i.Number && f.Id != id)) ModelState.AddModelError("Number", "This flat already exists.");
        if (!ModelState.IsValid) return await FlatForm(i);
        var flat = id is null ? new Flat() : await db.Flats.FindAsync(id);
        if (flat is null) return NotFound();
        var ownerChanged = flat.OwnerId != i.OwnerId;
        (flat.Wing, flat.Number, flat.Floor, flat.OwnerId) = (i.Wing, i.Number!.Value, i.Floor!.Value, i.OwnerId);
        if (id is null) db.Flats.Add(flat);
        await db.SaveChangesAsync();
        // A current tenant stays when ownership changes.
        if (ownerChanged && !await db.Occupancies.AnyAsync(o => o.FlatId == flat.Id && o.EndDate == null && o.IsTenant))
            await access.SetOccupantAsync(flat.Id, flat.OwnerId, false);
        return RedirectToAction(nameof(Flats));
    }
    [HttpPost]
    public async Task<IActionResult> Occupy(int flatId, string? tenantId)
    {
        var flat = await db.Flats.FindAsync(flatId);
        if (flat is null) return NotFound();
        var tenant = !string.IsNullOrEmpty(tenantId);
        if (tenant && !(await users.GetUsersInRoleAsync(Roles.Tenant)).Any(u => u.Id == tenantId && u.IsActive)) return BadRequest();
        await access.SetOccupantAsync(flatId, tenant ? tenantId! : flat.OwnerId, tenant);
        return RedirectToAction(nameof(Flats));
    }
}
