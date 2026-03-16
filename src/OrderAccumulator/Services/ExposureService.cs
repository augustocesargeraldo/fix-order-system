using System.Collections.Concurrent;

namespace OrderAccumulator.Services;

/// <summary>
/// Service responsible for maintaining symbol exposures based on received orders.
///
/// Exposure represents the total traded value for a symbol:
/// - Buy orders increase exposure
/// - Sell orders decrease exposure
///
/// The service stores exposures in memory using a thread-safe dictionary,
/// allowing concurrent updates from multiple FIX messages.
/// </summary>
public class ExposureService : IExposureService
{
    private readonly ConcurrentDictionary<string, decimal> _exposures = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Updates the exposure for a given symbol based on the order details.
    /// </summary>
    public void UpdateExposure(string symbol, decimal quantity, decimal price, bool isBuy)
    {
        var value = quantity * price;

        var signedValue = isBuy ? value : -value;

        _exposures.AddOrUpdate(
            symbol.ToUpper(),
            signedValue,
            (_, current) => current + signedValue
        );
    }

    /// <summary>
    /// Returns the current exposure for a specific symbol.
    /// </summary>
    public decimal GetExposure(string symbol)
    {
        return _exposures.TryGetValue(symbol, out var value)
            ? value
            : 0;
    }

    /// <summary>
    /// Returns the exposures for all symbols.
    /// </summary>
    public IReadOnlyDictionary<string, decimal> GetAllExposures() => new Dictionary<string, decimal>(_exposures);
}
