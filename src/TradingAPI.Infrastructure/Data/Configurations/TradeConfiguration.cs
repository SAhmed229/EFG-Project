using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TradingAPI.Domain.Entities;

namespace TradingAPI.Infrastructure.Data.Configurations;

public class TradeConfiguration : IEntityTypeConfiguration<Trade>
{
    public void Configure(EntityTypeBuilder<Trade> builder)
    {
        builder.ToTable("trades");
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id).ValueGeneratedOnAdd();
        builder.Property(t => t.Price).HasPrecision(18, 4);
        builder.Property(t => t.Symbol).IsRequired().HasMaxLength(10);
        builder.HasIndex(t => t.Symbol);
        builder.HasIndex(t => t.ExecutedAt);
        builder.Ignore(t => t.Total);
    }
}
