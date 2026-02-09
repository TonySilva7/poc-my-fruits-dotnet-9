namespace MyFruits.Application.DTOs;

public record CustomerDto(Guid Id, string Name, string Email, DateTime CreatedAtUtc, DateTime UpdatedAtUtc);
