using AutoMapper;
using TradingAPI.Application.DTOs;
using TradingAPI.Domain.Entities;

namespace TradingAPI.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Order, OrderDto>()
            .ForCtorParam("Type", opt => opt.MapFrom(src => src.Type.ToString()))
            .ForCtorParam("Side", opt => opt.MapFrom(src => src.Side.ToString()))
            .ForCtorParam("Status", opt => opt.MapFrom(src => src.Status.ToString()));

        CreateMap<Trade, TradeDto>();
        CreateMap<Stock, StockDto>();
    }
}
