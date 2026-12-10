using dw.quantities;

namespace Dw.Tools.Math.Temporal;

/// <summary>An exact signed elapsed difference in seconds. Default is canonical zero.</summary>
/// <remarks>This is not the nonnegative physical Duration, a calendar period, or a clock reading.</remarks>
public readonly record struct SignedElapsedDuration
{
    public SignedElapsedDuration(ExactRational seconds) =>
        Seconds = TemporalExactPolicy.Admit(seconds);

    public ExactRational Seconds { get; }

    public SignedElapsedDuration Add(SignedElapsedDuration other) =>
        new(TemporalExactPolicy.Add(Seconds, other.Seconds));

    public SignedElapsedDuration Subtract(SignedElapsedDuration other) =>
        new(TemporalExactPolicy.Subtract(Seconds, other.Seconds));

    public int CompareTo(SignedElapsedDuration other) =>
        TemporalExactPolicy.Compare(Seconds, other.Seconds);
}
