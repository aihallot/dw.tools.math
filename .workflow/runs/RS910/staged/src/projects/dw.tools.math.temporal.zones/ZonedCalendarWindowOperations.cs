using Dw.Tools.Math.Temporal;

namespace Dw.Tools.Math.Temporal.Zones;

/// <summary>Compose caller-selected civil boundaries under one explicit verified zone and resolution policy.</summary>
public static class ZonedCalendarWindowOperations
{
    private const int MaximumWindows = 4096;

    /// <summary>Map the complete ordered snapshot exactly once per boundary; return only complete positive windows.</summary>
    public static IReadOnlyList<ZonedCalendarWindow> Build(VersionedZoneSource source, VersionedZoneId zone,
        IReadOnlyList<CivilDateTime> boundaries, ZoneLocalResolutionPolicy policy, int maxWindows)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(zone);
        ArgumentNullException.ThrowIfNull(boundaries);
        if (policy is not (ZoneLocalResolutionPolicy.Strict or ZoneLocalResolutionPolicy.Earlier or ZoneLocalResolutionPolicy.Later))
            throw new ArgumentOutOfRangeException(nameof(policy));
        if (maxWindows is < 1 or > MaximumWindows)
            throw new ArgumentOutOfRangeException(nameof(maxWindows));
        int count = boundaries.Count;
        if (count < 2)
            throw new ArgumentException("At least two civil boundaries are required.", nameof(boundaries));
        if (count > maxWindows + 1)
            throw new ArgumentOutOfRangeException(nameof(boundaries), "The raw boundary count exceeds the selected window budget.");

        var labels = new CivilDateTime[count];
        for (int i = 0; i < count; i++)
        {
            var label = boundaries[i];
            ArgumentNullException.ThrowIfNull(label);
            labels[i] = label;
            if (i > 0 && CompareCivil(labels[i - 1], label) >= 0)
                throw new ArgumentException("Civil boundaries must be strictly increasing.", nameof(boundaries));
        }

        var mapped = new ZonedTemporalValue[count];
        for (int i = 0; i < count; i++)
        {
            mapped[i] = source.MapLocal(zone, labels[i]).Resolve(policy);
            if (i > 0 && mapped[i - 1].Instant.CompareTo(mapped[i].Instant) >= 0)
                throw new ArgumentException("Mapped instant boundaries must be strictly increasing.", nameof(boundaries));
        }

        var windows = new ZonedCalendarWindow[count - 1];
        for (int i = 0; i < windows.Length; i++)
            windows[i] = new ZonedCalendarWindow(mapped[i], mapped[i + 1]);
        return Array.AsReadOnly(windows);
    }

    private static int CompareCivil(CivilDateTime left, CivilDateTime right)
    {
        // Compare validated Gregorian labels using only the public temporal contract.
        int date = (left.Date.Year, left.Date.Month, left.Date.Day)
            .CompareTo((right.Date.Year, right.Date.Month, right.Date.Day));
        if (date != 0) return date;
        var a = left.Time.SecondsOfDay;
        var b = right.Time.SecondsOfDay;
        return a < b ? -1 : a > b ? 1 : 0;
    }
}
