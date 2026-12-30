using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SmartSociety.Models;
namespace SmartSociety.Data;

public class AppDb(DbContextOptions<AppDb> options) : IdentityDbContext<AppUser>(options)
{
    public DbSet<Flat> Flats => Set<Flat>();
    public DbSet<FlatOccupancy> Occupancies => Set<FlatOccupancy>();
    public DbSet<Maintenance> Maintenances => Set<Maintenance>();
    public DbSet<Complaint> Complaints => Set<Complaint>();
    public DbSet<Announcement> Announcements => Set<Announcement>();
    public DbSet<Visitor> Visitors => Set<Visitor>();

    protected override void ConfigureConventions(ModelConfigurationBuilder c)
    {
        c.Properties<PayStatus>().HaveConversion<string>().HaveMaxLength(20);
        c.Properties<PayMethod>().HaveConversion<string>().HaveMaxLength(20);
        c.Properties<ComplaintStatus>().HaveConversion<string>().HaveMaxLength(20);
        c.Properties<Priority>().HaveConversion<string>().HaveMaxLength(20);
        c.Properties<NoticeType>().HaveConversion<string>().HaveMaxLength(20);
        c.Properties<VisitorStatus>().HaveConversion<string>().HaveMaxLength(20);
        c.Properties<decimal>().HavePrecision(10, 2);
    }
    protected override void OnModelCreating(ModelBuilder m)
    {
        base.OnModelCreating(m);
        m.Entity<Flat>().HasIndex(f => new { f.Wing, f.Number }).IsUnique();
        m.Entity<FlatOccupancy>().HasIndex(o => o.CurrentKey).IsUnique();
        m.Entity<Maintenance>().HasIndex(x => new { x.FlatId, x.Period }).IsUnique();
        foreach (var fk in m.Model.GetEntityTypes().Where(e => e.ClrType.Namespace == typeof(Flat).Namespace).SelectMany(e => e.GetForeignKeys()))
            fk.DeleteBehavior = DeleteBehavior.Restrict;
    }
}
public static class Seed
{
    public static async Task RunAsync(IServiceProvider sp, IConfiguration cfg)
    {
        using var scope = sp.CreateScope();
        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        foreach (var r in Roles.All) if (!await roles.RoleExistsAsync(r)) await roles.CreateAsync(new(r));
        var email = cfg["Seed:AdminEmail"]!;
        if (await users.FindByEmailAsync(email) is not null) return;
        var admin = new AppUser { UserName = email, Email = email, FullName = "Society Admin" };
        var result = await users.CreateAsync(admin, cfg["Seed:AdminPassword"]!);
        if (!result.Succeeded) throw new InvalidOperationException(string.Join("; ", result.Errors.Select(e => e.Description)));
        await users.AddToRoleAsync(admin, Roles.Admin);
    }
}
