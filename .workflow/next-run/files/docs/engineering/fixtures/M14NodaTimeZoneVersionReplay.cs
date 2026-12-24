using System.Globalization;
using System.Text;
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
Need(data.Length == 132773 && dataHash == "b17c31650e9163761b50645b4ab3806649deb24be55c790857fdd004b5611be3", "RS840 NZD identity mismatch");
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
Need(mappingHash == "03428be03201686ee7fceb73a8eda7c68f1dec81325ab53176fbf6d1c602bb76", "RS840 mapping projection mismatch");
using (var output = new FileStream("windows-mapping.json", FileMode.CreateNew, FileAccess.Write, FileShare.None))
    output.Write(mappingBytes);
foreach (var source in new[] { first, replay, builtIn })
{
    Need(source.TzdbVersion == "2026f" && source.VersionId == "TZDB: 2026f (mapping: 49)" &&
        source.WindowsMapping.Version == "49", "Unexpected candidate metadata");
    Need(source.WindowsMapping.TzdbVersion == "2021a" && source.WindowsMapping.MapZones.Count == 505 && source.CanonicalIdMap.Count == 597, "RS840 mapping/alias metadata differs");
    Need(MappingProjection(source).SequenceEqual(mappingBytes), "Mapping projection differs across sources");
    Need(source.CanonicalIdMap.OrderBy(pair => pair.Key, StringComparer.Ordinal)
        .SequenceEqual(first.CanonicalIdMap.OrderBy(pair => pair.Key, StringComparer.Ordinal)), "Alias map differs");
}
Need(first.CanonicalIdMap.TryGetValue("Asia/Katmandu", out var canonical) && canonical == "Asia/Kathmandu",
    "Independent IANA alias reference differs");
Need(!first.CanonicalIdMap.ContainsKey("europe/brussels"), "Unexpected case-folded TZDB ID");
Need(!first.WindowsMapping.MapZones.Any(row => row.WindowsId == "unknown-windows-id"), "Unexpected unknown Windows ID");
Console.WriteLine("MATH-RS842-DATA-IDENTITY|resource=" + resourceName +
    "|bytes=" + data.Length.ToString(CultureInfo.InvariantCulture) + "|nzdSha256=" + dataHash +
    "|mappingSha256=" + mappingHash + "|tzdb=" + first.TzdbVersion +
    "|mappingVersion=" + first.WindowsMapping.Version + "|mappingTzdbVersion=" + first.WindowsMapping.TzdbVersion +
    "|mappingRows=" + first.WindowsMapping.MapZones.Count.ToString(CultureInfo.InvariantCulture) +
    "|aliasEntries=" + first.CanonicalIdMap.Count.ToString(CultureInfo.InvariantCulture) + "|explicitReload=true|PASS");
Console.WriteLine("MATH-RS842-ENVIRONMENT|runtime=" + RuntimeInformation.FrameworkDescription +
    "|os=" + RuntimeInformation.OSDescription + "|architecture=" + RuntimeInformation.ProcessArchitecture + "|PASS");

// Isolated candidate replay and test-only identity policy; no Math product adapter.
const string syntheticA = "schema=synthetic-zone-v1\nzone=Synthetic/Replay\nversion=A\ninitialOffset=3600\n2024-03-31T01:00:00Z=7200\n2024-10-27T01:00:00Z=3600\n";
const string syntheticB = "schema=synthetic-zone-v1\nzone=Synthetic/Replay\nversion=B\ninitialOffset=3600\n";
const string aHash = "7af69fd16ec4d1fa1341546a93edab77bd9fc6663bd73425dbb8cee977608d9a";
const string bHash = "08c5c35650ec870d3e47f28cd7ef569a1a2fb8900947bda351c94f8d5f061375";
const string syntheticZone = "Synthetic/Replay";
var actualIdentity = new ProbeIdentity("iana-tzdb-nzd", "2026f", dataHash);
var actualMapping = new ProbeMappingIdentity("49", "2021a", mappingHash);
var aIdentity = new ProbeIdentity("synthetic-zone-v1", "A", aHash);
var bIdentity = new ProbeIdentity("synthetic-zone-v1", "B", bHash);
var realSources = new Dictionary<ProbeIdentity, TzdbDateTimeZoneSource> { [actualIdentity] = first };
static void ValidateIdentity(ProbeIdentity identity)
{
    if (string.IsNullOrEmpty(identity.Dataset) || string.IsNullOrEmpty(identity.Version) ||
        identity.Digest.Length != 64 || identity.Digest.Any(c => c is not (>= '0' and <= '9' or >= 'a' and <= 'f')))
        throw new ArgumentException("Malformed probe identity.", nameof(identity));
}
TzdbDateTimeZoneSource OpenCandidate(ProbeIdentity identity, ProbeMappingIdentity mapping)
{
    ValidateIdentity(identity);
    if (mapping != actualMapping || !realSources.TryGetValue(identity, out var source))
        throw new NotSupportedException("Exact candidate identity unavailable.");
    return source;
}
static DateTimeZone Lookup(TzdbDateTimeZoneSource source, string id)
{
    if (!source.CanonicalIdMap.ContainsKey(id)) throw new KeyNotFoundException("Unknown explicit zone ID.");
    return source.ForId(id);
}
static ProbeResult Unique(ProbeIdentity identity, ProbeMappingIdentity? mappingIdentity, string id, DateTimeZone zone, LocalDateTime label)
{
    var localMapping = zone.MapLocal(label);
    Need(localMapping.Count == 1, "Expected unique mapping.");
    var value = localMapping.Single();
    return new ProbeResult(identity, mappingIdentity, id, label, value.Offset.Seconds, value.ToInstant());
}
static bool Refuse<T>(Action action) where T : Exception
{
    try { action(); return false; }
    catch (T error) { return error.GetType() == typeof(T); }
}
static void Pass(string id) => Console.WriteLine("MATH-RS842-ORACLE|id=" + id + "|PASS");
static void Retain(string path, byte[] bytes)
{
    using var output = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None);
    output.Write(bytes);
}
DateTimeZone LoadSynthetic(ProbeIdentity identity, byte[] bytes)
{
    ValidateIdentity(identity);
    if (Hash(bytes) != identity.Digest) throw new InvalidDataException("Synthetic data digest mismatch.");
    string descriptor = Encoding.UTF8.GetString(bytes);
    if (identity == aIdentity && descriptor == syntheticA) return new SyntheticReplayZone(true);
    if (identity == bIdentity && descriptor == syntheticB) return new SyntheticReplayZone(false);
    throw new NotSupportedException("Unadmitted synthetic fixture.");
}

var winterLabel = new LocalDateTime(2024, 1, 15, 12, 0);
const string brussels = "Europe/Brussels";
var realResult = Unique(actualIdentity, actualMapping, brussels, Lookup(OpenCandidate(actualIdentity, actualMapping), brussels), winterLabel);
var replayResult = Unique(actualIdentity, actualMapping, brussels, Lookup(replay, brussels), winterLabel);
var builtInResult = Unique(actualIdentity, actualMapping, brussels, Lookup(builtIn, brussels), winterLabel);
Need(realResult == replayResult && realResult == builtInResult && realResult.Identity == actualIdentity &&
    realResult.Mapping == actualMapping && realResult.ZoneId == brussels && realResult.Label == winterLabel &&
    realResult.OffsetSeconds == 3600 && realResult.Instant == Instant.FromUtc(2024, 1, 15, 11, 0),
    "V01 candidate identity/replay differs.");
Pass("V01");
Need(Refuse<ArgumentException>(() => OpenCandidate(actualIdentity with { Version = "" }, actualMapping)), "Missing version did not refuse.");
Pass("V02");
Need(Refuse<NotSupportedException>(() => OpenCandidate(actualIdentity with { Version = "2024a" }, actualMapping)),
    "Unavailable historical identity substituted.");
Pass("V03");

Retain("synthetic-a.txt", Encoding.UTF8.GetBytes(syntheticA));
Retain("synthetic-b.txt", Encoding.UTF8.GetBytes(syntheticB));
var availableSynthetic = new Dictionary<ProbeIdentity, DateTimeZone>
{
    [aIdentity] = LoadSynthetic(aIdentity, File.ReadAllBytes("synthetic-a.txt"))
};
DateTimeZone OpenSynthetic(ProbeIdentity identity)
{
    ValidateIdentity(identity);
    return availableSynthetic.TryGetValue(identity, out var source) ? source :
        throw new NotSupportedException("Exact synthetic identity unavailable.");
}
var gapLabel = new LocalDateTime(2024, 3, 31, 2, 30);
Need(OpenSynthetic(aIdentity).Id == syntheticZone && OpenSynthetic(aIdentity).MapLocal(gapLabel).Count == 0 &&
    Refuse<NotSupportedException>(() => OpenSynthetic(bIdentity)), "Initial A or missing B differs.");
availableSynthetic.Add(bIdentity, LoadSynthetic(bIdentity, File.ReadAllBytes("synthetic-b.txt")));
var bResult = Unique(bIdentity, null, syntheticZone, OpenSynthetic(bIdentity), gapLabel);
Need(OpenSynthetic(aIdentity).MapLocal(gapLabel).Count == 0 && OpenSynthetic(bIdentity).Id == syntheticZone &&
    bResult.Identity == bIdentity && bResult.OffsetSeconds == 3600 &&
    bResult.Instant == Instant.FromUtc(2024, 3, 31, 1, 30) && aIdentity != bIdentity,
    "V04 synthetic gap/unique contrast differs.");
Pass("V04");
Need(availableSynthetic.Remove(aIdentity), "Missing retained A.");
Need(Refuse<NotSupportedException>(() => OpenSynthetic(aIdentity)), "Unavailable A substituted B.");
availableSynthetic.Add(aIdentity, LoadSynthetic(aIdentity, File.ReadAllBytes("synthetic-a.txt")));
Need(OpenSynthetic(aIdentity).MapLocal(gapLabel).Count == 0 &&
    Unique(bIdentity, null, syntheticZone, OpenSynthetic(bIdentity), gapLabel) == bResult,
    "V05 exact A reload or preserved B differs.");
Pass("V05");
Need(Refuse<KeyNotFoundException>(() => Lookup(OpenCandidate(actualIdentity, actualMapping), "Unknown/Explicit")) &&
    Refuse<KeyNotFoundException>(() => Lookup(OpenCandidate(actualIdentity, actualMapping), "europe/brussels")),
    "Unknown or case-altered zone did not refuse.");
Pass("V06");
var aWinter = Unique(aIdentity, null, syntheticZone, OpenSynthetic(aIdentity), winterLabel);
var bWinter = Unique(bIdentity, null, syntheticZone, OpenSynthetic(bIdentity), winterLabel);
Need(aWinter.ZoneId == bWinter.ZoneId && aWinter.Label == bWinter.Label &&
    aWinter.OffsetSeconds == bWinter.OffsetSeconds && aWinter.Instant == bWinter.Instant &&
    aWinter.Instant == Instant.FromUtc(2024, 1, 15, 11, 0) && aWinter.Identity != bWinter.Identity &&
    aWinter != bWinter, "V07 representation identity collapsed.");
Pass("V07");

string wrongDigest = new string('0', 64);
Need(Refuse<NotSupportedException>(() => OpenCandidate(actualIdentity with { Digest = wrongDigest }, actualMapping)) &&
    Refuse<NotSupportedException>(() => OpenSynthetic(aIdentity with { Digest = bHash })), "Same-version wrong digest substituted.");
Need(Refuse<NotSupportedException>(() => OpenCandidate(actualIdentity, actualMapping with { Digest = wrongDigest })),
    "Wrong mapping identity substituted.");
byte[] altered = File.ReadAllBytes("synthetic-a.txt");
altered[0] ^= 1;
Need(Refuse<InvalidDataException>(() => LoadSynthetic(aIdentity, altered)), "Tampered A did not refuse.");
Need(Hash(File.ReadAllBytes("synthetic-a.txt")) == aHash && Hash(File.ReadAllBytes("synthetic-b.txt")) == bHash &&
    Hash(File.ReadAllBytes("tzdb.nzd")) == dataHash && Hash(File.ReadAllBytes("windows-mapping.json")) == mappingHash,
    "Retained identity drift.");
Console.WriteLine("MATH-RS842-REPLAY-CONTROLS|sameVersionWrongDigest=true|wrongMapping=true|tamperRefused=true|PASS");
Console.WriteLine("MATH-RS842-REPLAY-OBSERVATION|frozenReplayRows=7|syntheticVersions=2|probePolicy=true|productOracles=0|PASS");

sealed record ProbeIdentity(string Dataset, string Version, string Digest);
sealed record ProbeMappingIdentity(string Version, string Origin, string Digest);
sealed record ProbeResult(ProbeIdentity Identity, ProbeMappingIdentity? Mapping, string ZoneId, LocalDateTime Label, int OffsetSeconds, Instant Instant);

// Literal synthetic intervals, not a provider dataset or public registration API.
sealed class SyntheticReplayZone : DateTimeZone
{
    private static readonly Offset Standard = Offset.FromSeconds(3600);
    private static readonly Offset Summer = Offset.FromSeconds(7200);
    private static readonly Instant Spring = Instant.FromUtc(2024, 3, 31, 1, 0);
    private static readonly Instant Autumn = Instant.FromUtc(2024, 10, 27, 1, 0);
    private readonly bool hasTransitions;
    private readonly ZoneInterval firstInterval;
    private readonly ZoneInterval summerInterval;
    private readonly ZoneInterval lastInterval;

    public SyntheticReplayZone(bool hasTransitions)
        : base("Synthetic/Replay", !hasTransitions, Standard, hasTransitions ? Summer : Standard)
    {
        this.hasTransitions = hasTransitions;
        firstInterval = new ZoneInterval("STD", null, hasTransitions ? Spring : null, Standard, Offset.Zero);
        summerInterval = new ZoneInterval("DST", Spring, Autumn, Summer, Standard);
        lastInterval = new ZoneInterval("STD", Autumn, null, Standard, Offset.Zero);
    }

    public override ZoneInterval GetZoneInterval(Instant instant) =>
        !hasTransitions || instant < Spring ? firstInterval : instant < Autumn ? summerInterval : lastInterval;
}
