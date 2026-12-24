using dw.quantities;
using Dw.Tools.Math.Temporal;

namespace Dw.Tools.Math.Temporal.Zones;

/// <summary>A bounded exact named-zone representation; only an admitted source may establish its rule semantics.</summary>
public sealed record ZonedTemporalValue
{
    private static readonly ExactRational MinimumInstant = new(-62135596800L, 1);
    private static readonly ExactRational ExclusiveMaximumInstant = new(253402300800L, 1);

    internal ZonedTemporalValue(VersionedZoneId zone, OffsetCivilDateTime offsetLabel)
    {
        ArgumentNullException.ThrowIfNull(zone);
        ArgumentNullException.ThrowIfNull(offsetLabel);
        RequireLocalProfile(offsetLabel.LocalDateTime);
        var instant = offsetLabel.ToInstant(TemporalInstant.UniformUnixSecondsScaleId);
        RequireInstantProfile(instant);
        Zone = zone;
        OffsetLabel = offsetLabel;
        Instant = instant;
    }

    public VersionedZoneId Zone { get; }
    public OffsetCivilDateTime OffsetLabel { get; }
    public TemporalInstant Instant { get; }

    // Existing civil and instant values already enforce the exact scalar budget.
    // These checks bound only the zone profile, never the wider temporal core.
    internal static void RequireLocalProfile(CivilDateTime localDateTime)
    {
        ArgumentNullException.ThrowIfNull(localDateTime);
        RequireNanosecondResolution(localDateTime.Time.SecondsOfDay);
    }

    internal static void RequireInstantProfile(TemporalInstant instant)
    {
        ArgumentNullException.ThrowIfNull(instant);
        if (!string.Equals(instant.ScaleId, TemporalInstant.UniformUnixSecondsScaleId, StringComparison.Ordinal))
            throw new ArgumentException("Unsupported zone coordinate scale.", nameof(instant));
        if (instant.EpochSeconds < MinimumInstant || instant.EpochSeconds >= ExclusiveMaximumInstant)
            throw new ArgumentOutOfRangeException(nameof(instant), "Outside the bounded zone instant profile.");
        RequireNanosecondResolution(instant.EpochSeconds);
    }

    private static void RequireNanosecondResolution(ExactRational value)
    {
        if (1000000000 % value.Denominator != 0)
            throw new ArithmeticException("The exact value is not representable in whole nanoseconds.");
    }
}
