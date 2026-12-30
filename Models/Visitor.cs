namespace SmartSociety.Models;

public class Visitor
{
    public int Id { get; set; }

    public int FlatId { get; set; }

    public Flat Flat { get; set; } = null!;

    public string Name { get; set; } = "";

    public string Mobile { get; set; } = "";

    public string Purpose { get; set; } = "";

    public string PhotoPath { get; set; } = "";

    public VisitorStatus Status { get; set; }

    public string GuardId { get; set; } = "";

    public AppUser Guard { get; set; } = null!;

    public string? DecidedById { get; set; }

    public AppUser? DecidedBy { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? DecidedAt { get; set; }

    public DateTime? EntryAt { get; set; }

    public DateTime? ExitAt { get; set; }
}