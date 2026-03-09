namespace TradingAPI.Domain.Entities;

public class Trade
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public string Symbol { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public decimal Total => Price * Quantity;
    public DateTime ExecutedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public Order Order { get; set; } = null!;
}
