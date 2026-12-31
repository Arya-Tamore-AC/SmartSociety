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
public class ComplaintsController(AppDb db, AccessService access)
    : Controller
{
    // ============ RESIDENT MODULE START ============

    [HttpGet]
    public async Task<IActionResult> Index(
        string? search,
        ComplaintStatus? status,
        Priority? priority)
    {
        var admin = User.IsInRole(Roles.Admin);

        var query = db.Complaints.AsNoTracking();


        // Resident and Tenant can see their own complaints
        if (!admin)
        {
            var me = AccessService.Id(User);

            query = query.Where(c => c.UserId == me);
        }


        // Resident dashboard functionality
        if (!admin && User.IsInRole(Roles.Resident))
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("Invalid filter.");
            }


            // 1. Complaint count according to status
            ViewBag.Counts = await query
                .GroupBy(c => c.Status)
                .Select(g => new
                {
                    Status = g.Key,
                    Count = g.Count()
                })
                .ToDictionaryAsync(
                    x => x.Status,
                    x => x.Count);


            // 2. Search by complaint subject
            search = search?.Trim();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(c =>
                    c.Subject.Contains(search));
            }


            // 3. Filter by complaint status
            if (status.HasValue)
            {
                query = query.Where(c =>
                    c.Status == status.Value);
            }


            // 4. Filter by complaint priority
            if (priority.HasValue)
            {
                query = query.Where(c =>
                    c.Priority == priority.Value);
            }


            // 5. Send selected values to frontend
            ViewBag.Search = search;
            ViewBag.SelectedStatus = status;
            ViewBag.SelectedPriority = priority;
        }


        // Fetch complaint records
        return View(await query
            .Include(c => c.Flat)
            .Include(c => c.User)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync());
    }

    // ============ RESIDENT MODULE END ============


    // Prepare Complaint Form
    async Task<IActionResult> CreateForm(ComplaintInput i)
    {
        ViewData["FlatId"] = new SelectList(
            await access.MyFlats(User).ToListAsync(),
            "Id",
            "Label");

        ViewData["Priority"] = new SelectList(
            Enum.GetNames<Priority>());

        return View("Form", i);
    }


    // Display Complaint Registration Form
    [HttpGet, Authorize(Roles = "Resident,Tenant")]
    public Task<IActionResult> Create()
    {
        return CreateForm(new());
    }


    // Register New Complaint
    [HttpPost, Authorize(Roles = "Resident,Tenant")]
    public async Task<IActionResult> Create(ComplaintInput i)
    {
        if (!await access.MyFlats(User)
            .AnyAsync(f => f.Id == i.FlatId))
        {
            ModelState.AddModelError(
                "FlatId",
                "Choose your flat.");
        }

        if (!ModelState.IsValid)
        {
            return await CreateForm(i);
        }

        db.Complaints.Add(new()
        {
            FlatId = i.FlatId!.Value,
            UserId = AccessService.Id(User),
            Subject = i.Subject,
            Description = i.Description,
            Priority = i.Priority
        });

        await db.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }


    // Update Complaint Status - Admin Only
    [HttpPost, Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Status(
        int id,
        ComplaintStatus status)
    {
        if (!Enum.IsDefined(status))
        {
            return BadRequest();
        }

        await db.Complaints
            .Where(c => c.Id == id)
            .ExecuteUpdateAsync(s =>
                s.SetProperty(c => c.Status, status));

        return RedirectToAction(nameof(Index));
    }
}