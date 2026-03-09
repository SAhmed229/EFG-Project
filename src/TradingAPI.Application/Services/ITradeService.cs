using TradingAPI.Application.DTOs;

namespace TradingAPI.Application.Services;

public interface ITradeService
{
    Task<TradeDto> GetByIdAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<TradeDto>> GetByOrderIdAsync(int orderId, CancellationToken ct = default);
    Task<IReadOnlyList<TradeDto>> GetBySymbolAsync(string symbol, CancellationToken ct = default);
}
