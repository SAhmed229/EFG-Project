using Microsoft.EntityFrameworkCore;
using TradingAPI.Domain.Entities;
using TradingAPI.Domain.Interfaces;
using TradingAPI.Infrastructure.Data;

namespace TradingAPI.Infrastructure.Repositories;

public class StockRepository : IStockRepository
{
    private readonly TradingDbContext _context;

    public StockRepository(TradingDbContext context) => _context = context;

    public async Task<Stock?> GetByIdAsync(int id, CancellationToken ct = default)
        => await _context.Stocks.FindAsync(new object[] { id }, ct);

    public async Task<Stock?> GetBySymbolAsync(string symbol, CancellationToken ct = default)
        => await _context.Stocks
            .FirstOrDefaultAsync(s => s.Symbol == symbol, ct);

    public async Task<IReadOnlyList<Stock>> GetAllAsync(CancellationToken ct = default)
        => await _context.Stocks
            .AsNoTracking()
            .ToListAsync(ct);

    public async Task AddAsync(Stock stock, CancellationToken ct = default)
        => await _context.Stocks.AddAsync(stock, ct);

    public void Update(Stock stock)
        => _context.Stocks.Update(stock);
}
