namespace SmartSociety.Models;

public class Complaint
{
    public int Id { get; set; }

    public int FlatId { get; set; }

    public Flat Flat { get; set; } = null!;

    public string UserId { get; set; } = "";

    public AppUser User { get; set; } = null!;

    public string Subject { get; set; } = "";

    public string Description { get; set; } = "";

    public Priority Priority { get; set; }

    public ComplaintStatus Status { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}