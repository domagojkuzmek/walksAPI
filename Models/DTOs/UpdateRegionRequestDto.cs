namespace asp.net_api.Models;

public class UpdateRegionRequestDto
{
    public required string Code { get; set; }
    public required string Name { get; set; }
    public string? RegionImageUrl { get; set; }
}