using EjaryApi.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EjaryApi.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<ApplicationDbContext>();
        await db.Database.EnsureCreatedAsync();
        var users = services.GetRequiredService<UserManager<ApplicationUser>>();
        var demo = await users.FindByEmailAsync("demo@ejary.api");
        if (demo is null)
        {
            demo = new ApplicationUser { UserName = "demo@ejary.api", Email = "demo@ejary.api", EmailConfirmed = true, FullName = "Demo Ejary User" };
            await users.CreateAsync(demo, "Demo123!");
        }
        if (!await db.Properties.AnyAsync())
        {
            db.Properties.AddRange(
                new Property { Title = "شقة عصرية في الرياض", City = "الرياض", Type = "Apartment", Description = "شقة مناسبة للعائلات بالقرب من الخدمات.", MonthlyRent = 4200, Bedrooms = 3, Bathrooms = 2, Area = 180, IsFurnished = true, OwnerId = demo.Id },
                new Property { Title = "فيلا هادئة في جدة", City = "جدة", Type = "Villa", Description = "فيلا واسعة مع موقف وحديقة.", MonthlyRent = 8500, Bedrooms = 5, Bathrooms = 4, Area = 420, OwnerId = demo.Id });
            await db.SaveChangesAsync();
        }
    }
}
