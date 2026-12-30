using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using SmartSociety.Data;
using SmartSociety.Models;
namespace SmartSociety.Services;

/// <summary>Record-level rules: which flats and visitors a signed-in person may see or act on.</summary>
public class AccessService(AppDb db)
{
    public static string Id(ClaimsPrincipal u) => u.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public IQueryable<Flat> MyFlats(ClaimsPrincipal u)
    {
        var me = Id(u);
        return db.Flats.Where(f => f.OwnerId == me || db.Occupancies.Any(o => o.FlatId == f.Id && o.UserId == me && o.EndDate == null));
    }
    public IQueryable<int> OccupiedFlatIds(ClaimsPrincipal u)
    {
        var me = Id(u);
        return db.Occupancies.Where(o => o.UserId == me && o.EndDate == null).Select(o => o.FlatId);
    }
    public IQueryable<Visitor> Visitors(ClaimsPrincipal u)
    {
        if (u.IsInRole(Roles.Admin) || u.IsInRole(Roles.Guard)) return db.Visitors;
        var me = Id(u);
        // Owners see their flats; a tenant sees only visitors from their own tenancy.
        return db.Visitors.Where(v => v.Flat.OwnerId == me || db.Occupancies.Any(o => o.FlatId == v.FlatId && o.UserId == me && o.EndDate == null && v.CreatedAt >= o.StartDate));
    }
    /// <summary>Ends the current occupancy, starts a new one and cancels visitors who have not entered.</summary>
    public async Task SetOccupantAsync(int flatId, string userId, bool tenant)
    {
        await using var tx = await db.Database.BeginTransactionAsync();
        await db.Occupancies.Where(o => o.FlatId == flatId && o.EndDate == null)
            .ExecuteUpdateAsync(s => s.SetProperty(o => o.EndDate, DateTime.UtcNow).SetProperty(o => o.CurrentKey, (int?)null));
        await db.Visitors.Where(v => v.FlatId == flatId && v.EntryAt == null)
            .ExecuteUpdateAsync(s => s.SetProperty(v => v.Status, VisitorStatus.Rejected));
        db.Occupancies.Add(new() { FlatId = flatId, UserId = userId, IsTenant = tenant, CurrentKey = flatId });
        await db.SaveChangesAsync();
        await tx.CommitAsync();
    }
}
