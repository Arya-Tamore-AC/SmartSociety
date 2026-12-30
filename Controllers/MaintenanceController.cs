using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartSociety.Data;
using SmartSociety.Models;
using SmartSociety.Services;
namespace SmartSociety.Controllers;

[Authorize(Roles = "Admin,Resident,Tenant")]
public class MaintenanceController(AppDb db, AccessService access) : Controller
{
    IQueryable<Maintenance> Visible { get { if (User.IsInRole(Roles.Admin)) return db.Maintenances; var flats = access.MyFlats(User).Select(f => f.Id); return db.Maintenances.Where(m => flats.Contains(m.FlatId)); } }

    public async Task<IActionResult> Index() => View(await Visible.Include(m => m.Flat).Include(m => m.PaidBy).OrderByDescending(m => m.Period).ToListAsync());

    [HttpPost, Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Generate(string period, decimal amount)
    {
        if (!Regex.IsMatch(period ?? "", @"^\d{4}-(0[1-9]|1[0-2])$") || amount is <= 0 or > 1_000_000) return BadRequest("Invalid month or amount.");
        var ids = await db.Flats.Where(f => !db.Maintenances.Any(m => m.FlatId == f.Id && m.Period == period)).Select(f => f.Id).ToListAsync();
        db.Maintenances.AddRange(ids.Select(id => new Maintenance { FlatId = id, Period = period!, Amount = amount }));
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
    [HttpPost, Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Change(int id, decimal amount, bool delete)
    {
        var q = db.Maintenances.Where(m => m.Id == id && m.Status == PayStatus.Pending);
        if (delete) await q.ExecuteDeleteAsync();
        else if (amount is > 0 and <= 1_000_000) await q.ExecuteUpdateAsync(s => s.SetProperty(m => m.Amount, amount));
        return RedirectToAction(nameof(Index));
    }
    // Demo payment: records the method only. One row per flat and month, so owner and tenant see the same status.
    [HttpPost]
    public async Task<IActionResult> Pay(int id, PayMethod method)
    {
        if (!Enum.IsDefined(method) || (!User.IsInRole(Roles.Admin) && method == PayMethod.Cash)) return BadRequest();
        var me = AccessService.Id(User);
        var rows = await Visible.Where(m => m.Id == id && m.Status == PayStatus.Pending).ExecuteUpdateAsync(s => s
            .SetProperty(m => m.Status, PayStatus.Paid).SetProperty(m => m.PaidAmount, m => m.Amount)
            .SetProperty(m => m.Method, method).SetProperty(m => m.PaidById, me).SetProperty(m => m.PaidAt, DateTime.UtcNow));
        if (rows == 0) TempData["Msg"] = "This bill is already paid or is not yours.";
        return RedirectToAction(nameof(Index));
    }
}
