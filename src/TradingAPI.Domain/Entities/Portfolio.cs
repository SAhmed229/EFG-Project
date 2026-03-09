namespace TradingAPI.Domain.Entities;

public class Portfolio
{
    public int Id { get; set; }
    public string ClientId { get; set; } = string.Empty;
    public string Symbol { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal AverageCost { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
