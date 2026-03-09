using TradingAPI.Application.DTOs;

namespace TradingAPI.Application.Services;

public interface IOrderService
{
    Task<OrderDto> GetByIdAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<OrderDto>> GetAllAsync(CancellationToken ct = default);
    Task<IReadOnlyList<OrderDto>> GetBySymbolAsync(string symbol, CancellationToken ct = default);
    Task<OrderDto> CreateAsync(CreateOrderRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<OrderDto>> CreateBulkAsync(IEnumerable<CreateOrderRequest> requests, CancellationToken ct = default);
    Task<OrderDto> CancelAsync(int id, CancellationToken ct = default);
}
