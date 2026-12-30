using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartSociety.Data;
using SmartSociety.Models;
using SmartSociety.Services;
namespace SmartSociety.Controllers;

[Authorize]
public class HomeController(AppDb db, AccessService access) : Controller
{
    public async Task<IActionResult> Index()
    {
        var mine = access.MyFlats(User).Select(f => f.Id);
        var occupied = access.OccupiedFlatIds(User);
        ViewBag.Me = await db.Users.FindAsync(AccessService.Id(User));
        ViewBag.Pending = await db.Visitors.CountAsync(v => v.Status == VisitorStatus.Pending && occupied.Contains(v.FlatId));
        return View(await db.Occupancies.Include(o => o.User).Include(o => o.Flat).ThenInclude(f => f.Owner)
            .Where(o => o.EndDate == null && mine.Contains(o.FlatId)).ToListAsync());
    }
    [AllowAnonymous] public IActionResult Error() => Content("Something went wrong. Please try again.");
}
