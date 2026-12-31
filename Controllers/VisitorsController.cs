using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SmartSociety.Data;
using SmartSociety.Models;
using SmartSociety.Services;
using SmartSociety.ViewModels;
namespace SmartSociety.Controllers;

[Authorize]
public class VisitorsController(AppDb db, AccessService access, PhotoService photos) : Controller
{
    // =============== RESIDENT MODULE START ===============

    [HttpGet]
    public async Task<IActionResult> Index(
        string? search,
        VisitorStatus? status,
        DateOnly? date)
    {
        // Get occupied flats
        ViewBag.Occupied = await access
            .OccupiedFlatIds(User)
            .ToListAsync();


        // Get authorized visitor records
        var query = access.Visitors(User)
                          .AsNoTracking();


        // Resident functionality
        if (User.IsInRole(Roles.Resident) &&
            !User.IsInRole(Roles.Admin) &&
            !User.IsInRole(Roles.Guard))
        {
            // Validate filters
            if (!ModelState.IsValid ||
                (date.HasValue &&
                (date.Value.Year < 1001 ||
                 date.Value.Year > 9998)))
            {
                return BadRequest("Invalid visitor filter.");
            }


            // 1. Visitor count according to status
            ViewBag.Counts = await query
                .GroupBy(v => v.Status)
                .Select(g => new
                {
                    Status = g.Key,
                    Count = g.Count()
                })
                .ToDictionaryAsync(
                    x => x.Status,
                    x => x.Count);


            // 2. Currently inside society
            ViewBag.Inside = await query
                .CountAsync(v =>
                    v.EntryAt != null &&
                    v.ExitAt == null);


            // 3. Search by name or mobile number
            search = search?.Trim();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(v =>
                    v.Name.Contains(search) ||
                    v.Mobile.Contains(search));
            }


            // 4. Filter by visitor status
            if (status.HasValue)
            {
                query = query.Where(v =>
                    v.Status == status.Value);
            }


            // 5. Filter by registration date in IST
            if (date.HasValue)
            {
                var start = date.Value
                    .ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc)
                    .AddMinutes(-330);

                var end = start.AddDays(1);

                query = query.Where(v =>
                    v.CreatedAt >= start &&
                    v.CreatedAt < end);
            }


            // 6. Send selected filters to frontend
            ViewBag.Search = search;

            ViewBag.SelectedStatus = status;

            ViewBag.DateText = date?.ToString(
                "yyyy-MM-dd",
                System.Globalization.CultureInfo.InvariantCulture);
        }


        // Fetch visitor history
        return View(await query
            .Include(v => v.Flat)
            .Include(v => v.DecidedBy)
            .OrderByDescending(v => v.CreatedAt)
            .ThenByDescending(v => v.Id)
            .Take(200)
            .ToListAsync());
    }

    // =============== RESIDENT MODULE END ===============
    public async Task<IActionResult> Photo(int id)
    {
        var v = await access.Visitors(User).FirstOrDefaultAsync(x => x.Id == id);
        if (v is null || !System.IO.File.Exists(photos.FullPath(v.PhotoPath))) return NotFound();
        Response.Headers.CacheControl = "private, no-store";
        return PhysicalFile(photos.FullPath(v.PhotoPath), v.PhotoPath.EndsWith(".png") ? "image/png" : "image/jpeg");
    }
    async Task<IActionResult> CreateForm(VisitorInput i)
    {
        ViewData["FlatId"] = new SelectList(await db.Flats.OrderBy(f => f.Wing).ThenBy(f => f.Number).ToListAsync(), "Id", "Label");
        return View("Form", i);
    }
    [HttpGet, Authorize(Roles = Roles.Guard)] public Task<IActionResult> Create() => CreateForm(new());
    [HttpPost, Authorize(Roles = Roles.Guard), RequestSizeLimit(3 * 1024 * 1024)]
    public async Task<IActionResult> Create(VisitorInput i)
    {
        if (!await db.Flats.AnyAsync(f => f.Id == i.FlatId)) ModelState.AddModelError("FlatId", "Choose a flat.");
        if (!ModelState.IsValid) return await CreateForm(i);
        var file = await photos.SaveAsync(i.Photo!);
        if (file is null) { ModelState.AddModelError("Photo", "Upload a JPG or PNG up to 2 MB."); return await CreateForm(i); }
        db.Visitors.Add(new() { FlatId = i.FlatId!.Value, Name = i.Name, Mobile = i.Mobile, Purpose = i.Purpose, PhotoPath = file, GuardId = AccessService.Id(User) });
        try { await db.SaveChangesAsync(); }
        catch { photos.Delete(file); throw; }
        return RedirectToAction(nameof(Index));
    }
    // Each update repeats the required state in its WHERE clause, so stale or double clicks change nothing.
    [HttpPost, Authorize(Roles = "Resident,Tenant")]
    public async Task<IActionResult> Decide(int id, bool approve)
    {
        var occupied = access.OccupiedFlatIds(User);
        var status = approve ? VisitorStatus.Approved : VisitorStatus.Rejected;
        var me = AccessService.Id(User);
        return Done(await db.Visitors.Where(v => v.Id == id && v.Status == VisitorStatus.Pending && occupied.Contains(v.FlatId))
            .ExecuteUpdateAsync(s => s.SetProperty(v => v.Status, status).SetProperty(v => v.DecidedById, me).SetProperty(v => v.DecidedAt, DateTime.UtcNow)));
    }
    [HttpPost, Authorize(Roles = Roles.Guard)]
    public async Task<IActionResult> Entry(int id) => Done(await db.Visitors.Where(v => v.Id == id && v.Status == VisitorStatus.Approved && v.EntryAt == null)
        .ExecuteUpdateAsync(s => s.SetProperty(v => v.EntryAt, DateTime.UtcNow)));
    [HttpPost]
    public async Task<IActionResult> Exit(int id)
    {
        var q = db.Visitors.Where(v => v.Id == id && v.EntryAt != null && v.ExitAt == null);
        if (!User.IsInRole(Roles.Admin) && !User.IsInRole(Roles.Guard))
        {
            var occupied = access.OccupiedFlatIds(User);
            q = q.Where(v => occupied.Contains(v.FlatId));
        }
        return Done(await q.ExecuteUpdateAsync(s => s.SetProperty(v => v.ExitAt, DateTime.UtcNow)));
    }
    IActionResult Done(int rows)
    {
        if (rows == 0) TempData["Msg"] = "Nothing changed. The request was already handled or you are not allowed to do that.";
        return RedirectToAction(nameof(Index));
    }
}
