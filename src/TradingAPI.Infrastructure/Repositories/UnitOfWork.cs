using TradingAPI.Domain.Interfaces;
using TradingAPI.Infrastructure.Data;

namespace TradingAPI.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly TradingDbContext _context;

    public UnitOfWork(TradingDbContext context)
    {
        _context = context;
        Orders = new OrderRepository(context);
        Trades = new TradeRepository(context);
        Stocks = new StockRepository(context);
    }

    public IOrderRepository Orders { get; }
    public ITradeRepository Trades { get; }
    public IStockRepository Stocks { get; }

    public async Task<int> SaveChangesAsync(CancellationToken ct = default)
        => await _context.SaveChangesAsync(ct);

    public void Dispose() => _context.Dispose();
}
