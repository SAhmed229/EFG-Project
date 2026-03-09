using AutoMapper;
using FluentValidation;
using TradingAPI.Application.DTOs;
using TradingAPI.Domain.Entities;
using TradingAPI.Domain.Enums;
using TradingAPI.Domain.Exceptions;
using TradingAPI.Domain.Interfaces;

namespace TradingAPI.Application.Services;

public class OrderService : IOrderService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IValidator<CreateOrderRequest> _validator;
    private readonly IMatchingEngine _matchingEngine;

    public OrderService(IUnitOfWork unitOfWork, IMapper mapper, IValidator<CreateOrderRequest> validator, IMatchingEngine matchingEngine)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _validator = validator;
        _matchingEngine = matchingEngine;
    }

    public async Task<OrderDto> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var order = await _unitOfWork.Orders.GetByIdAsync(id, ct)
            ?? throw new NotFoundException(nameof(Order), id);
        return _mapper.Map<OrderDto>(order);
    }

    public async Task<IReadOnlyList<OrderDto>> GetAllAsync(CancellationToken ct = default)
    {
        var orders = await _unitOfWork.Orders.GetAllAsync(ct);
        return _mapper.Map<IReadOnlyList<OrderDto>>(orders);
    }

    public async Task<IReadOnlyList<OrderDto>> GetBySymbolAsync(string symbol, CancellationToken ct = default)
    {
        var orders = await _unitOfWork.Orders.GetBySymbolAsync(symbol.ToUpperInvariant(), ct);
        return _mapper.Map<IReadOnlyList<OrderDto>>(orders);
    }

    public async Task<OrderDto> CreateAsync(CreateOrderRequest request, CancellationToken ct = default)
    {
        var validationResult = await _validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
            throw new ValidationException(validationResult.Errors);

        var order = new Order
        {
            Symbol = request.Symbol.ToUpperInvariant(),
            Type = request.Type,
            Side = request.Side,
            Price = request.Price,
            Quantity = request.Quantity,
            ClientId = request.ClientId,
            Status = OrderStatus.Open
        };

        await _unitOfWork.Orders.AddAsync(order, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        await _matchingEngine.TryMatchAsync(order, ct);

        return _mapper.Map<OrderDto>(order);
    }

    public async Task<IReadOnlyList<OrderDto>> CreateBulkAsync(
        IEnumerable<CreateOrderRequest> requests, CancellationToken ct = default)
    {
        var orders = new List<Order>();
        foreach (var request in requests)
        {
            var validationResult = await _validator.ValidateAsync(request, ct);
            if (!validationResult.IsValid)
                throw new ValidationException(validationResult.Errors);

            orders.Add(new Order
            {
                Symbol = request.Symbol.ToUpperInvariant(),
                Type = request.Type,
                Side = request.Side,
                Price = request.Price,
                Quantity = request.Quantity,
                ClientId = request.ClientId,
                Status = OrderStatus.Open
            });
        }

        await _unitOfWork.Orders.AddRangeAsync(orders, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return _mapper.Map<IReadOnlyList<OrderDto>>(orders);
    }

    public async Task<OrderDto> CancelAsync(int id, CancellationToken ct = default)
    {
        var order = await _unitOfWork.Orders.GetByIdAsync(id, ct)
            ?? throw new NotFoundException(nameof(Order), id);

        if (order.Status is OrderStatus.Filled or OrderStatus.Cancelled)
            throw new DomainException($"Cannot cancel order in {order.Status} status.");

        order.Status = OrderStatus.Cancelled;
        order.UpdatedAt = DateTime.UtcNow;
        _unitOfWork.Orders.Update(order);
        await _unitOfWork.SaveChangesAsync(ct);

        return _mapper.Map<OrderDto>(order);
    }
}
