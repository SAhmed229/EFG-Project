namespace TradingAPI.Application.DTOs;

public record TradeDto(
    int Id,
    int OrderId,
    string Symbol,
    decimal Price,
    int Quantity,
    decimal Total,
    DateTime ExecutedAt
);
