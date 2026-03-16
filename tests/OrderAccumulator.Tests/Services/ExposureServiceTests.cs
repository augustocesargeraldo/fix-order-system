using OrderAccumulator.Services;

namespace OrderAccumulator.Tests.Services;

public class ExposureServiceTests
{
    [Theory(DisplayName = "Exposure - should increase exposure for a buy order (case-insensitive symbol)")]
    [InlineData("PETR4")]
    [InlineData("petr4")]
    [InlineData("PeTr4")]
    public void UpdateExposure_ShouldIncreaseExposureForBuyOrder_OrdinalIgnoreCase(string symbol)
    {
        var service = new ExposureService();

        service.UpdateExposure(symbol, 100, 10, true);

        var exposure = service.GetExposure("PETR4");

        Assert.Equal(1000, exposure);
    }

    [Theory(DisplayName = "Exposure - should decrease exposure for a sell order (case-insensitive symbol)")]
    [InlineData("PETR4")]
    [InlineData("petr4")]
    [InlineData("PeTr4")]
    public void UpdateExposure_ShouldDecreaseExposureForSellOrder_OrdinalIgnoreCase(string symbol)
    {
        var service = new ExposureService();

        service.UpdateExposure(symbol, 100, 10, false);

        var exposure = service.GetExposure("PETR4");

        Assert.Equal(-1000, exposure);
    }

    [Fact(DisplayName = "Exposure - should store symbols in uppercase and return all exposures with case-insensitive lookups")]
    public void GetAllExposures_ShouldReturnAllSymbolsWithExposures_OrdinalIgnoreCase()
    {
        var service = new ExposureService();

        service.UpdateExposure("PeTr4", 100, 10, true);
        service.UpdateExposure("VaLe3", 50, 20, true);

        var exposures = service.GetAllExposures();

        Assert.Equal(1000, exposures["PETR4"]);
        Assert.Equal(1000, exposures["VALE3"]);
    }
}
