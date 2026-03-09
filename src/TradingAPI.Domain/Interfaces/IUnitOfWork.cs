namespace TradingAPI.Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IOrderRepository Orders { get; }
    ITradeRepository Trades { get; }
    IStockRepository Stocks { get; }
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
