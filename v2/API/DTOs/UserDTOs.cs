namespace API.DTOs;

using System.ComponentModel.DataAnnotations;

public record LoginRequest
{
    [Required]
    public required string Name { get; init; }

    [Required]
    public required string APIKey { get; init; }
}

public record TokenResponse
{
    public required string Token { get; init; }
}