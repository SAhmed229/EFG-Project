using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TradingAPI.Domain.Entities;

namespace TradingAPI.Infrastructure.Data.Configurations;

public class StockConfiguration : IEntityTypeConfiguration<Stock>
{
    public void Configure(EntityTypeBuilder<Stock> builder)
    {
        builder.ToTable("stocks");
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).ValueGeneratedOnAdd();
        builder.Property(s => s.Symbol).IsRequired().HasMaxLength(10);
        builder.HasIndex(s => s.Symbol).IsUnique();
        builder.Property(s => s.LastPrice).HasPrecision(18, 4);
        builder.Property(s => s.DayHigh).HasPrecision(18, 4);
        builder.Property(s => s.DayLow).HasPrecision(18, 4);
        builder.Property(s => s.Name).IsRequired().HasMaxLength(100);
    }
}
