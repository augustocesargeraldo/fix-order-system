using FluentValidation;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace OrderGenerator.Models;

public class OrderRequest
{
    [Required]
    [MaxLength(10)]
    [Description("Stock symbol: PETR4, VALE3 or VIIA4")]
    [DefaultValue("PETR4")]
    public required string Symbol { get; set; }

    [Description("Order quantity (1 - 100000)")]
    [DefaultValue(1)]
    public int Quantity { get; set; }

    [Description("Order price (multiple of 0.01, max 1000)")]
    [DefaultValue(0.01)]
    public decimal Price { get; set; }

    [Description("Order side (1 = Buy, 2 = Sell)")]
    [DefaultValue(OrderSide.Buy)]
    public OrderSide Side { get; set; }
}

public enum OrderSide
{
    Buy = 1,
    Sell = 2
}

public class OrderRequestValidator : AbstractValidator<OrderRequest>
{
    private static readonly string[] AllowedSymbols = ["PETR4", "VALE3", "VIIA4"];

    public OrderRequestValidator()
    {
        RuleFor(x => x.Symbol)
            .NotEmpty()
            .Must(symbol => AllowedSymbols.Contains(symbol))
            .WithMessage("Symbol must be one of: PETR4, VALE3, VIIA4.");

        RuleFor(x => x.Quantity)
            .GreaterThan(0)
            .LessThan(100000)
            .WithMessage("Quantity must be a positive integer less than 100,000.");

        RuleFor(x => x.Price)
            .GreaterThan(0)
            .LessThan(1000)
            .Must(price => price % 0.01m == 0)
            .WithMessage("Price must be a positive decimal less than 1,000 and a multiple of 0.01.");

        RuleFor(x => x.Side)
            .IsInEnum()
            .WithMessage("Side must be either Compra or Venda.");
    }
}