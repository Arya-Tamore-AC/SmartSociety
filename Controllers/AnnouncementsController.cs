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
public class AnnouncementsController(AppDb db) : Controller
{
    public async Task<IActionResult> Index() => View(await db.Announcements.OrderByDescending(a => a.CreatedAt).ToListAsync());
    IActionResult CreateForm(AnnouncementInput i) { ViewData["Type"] = new SelectList(Enum.GetNames<NoticeType>()); return View("Form", i); }
    [HttpGet, Authorize(Roles = Roles.Admin)] public IActionResult Create() => CreateForm(new());
    [HttpPost, Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Create(AnnouncementInput i)
    {
        if (!ModelState.IsValid) return CreateForm(i);
        db.Announcements.Add(new() { Title = i.Title, Body = i.Body, Type = i.Type, CreatedById = AccessService.Id(User) });
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
    [HttpPost, Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(int id) { await db.Announcements.Where(a => a.Id == id).ExecuteDeleteAsync(); return RedirectToAction(nameof(Index)); }
}
