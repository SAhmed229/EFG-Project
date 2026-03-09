using TradingAPI.Domain.Enums;

namespace TradingAPI.Application.DTOs;

public record CreateOrderRequest(
    string Symbol,
    OrderType Type,
    OrderSide Side,
    decimal Price,
    int Quantity,
    string? ClientId = null
);
