using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TradingAPI.Domain.Entities;
using TradingAPI.Domain.Enums;

namespace TradingAPI.Infrastructure.Data.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("orders");

        builder.HasKey(o => o.Id);
        builder.Property(o => o.Id).ValueGeneratedOnAdd();

        builder.Property(o => o.Symbol)
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(o => o.Price)
            .HasPrecision(18, 4);

        builder.Property(o => o.Type)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(o => o.Side)
            .HasConversion<string>()
            .HasMaxLength(10);

        builder.Property(o => o.Status)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(o => o.ClientId)
            .HasMaxLength(50);

        // Indexes for high-throughput queries
        builder.HasIndex(o => o.Symbol);
        builder.HasIndex(o => o.Status);
        builder.HasIndex(o => o.CreatedAt);
        builder.HasIndex(o => new { o.Symbol, o.Status });

        builder.HasMany(o => o.Trades)
            .WithOne(t => t.Order)
            .HasForeignKey(t => t.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
