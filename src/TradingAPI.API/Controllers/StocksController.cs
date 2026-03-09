using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using TradingAPI.Application.DTOs;
using TradingAPI.Domain.Entities;
using TradingAPI.Domain.Exceptions;
using TradingAPI.Domain.Interfaces;

namespace TradingAPI.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StocksController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public StocksController(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<StockDto>>> GetAll(CancellationToken ct)
    {
        var stocks = await _unitOfWork.Stocks.GetAllAsync(ct);
        return Ok(_mapper.Map<IReadOnlyList<StockDto>>(stocks));
    }

    [HttpGet("{symbol}")]
    public async Task<ActionResult<StockDto>> GetBySymbol(string symbol, CancellationToken ct)
    {
        var stock = await _unitOfWork.Stocks.GetBySymbolAsync(symbol.ToUpperInvariant(), ct)
            ?? throw new NotFoundException(nameof(Stock), symbol);
        return Ok(_mapper.Map<StockDto>(stock));
    }
}
