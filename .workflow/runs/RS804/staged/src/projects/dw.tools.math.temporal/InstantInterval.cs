namespace Dw.Tools.Math.Temporal;

/// <summary>An exact half-open interval [Start, End) on a supported temporal scale.</summary>
/// <remarks>Equal endpoints retain an empty label; set operations disregard that location.
/// Binary operations return ordered, read-only collections of at most two nonempty segments.</remarks>
public sealed record InstantInterval
{
    public InstantInterval(TemporalInstant start, TemporalInstant end)
    {
        ArgumentNullException.ThrowIfNull(start);
        ArgumentNullException.ThrowIfNull(end);
        if (start.CompareTo(end) > 0)
            throw new ArgumentException("Interval endpoints are reversed.", nameof(end));
        Start = start;
        End = end;
    }

    public TemporalInstant Start { get; }
    public TemporalInstant End { get; }
    public bool IsEmpty => Start.CompareTo(End) == 0;

    public bool Contains(TemporalInstant instant)
    {
        ArgumentNullException.ThrowIfNull(instant);
        return Start.CompareTo(instant) <= 0 && instant.CompareTo(End) < 0;
    }

    public IReadOnlyList<InstantInterval> Intersect(InstantInterval other)
    {
        ArgumentNullException.ThrowIfNull(other);
        var start = Later(Start, other.Start);
        var end = Earlier(End, other.End);
        return start.CompareTo(end) < 0
            ? Segments(new InstantInterval(start, end))
            : Array.Empty<InstantInterval>();
    }

    public IReadOnlyList<InstantInterval> Union(InstantInterval other)
    {
        ArgumentNullException.ThrowIfNull(other);
        if (IsEmpty)
            return other.IsEmpty ? Array.Empty<InstantInterval>() : Segments(other);
        if (other.IsEmpty)
            return Segments(this);
        var first = Start.CompareTo(other.Start) <= 0 ? this : other;
        var second = ReferenceEquals(first, this) ? other : this;
        return first.End.CompareTo(second.Start) < 0
            ? Segments(first, second)
            : Segments(new InstantInterval(first.Start, Later(first.End, second.End)));
    }

    public IReadOnlyList<InstantInterval> Difference(InstantInterval other)
    {
        ArgumentNullException.ThrowIfNull(other);
        if (IsEmpty)
            return Array.Empty<InstantInterval>();
        if (other.IsEmpty || End.CompareTo(other.Start) <= 0 || other.End.CompareTo(Start) <= 0)
            return Segments(this);
        bool hasLeft = Start.CompareTo(other.Start) < 0;
        bool hasRight = other.End.CompareTo(End) < 0;
        if (hasLeft && hasRight)
            return Segments(new InstantInterval(Start, other.Start), new InstantInterval(other.End, End));
        if (hasLeft)
            return Segments(new InstantInterval(Start, other.Start));
        if (hasRight)
            return Segments(new InstantInterval(other.End, End));
        return Array.Empty<InstantInterval>();
    }

    private static TemporalInstant Earlier(TemporalInstant a, TemporalInstant b) =>
        a.CompareTo(b) <= 0 ? a : b;

    private static TemporalInstant Later(TemporalInstant a, TemporalInstant b) =>
        a.CompareTo(b) >= 0 ? a : b;

    private static IReadOnlyList<InstantInterval> Segments(params InstantInterval[] segments) =>
        Array.AsReadOnly(segments);
}
