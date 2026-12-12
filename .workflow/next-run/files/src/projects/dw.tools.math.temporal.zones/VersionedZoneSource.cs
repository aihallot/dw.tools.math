using System.Security.Cryptography;
using System.Text.Json;
using NodaTime;
using NodaTime.TimeZones;

namespace Dw.Tools.Math.Temporal.Zones;

/// <summary>Explicitly opened and verified immutable rule and mapping authority.</summary>
public sealed class VersionedZoneSource
{
    private static readonly ZoneRulesetIdentity SupportedRules = new("iana-tzdb-nzd", "2026f",
        "b17c31650e9163761b50645b4ab3806649deb24be55c790857fdd004b5611be3");
    private static readonly WindowsZoneMappingIdentity SupportedMapping = new("49", "2021a",
        "03428be03201686ee7fceb73a8eda7c68f1dec81325ab53176fbf6d1c602bb76");
    private const string ResourceName = "NodaTime.TimeZones.Tzdb.nzd";
    private const int ResourceLength = 132773;
    private readonly Dictionary<string, string> canonicalIds;
    private readonly Dictionary<(string WindowsId, string Territory), string[]> windowsRows;
    private readonly TzdbDateTimeZoneSource source;

    private VersionedZoneSource(ZoneRulesetIdentity ruleset, WindowsZoneMappingIdentity mapping,
        TzdbDateTimeZoneSource verifiedSource, Dictionary<string, string> aliases,
        Dictionary<(string, string), string[]> rows)
    {
        Ruleset = ruleset;
        WindowsMapping = mapping;
        source = verifiedSource;
        canonicalIds = aliases;
        windowsRows = rows;
    }

    public ZoneRulesetIdentity Ruleset { get; }
    public WindowsZoneMappingIdentity WindowsMapping { get; }

    public static VersionedZoneSource Open(ZoneRulesetIdentity ruleset, WindowsZoneMappingIdentity mapping)
    {
        RequireSupported(ruleset, mapping);
        using var stream = typeof(Instant).Assembly.GetManifestResourceStream(ResourceName)
            ?? throw new InvalidDataException("Pinned NZD resource missing.");
        if (!stream.CanSeek || stream.Length != ResourceLength)
            throw new InvalidDataException("Pinned NZD resource length differs.");
        byte[] bytes = new byte[ResourceLength];
        stream.ReadExactly(bytes);
        return LoadVerified(ruleset, mapping, bytes);
    }

    internal static VersionedZoneSource LoadVerified(ZoneRulesetIdentity ruleset,
        WindowsZoneMappingIdentity mapping, byte[] bytes)
    {
        RequireSupported(ruleset, mapping);
        ArgumentNullException.ThrowIfNull(bytes);
        if (bytes.Length != ResourceLength)
            throw new InvalidDataException("Pinned NZD length differs.");
        var snapshot = (byte[])bytes.Clone();
        if (Hash(snapshot) != ruleset.ContentSha256)
            throw new InvalidDataException("Pinned NZD digest differs.");
        using var input = new MemoryStream(snapshot, writable: false);
        var loaded = TzdbDateTimeZoneSource.FromStream(input);
        var windows = loaded.WindowsMapping;
        if (loaded.TzdbVersion != ruleset.Version || loaded.VersionId != "TZDB: 2026f (mapping: 49)" ||
            windows.Version != mapping.Version || windows.TzdbVersion != mapping.MappingTzdbVersion ||
            loaded.CanonicalIdMap.Count != 597 || windows.MapZones.Count != 505)
            throw new InvalidDataException("Pinned zone metadata differs.");
        var ordered = windows.MapZones.OrderBy(row => row.WindowsId, StringComparer.Ordinal)
            .ThenBy(row => row.Territory, StringComparer.Ordinal).ToArray();
        if (ordered.Select(row => (row.WindowsId, row.Territory)).Distinct().Count() != ordered.Length ||
            ordered.Any(row => row.TzdbIds.Count == 0))
            throw new InvalidDataException("Invalid Windows mapping row set.");
        var projection = JsonSerializer.SerializeToUtf8Bytes(new
        {
            schemaVersion = 1,
            version = windows.Version,
            mappingTzdbVersion = windows.TzdbVersion,
            rows = ordered.Select(row => new
            {
                windowsId = row.WindowsId,
                territory = row.Territory,
                tzdbIds = row.TzdbIds.ToArray()
            }).ToArray()
        });
        if (Hash(projection) != mapping.ContentSha256)
            throw new InvalidDataException("Pinned Windows projection digest differs.");
        var aliases = loaded.CanonicalIdMap.ToDictionary(pair => pair.Key, pair => pair.Value, StringComparer.Ordinal);
        var rows = ordered.ToDictionary(row => (row.WindowsId, row.Territory), row => row.TzdbIds.ToArray());
        return new VersionedZoneSource(ruleset, mapping, loaded, aliases, rows);
    }

    public VersionedZoneId Canonicalize(VersionedZoneId zone)
    {
        ArgumentNullException.ThrowIfNull(zone);
        if (zone.Ruleset != Ruleset) throw new NotSupportedException("Zone ruleset differs from the opened source.");
        if (!canonicalIds.TryGetValue(zone.ZoneId, out var canonical))
            throw new KeyNotFoundException("Unrecognized ordinal zone identifier.");
        // The private provider instance is the exact verified source, never the default or host provider.
        if (source.ForId(canonical).Id != canonical)
            throw new InvalidDataException("Canonical rule identifier differs from the verified alias map.");
        return new VersionedZoneId(Ruleset, canonical);
    }

    public WindowsZoneMappingResult MapWindows(WindowsZoneMappingIdentity mapping, string windowsId, string territory)
    {
        ArgumentNullException.ThrowIfNull(mapping);
        WindowsZoneMappingResult.ValidateKey(windowsId, territory);
        if (mapping != WindowsMapping) throw new NotSupportedException("Windows mapping authority differs.");
        if (!windowsRows.TryGetValue((windowsId, territory), out var ids))
            throw new KeyNotFoundException("No exact Windows identifier and territory mapping.");
        return new WindowsZoneMappingResult(Ruleset, WindowsMapping, windowsId, territory, ids);
    }

    private static void RequireSupported(ZoneRulesetIdentity ruleset, WindowsZoneMappingIdentity mapping)
    {
        ArgumentNullException.ThrowIfNull(ruleset);
        ArgumentNullException.ThrowIfNull(mapping);
        if (ruleset != SupportedRules || mapping != SupportedMapping)
            throw new NotSupportedException("The exact ruleset and mapping identity pair is unavailable.");
    }

    private static string Hash(byte[] bytes) => Convert.ToHexStringLower(SHA256.HashData(bytes));
}
