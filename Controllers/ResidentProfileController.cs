using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartSociety.Models;
using SmartSociety.Services;
using SmartSociety.ViewModels;

namespace SmartSociety.Controllers;

[Authorize(Roles = Roles.Resident)]
public class ResidentProfileController : Controller
{
    private readonly UserManager<AppUser> _userManager;
    private readonly SignInManager<AppUser> _signInManager;
    private readonly AccessService _access;

    // Constructor Dependency Injection
    public ResidentProfileController(
        UserManager<AppUser> userManager,
        SignInManager<AppUser> signInManager,
        AccessService access)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _access = access;
    }


    // Display Resident Profile
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);

        if (user == null)
        {
            return NotFound();
        }

        var model = new ResidentProfileViewModel
        {
            FullName = user.FullName,
            Email = user.Email ?? "",
            Mobile = user.PhoneNumber ?? ""
        };

        ViewBag.Flats = await _access.MyFlats(User)
            .ToListAsync();

        return View(model);
    }


    // Update Resident Profile
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(
        ResidentProfileViewModel model)
    {
        var user = await _userManager.GetUserAsync(User);

        if (user == null)
        {
            return NotFound();
        }

        // Keep original email
        model.Email = user.Email ?? "";
        ModelState.Remove(nameof(model.Email));

        if (ModelState.IsValid)
        {
            user.FullName = model.FullName.Trim();

            IdentityResult result;

            if (user.PhoneNumber != model.Mobile)
            {
                result = await _userManager
                    .SetPhoneNumberAsync(user, model.Mobile);
            }
            else
            {
                result = await _userManager.UpdateAsync(user);
            }

            if (result.Succeeded)
            {
                await _signInManager.RefreshSignInAsync(user);

                TempData["Success"] =
                    "Profile updated successfully.";

                return RedirectToAction(nameof(Index));
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }
        }

        ViewBag.Flats = await _access.MyFlats(User)
            .ToListAsync();

        return View(model);
    }

    // ================= CHANGE PASSWORD START =================


    // Display Change Password Page
    [HttpGet]
    public IActionResult ChangePassword()
    {
        return View(new ChangePasswordViewModel());
    }


    // Update Password
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(
        ChangePasswordViewModel model)
    {
        // Check validation
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // Get logged-in resident
        var user = await _userManager.GetUserAsync(User);

        if (user == null)
        {
            return NotFound();
        }

        // Check old and new passwords are different
        if (model.CurrentPassword == model.NewPassword)
        {
            ModelState.AddModelError("NewPassword",
                "New password must be different from current password.");

            return View(model);
        }

        // Verify current password and update new password
        var result = await _userManager.ChangePasswordAsync(
            user,
            model.CurrentPassword,
            model.NewPassword
        );

        // Password changed successfully
        if (result.Succeeded)
        {
            await _signInManager.RefreshSignInAsync(user);

            TempData["Success"] =
                "Password changed successfully.";

            return RedirectToAction(nameof(Index));
        }

        // Display errors
        foreach (var error in result.Errors)
        {
            ModelState.AddModelError("", error.Description);
        }

        return View(model);
    }


   
}