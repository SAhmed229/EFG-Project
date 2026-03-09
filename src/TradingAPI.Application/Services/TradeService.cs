using AutoMapper;
using TradingAPI.Application.DTOs;
using TradingAPI.Domain.Entities;
using TradingAPI.Domain.Exceptions;
using TradingAPI.Domain.Interfaces;

namespace TradingAPI.Application.Services;

public class TradeService : ITradeService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public TradeService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<TradeDto> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var trade = await _unitOfWork.Trades.GetByIdAsync(id, ct)
            ?? throw new NotFoundException(nameof(Trade), id);
        return _mapper.Map<TradeDto>(trade);
    }

    public async Task<IReadOnlyList<TradeDto>> GetByOrderIdAsync(int orderId, CancellationToken ct = default)
    {
        var trades = await _unitOfWork.Trades.GetByOrderIdAsync(orderId, ct);
        return _mapper.Map<IReadOnlyList<TradeDto>>(trades);
    }

    public async Task<IReadOnlyList<TradeDto>> GetBySymbolAsync(string symbol, CancellationToken ct = default)
    {
        var trades = await _unitOfWork.Trades.GetBySymbolAsync(symbol.ToUpperInvariant(), ct);
        return _mapper.Map<IReadOnlyList<TradeDto>>(trades);
    }
}
