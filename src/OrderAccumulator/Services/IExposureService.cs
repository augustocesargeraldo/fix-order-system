namespace OrderAccumulator.Services;

public interface IExposureService
{
    void UpdateExposure(string symbol, decimal quantity, decimal price, bool isBuy);
    decimal GetExposure(string symbol);
    IReadOnlyDictionary<string, decimal> GetAllExposures();
}
