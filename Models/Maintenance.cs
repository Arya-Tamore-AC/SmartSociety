namespace SmartSociety.Models;

public class Maintenance
{
    public int Id { get; set; }

    public int FlatId { get; set; }

    public Flat Flat { get; set; } = null!;

    public string Period { get; set; } = "";

    public decimal Amount { get; set; }

    public decimal PaidAmount { get; set; }

    public PayStatus Status { get; set; }

    public PayMethod? Method { get; set; }

    public string? PaidById { get; set; }

    public AppUser? PaidBy { get; set; }

    public DateTime? PaidAt { get; set; }
}