using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SmartSociety.Data;
using SmartSociety.Models;
using SmartSociety.Services;
using SmartSociety.ViewModels;
namespace SmartSociety.Controllers;

[Authorize(Roles = "Admin,Resident,Tenant")]
public class ComplaintsController(AppDb db, AccessService access) : Controller
{
    public async Task<IActionResult> Index()
    {
        var me = AccessService.Id(User);
        return View(await db.Complaints.Include(c => c.Flat).Include(c => c.User)
            .Where(c => User.IsInRole(Roles.Admin) || c.UserId == me).OrderByDescending(c => c.CreatedAt).ToListAsync());
    }
    async Task<IActionResult> CreateForm(ComplaintInput i)
    {
        ViewData["FlatId"] = new SelectList(await access.MyFlats(User).ToListAsync(), "Id", "Label");
        ViewData["Priority"] = new SelectList(Enum.GetNames<Priority>());
        return View("Form", i);
    }
    [HttpGet, Authorize(Roles = "Resident,Tenant")] public Task<IActionResult> Create() => CreateForm(new());
    [HttpPost, Authorize(Roles = "Resident,Tenant")]
    public async Task<IActionResult> Create(ComplaintInput i)
    {
        if (!await access.MyFlats(User).AnyAsync(f => f.Id == i.FlatId)) ModelState.AddModelError("FlatId", "Choose your flat.");
        if (!ModelState.IsValid) return await CreateForm(i);
        db.Complaints.Add(new() { FlatId = i.FlatId!.Value, UserId = AccessService.Id(User), Subject = i.Subject, Description = i.Description, Priority = i.Priority });
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
    [HttpPost, Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Status(int id, ComplaintStatus status)
    {
        if (!Enum.IsDefined(status)) return BadRequest();
        await db.Complaints.Where(c => c.Id == id).ExecuteUpdateAsync(s => s.SetProperty(c => c.Status, status));
        return RedirectToAction(nameof(Index));
    }
}
