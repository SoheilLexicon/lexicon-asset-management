using AssetManagement.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AssetManagement.Controllers;

[ApiController]
[Authorize]
[Route("api/assets")]
public class AssetsApiController(ApplicationDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var assets = await context.Assets.OrderBy(a => a.Id).Select(a => new
        {
            a.Id, a.Brand, a.Model, a.Office, a.PurchaseDate, a.PriceSEK, a.Status,
            Category = a.Category == null ? "" : a.Category.Name
        }).ToListAsync();
        return Ok(assets);
    }

    [HttpGet("summary")]
    public async Task<IActionResult> Summary()
    {
        return Ok(new
        {
            Total = await context.Assets.CountAsync(),
            Available = await context.Assets.CountAsync(a => a.Status == "Available"),
            Assigned = await context.Assets.CountAsync(a => a.Status == "Assigned"),
            Repair = await context.Assets.CountAsync(a => a.Status == "Repair")
        });
    }
}
