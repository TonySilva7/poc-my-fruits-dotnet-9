namespace MyFruits.Application.DTOs;

public record UpdateCustomerRequest(Guid Id, string Name, string Email);
