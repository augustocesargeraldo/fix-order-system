using FluentValidation.TestHelper;
using OrderGenerator.Requests;

namespace OrderGenerator.Tests.Validator;

public class OrderRequestValidatorTests
{
    private readonly OrderRequestValidator _validator = new OrderRequestValidator();

    // ----- Symbol -----
    [Theory(DisplayName = "Symbol - should have error when symbol is empty or whitespace")]
    [InlineData("")]
    [InlineData("   ")]
    public void Validate_ShouldHaveError_WhenSymbolIsEmptyOrWhitespace(string symbol)
    {
        var request = new OrderRequest { Symbol = symbol, Quantity = 1, Price = 0.01m, Side = OrderSide.Buy };
        var result = _validator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.Symbol)
              .WithErrorMessage("Symbol is required.");
    }

    [Fact(DisplayName = "Symbol - should have error when symbol is invalid")]
    public void Validate_ShouldHaveError_WhenSymbolIsInvalid()
    {
        var request = new OrderRequest { Symbol = "INVALID", Quantity = 1, Price = 0.01m, Side = OrderSide.Buy };
        var result = _validator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.Symbol)
              .WithErrorMessage("Symbol must be one of: PETR4, VALE3, VIIA4.");
    }

    // ----- Quantity -----
    [Theory(DisplayName = "Quantity - should have error when quantity is less than 1")]
    [InlineData(0)]
    [InlineData(-10)]
    public void Validate_ShouldHaveError_WhenQuantityIsLessThanOne(int qty)
    {
        var request = new OrderRequest { Symbol = "PETR4", Quantity = qty, Price = 1m, Side = OrderSide.Buy };
        var result = _validator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.Quantity)
              .WithErrorMessage("Quantity must be greater than zero.");
    }

    [Fact(DisplayName = "Quantity - should have error when quantity is greater than 100,000")]
    public void Validate_ShouldHaveError_WhenQuantityIsGreaterThanOneHundredThousand()
    {
        var request = new OrderRequest { Symbol = "PETR4", Quantity = 100001, Price = 1m, Side = OrderSide.Buy };
        var result = _validator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.Quantity)
              .WithErrorMessage("Quantity must be less than or equal to 100,000.");
    }

    // ----- Price -----
    [Theory(DisplayName = "Price - should have error when price is less than or equal to zero")]
    [InlineData(0)]
    [InlineData(-5)]
    public void Validate_ShouldHaveError_WhenPriceIsLessOrEqualZero(decimal price)
    {
        var request = new OrderRequest { Symbol = "PETR4", Quantity = 1, Price = price, Side = OrderSide.Buy };
        var result = _validator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.Price)
              .WithErrorMessage("Price must be greater than zero.");
    }

    [Fact(DisplayName = "Price - should have error when price is greater than 1,000")]
    public void Validate_ShouldHaveError_WhenPriceIsGreaterThanOneThousand()
    {
        var request = new OrderRequest { Symbol = "PETR4", Quantity = 1, Price = 1000.01m, Side = OrderSide.Buy };
        var result = _validator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.Price)
              .WithErrorMessage("Price must be less than or equal to 1,000.");
    }

    [Fact(DisplayName = "Price - should have error when price is not a multiple of 0.01")]
    public void Validate_ShouldHaveError_WhenPriceIsNotMultipleOfOneCent()
    {
        var request = new OrderRequest { Symbol = "PETR4", Quantity = 1, Price = 0.015m, Side = OrderSide.Buy };
        var result = _validator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.Price)
              .WithErrorMessage("Price must be a multiple of 0.01.");
    }

    // ----- Side -----
    [Fact(DisplayName = "Side - should have error when side is an invalid enum value")]
    public void Validate_ShouldHaveError_WhenSideIsInvalidEnumValue()
    {
        var invalidSide = (OrderSide)999; // simula valor inválido
        var request = new OrderRequest { Symbol = "PETR4", Quantity = 1, Price = 10m, Side = invalidSide };
        var result = _validator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.Side)
              .WithErrorMessage("Side must be either Buy or Sell.");
    }

    // ----- All fields valid -----
    [Theory(DisplayName = "All fields - should pass validation when all fields are valid")]
    [InlineData("PETR4")]
    [InlineData("petr4")]
    [InlineData("PeTr4")]
    [InlineData("VALE3")]
    [InlineData("vale3")]
    [InlineData("VaLe3")]
    [InlineData("VIIA4")]
    [InlineData("viia4")]
    [InlineData("ViIa4")]
    public void Validate_ShouldPass_WhenAllFieldsAreValid(string symbol)
    {
        var request = new OrderRequest
        {
            Symbol = symbol,
            Quantity = 100,
            Price = 10.50m,
            Side = OrderSide.Sell
        };
        var result = _validator.TestValidate(request);
        result.ShouldNotHaveAnyValidationErrors();
    }
}
