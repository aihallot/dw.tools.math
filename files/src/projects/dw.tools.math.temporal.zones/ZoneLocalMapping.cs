using Dw.Tools.Math.Temporal;

namespace Dw.Tools.Math.Temporal.Zones;

/// <summary>A complete gap, unique mapping, or fold in increasing instant order.</summary>
public sealed class ZoneLocalMapping
{
    internal ZoneLocalMapping(VersionedZoneId zone, CivilDateTime localDateTime,
        ZonedTemporalValue? first, ZonedTemporalValue? second)
    {
        ArgumentNullException.ThrowIfNull(zone);
        ArgumentNullException.ThrowIfNull(localDateTime);
        ZonedTemporalValue.RequireLocalProfile(localDateTime);
        if (first is null && second is not null)
            throw new ArgumentException("A second candidate requires a first candidate.", nameof(second));
        RequireCandidate(first, zone, localDateTime, nameof(first));
        RequireCandidate(second, zone, localDateTime, nameof(second));
        if (first is not null && second is not null && first.Instant.CompareTo(second.Instant) >= 0)
            throw new ArgumentException("Fold candidates must have distinct increasing instants.", nameof(second));
        Zone = zone;
        LocalDateTime = localDateTime;
        First = first;
        Second = second;
        Count = first is null ? 0 : second is null ? 1 : 2;
    }

    public VersionedZoneId Zone { get; }
    public CivilDateTime LocalDateTime { get; }
    public int Count { get; }
    public ZonedTemporalValue? First { get; }
    public ZonedTemporalValue? Second { get; }

    public ZonedTemporalValue Resolve(ZoneLocalResolutionPolicy policy)
    {
        if (policy is not (ZoneLocalResolutionPolicy.Strict or ZoneLocalResolutionPolicy.Earlier or ZoneLocalResolutionPolicy.Later))
            throw new ArgumentOutOfRangeException(nameof(policy));
        if (First is null)
            throw new InvalidOperationException("The local label falls in a gap.");
        if (Second is null)
            return First;
        return policy switch
        {
            ZoneLocalResolutionPolicy.Earlier => First,
            ZoneLocalResolutionPolicy.Later => Second,
            _ => throw new InvalidOperationException("The local label is ambiguous.")
        };
    }

    private static void RequireCandidate(ZonedTemporalValue? candidate, VersionedZoneId zone,
        CivilDateTime localDateTime, string parameter)
    {
        if (candidate is not null &&
            (candidate.Zone != zone || candidate.OffsetLabel.LocalDateTime != localDateTime))
            throw new ArgumentException("Candidate must match the exact zone authority and local label.", parameter);
    }
}
