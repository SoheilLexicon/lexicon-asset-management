using AssetManagement.Data;
using AssetManagement.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AssetManagement.Controllers;

[Authorize]
public class AssetsController : Controller
{
    private readonly ApplicationDbContext _context;
    private static readonly string[] StatusOptions = ["Available", "Assigned", "Repair"];

    public AssetsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? search)
    {
        var assets = _context.Assets.Include(a => a.Category).AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
            assets = assets.Where(a => a.Brand.Contains(search) || a.Model.Contains(search) || a.Office.Contains(search));
        ViewBag.Search = search;
        return View(await assets.OrderBy(a => a.Brand).ThenBy(a => a.Model).ToListAsync());
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create()
    {
        await LoadOptions();
        return View(new Asset());
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([Bind("Brand,Model,Office,PurchaseDate,PriceSEK,Status,CategoryId")] Asset asset)
    {
        await ValidateAsset(asset);
        if (!ModelState.IsValid)
        {
            await LoadOptions(asset);
            return View(asset);
        }
        _context.Assets.Add(asset);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id)
    {
        var asset = await _context.Assets.FindAsync(id);
        if (asset == null) return NotFound();
        await LoadOptions(asset);
        return View(asset);
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Brand,Model,Office,PurchaseDate,PriceSEK,Status,CategoryId")] Asset asset)
    {
        if (id != asset.Id) return BadRequest();
        await ValidateAsset(asset);
        if (!ModelState.IsValid)
        {
            await LoadOptions(asset);
            return View(asset);
        }
        var existing = await _context.Assets.FindAsync(id);
        if (existing == null) return NotFound();

        existing.Brand = asset.Brand;
        existing.Model = asset.Model;
        existing.Office = asset.Office;
        existing.PurchaseDate = asset.PurchaseDate;
        existing.PriceSEK = asset.PriceSEK;
        existing.Status = asset.Status;
        existing.CategoryId = asset.CategoryId;
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var asset = await _context.Assets.Include(a => a.Category).FirstOrDefaultAsync(a => a.Id == id);
        return asset == null ? NotFound() : View(asset);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var asset = await _context.Assets.FindAsync(id);
        if (asset == null) return NotFound();
        _context.Assets.Remove(asset);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadOptions(Asset? asset = null)
    {
        ViewBag.Categories = new SelectList(await _context.Categories.OrderBy(c => c.Name).ToListAsync(),
            "Id", "Name", asset?.CategoryId);
        ViewBag.Statuses = new SelectList(StatusOptions, asset?.Status);
    }

    private async Task ValidateAsset(Asset asset)
    {
        if (!await _context.Categories.AnyAsync(c => c.Id == asset.CategoryId))
            ModelState.AddModelError(nameof(Asset.CategoryId), "Select a valid category.");
        if (!StatusOptions.Contains(asset.Status))
            ModelState.AddModelError(nameof(Asset.Status), "Select a valid status.");
    }
}
