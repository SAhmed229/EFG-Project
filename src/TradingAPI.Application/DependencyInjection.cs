using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using TradingAPI.Application.Services;

namespace TradingAPI.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddAutoMapper(typeof(DependencyInjection).Assembly);
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);
        services.AddScoped<IMatchingEngine, MatchingEngine>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<ITradeService, TradeService>();
        return services;
    }
}
