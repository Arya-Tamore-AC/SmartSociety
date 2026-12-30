namespace SmartSociety.Models;

public class FlatOccupancy
{
    public int Id { get; set; }

    public int FlatId { get; set; }

    public Flat Flat { get; set; } = null!;

    public string UserId { get; set; } = "";

    public AppUser User { get; set; } = null!;

    public bool IsTenant { get; set; }

    public DateTime StartDate { get; set; } = DateTime.UtcNow;

    public DateTime? EndDate { get; set; }

    public int? CurrentKey { get; set; }
}