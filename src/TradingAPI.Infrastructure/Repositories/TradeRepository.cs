using Microsoft.EntityFrameworkCore;
using TradingAPI.Domain.Entities;
using TradingAPI.Domain.Interfaces;
using TradingAPI.Infrastructure.Data;

namespace TradingAPI.Infrastructure.Repositories;

public class TradeRepository : ITradeRepository
{
    private readonly TradingDbContext _context;

    public TradeRepository(TradingDbContext context) => _context = context;

    public async Task<Trade?> GetByIdAsync(int id, CancellationToken ct = default)
        => await _context.Trades.FindAsync(new object[] { id }, ct);

    public async Task<IReadOnlyList<Trade>> GetByOrderIdAsync(int orderId, CancellationToken ct = default)
        => await _context.Trades
            .AsNoTracking()
            .Where(t => t.OrderId == orderId)
            .OrderByDescending(t => t.ExecutedAt)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<Trade>> GetBySymbolAsync(string symbol, CancellationToken ct = default)
        => await _context.Trades
            .AsNoTracking()
            .Where(t => t.Symbol == symbol)
            .OrderByDescending(t => t.ExecutedAt)
            .ToListAsync(ct);

    public async Task AddAsync(Trade trade, CancellationToken ct = default)
        => await _context.Trades.AddAsync(trade, ct);
}
