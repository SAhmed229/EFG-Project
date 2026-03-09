namespace TradingAPI.Application.DTOs;

public record OrderDto(
    int Id,
    string Symbol,
    string Type,
    string Side,
    string Status,
    decimal Price,
    int Quantity,
    int FilledQuantity,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);
