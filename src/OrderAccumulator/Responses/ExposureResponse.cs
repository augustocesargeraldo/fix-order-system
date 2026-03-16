namespace OrderAccumulator.Responses;

/// <summary>
/// Response containing exposure for a single symbol.
/// </summary>
public class ExposureResponse
{
    /// <summary>Security symbol.</summary>
    public required string Symbol { get; init; }

    /// <summary>Net exposure value (positive for long, negative for short).</summary>
    public decimal Value { get; init; }
}