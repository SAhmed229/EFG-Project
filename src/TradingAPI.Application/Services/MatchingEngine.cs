using TradingAPI.Domain.Entities;
using TradingAPI.Domain.Enums;
using TradingAPI.Domain.Exceptions;
using TradingAPI.Domain.Interfaces;

namespace TradingAPI.Application.Services;

public class MatchingEngine : IMatchingEngine
{
    private readonly IUnitOfWork _unitOfWork;

    public MatchingEngine(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task TryMatchAsync(Order order, CancellationToken ct = default)
    {
        if (order.Status is not (OrderStatus.Open or OrderStatus.PartiallyFilled))
            return;

        var opposingSide = order.Side == OrderSide.Buy ? OrderSide.Sell : OrderSide.Buy;
        var opposingOrders = await _unitOfWork.Orders.GetOpenOrdersForMatchingAsync(
            order.Symbol, opposingSide, ct);

        if (order.Type == OrderType.Market && opposingOrders.Count == 0)
        {
            order.Status = OrderStatus.Rejected;
            order.UpdatedAt = DateTime.UtcNow;
            _unitOfWork.Orders.Update(order);
            await _unitOfWork.SaveChangesAsync(ct);
            return;
        }

        foreach (var opposingOrder in opposingOrders)
        {
            if (order.FilledQuantity >= order.Quantity)
                break;

            if (!PricesCross(order, opposingOrder))
                break;

            var remainingQty = order.Quantity - order.FilledQuantity;
            var opposingRemainingQty = opposingOrder.Quantity - opposingOrder.FilledQuantity;
            var fillQty = Math.Min(remainingQty, opposingRemainingQty);

            // Execute at the resting (opposing) order's price
            var tradePrice = opposingOrder.Price;

            // For market orders matching against market orders, use the opposing order's price
            // (which would be 0 for market orders — but market orders should always have a resting limit to match against)
            if (order.Type == OrderType.Market && opposingOrder.Type == OrderType.Market)
                continue;

            if (opposingOrder.Type == OrderType.Market)
                tradePrice = order.Price;

            // Create trade for the incoming order
            var incomingTrade = new Trade
            {
                OrderId = order.Id,
                Symbol = order.Symbol,
                Price = tradePrice,
                Quantity = fillQty,
                ExecutedAt = DateTime.UtcNow
            };
            await _unitOfWork.Trades.AddAsync(incomingTrade, ct);

            // Create trade for the opposing order
            var opposingTrade = new Trade
            {
                OrderId = opposingOrder.Id,
                Symbol = order.Symbol,
                Price = tradePrice,
                Quantity = fillQty,
                ExecutedAt = DateTime.UtcNow
            };
            await _unitOfWork.Trades.AddAsync(opposingTrade, ct);

            // Update filled quantities
            order.FilledQuantity += fillQty;
            opposingOrder.FilledQuantity += fillQty;

            // Update order statuses
            order.Status = order.FilledQuantity >= order.Quantity
                ? OrderStatus.Filled : OrderStatus.PartiallyFilled;
            order.UpdatedAt = DateTime.UtcNow;

            opposingOrder.Status = opposingOrder.FilledQuantity >= opposingOrder.Quantity
                ? OrderStatus.Filled : OrderStatus.PartiallyFilled;
            opposingOrder.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Orders.Update(order);
            _unitOfWork.Orders.Update(opposingOrder);

            // Update stock price
            await UpdateStockPriceAsync(order.Symbol, tradePrice, fillQty, ct);
        }

        await _unitOfWork.SaveChangesAsync(ct);
    }

    private static bool PricesCross(Order incomingOrder, Order restingOrder)
    {
        // Market orders always cross
        if (incomingOrder.Type == OrderType.Market || restingOrder.Type == OrderType.Market)
            return true;

        // Buy crosses if buy price >= sell price
        if (incomingOrder.Side == OrderSide.Buy)
            return incomingOrder.Price >= restingOrder.Price;

        // Sell crosses if sell price <= buy price
        return incomingOrder.Price <= restingOrder.Price;
    }

    private async Task UpdateStockPriceAsync(string symbol, decimal tradePrice, int quantity, CancellationToken ct)
    {
        var stock = await _unitOfWork.Stocks.GetBySymbolAsync(symbol, ct);
        if (stock == null)
            return;

        stock.LastPrice = tradePrice;
        stock.Volume += quantity;

        if (tradePrice > stock.DayHigh)
            stock.DayHigh = tradePrice;
        if (tradePrice < stock.DayLow || stock.DayLow == 0)
            stock.DayLow = tradePrice;

        stock.UpdatedAt = DateTime.UtcNow;
        _unitOfWork.Stocks.Update(stock);
    }
}
