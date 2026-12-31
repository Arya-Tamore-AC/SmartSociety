using System.ComponentModel.DataAnnotations;

namespace SmartSociety.ViewModels;

public class ResidentProfileViewModel
{
    [Required(ErrorMessage = "Full name is required")]
    [StringLength(60, MinimumLength = 2)]
    [RegularExpression(@"^[A-Za-z][A-Za-z .'\-]{1,59}$",
        ErrorMessage = "Enter a valid name")]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = "";

    [Display(Name = "Email Address")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Mobile number is required")]
    [RegularExpression(@"^[6-9]\d{9}$",
        ErrorMessage = "Enter a valid 10-digit mobile number")]
    [Display(Name = "Mobile Number")]
    public string Mobile { get; set; } = "";
}