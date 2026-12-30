using System.ComponentModel.DataAnnotations;
using SmartSociety.Models;
namespace SmartSociety.ViewModels;
using R = System.ComponentModel.DataAnnotations.RequiredAttribute;
using Re = System.ComponentModel.DataAnnotations.RegularExpressionAttribute;

public static class Rx { public const string Mobile = @"^[6-9]\d{9}$", Name = @"^[A-Za-z][A-Za-z .'\-]{1,59}$", Password = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^A-Za-z0-9]).{8,}$", PwdMsg = "Use 8+ characters with upper, lower, digit and symbol."; }
public class LoginInput { [R, EmailAddress] public string Email { get; set; } = ""; [R, DataType(DataType.Password)] public string Password { get; set; } = ""; }
public class UserInput
{
    [R, Re(Rx.Name), Display(Name = "Full name")] public string FullName { get; set; } = "";
    [R, EmailAddress] public string Email { get; set; } = "";
    [R, Re(Rx.Mobile, ErrorMessage = "Enter a 10-digit mobile number.")] public string Mobile { get; set; } = "";
    [R, UIHint("Select")] public string Role { get; set; } = "";
    [DataType(DataType.Password), Re(Rx.Password, ErrorMessage = Rx.PwdMsg), Display(Name = "Password (blank keeps current)")] public string? Password { get; set; }
}
public class FlatInput
{
    [R, Re("^[A-Z]{1,3}$", ErrorMessage = "1-3 capital letters.")] public string Wing { get; set; } = "";
    [R, Range(1, 9999)] public int? Number { get; set; }
    [R, Range(0, 100)] public int? Floor { get; set; }
    [R, UIHint("Select"), Display(Name = "Owner")] public string OwnerId { get; set; } = "";
}
public class VisitorInput
{
    [R, Re(Rx.Name)] public string Name { get; set; } = "";
    [R, Re(Rx.Mobile, ErrorMessage = "Enter a 10-digit mobile number.")] public string Mobile { get; set; } = "";
    [R, StringLength(200)] public string Purpose { get; set; } = "";
    [R, UIHint("Select"), Display(Name = "Flat")] public int? FlatId { get; set; }
    [R, Display(Name = "Photo (JPG or PNG, max 2 MB)")] public IFormFile? Photo { get; set; }
}
public class ComplaintInput
{
    [R, UIHint("Select"), Display(Name = "Flat")] public int? FlatId { get; set; }
    [R, StringLength(100, MinimumLength = 3)] public string Subject { get; set; } = "";
    [R, StringLength(1000, MinimumLength = 5), DataType(DataType.MultilineText)] public string Description { get; set; } = "";
    [UIHint("Select")] public Priority Priority { get; set; } = Priority.Medium;
}
public class AnnouncementInput
{
    [R, StringLength(120)] public string Title { get; set; } = "";
    [R, StringLength(2000), DataType(DataType.MultilineText)] public string Body { get; set; } = "";
    [UIHint("Select")] public NoticeType Type { get; set; }
}
