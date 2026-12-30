namespace SmartSociety.Models;

public class Announcement
{
    public int Id { get; set; }

    public string Title { get; set; } = "";

    public string Body { get; set; } = "";

    public NoticeType Type { get; set; }

    public string CreatedById { get; set; } = "";

    public AppUser CreatedBy { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}