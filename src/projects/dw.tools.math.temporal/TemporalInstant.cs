using dw.quantities;

namespace Dw.Tools.Math.Temporal;

/// <summary>An exact instant in an explicitly supported uniform-seconds computational scale.</summary>
/// <remarks>There is no ambient clock, zone, tick resolution, civil range, or leap-second fidelity.</remarks>
public sealed record TemporalInstant
{
    public const string UniformUnixSecondsScaleId = "uniform-unix-seconds-v1";

    public TemporalInstant(string scaleId, ExactRational epochSeconds)
    {
        ArgumentNullException.ThrowIfNull(scaleId);
        if (!string.Equals(scaleId, UniformUnixSecondsScaleId, StringComparison.Ordinal))
            throw new ArgumentException("Unsupported temporal scale.", nameof(scaleId));
        ScaleId = scaleId;
        EpochSeconds = TemporalExactPolicy.Admit(epochSeconds);
    }

    public string ScaleId { get; }

    public ExactRational EpochSeconds { get; }

    public TemporalInstant Add(SignedElapsedDuration duration) =>
        new(ScaleId, TemporalExactPolicy.Add(EpochSeconds, duration.Seconds));

    public SignedElapsedDuration DifferenceFrom(TemporalInstant other)
    {
        RequireCompatible(other);
        return new(TemporalExactPolicy.Subtract(EpochSeconds, other.EpochSeconds));
    }

    public int CompareTo(TemporalInstant other)
    {
        RequireCompatible(other);
        return TemporalExactPolicy.Compare(EpochSeconds, other.EpochSeconds);
    }

    private void RequireCompatible(TemporalInstant other)
    {
        ArgumentNullException.ThrowIfNull(other);
        if (!string.Equals(ScaleId, other.ScaleId, StringComparison.Ordinal))
            throw new ArgumentException("Temporal scales are incompatible.", nameof(other));
    }
}
