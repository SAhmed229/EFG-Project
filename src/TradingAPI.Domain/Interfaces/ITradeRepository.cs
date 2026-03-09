using TradingAPI.Domain.Entities;

namespace TradingAPI.Domain.Interfaces;

public interface ITradeRepository
{
    Task<Trade?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<Trade>> GetByOrderIdAsync(int orderId, CancellationToken ct = default);
    Task<IReadOnlyList<Trade>> GetBySymbolAsync(string symbol, CancellationToken ct = default);
    Task AddAsync(Trade trade, CancellationToken ct = default);
}
