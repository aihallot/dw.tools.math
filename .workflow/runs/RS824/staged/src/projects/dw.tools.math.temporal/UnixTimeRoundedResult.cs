using dw.quantities;

namespace Dw.Tools.Math.Temporal;

/// <summary>Immutable explicit Unix count rounding result with exact source and signed loss.</summary>
/// <remarks>ResolutionSeconds describes the target count unit, not an inferred source measurement resolution.</remarks>
public sealed class UnixTimeRoundedResult
{
    internal UnixTimeRoundedResult(long count, UnixTimeUnit unit, DecimalRoundingMode rounding,
        TemporalInstant source, TemporalInstant represented, SignedElapsedDuration error, ExactRational resolutionSeconds)
    {
        Count = count;
        Unit = unit;
        Rounding = rounding;
        Source = source;
        Represented = represented;
        Error = error;
        ResolutionSeconds = resolutionSeconds;
    }

    public long Count { get; }
    public UnixTimeUnit Unit { get; }
    public DecimalRoundingMode Rounding { get; }
    public TemporalInstant Source { get; }
    public TemporalInstant Represented { get; }
    public SignedElapsedDuration Error { get; }
    public ExactRational ResolutionSeconds { get; }
    public bool IsExact => Error.Seconds == ExactRational.Zero;
}
