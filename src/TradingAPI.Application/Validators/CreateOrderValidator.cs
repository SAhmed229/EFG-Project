using FluentValidation;
using TradingAPI.Application.DTOs;
using TradingAPI.Domain.Enums;

namespace TradingAPI.Application.Validators;

public class CreateOrderValidator : AbstractValidator<CreateOrderRequest>
{
    public CreateOrderValidator()
    {
        RuleFor(x => x.Symbol)
            .NotEmpty().WithMessage("Symbol is required")
            .MaximumLength(10).WithMessage("Symbol max 10 chars")
            .Matches("^[A-Z]+$").WithMessage("Symbol must be uppercase letters only");

        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage("Quantity must be positive")
            .LessThanOrEqualTo(1_000_000).WithMessage("Quantity max 1,000,000");

        RuleFor(x => x.Price)
            .GreaterThan(0).When(x => x.Type != OrderType.Market)
            .WithMessage("Price required for non-market orders");

        RuleFor(x => x.Type).IsInEnum();
        RuleFor(x => x.Side).IsInEnum();
    }
}
