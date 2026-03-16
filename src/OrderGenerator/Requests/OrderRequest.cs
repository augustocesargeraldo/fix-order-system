using FluentValidation;
using Swashbuckle.AspNetCore.Annotations;
using System.ComponentModel;

namespace OrderGenerator.Requests;

/// <summary>
/// Request model to create and send a new order.
/// </summary>
[SwaggerSchema(Title = "OrderRequest", Description = "Request to create and send a new order")]
public class OrderRequest
{
    /// <summary>
    /// Stock symbol (e.g. PETR4, VALE3, VIIA4).
    /// </summary>
    [DefaultValue("PETR4")]
    [SwaggerSchema(
        Title = "Symbol",
        Description = "Stock symbol. Allowed values: PETR4, VALE3, VIIA4.",
        Format = "string",
        Nullable = false)]
    public required string Symbol { get; set; }

    /// <summary>
    /// Order quantity (1 - 100000).
    /// </summary>
    [DefaultValue(1)]
    [SwaggerSchema(
        Title = "Quantity",
        Description = "Order quantity (minimum 1, maximum 100000).",
        Format = "int32")]
    public int Quantity { get; set; }

    /// <summary>
    /// Order price (multiple of 0.01, max 1000).
    /// </summary>
    [DefaultValue(0.01)]
    [SwaggerSchema(
        Title = "Price",
        Description = "Unit price. Must be a multiple of 0.01. Maximum 1000.",
        Format = "decimal")]
    public decimal Price { get; set; }

    /// <summary>
    /// Order side: Buy or Sell.
    /// </summary>
    [DefaultValue(OrderSide.Buy)]
    [SwaggerSchema(
        Title = "Side",
        Description = "Order side: Buy or Sell.")]
    public OrderSide Side { get; set; }
}

/// <summary>
/// Order side as string in JSON (shows as 'Buy' / 'Sell' on Swagger UI).
/// </summary>
public enum OrderSide
{
    Buy,
    Sell
}

/// <summary>
/// FluentValidation validator for OrderRequest.
/// </summary>
public class OrderRequestValidator : AbstractValidator<OrderRequest>
{
    private static readonly string[] AllowedSymbols = ["PETR4", "VALE3", "VIIA4"];

    public OrderRequestValidator()
    {
        RuleFor(x => x.Symbol)
            .NotEmpty().WithMessage("Symbol is required.")
            .Must(symbol => AllowedSymbols.Any(s => s.Equals(symbol, StringComparison.OrdinalIgnoreCase)))
            .WithMessage("Symbol must be one of: PETR4, VALE3, VIIA4.");

        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage("Quantity must be greater than zero.")
            .LessThanOrEqualTo(100000).WithMessage("Quantity must be less than or equal to 100,000.");

        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("Price must be greater than zero.")
            .LessThanOrEqualTo(1000).WithMessage("Price must be less than or equal to 1,000.")
            .Must(price => (price * 100) % 1 == 0).WithMessage("Price must be a multiple of 0.01.");

        RuleFor(x => x.Side)
            .IsInEnum().WithMessage("Side must be either Buy or Sell.");
    }
}