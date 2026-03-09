using Microsoft.AspNetCore.Mvc;
using TradingAPI.Application.DTOs;
using TradingAPI.Application.Services;

namespace TradingAPI.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService) => _orderService = orderService;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<OrderDto>>> GetAll(CancellationToken ct)
        => Ok(await _orderService.GetAllAsync(ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderDto>> GetById(int id, CancellationToken ct)
        => Ok(await _orderService.GetByIdAsync(id, ct));

    [HttpGet("symbol/{symbol}")]
    public async Task<ActionResult<IReadOnlyList<OrderDto>>> GetBySymbol(string symbol, CancellationToken ct)
        => Ok(await _orderService.GetBySymbolAsync(symbol, ct));

    [HttpPost]
    public async Task<ActionResult<OrderDto>> Create(
        [FromBody] CreateOrderRequest request, CancellationToken ct)
    {
        var order = await _orderService.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
    }

    [HttpPost("bulk")]
    public async Task<ActionResult<IReadOnlyList<OrderDto>>> CreateBulk(
        [FromBody] IEnumerable<CreateOrderRequest> requests, CancellationToken ct)
        => Ok(await _orderService.CreateBulkAsync(requests, ct));

    [HttpPut("{id:int}/cancel")]
    public async Task<ActionResult<OrderDto>> Cancel(int id, CancellationToken ct)
        => Ok(await _orderService.CancelAsync(id, ct));
}
