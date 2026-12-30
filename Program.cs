using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartSociety.Data;
using SmartSociety.Models;
using SmartSociety.Services;

var b = WebApplication.CreateBuilder(args);
b.Services.AddDbContext<AppDb>(o => o.UseMySQL(b.Configuration.GetConnectionString("Default")!));
b.Services.AddIdentity<AppUser, IdentityRole>(o => { o.User.RequireUniqueEmail = true; o.Password.RequiredLength = 8; o.Lockout.MaxFailedAccessAttempts = 5; })
    .AddEntityFrameworkStores<AppDb>().AddDefaultTokenProviders();
b.Services.ConfigureApplicationCookie(o => { o.ExpireTimeSpan = TimeSpan.FromMinutes(20); o.SlidingExpiration = true; o.Cookie.HttpOnly = true; o.LoginPath = "/Account/Login"; o.AccessDeniedPath = "/Account/Denied"; });
b.Services.Configure<SecurityStampValidatorOptions>(o => o.ValidationInterval = TimeSpan.FromMinutes(1));
b.Services.AddScoped<PhotoService>();
b.Services.AddScoped<AccessService>();
b.Services.AddControllersWithViews(o => o.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));
var app = b.Build();
if (!app.Environment.IsDevelopment()) { app.UseExceptionHandler("/Home/Error"); app.UseHsts(); }
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");
await Seed.RunAsync(app.Services, app.Configuration);
app.Run();
