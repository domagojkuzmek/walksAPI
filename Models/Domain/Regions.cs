namespace asp.net_api.Models.Domain;

public class Regions
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? RegionImageUrl { get; set; } = string.Empty;
}