namespace TradingAPI.Domain.Enums;

public enum OrderType { Market, Limit, Stop, StopLimit }
public enum OrderSide { Buy, Sell }
public enum OrderStatus { Pending, Open, PartiallyFilled, Filled, Cancelled, Rejected }
