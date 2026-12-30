using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SmartSociety.Models;
using SmartSociety.ViewModels;
namespace SmartSociety.Controllers;

public class AccountController(SignInManager<AppUser> signIn, UserManager<AppUser> users) : Controller
{
    [HttpGet] public IActionResult Login() => View("Form", new LoginInput());
    [HttpPost]
    public async Task<IActionResult> Login(LoginInput input, string? returnUrl)
    {
        if (ModelState.IsValid)
        {
            var user = await users.FindByEmailAsync(input.Email);
            if (user is { IsActive: true } && (await signIn.PasswordSignInAsync(user, input.Password, false, true)).Succeeded)
                return LocalRedirect(Url.IsLocalUrl(returnUrl) ? returnUrl : "/");
            ModelState.AddModelError("", "Sign-in failed. Check your details, or ask the admin if your account is locked.");
        }
        return View("Form", input);
    }
    [HttpPost, Authorize] public async Task<IActionResult> Logout() { await signIn.SignOutAsync(); return RedirectToAction(nameof(Login)); }
    public IActionResult Denied() => Content("You do not have access to this page.");
}
