using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace EjaryApi.Models;

public class ApplicationUser : IdentityUser
{
    [MaxLength(120)]
    public string FullName { get; set; } = string.Empty;
}

public class Property
{
    public int Id { get; set; }
    [Required, MaxLength(140)] public string Title { get; set; } = string.Empty;
    [Required, MaxLength(80)] public string City { get; set; } = string.Empty;
    [Required, MaxLength(50)] public string Type { get; set; } = string.Empty;
    [MaxLength(1000)] public string Description { get; set; } = string.Empty;
    [Range(1, 100000000)] public decimal MonthlyRent { get; set; }
    [Range(0, 50)] public int Bedrooms { get; set; }
    [Range(0, 50)] public int Bathrooms { get; set; }
    [Range(1, 100000)] public int Area { get; set; }
    public bool IsFurnished { get; set; }
    public string? ImageUrl { get; set; }
    public string OwnerId { get; set; } = string.Empty;
    public ApplicationUser? Owner { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
