namespace Dw.Tools.Math.Temporal;

/// <summary>Finite immutable snapshot of classified periods tied to one explicit year policy.</summary>
public sealed class CivilYearPeriodPolicy
{
    private readonly Dictionary<(string YearLabel, CivilYearPeriodKind Kind), CivilYearPeriod[]> _groups;

    public CivilYearPeriodPolicy(CivilYearPolicy years, IReadOnlyList<CivilYearPeriod> periods, int maxPeriods)
    {
        ArgumentNullException.ThrowIfNull(years);
        ArgumentNullException.ThrowIfNull(periods);
        if (maxPeriods <= 0)
            throw new ArgumentOutOfRangeException(nameof(maxPeriods));
        int count = periods.Count;
        if (count > maxPeriods)
            throw new InvalidOperationException("Period input budget exhausted.");

        var byLabel = years.Years.ToDictionary(year => year.Label, StringComparer.Ordinal);
        var copy = new CivilYearPeriod[count];
        var identities = new HashSet<(string YearLabel, CivilYearPeriodKind Kind, string Label)>();
        for (int i = 0; i < count; i++)
        {
            var period = periods[i];
            ArgumentNullException.ThrowIfNull(period);
            ValidateKind(years.Identity.Kind, period.Kind);
            if (!byLabel.TryGetValue(period.YearLabel, out var year))
                throw new ArgumentException("Unknown year label.", nameof(periods));
            if (period.StartInclusive.DayNumber < year.StartInclusive.DayNumber ||
                period.EndExclusive.DayNumber > year.EndExclusive.DayNumber)
                throw new ArgumentException("Period lies outside its declared year.", nameof(periods));
            if (!identities.Add((period.YearLabel, period.Kind, period.Label)))
                throw new ArgumentException("Duplicate period identity.", nameof(periods));
            copy[i] = period;
        }

        Array.Sort(copy, (a, b) =>
        {
            int order = byLabel[a.YearLabel].StartInclusive.DayNumber.CompareTo(byLabel[b.YearLabel].StartInclusive.DayNumber);
            if (order != 0)
                return order;
            order = a.Kind.CompareTo(b.Kind);
            return order != 0 ? order : a.StartInclusive.DayNumber.CompareTo(b.StartInclusive.DayNumber);
        });

        _groups = copy.GroupBy(period => (period.YearLabel, period.Kind))
            .ToDictionary(group => group.Key, group => group.ToArray());
        foreach (var group in _groups.Values)
        {
            for (int i = 1; i < group.Length; i++)
            {
                if (group[i - 1].EndExclusive.DayNumber > group[i].StartInclusive.DayNumber)
                    throw new ArgumentException("Overlapping periods of the same kind.", nameof(periods));
            }
        }

        foreach (var year in years.Years)
        {
            if (!_groups.TryGetValue((year.Label, CivilYearPeriodKind.Teaching), out var teaching) ||
                !_groups.TryGetValue((year.Label, CivilYearPeriodKind.Transition), out var transitions))
                continue;
            int i = 0;
            int j = 0;
            while (i < teaching.Length && j < transitions.Length)
            {
                if (teaching[i].EndExclusive.DayNumber <= transitions[j].StartInclusive.DayNumber)
                    i++;
                else if (transitions[j].EndExclusive.DayNumber <= teaching[i].StartInclusive.DayNumber)
                    j++;
                else
                    throw new ArgumentException("Teaching and transition periods must be disjoint.", nameof(periods));
            }
        }

        Years = years;
        Periods = Array.AsReadOnly(copy);
    }

    public CivilYearPolicy Years { get; }
    public IReadOnlyList<CivilYearPeriod> Periods { get; }

    /// <summary>Find one declared period of the selected kind, or null when uncovered.</summary>
    public CivilYearPeriod? FindPeriod(CivilDate date, CivilYearPeriodKind kind)
    {
        ArgumentNullException.ThrowIfNull(date);
        ValidateKind(Years.Identity.Kind, kind);
        var year = Years.FindYear(date);
        if (year is null || !_groups.TryGetValue((year.Label, kind), out var group))
            return null;

        int day = date.DayNumber;
        int low = 0;
        int high = group.Length - 1;
        while (low <= high)
        {
            int middle = low + (high - low) / 2;
            var period = group[middle];
            if (day < period.StartInclusive.DayNumber)
                high = middle - 1;
            else if (day >= period.EndExclusive.DayNumber)
                low = middle + 1;
            else
                return period;
        }
        return null;
    }

    private static void ValidateKind(CivilYearPolicyKind policyKind, CivilYearPeriodKind kind)
    {
        if (kind is not (CivilYearPeriodKind.Teaching or CivilYearPeriodKind.Session or
            CivilYearPeriodKind.Transition or CivilYearPeriodKind.Fiscal))
            throw new ArgumentOutOfRangeException(nameof(kind));
        if ((policyKind == CivilYearPolicyKind.Fiscal) != (kind == CivilYearPeriodKind.Fiscal))
            throw new ArgumentException("Period kind is incompatible with the year policy.", nameof(kind));
    }
}
