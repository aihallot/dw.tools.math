namespace Dw.Tools.Math.Temporal;

/// <summary>A named, classified half-open period within a declared civil year.</summary>
public sealed record CivilYearPeriod
{
    public CivilYearPeriod(string yearLabel, string label, CivilYearPeriodKind kind,
        CivilDate startInclusive, CivilDate endExclusive)
    {
        ArgumentNullException.ThrowIfNull(yearLabel);
        ArgumentNullException.ThrowIfNull(label);
        ArgumentNullException.ThrowIfNull(startInclusive);
        ArgumentNullException.ThrowIfNull(endExclusive);
        if (string.IsNullOrWhiteSpace(yearLabel))
            throw new ArgumentException("Year label must not be blank.", nameof(yearLabel));
        if (string.IsNullOrWhiteSpace(label))
            throw new ArgumentException("Period label must not be blank.", nameof(label));
        if (kind is not (CivilYearPeriodKind.Teaching or CivilYearPeriodKind.Session or
            CivilYearPeriodKind.Transition or CivilYearPeriodKind.Fiscal))
            throw new ArgumentOutOfRangeException(nameof(kind));
        if (startInclusive.DayNumber >= endExclusive.DayNumber)
            throw new ArgumentOutOfRangeException(nameof(endExclusive));
        YearLabel = yearLabel;
        Label = label;
        Kind = kind;
        StartInclusive = startInclusive;
        EndExclusive = endExclusive;
    }

    public string YearLabel { get; }
    public string Label { get; }
    public CivilYearPeriodKind Kind { get; }
    public CivilDate StartInclusive { get; }
    public CivilDate EndExclusive { get; }
    public int DayCount => EndExclusive.DayNumber - StartInclusive.DayNumber;
}
