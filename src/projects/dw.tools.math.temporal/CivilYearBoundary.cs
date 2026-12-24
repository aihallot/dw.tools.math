namespace Dw.Tools.Math.Temporal;

/// <summary>A named, nonempty half-open interval of representable civil dates.</summary>
public sealed record CivilYearBoundary
{
    public CivilYearBoundary(string label, CivilDate startInclusive, CivilDate endExclusive)
    {
        ArgumentNullException.ThrowIfNull(label);
        ArgumentNullException.ThrowIfNull(startInclusive);
        ArgumentNullException.ThrowIfNull(endExclusive);
        if (string.IsNullOrWhiteSpace(label))
            throw new ArgumentException("Year label must not be blank.", nameof(label));
        if (startInclusive.DayNumber >= endExclusive.DayNumber)
            throw new ArgumentOutOfRangeException(nameof(endExclusive));
        Label = label;
        StartInclusive = startInclusive;
        EndExclusive = endExclusive;
    }

    public string Label { get; }
    public CivilDate StartInclusive { get; }
    public CivilDate EndExclusive { get; }
    public int DayCount => EndExclusive.DayNumber - StartInclusive.DayNumber;
}
