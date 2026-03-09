namespace TradingAPI.Application.DTOs;

public record StockDto(
    int Id,
    string Symbol,
    string Name,
    decimal LastPrice,
    decimal DayHigh,
    decimal DayLow,
    long Volume,
    DateTime UpdatedAt
);
