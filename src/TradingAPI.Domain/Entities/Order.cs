using TradingAPI.Domain.Enums;

namespace TradingAPI.Domain.Entities;

public class Order
{
    public int Id { get; set; }
    public string Symbol { get; set; } = string.Empty;
    public OrderType Type { get; set; }
    public OrderSide Side { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public int FilledQuantity { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public string? ClientId { get; set; }

    // Navigation
    public ICollection<Trade> Trades { get; set; } = new List<Trade>();
}
