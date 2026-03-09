using Microsoft.EntityFrameworkCore;
using TradingAPI.Domain.Entities;
using TradingAPI.Domain.Enums;
using TradingAPI.Domain.Interfaces;
using TradingAPI.Infrastructure.Data;

namespace TradingAPI.Infrastructure.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly TradingDbContext _context;

    public OrderRepository(TradingDbContext context) => _context = context;

    public async Task<Order?> GetByIdAsync(int id, CancellationToken ct = default)
        => await _context.Orders
            .Include(o => o.Trades)
            .FirstOrDefaultAsync(o => o.Id == id, ct);

    public async Task<IReadOnlyList<Order>> GetAllAsync(CancellationToken ct = default)
        => await _context.Orders
            .AsNoTracking()
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<Order>> GetBySymbolAsync(string symbol, CancellationToken ct = default)
        => await _context.Orders
            .AsNoTracking()
            .Where(o => o.Symbol == symbol)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<Order>> GetByStatusAsync(OrderStatus status, CancellationToken ct = default)
        => await _context.Orders
            .AsNoTracking()
            .Where(o => o.Status == status)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<Order>> GetOpenOrdersForMatchingAsync(
        string symbol, OrderSide side, CancellationToken ct = default)
    {
        var openStatuses = new[] { OrderStatus.Open, OrderStatus.PartiallyFilled };

        var query = _context.Orders
            .Where(o => o.Symbol == symbol
                && o.Side == side
                && openStatuses.Contains(o.Status)
                && o.FilledQuantity < o.Quantity);

        // For sells (asks), sort ascending (lowest price first = best ask)
        // For buys (bids), sort descending (highest price first = best bid)
        query = side == OrderSide.Sell
            ? query.OrderBy(o => o.Price).ThenBy(o => o.CreatedAt)
            : query.OrderByDescending(o => o.Price).ThenBy(o => o.CreatedAt);

        return await query.ToListAsync(ct);
    }

    public async Task AddAsync(Order order, CancellationToken ct = default)
        => await _context.Orders.AddAsync(order, ct);

    public async Task AddRangeAsync(IEnumerable<Order> orders, CancellationToken ct = default)
        => await _context.Orders.AddRangeAsync(orders, ct);

    public void Update(Order order)
        => _context.Orders.Update(order);

    public void Delete(Order order)
        => _context.Orders.Remove(order);
}
