using OrderAccumulator.Services;

namespace OrderAccumulator.Tests.Services;

public class ExposureServiceTests
{
    [Fact]
    public void UpdateExposure_ShouldIncreaseExposure_ForBuyOrder()
    {
        var service = new ExposureService();

        service.UpdateExposure("PETR4", 100, 10, true);

        var exposure = service.GetExposure("PETR4");

        Assert.Equal(1000, exposure);
    }

    [Fact]
    public void UpdateExposure_ShouldDecreaseExposure_ForSellOrder()
    {
        var service = new ExposureService();

        service.UpdateExposure("PETR4", 100, 10, false);

        var exposure = service.GetExposure("PETR4");

        Assert.Equal(-1000, exposure);
    }

    [Fact]
    public void GetAllExposures_ShouldReturnAllSymbols()
    {
        var service = new ExposureService();

        service.UpdateExposure("PETR4", 100, 10, true);
        service.UpdateExposure("VALE3", 50, 20, true);

        var exposures = service.GetAllExposures();

        Assert.Equal(1000, exposures["PETR4"]);
        Assert.Equal(1000, exposures["VALE3"]);
    }
}
