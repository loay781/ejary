using System.ComponentModel.DataAnnotations;

namespace EjaryApi.Models;

public record RegisterRequest(
    [Required, MaxLength(120)] string FullName,
    [Required, EmailAddress] string Email,
    [Required, MinLength(6)] string Password);

public record LoginRequest(
    [Required, EmailAddress] string Email,
    [Required] string Password);

public record PropertyRequest(
    [Required, MaxLength(140)] string Title,
    [Required, MaxLength(80)] string City,
    [Required, MaxLength(50)] string Type,
    [MaxLength(1000)] string Description,
    [Range(1, 100000000)] decimal MonthlyRent,
    [Range(0, 50)] int Bedrooms,
    [Range(0, 50)] int Bathrooms,
    [Range(1, 100000)] int Area,
    bool IsFurnished,
    string? ImageUrl);

public record AuthResponse(string Token, DateTime ExpiresAtUtc, string UserId, string Email, string FullName);
