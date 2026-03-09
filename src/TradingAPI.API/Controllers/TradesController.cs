using Microsoft.AspNetCore.Mvc;
using TradingAPI.Application.DTOs;
using TradingAPI.Application.Services;

namespace TradingAPI.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TradesController : ControllerBase
{
    private readonly ITradeService _tradeService;

    public TradesController(ITradeService tradeService) => _tradeService = tradeService;

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TradeDto>> GetById(int id, CancellationToken ct)
        => Ok(await _tradeService.GetByIdAsync(id, ct));

    [HttpGet("order/{orderId:int}")]
    public async Task<ActionResult<IReadOnlyList<TradeDto>>> GetByOrderId(int orderId, CancellationToken ct)
        => Ok(await _tradeService.GetByOrderIdAsync(orderId, ct));

    [HttpGet("symbol/{symbol}")]
    public async Task<ActionResult<IReadOnlyList<TradeDto>>> GetBySymbol(string symbol, CancellationToken ct)
        => Ok(await _tradeService.GetBySymbolAsync(symbol, ct));
}
