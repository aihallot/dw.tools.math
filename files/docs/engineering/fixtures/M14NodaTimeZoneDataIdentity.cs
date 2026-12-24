using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;
using NodaTime;
using NodaTime.TimeZones;

const string expectedDll = "65ac20e37ed7c2dcd058588ffa36d50ad26ea22a25eb46c416f7b7a6021867ac";
const string resourceName = "NodaTime.TimeZones.Tzdb.nzd";
static void Need(bool condition, string message)
{
    if (!condition) throw new InvalidOperationException(message);
}
static string Hash(byte[] bytes) => Convert.ToHexStringLower(SHA256.HashData(bytes));

var assembly = typeof(Instant).Assembly;
Need(Hash(File.ReadAllBytes(assembly.Location)) == expectedDll, "Loaded candidate DLL identity differs");
Need(assembly.GetManifestResourceNames().Contains(resourceName, StringComparer.Ordinal), "Expected embedded NZD resource missing");
using var embedded = assembly.GetManifestResourceStream(resourceName) ?? throw new InvalidOperationException("Missing NZD resource");
Need(embedded.CanSeek && embedded.Length > 0 && embedded.Length <= 16777216, "NZD resource size outside bound");
using var buffer = new MemoryStream();
embedded.CopyTo(buffer);
byte[] data = buffer.ToArray();
Need(data.LongLength == embedded.Length, "NZD resource length differs");
string dataHash = Hash(data);
using (var output = new FileStream("tzdb.nzd", FileMode.CreateNew, FileAccess.Write, FileShare.None))
    output.Write(data);
Need(Hash(File.ReadAllBytes("tzdb.nzd")) == dataHash, "Retained NZD differs");

static TzdbDateTimeZoneSource Load(byte[] bytes)
{
    using var input = new MemoryStream(bytes, writable: false);
    return TzdbDateTimeZoneSource.FromStream(input);
}

// Parse the actual immutable data, not a host or current-version provider.
var first = Load(data);
var replay = Load(File.ReadAllBytes("tzdb.nzd"));
var builtIn = TzdbDateTimeZoneSource.Default;
static byte[] MappingProjection(TzdbDateTimeZoneSource source)
{
    var mapping = source.WindowsMapping;
    var ordered = mapping.MapZones.OrderBy(row => row.WindowsId, StringComparer.Ordinal)
        .ThenBy(row => row.Territory, StringComparer.Ordinal).ToArray();
    Need(ordered.Select(row => (row.WindowsId, row.Territory)).Distinct().Count() == ordered.Length,
        "Duplicate Windows/territory keys");
    Need(ordered.All(row => row.TzdbIds.Count > 0), "Empty Windows mapping");
    return JsonSerializer.SerializeToUtf8Bytes(new
    {
        schemaVersion = 1,
        version = mapping.Version,
        mappingTzdbVersion = mapping.TzdbVersion,
        rows = ordered.Select(row => new
        {
            windowsId = row.WindowsId,
            territory = row.Territory,
            tzdbIds = row.TzdbIds.ToArray()
        }).ToArray()
    });
}
var mappingBytes = MappingProjection(first);
string mappingHash = Hash(mappingBytes);
using (var output = new FileStream("windows-mapping.json", FileMode.CreateNew, FileAccess.Write, FileShare.None))
    output.Write(mappingBytes);
foreach (var source in new[] { first, replay, builtIn })
{
    Need(source.TzdbVersion == "2026f" && source.VersionId == "TZDB: 2026f (mapping: 49)" &&
        source.WindowsMapping.Version == "49", "Unexpected candidate metadata");
    Need(!string.IsNullOrEmpty(source.WindowsMapping.TzdbVersion), "Missing mapping source TZDB version");
    Need(MappingProjection(source).SequenceEqual(mappingBytes), "Mapping projection differs across sources");
    Need(source.CanonicalIdMap.OrderBy(pair => pair.Key, StringComparer.Ordinal)
        .SequenceEqual(first.CanonicalIdMap.OrderBy(pair => pair.Key, StringComparer.Ordinal)), "Alias map differs");
}
Need(first.CanonicalIdMap.TryGetValue("Asia/Katmandu", out var canonical) && canonical == "Asia/Kathmandu",
    "Independent IANA alias reference differs");
Need(!first.CanonicalIdMap.ContainsKey("europe/brussels"), "Unexpected case-folded TZDB ID");
Need(!first.WindowsMapping.MapZones.Any(row => row.WindowsId == "unknown-windows-id"), "Unexpected unknown Windows ID");
Console.WriteLine("MATH-RS839-DATA-IDENTITY|resource=" + resourceName +
    "|bytes=" + data.Length.ToString(CultureInfo.InvariantCulture) + "|nzdSha256=" + dataHash +
    "|mappingSha256=" + mappingHash + "|tzdb=" + first.TzdbVersion +
    "|mappingVersion=" + first.WindowsMapping.Version + "|mappingTzdbVersion=" + first.WindowsMapping.TzdbVersion +
    "|mappingRows=" + first.WindowsMapping.MapZones.Count.ToString(CultureInfo.InvariantCulture) +
    "|aliasEntries=" + first.CanonicalIdMap.Count.ToString(CultureInfo.InvariantCulture) + "|explicitReload=true|PASS");
Console.WriteLine("MATH-RS839-ENVIRONMENT|runtime=" + RuntimeInformation.FrameworkDescription +
    "|os=" + RuntimeInformation.OSDescription + "|architecture=" + RuntimeInformation.ProcessArchitecture + "|PASS");

static bool Projection(DateTimeZone zone, Instant point, int offset, LocalDateTime local)
{
    var value = point.InZone(zone);
    return value.Offset.Seconds == offset && value.LocalDateTime == local;
}
static bool Day(DateTimeZone zone, LocalDateTime start, LocalDateTime end, Instant startInstant, Instant endInstant, long seconds)
{
    var a = zone.AtStrictly(start).ToInstant();
    var b = zone.AtStrictly(end).ToInstant();
    return a == startInstant && b == endInstant && b - a == Duration.FromSeconds(seconds);
}
static bool RawMapping(TzdbDateTimeZoneSource source, string windowsId, string territory, params string[] expected)
{
    var rows = source.WindowsMapping.MapZones.Where(row => row.WindowsId == windowsId && row.Territory == territory).ToArray();
    return rows.Length == 1 && rows[0].TzdbIds.SequenceEqual(expected, StringComparer.Ordinal);
}
void Check(string id, Func<TzdbDateTimeZoneSource, bool> check)
{
    Need(check(first), "Independent candidate oracle differs: " + id);
    Need(check(replay), "Explicit reloaded candidate differs: " + id);
    Need(check(builtIn), "Built-in candidate differs: " + id);
    Console.WriteLine("MATH-RS839-ORACLE|id=" + id + "|PASS");
}
Check("D01", s => Day(s.ForId("Europe/Brussels"), new LocalDateTime(2024, 3, 31, 0, 0), new LocalDateTime(2024, 4, 1, 0, 0),
    Instant.FromUtc(2024, 3, 30, 23, 0), Instant.FromUtc(2024, 3, 31, 22, 0), 82800));
Check("D02", s => Day(s.ForId("Europe/Brussels"), new LocalDateTime(2024, 10, 27, 0, 0), new LocalDateTime(2024, 10, 28, 0, 0),
    Instant.FromUtc(2024, 10, 26, 22, 0), Instant.FromUtc(2024, 10, 27, 23, 0), 90000));
Check("D03", s => Day(s.ForId("Europe/Brussels"), new LocalDateTime(2024, 2, 1, 0, 0), new LocalDateTime(2024, 2, 2, 0, 0),
    Instant.FromUtc(2024, 1, 31, 23, 0), Instant.FromUtc(2024, 2, 1, 23, 0), 86400));
Check("H01", s => Projection(s.ForId("Europe/Paris"), Instant.FromUtc(1900, 1, 1, 0, 0), 561, new LocalDateTime(1900, 1, 1, 0, 9, 21)));
Check("H02", s => Projection(s.ForId("Asia/Kathmandu"), Instant.FromUtc(1900, 1, 1, 0, 0), 20476, new LocalDateTime(1900, 1, 1, 5, 41, 16)));
Check("H03", s => Projection(s.ForId("Asia/Kathmandu"), Instant.FromUtc(1985, 12, 31, 18, 29, 59), 19800, new LocalDateTime(1985, 12, 31, 23, 59, 59)));
Check("H04", s => Projection(s.ForId("Asia/Kathmandu"), Instant.FromUtc(1985, 12, 31, 18, 30), 20700, new LocalDateTime(1986, 1, 1, 0, 15)));
Check("H05", s => s.ForId("Asia/Kathmandu").MapLocal(new LocalDateTime(1986, 1, 1, 0, 0)).Count == 0);
Check("H06", s => s.ForId("Asia/Kathmandu").MapLocal(new LocalDateTime(1986, 1, 1, 0, 14, 59)).Count == 0);
Check("H07", s =>
{
    var mapping = s.ForId("Asia/Kathmandu").MapLocal(new LocalDateTime(1986, 1, 1, 0, 15));
    return mapping.Count == 1 && mapping.Single().ToInstant() == Instant.FromUtc(1985, 12, 31, 18, 30) &&
        mapping.Single().Offset.Seconds == 20700;
});
Check("H08", s => Projection(s.ForId("Asia/Kathmandu"), Instant.FromUtc(2024, 1, 1, 0, 0), 20700, new LocalDateTime(2024, 1, 1, 5, 45)));
Check("W01", s => RawMapping(s, "Romance Standard Time", "BE", "Europe/Brussels"));
Check("W02", s => RawMapping(s, "Romance Standard Time", "001", "Europe/Paris"));
Check("W03", s => RawMapping(s, "Romance Standard Time", "ES", "Europe/Madrid", "Africa/Ceuta"));
Check("W07", s => RawMapping(s, "Nepal Standard Time", "NP", "Asia/Katmandu") &&
    s.CanonicalIdMap.TryGetValue("Asia/Katmandu", out var alias) && alias == "Asia/Kathmandu");
Need(Hash(File.ReadAllBytes("tzdb.nzd")) == dataHash && Hash(File.ReadAllBytes("windows-mapping.json")) == mappingHash,
    "Observed artifacts changed");
Console.WriteLine("MATH-RS839-REPLAY|sameDataBytes=true|candidateOracles=15|sourceInstances=3|aliasAuthority=true|PASS");
