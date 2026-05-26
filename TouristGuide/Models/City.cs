namespace TouristGuide.Models;

public class City
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Region { get; set; } = string.Empty;
    public int Population { get; set; }
    public string History { get; set; } = string.Empty;
    public string? CoatOfArmsImageUrl { get; set; }
    public string PhotoImageUrl { get; set; } = string.Empty;

    public ICollection<Attraction> Attractions { get; set; } = new List<Attraction>();
}
