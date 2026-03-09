using Moq;
using TradingAPI.Application.Services;
using TradingAPI.Domain.Entities;
using TradingAPI.Domain.Enums;
using TradingAPI.Domain.Interfaces;

namespace TradingAPI.UnitTests.Services;

public class MatchingEngineTests
{
    private readonly Mock<IUnitOfWork> _mockUow;
    private readonly Mock<IOrderRepository> _mockOrderRepo;
    private readonly Mock<ITradeRepository> _mockTradeRepo;
    private readonly Mock<IStockRepository> _mockStockRepo;
    private readonly MatchingEngine _sut;

    public MatchingEngineTests()
    {
        _mockUow = new Mock<IUnitOfWork>();
        _mockOrderRepo = new Mock<IOrderRepository>();
        _mockTradeRepo = new Mock<ITradeRepository>();
        _mockStockRepo = new Mock<IStockRepository>();

        _mockUow.Setup(u => u.Orders).Returns(_mockOrderRepo.Object);
        _mockUow.Setup(u => u.Trades).Returns(_mockTradeRepo.Object);
        _mockUow.Setup(u => u.Stocks).Returns(_mockStockRepo.Object);

        _sut = new MatchingEngine(_mockUow.Object);
    }

    [Fact]
    public async Task MarketBuy_MatchesLowestOpenSell()
    {
        var sellOrder = new Order
        {
            Id = 1, Symbol = "AAPL", Side = OrderSide.Sell, Type = OrderType.Limit,
            Price = 150m, Quantity = 100, Status = OrderStatus.Open
        };
        var buyOrder = new Order
        {
            Id = 2, Symbol = "AAPL", Side = OrderSide.Buy, Type = OrderType.Market,
            Price = 0m, Quantity = 100, Status = OrderStatus.Open
        };

        _mockOrderRepo.Setup(r => r.GetOpenOrdersForMatchingAsync("AAPL", OrderSide.Sell, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Order> { sellOrder });
        _mockStockRepo.Setup(r => r.GetBySymbolAsync("AAPL", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Stock { Symbol = "AAPL", LastPrice = 145m, DayHigh = 145m, DayLow = 145m });

        await _sut.TryMatchAsync(buyOrder);

        Assert.Equal(OrderStatus.Filled, buyOrder.Status);
        Assert.Equal(100, buyOrder.FilledQuantity);
        Assert.Equal(OrderStatus.Filled, sellOrder.Status);
        Assert.Equal(100, sellOrder.FilledQuantity);
        _mockTradeRepo.Verify(r => r.AddAsync(It.Is<Trade>(t => t.Price == 150m && t.Quantity == 100), It.IsAny<CancellationToken>()), Times.Exactly(2));
        _mockUow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task LimitBuy_MatchesWhenSellPriceLessThanOrEqual()
    {
        var sellOrder = new Order
        {
            Id = 1, Symbol = "AAPL", Side = OrderSide.Sell, Type = OrderType.Limit,
            Price = 148m, Quantity = 50, Status = OrderStatus.Open
        };
        var buyOrder = new Order
        {
            Id = 2, Symbol = "AAPL", Side = OrderSide.Buy, Type = OrderType.Limit,
            Price = 150m, Quantity = 50, Status = OrderStatus.Open
        };

        _mockOrderRepo.Setup(r => r.GetOpenOrdersForMatchingAsync("AAPL", OrderSide.Sell, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Order> { sellOrder });
        _mockStockRepo.Setup(r => r.GetBySymbolAsync("AAPL", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Stock { Symbol = "AAPL", LastPrice = 145m, DayHigh = 145m, DayLow = 145m });

        await _sut.TryMatchAsync(buyOrder);

        Assert.Equal(OrderStatus.Filled, buyOrder.Status);
        Assert.Equal(OrderStatus.Filled, sellOrder.Status);
        // Trade executes at resting order's price (148)
        _mockTradeRepo.Verify(r => r.AddAsync(It.Is<Trade>(t => t.Price == 148m), It.IsAny<CancellationToken>()), Times.Exactly(2));
    }

    [Fact]
    public async Task PartialFill_WhenQuantitiesDiffer()
    {
        var sellOrder = new Order
        {
            Id = 1, Symbol = "AAPL", Side = OrderSide.Sell, Type = OrderType.Limit,
            Price = 150m, Quantity = 30, Status = OrderStatus.Open
        };
        var buyOrder = new Order
        {
            Id = 2, Symbol = "AAPL", Side = OrderSide.Buy, Type = OrderType.Limit,
            Price = 150m, Quantity = 100, Status = OrderStatus.Open
        };

        _mockOrderRepo.Setup(r => r.GetOpenOrdersForMatchingAsync("AAPL", OrderSide.Sell, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Order> { sellOrder });
        _mockStockRepo.Setup(r => r.GetBySymbolAsync("AAPL", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Stock { Symbol = "AAPL", LastPrice = 145m, DayHigh = 145m, DayLow = 145m });

        await _sut.TryMatchAsync(buyOrder);

        Assert.Equal(OrderStatus.PartiallyFilled, buyOrder.Status);
        Assert.Equal(30, buyOrder.FilledQuantity);
        Assert.Equal(OrderStatus.Filled, sellOrder.Status);
        Assert.Equal(30, sellOrder.FilledQuantity);
    }

    [Fact]
    public async Task NoMatch_WhenPricesDontCross()
    {
        var sellOrder = new Order
        {
            Id = 1, Symbol = "AAPL", Side = OrderSide.Sell, Type = OrderType.Limit,
            Price = 155m, Quantity = 100, Status = OrderStatus.Open
        };
        var buyOrder = new Order
        {
            Id = 2, Symbol = "AAPL", Side = OrderSide.Buy, Type = OrderType.Limit,
            Price = 150m, Quantity = 100, Status = OrderStatus.Open
        };

        _mockOrderRepo.Setup(r => r.GetOpenOrdersForMatchingAsync("AAPL", OrderSide.Sell, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Order> { sellOrder });

        await _sut.TryMatchAsync(buyOrder);

        Assert.Equal(OrderStatus.Open, buyOrder.Status);
        Assert.Equal(0, buyOrder.FilledQuantity);
        _mockTradeRepo.Verify(r => r.AddAsync(It.IsAny<Trade>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task StockPrice_UpdatesAfterTrade()
    {
        var stock = new Stock { Symbol = "AAPL", LastPrice = 145m, DayHigh = 148m, DayLow = 142m, Volume = 1000 };

        var sellOrder = new Order
        {
            Id = 1, Symbol = "AAPL", Side = OrderSide.Sell, Type = OrderType.Limit,
            Price = 150m, Quantity = 50, Status = OrderStatus.Open
        };
        var buyOrder = new Order
        {
            Id = 2, Symbol = "AAPL", Side = OrderSide.Buy, Type = OrderType.Limit,
            Price = 150m, Quantity = 50, Status = OrderStatus.Open
        };

        _mockOrderRepo.Setup(r => r.GetOpenOrdersForMatchingAsync("AAPL", OrderSide.Sell, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Order> { sellOrder });
        _mockStockRepo.Setup(r => r.GetBySymbolAsync("AAPL", It.IsAny<CancellationToken>()))
            .ReturnsAsync(stock);

        await _sut.TryMatchAsync(buyOrder);

        Assert.Equal(150m, stock.LastPrice);
        Assert.Equal(150m, stock.DayHigh);
        Assert.Equal(142m, stock.DayLow);
        Assert.Equal(1050, stock.Volume);
        _mockStockRepo.Verify(r => r.Update(stock), Times.Once);
    }

    [Fact]
    public async Task MarketBuy_RejectedWhenNoOpposingOrders()
    {
        var buyOrder = new Order
        {
            Id = 1, Symbol = "AAPL", Side = OrderSide.Buy, Type = OrderType.Market,
            Price = 0m, Quantity = 100, Status = OrderStatus.Open
        };

        _mockOrderRepo.Setup(r => r.GetOpenOrdersForMatchingAsync("AAPL", OrderSide.Sell, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Order>());

        await _sut.TryMatchAsync(buyOrder);

        Assert.Equal(OrderStatus.Rejected, buyOrder.Status);
        _mockUow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task MultipleSells_MatchedInPriceOrder()
    {
        var sell1 = new Order
        {
            Id = 1, Symbol = "AAPL", Side = OrderSide.Sell, Type = OrderType.Limit,
            Price = 149m, Quantity = 30, Status = OrderStatus.Open
        };
        var sell2 = new Order
        {
            Id = 2, Symbol = "AAPL", Side = OrderSide.Sell, Type = OrderType.Limit,
            Price = 150m, Quantity = 30, Status = OrderStatus.Open
        };
        var buyOrder = new Order
        {
            Id = 3, Symbol = "AAPL", Side = OrderSide.Buy, Type = OrderType.Limit,
            Price = 150m, Quantity = 50, Status = OrderStatus.Open
        };

        // Repository returns sells sorted by price ascending (best ask first)
        _mockOrderRepo.Setup(r => r.GetOpenOrdersForMatchingAsync("AAPL", OrderSide.Sell, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Order> { sell1, sell2 });
        _mockStockRepo.Setup(r => r.GetBySymbolAsync("AAPL", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Stock { Symbol = "AAPL", LastPrice = 145m, DayHigh = 145m, DayLow = 145m });

        await _sut.TryMatchAsync(buyOrder);

        Assert.Equal(50, buyOrder.FilledQuantity);
        Assert.Equal(OrderStatus.Filled, buyOrder.Status);
        Assert.Equal(30, sell1.FilledQuantity);
        Assert.Equal(OrderStatus.Filled, sell1.Status);
        Assert.Equal(20, sell2.FilledQuantity);
        Assert.Equal(OrderStatus.PartiallyFilled, sell2.Status);
        // 4 trades total: 2 per match (one for each side)
        _mockTradeRepo.Verify(r => r.AddAsync(It.IsAny<Trade>(), It.IsAny<CancellationToken>()), Times.Exactly(4));
    }
}
