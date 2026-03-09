using Moq;
using AutoMapper;
using FluentValidation;
using FluentValidation.Results;
using TradingAPI.Application.DTOs;
using TradingAPI.Application.Services;
using TradingAPI.Application.Mappings;
using TradingAPI.Domain.Entities;
using TradingAPI.Domain.Enums;
using TradingAPI.Domain.Exceptions;
using TradingAPI.Domain.Interfaces;

namespace TradingAPI.UnitTests.Services;

public class OrderServiceTests
{
    private readonly Mock<IUnitOfWork> _mockUow;
    private readonly Mock<IOrderRepository> _mockOrderRepo;
    private readonly IMapper _mapper;
    private readonly Mock<IValidator<CreateOrderRequest>> _mockValidator;
    private readonly Mock<IMatchingEngine> _mockMatchingEngine;
    private readonly OrderService _sut;

    public OrderServiceTests()
    {
        _mockUow = new Mock<IUnitOfWork>();
        _mockOrderRepo = new Mock<IOrderRepository>();
        _mockUow.Setup(u => u.Orders).Returns(_mockOrderRepo.Object);

        var config = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());
        _mapper = config.CreateMapper();

        _mockValidator = new Mock<IValidator<CreateOrderRequest>>();
        _mockValidator
            .Setup(v => v.ValidateAsync(It.IsAny<CreateOrderRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _mockMatchingEngine = new Mock<IMatchingEngine>();

        _sut = new OrderService(_mockUow.Object, _mapper, _mockValidator.Object, _mockMatchingEngine.Object);
    }

    [Fact]
    public async Task CreateAsync_ValidOrder_ReturnsDto()
    {
        var request = new CreateOrderRequest("AAPL", OrderType.Limit, OrderSide.Buy, 150m, 100);

        var result = await _sut.CreateAsync(request);

        Assert.Equal("AAPL", result.Symbol);
        Assert.Equal(100, result.Quantity);
        _mockOrderRepo.Verify(r => r.AddAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()), Times.Once);
        _mockUow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_NotFound_ThrowsNotFoundException()
    {
        _mockOrderRepo
            .Setup(r => r.GetByIdAsync(999, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Order?)null);

        await Assert.ThrowsAsync<NotFoundException>(() => _sut.GetByIdAsync(999));
    }

    [Fact]
    public async Task CancelAsync_FilledOrder_ThrowsDomainException()
    {
        var order = new Order { Id = 1, Status = OrderStatus.Filled };
        _mockOrderRepo
            .Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);

        await Assert.ThrowsAsync<DomainException>(() => _sut.CancelAsync(1));
    }

    [Fact]
    public async Task CancelAsync_OpenOrder_ReturnsCancelledDto()
    {
        var order = new Order { Id = 1, Symbol = "AAPL", Status = OrderStatus.Open, Type = OrderType.Limit, Side = OrderSide.Buy };
        _mockOrderRepo
            .Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);

        var result = await _sut.CancelAsync(1);

        Assert.Equal("Cancelled", result.Status);
        _mockUow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateBulkAsync_MultipleOrders_ReturnsAllDtos()
    {
        var requests = new[]
        {
            new CreateOrderRequest("AAPL", OrderType.Market, OrderSide.Buy, 0m, 50),
            new CreateOrderRequest("MSFT", OrderType.Limit, OrderSide.Sell, 300m, 25)
        };

        var result = await _sut.CreateBulkAsync(requests);

        Assert.Equal(2, result.Count);
        _mockOrderRepo.Verify(r => r.AddRangeAsync(It.IsAny<IEnumerable<Order>>(), It.IsAny<CancellationToken>()), Times.Once);
    }
}
