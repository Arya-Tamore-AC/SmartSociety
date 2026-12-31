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
    // ============ RESIDENT MODULE START ============

    [HttpGet]
    public async Task<IActionResult> Index(
        string? search,
        NoticeType? category,
        DateOnly? date)
    {
        // Fetch announcements
        var query = db.Announcements.AsNoTracking();


        // Resident functionality
        if (User.IsInRole(Roles.Resident) &&
            !User.IsInRole(Roles.Admin))
        {
            // Validate filters
            if (!ModelState.IsValid ||
                date?.Year is < 1001 or > 9998)
            {
                return BadRequest("Invalid announcement filter.");
            }


            // 1. Total Announcements Count
            ViewBag.Total = await query.CountAsync();


            // 2. Search by Announcement Title
            search = search?.Trim();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(a =>
                    a.Title.Contains(search));
            }


            // 3. Filter by Category
            if (category.HasValue)
            {
                query = query.Where(a =>
                    a.Type == category.Value);
            }


            // 4. Filter by Date (IST)
            if (date.HasValue)
            {
                var start = date.Value
                    .ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc)
                    .AddMinutes(-330);

                var end = start.AddDays(1);

                query = query.Where(a =>
                    a.CreatedAt >= start &&
                    a.CreatedAt < end);
            }


            // 5. Send selected values to frontend
            ViewBag.Search = search;

            ViewBag.Category = category;

            ViewBag.DateText = date?.ToString(
                "yyyy-MM-dd",
                System.Globalization.CultureInfo.InvariantCulture);
        }


        // Latest announcements first
        return View(await query
            .OrderByDescending(a => a.CreatedAt)
            .ThenByDescending(a => a.Id)
            .ToListAsync());
    }

    // ============ RESIDENT MODULE END ============


    // Prepare Announcement Form
    IActionResult CreateForm(AnnouncementInput i)
    {
        ViewData["Type"] = new SelectList(
            Enum.GetNames<NoticeType>());

        return View("Form", i);
    }


    // Display Create Announcement Page - Admin Only
    [HttpGet, Authorize(Roles = Roles.Admin)]
    public IActionResult Create()
    {
        return CreateForm(new());
    }


    // Publish Announcement - Admin Only
    [HttpPost, Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Create(
        AnnouncementInput i)
    {
        if (!ModelState.IsValid)
        {
            return CreateForm(i);
        }

        db.Announcements.Add(new()
        {
            Title = i.Title,
            Body = i.Body,
            Type = i.Type,
            CreatedById = AccessService.Id(User)
        });

        await db.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }


    // Delete Announcement - Admin Only
    [HttpPost, Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(int id)
    {
        await db.Announcements
            .Where(a => a.Id == id)
            .ExecuteDeleteAsync();

        return RedirectToAction(nameof(Index));
    }
}