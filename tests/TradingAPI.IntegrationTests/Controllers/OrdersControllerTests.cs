using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.MySql;
using TradingAPI.Application.DTOs;
using TradingAPI.Domain.Enums;
using TradingAPI.Infrastructure.Data;

namespace TradingAPI.IntegrationTests.Controllers;

public class OrdersControllerTests : IAsyncLifetime
{
    private readonly MySqlContainer _mysql = new MySqlBuilder()
        .WithDatabase("trading_test")
        .WithUsername("root")
        .WithPassword("test")
        .Build();

    private WebApplicationFactory<Program> _factory = null!;
    private HttpClient _client = null!;

    public async Task InitializeAsync()
    {
        await _mysql.StartAsync();

        _factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    var descriptor = services.Single(
                        d => d.ServiceType == typeof(DbContextOptions<TradingDbContext>));
                    services.Remove(descriptor);

                    services.AddDbContext<TradingDbContext>(options =>
                        options.UseMySql(
                            _mysql.GetConnectionString(),
                            ServerVersion.AutoDetect(_mysql.GetConnectionString())));
                });
            });

        _client = _factory.CreateClient();
    }

    public async Task DisposeAsync()
    {
        _client.Dispose();
        await _factory.DisposeAsync();
        await _mysql.DisposeAsync();
    }

    [Fact]
    public async Task CreateOrder_ReturnsCreated()
    {
        var request = new CreateOrderRequest("TSLA", OrderType.Limit, OrderSide.Buy, 250m, 50);

        var response = await _client.PostAsJsonAsync("/api/orders", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var order = await response.Content.ReadFromJsonAsync<OrderDto>();
        Assert.NotNull(order);
        Assert.Equal("TSLA", order.Symbol);
    }

    [Fact]
    public async Task GetOrder_NotFound_Returns404()
    {
        var response = await _client.GetAsync("/api/orders/99999");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task BulkCreate_1000Orders_CompletesUnder5Seconds()
    {
        var orders = Enumerable.Range(1, 1000)
            .Select(i => new CreateOrderRequest("SYM", OrderType.Market, OrderSide.Buy, 100m, i))
            .ToList();

        var sw = System.Diagnostics.Stopwatch.StartNew();
        var response = await _client.PostAsJsonAsync("/api/orders/bulk", orders);
        sw.Stop();

        Assert.True(response.IsSuccessStatusCode);
        Assert.True(sw.ElapsedMilliseconds < 5000, $"Bulk insert took {sw.ElapsedMilliseconds}ms");
    }
}
