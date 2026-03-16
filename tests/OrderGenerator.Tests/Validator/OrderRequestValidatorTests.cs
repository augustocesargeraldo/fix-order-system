using FluentValidation.TestHelper;
using OrderGenerator.Requests;

namespace OrderGenerator.Tests.Validator;

public class OrderRequestValidatorTests
{
    private readonly OrderRequestValidator _validator = new OrderRequestValidator();

    // ----- Symbol -----
    [Fact]
    public void Should_Have_Error_When_Symbol_Is_Empty()
    {
        var request = new OrderRequest { Symbol = "", Quantity = 1, Price = 0.01m, Side = OrderSide.Buy };
        var result = _validator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.Symbol)
              .WithErrorMessage("Symbol is required.");
    }

    [Fact]
    public void Should_Have_Error_When_Symbol_Is_Invalid()
    {
        var request = new OrderRequest { Symbol = "INVALID", Quantity = 1, Price = 0.01m, Side = OrderSide.Buy };
        var result = _validator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.Symbol)
              .WithErrorMessage("Symbol must be one of: PETR4, VALE3, VIIA4.");
    }

    // ----- Quantity -----
    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    public void Should_Have_Error_When_Quantity_Less_Than_1(int qty)
    {
        var request = new OrderRequest { Symbol = "PETR4", Quantity = qty, Price = 1m, Side = OrderSide.Buy };
        var result = _validator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.Quantity)
              .WithErrorMessage("Quantity must be greater than zero.");
    }

    [Fact]
    public void Should_Have_Error_When_Quantity_Greater_Than_100000()
    {
        var request = new OrderRequest { Symbol = "PETR4", Quantity = 100001, Price = 1m, Side = OrderSide.Buy };
        var result = _validator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.Quantity)
              .WithErrorMessage("Quantity must be less than or equal to 100,000.");
    }

    // ----- Price -----
    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void Should_Have_Error_When_Price_Less_Or_Equal_Zero(decimal price)
    {
        var request = new OrderRequest { Symbol = "PETR4", Quantity = 1, Price = price, Side = OrderSide.Buy };
        var result = _validator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.Price)
              .WithErrorMessage("Price must be greater than zero.");
    }

    [Fact]
    public void Should_Have_Error_When_Price_Greater_Than_1000()
    {
        var request = new OrderRequest { Symbol = "PETR4", Quantity = 1, Price = 1000.01m, Side = OrderSide.Buy };
        var result = _validator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.Price)
              .WithErrorMessage("Price must be less than or equal to 1,000.");
    }

    [Fact]
    public void Should_Have_Error_When_Price_Not_Multiple_Of_0_01()
    {
        var request = new OrderRequest { Symbol = "PETR4", Quantity = 1, Price = 0.015m, Side = OrderSide.Buy };
        var result = _validator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.Price)
              .WithErrorMessage("Price must be a multiple of 0.01.");
    }

    // ----- Side -----
    [Fact]
    public void Should_Have_Error_When_Side_Invalid_Cast()
    {
        var invalidSide = (OrderSide)999; // simula valor inválido
        var request = new OrderRequest { Symbol = "PETR4", Quantity = 1, Price = 10m, Side = invalidSide };
        var result = _validator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.Side)
              .WithErrorMessage("Side must be either Buy or Sell.");
    }

    // ----- All fields valid -----
    [Fact]
    public void Should_Pass_When_All_Fields_Valid()
    {
        var request = new OrderRequest
        {
            Symbol = "VALE3",
            Quantity = 100,
            Price = 10.50m,
            Side = OrderSide.Sell
        };
        var result = _validator.TestValidate(request);
        result.ShouldNotHaveAnyValidationErrors();
    }
}
