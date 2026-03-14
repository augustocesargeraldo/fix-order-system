using System.Collections.Concurrent;

namespace OrderAccumulator.Services;

public class OrderService
{
    private readonly ConcurrentDictionary<string, decimal> _exposures = new();

    public void AddOrder(string symbol, decimal quantity, decimal price, bool isBuy)
    {
        var value = quantity * price;

        var signedValue = isBuy ? value : -value;

        _exposures.AddOrUpdate(
            symbol,
            signedValue,
            (_, current) => current + signedValue
        );
    }

    public decimal GetExposure(string symbol)
    {
        return _exposures.TryGetValue(symbol, out var value)
            ? value
            : 0;
    }

    public IReadOnlyDictionary<string, decimal> GetAll()
    {
        return _exposures;
    }
}
