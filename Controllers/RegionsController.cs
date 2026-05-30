using asp.net_api.Data;
using Microsoft.AspNetCore.Mvc;
using asp.net_api.Models;
using asp.net_api.Models.Domain;
using Microsoft.EntityFrameworkCore;

namespace asp.net_api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RegionsController : ControllerBase
{
    // Constructor injection
    private readonly WalksDbContext dbContext;
    public RegionsController(WalksDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    // GET ALL REGIONS
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var regionsList = await dbContext.Regions.ToListAsync();

        var regionsDtoList = new List<RegionsDTO>();

        foreach (var region in regionsList)
        {
            regionsDtoList.Add(

                new RegionsDTO()
                {
                    Id = region.Id,
                    Code = region.Code,
                    Name = region.Name,
                    RegionImageUrl = region.RegionImageUrl
                }
            );
        }
        return Ok(regionsDtoList);
    }

    // GET SINGLE REGION
    [HttpGet]
    [Route("{Id}")]
    public async Task<IActionResult> GetByID(Guid Id)
    {
        var region = await dbContext.Regions.FindAsync(Id);

        if (region == null)
        {
            return NotFound();
        }

        var regionDtoSingle = new RegionsDTO()
        {
            Id = region.Id,
            Code = region.Code,
            Name = region.Name,
            RegionImageUrl = region.RegionImageUrl
        };

        return Ok(regionDtoSingle);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] AddRegionRequestDto regionRequestDto)
    {
        var regionDomainModel = new Regions
        {
            Code = regionRequestDto.Code,
            Name = regionRequestDto.Name,
            RegionImageUrl = regionRequestDto.RegionImageUrl
        };

        await dbContext.Regions.AddAsync(regionDomainModel);
        await dbContext.SaveChangesAsync();

        return Ok();
    }

    [HttpPut]
    [Route("{Id}")]
    public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateRegionRequestDto updateRegionRequest)

    {
        var regionToUpdate = await dbContext.Regions.FindAsync(id);

        if (regionToUpdate == null)
        {
            return NotFound();
        }

        regionToUpdate.Code = updateRegionRequest.Code;
        regionToUpdate.Name = updateRegionRequest.Name;
        regionToUpdate.RegionImageUrl = updateRegionRequest.RegionImageUrl;

        await dbContext.SaveChangesAsync();

        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var regionToDelete = await dbContext.Regions.FindAsync(id);

        if (regionToDelete == null)
        {
            return NotFound();
        }

        await dbContext.Regions
        .Where(r => r.Id == id)
        .ExecuteDeleteAsync();

        await dbContext.SaveChangesAsync();

        return NoContent();
    }
}