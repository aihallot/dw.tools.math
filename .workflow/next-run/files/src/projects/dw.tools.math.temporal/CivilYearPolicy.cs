namespace Dw.Tools.Math.Temporal;

/// <summary>Finite immutable snapshot of nonoverlapping caller-defined years.</summary>
public sealed class CivilYearPolicy
{
    public CivilYearPolicy(CivilYearPolicyIdentity identity, IReadOnlyList<CivilYearBoundary> years, int maxYears)
    {
        ArgumentNullException.ThrowIfNull(identity);
        ArgumentNullException.ThrowIfNull(years);
        if (maxYears <= 0)
            throw new ArgumentOutOfRangeException(nameof(maxYears));
        int count = years.Count;
        if (count > maxYears)
            throw new InvalidOperationException("Year input budget exhausted.");
        if (count == 0)
            throw new ArgumentException("At least one year is required.", nameof(years));

        var copy = new CivilYearBoundary[count];
        var labels = new HashSet<string>(StringComparer.Ordinal);
        for (int i = 0; i < count; i++)
        {
            var year = years[i];
            ArgumentNullException.ThrowIfNull(year);
            if (!labels.Add(year.Label))
                throw new ArgumentException("Duplicate year label.", nameof(years));
            copy[i] = year;
        }
        Array.Sort(copy, static (a, b) => a.StartInclusive.DayNumber.CompareTo(b.StartInclusive.DayNumber));
        for (int i = 1; i < count; i++)
        {
            if (copy[i - 1].EndExclusive.DayNumber > copy[i].StartInclusive.DayNumber)
                throw new ArgumentException("Overlapping years.", nameof(years));
        }

        Identity = identity;
        Years = Array.AsReadOnly(copy);
    }

    public CivilYearPolicyIdentity Identity { get; }
    public IReadOnlyList<CivilYearBoundary> Years { get; }

    /// <summary>Find the declared year containing a civil date, or null when uncovered.</summary>
    public CivilYearBoundary? FindYear(CivilDate date)
    {
        ArgumentNullException.ThrowIfNull(date);
        int day = date.DayNumber;
        int low = 0;
        int high = Years.Count - 1;
        while (low <= high)
        {
            int middle = low + (high - low) / 2;
            var year = Years[middle];
            if (day < year.StartInclusive.DayNumber)
                high = middle - 1;
            else if (day >= year.EndExclusive.DayNumber)
                low = middle + 1;
            else
                return year;
        }
        return null;
    }
}
