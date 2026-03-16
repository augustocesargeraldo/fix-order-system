namespace OrderAccumulator.Responses;

/// <summary>
/// Response containing all accumulated exposures.
/// </summary>
public class AllExposuresResponse
{
    /// <summary>Dictionary with symbol keys and net exposure values.</summary>
    public required IReadOnlyDictionary<string, decimal> Exposures { get; init; }
}