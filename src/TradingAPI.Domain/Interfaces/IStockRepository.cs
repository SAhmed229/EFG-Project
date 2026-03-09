using TradingAPI.Domain.Entities;

namespace TradingAPI.Domain.Interfaces;

public interface IStockRepository
{
    Task<Stock?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Stock?> GetBySymbolAsync(string symbol, CancellationToken ct = default);
    Task<IReadOnlyList<Stock>> GetAllAsync(CancellationToken ct = default);
    Task AddAsync(Stock stock, CancellationToken ct = default);
    void Update(Stock stock);
}
