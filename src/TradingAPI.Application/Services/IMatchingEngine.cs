using TradingAPI.Domain.Entities;

namespace TradingAPI.Application.Services;

public interface IMatchingEngine
{
    Task TryMatchAsync(Order order, CancellationToken ct = default);
}
