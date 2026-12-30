namespace SmartSociety.Models;

public static class Roles
{
    public const string Admin = "Admin";
    public const string Resident = "Resident";
    public const string Tenant = "Tenant";
    public const string Guard = "Guard";

    public static readonly string[] All =
    [
        Admin,
        Resident,
        Tenant,
        Guard
    ];
}