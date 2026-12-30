namespace SmartSociety.Models;

public class Flat
{
    public int Id { get; set; }

    public string Wing { get; set; } = "";

    public int Number { get; set; }

    public int Floor { get; set; }

    public string OwnerId { get; set; } = "";

    public AppUser Owner { get; set; } = null!;

    public string Label => $"{Wing}-{Number}";
}