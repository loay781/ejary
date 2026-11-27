using EjaryApi.Data;
using EjaryApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EjaryApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PropertiesController(ApplicationDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Property>>> GetAll() => Ok(await db.Properties.AsNoTracking().OrderByDescending(p => p.CreatedAtUtc).ToListAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Property>> GetById(int id)
    {
        var property = await db.Properties.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
        return property is null ? NotFound(new { message = "العقار غير موجود" }) : Ok(property);
    }

    [HttpPost]
    public async Task<ActionResult<Property>> Create(PropertyRequest request)
    {
        var property = new Property { Title = request.Title, City = request.City, Type = request.Type, Description = request.Description, MonthlyRent = request.MonthlyRent, Bedrooms = request.Bedrooms, Bathrooms = request.Bathrooms, Area = request.Area, IsFurnished = request.IsFurnished, ImageUrl = request.ImageUrl, OwnerId = User.FindFirstValue(ClaimTypes.NameIdentifier)! };
        db.Properties.Add(property);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = property.Id }, property);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, PropertyRequest request)
    {
        var property = await db.Properties.FindAsync(id);
        if (property is null) return NotFound(new { message = "العقار غير موجود" });
        var ownerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (property.OwnerId != ownerId) return Forbid();
        property.Title = request.Title; property.City = request.City; property.Type = request.Type; property.Description = request.Description; property.MonthlyRent = request.MonthlyRent; property.Bedrooms = request.Bedrooms; property.Bathrooms = request.Bathrooms; property.Area = request.Area; property.IsFurnished = request.IsFurnished; property.ImageUrl = request.ImageUrl;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var property = await db.Properties.FindAsync(id);
        if (property is null) return NotFound(new { message = "العقار غير موجود" });
        if (property.OwnerId != User.FindFirstValue(ClaimTypes.NameIdentifier)) return Forbid();
        db.Properties.Remove(property);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
