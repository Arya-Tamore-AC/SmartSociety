using System.ComponentModel.DataAnnotations;

namespace SmartSociety.ViewModels;

public class ChangePasswordViewModel
{
    // Current Password
    [Required(ErrorMessage = "Current password is required")]
    [DataType(DataType.Password)]
    [Display(Name = "Current Password")]
    public string CurrentPassword { get; set; } = "";


    // New Password
    [Required(ErrorMessage = "New password is required")]
    [DataType(DataType.Password)]
    [Display(Name = "New Password")]
    [MinLength(8, ErrorMessage =
        "Password must contain at least 8 characters")]
    [RegularExpression(
        @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^A-Za-z0-9]).{8,}$",
        ErrorMessage = "Password must contain uppercase, lowercase, digit and special character")]
    public string NewPassword { get; set; } = "";


    // Confirm Password
    [Required(ErrorMessage = "Confirm password is required")]
    [DataType(DataType.Password)]
    [Display(Name = "Confirm New Password")]
    [Compare("NewPassword",
        ErrorMessage = "New password and confirm password do not match")]
    public string ConfirmPassword { get; set; } = "";
}