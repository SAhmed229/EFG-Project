using TradingAPI.Domain.Entities;
using TradingAPI.Domain.Enums;

namespace TradingAPI.Domain.Interfaces;

public interface IOrderRepository
{
    Task<Order?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<Order>> GetAllAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Order>> GetBySymbolAsync(string symbol, CancellationToken ct = default);
    Task<IReadOnlyList<Order>> GetByStatusAsync(OrderStatus status, CancellationToken ct = default);
    Task AddAsync(Order order, CancellationToken ct = default);
    Task AddRangeAsync(IEnumerable<Order> orders, CancellationToken ct = default);
    Task<IReadOnlyList<Order>> GetOpenOrdersForMatchingAsync(string symbol, OrderSide side, CancellationToken ct = default);
    void Update(Order order);
    void Delete(Order order);
}
