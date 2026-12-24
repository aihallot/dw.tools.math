namespace Dw.Tools.Math.Temporal.Zones;

/// <summary>Ordered raw candidates for an exact Windows identifier and explicit territory.</summary>
public sealed class WindowsZoneMappingResult
{
    internal WindowsZoneMappingResult(ZoneRulesetIdentity ruleset, WindowsZoneMappingIdentity mapping,
        string windowsId, string territory, IEnumerable<string> rawZoneIds)
    {
        ArgumentNullException.ThrowIfNull(ruleset);
        ArgumentNullException.ThrowIfNull(mapping);
        ArgumentNullException.ThrowIfNull(rawZoneIds);
        ValidateKey(windowsId, territory);
        var ids = rawZoneIds.ToArray();
        if (ids.Length == 0) throw new InvalidDataException("Empty Windows mapping row.");
        foreach (var id in ids) _ = new VersionedZoneId(ruleset, id);
        Ruleset = ruleset;
        Mapping = mapping;
        WindowsId = windowsId;
        Territory = territory;
        RawZoneIds = Array.AsReadOnly(ids);
    }

    public ZoneRulesetIdentity Ruleset { get; }
    public WindowsZoneMappingIdentity Mapping { get; }
    public string WindowsId { get; }
    public string Territory { get; }
    public IReadOnlyList<string> RawZoneIds { get; }

    internal static void ValidateKey(string windowsId, string territory)
    {
        ArgumentNullException.ThrowIfNull(windowsId);
        ArgumentNullException.ThrowIfNull(territory);
        if (windowsId.Length is < 1 or > 255 || windowsId.Any(char.IsControl) ||
            char.IsWhiteSpace(windowsId[0]) || char.IsWhiteSpace(windowsId[^1]))
            throw new ArgumentException("Malformed Windows zone identifier.", nameof(windowsId));
        if (territory != "001" && (territory.Length != 2 || !territory.All(c => c is >= 'A' and <= 'Z')))
            throw new ArgumentException("Expected an explicit CLDR territory.", nameof(territory));
    }
}
