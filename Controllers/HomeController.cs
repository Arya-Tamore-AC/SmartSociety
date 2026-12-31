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

        ViewBag.Pending = await db.Visitors.CountAsync(v =>
            v.Status == VisitorStatus.Pending &&
            occupied.Contains(v.FlatId));


        // ================= RESIDENT MODULE START =================

        if (User.IsInRole(Roles.Resident))
        {
            var userId = AccessService.Id(User);

            // 1. Pending Maintenance Bills Count
            ViewBag.PendingBills = await db.Maintenances
                .CountAsync(m =>
                    mine.Contains(m.FlatId) &&
                    m.Status == PayStatus.Pending);


            // 2. Total Pending Maintenance Amount
            ViewBag.TotalPendingAmount = await db.Maintenances
                .Where(m =>
                    mine.Contains(m.FlatId) &&
                    m.Status == PayStatus.Pending)
                .SumAsync(m => (decimal?)m.Amount) ?? 0m;


            // 3. Active Complaints Count
            ViewBag.ActiveComplaints = await db.Complaints
                .CountAsync(c =>
                    c.UserId == userId &&
                    (c.Status == ComplaintStatus.Open ||
                     c.Status == ComplaintStatus.InProgress));


            // 4. Latest Five Announcements
            ViewBag.LatestAnnouncements = await db.Announcements
                .OrderByDescending(a => a.CreatedAt)
                .Take(5)
                .ToListAsync();
        }

        // ================= RESIDENT MODULE END =================


        return View(await db.Occupancies
            .Include(o => o.User)
            .Include(o => o.Flat)
            .ThenInclude(f => f.Owner)
            .Where(o => o.EndDate == null &&
                        mine.Contains(o.FlatId))
            .ToListAsync());
    }


    [AllowAnonymous]
    public IActionResult Error() =>
        Content("Something went wrong. Please try again.");
}