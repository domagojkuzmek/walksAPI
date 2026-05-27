using asp.net_api.Data;
using Microsoft.AspNetCore.Mvc;
using asp.net_api.Models;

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
    public IActionResult GetAll()
    {
        var regionsList = dbContext.Regions.ToList();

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
    public IActionResult GetByID(Guid Id)
    {
        var region = dbContext.Regions.Find(Id);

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
}