namespace Dw.Tools.Math.Temporal.Zones;

/// <summary>A requested ordinal zone ID under an exact ruleset; not proof of recognition.</summary>
public sealed record VersionedZoneId
{
    public VersionedZoneId(ZoneRulesetIdentity ruleset, string zoneId)
    {
        ArgumentNullException.ThrowIfNull(ruleset);
        ArgumentNullException.ThrowIfNull(zoneId);
        if (zoneId.Length is < 1 or > 255 ||
            zoneId.Split('/').Any(segment => segment.Length == 0 || segment is "." or ".." ||
                !segment.All(ZoneRulesetIdentity.IsTokenCharacter)))
            throw new ArgumentException("Malformed ordinal zone identifier.", nameof(zoneId));
        Ruleset = ruleset;
        ZoneId = zoneId;
    }

    public ZoneRulesetIdentity Ruleset { get; }
    public string ZoneId { get; }
}
