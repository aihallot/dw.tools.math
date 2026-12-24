using System.Globalization;
using System.Numerics;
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
Console.WriteLine("MATH-RS841-DATA-IDENTITY|resource=" + resourceName +
    "|bytes=" + data.Length.ToString(CultureInfo.InvariantCulture) + "|nzdSha256=" + dataHash +
    "|mappingSha256=" + mappingHash + "|tzdb=" + first.TzdbVersion +
    "|mappingVersion=" + first.WindowsMapping.Version + "|mappingTzdbVersion=" + first.WindowsMapping.TzdbVersion +
    "|mappingRows=" + first.WindowsMapping.MapZones.Count.ToString(CultureInfo.InvariantCulture) +
    "|aliasEntries=" + first.CanonicalIdMap.Count.ToString(CultureInfo.InvariantCulture) + "|explicitReload=true|PASS");
Console.WriteLine("MATH-RS841-ENVIRONMENT|runtime=" + RuntimeInformation.FrameworkDescription +
    "|os=" + RuntimeInformation.OSDescription + "|architecture=" + RuntimeInformation.ProcessArchitecture + "|PASS");

// Isolated finite bridge recipe observation, not a Math product adapter.
// All input fractions in this fixture are exact literal rational coordinates.
static BigInteger Nanoseconds(BigInteger numerator, BigInteger denominator)
{
    if (denominator.Sign <= 0) throw new ArgumentOutOfRangeException(nameof(denominator));
    if (BigInteger.Abs(numerator).GetBitLength() > 2048 || denominator.GetBitLength() > 2048)
        throw new ArithmeticException("Proposed bridge operand budget.");
    var scaled = BigInteger.DivRem(numerator * 1000000000, denominator, out var remainder);
    if (!remainder.IsZero) throw new ArithmeticException("Not exactly representable in nanoseconds.");
    return scaled;
}
static Instant Import(BigInteger numerator, BigInteger denominator)
{
    if (denominator.Sign <= 0) throw new ArgumentOutOfRangeException(nameof(denominator));
    if (BigInteger.Abs(numerator).GetBitLength() > 2048 || denominator.GetBitLength() > 2048)
        throw new ArithmeticException("Proposed bridge operand budget.");
    if (numerator < -62135596800L * denominator || numerator >= 253402300800L * denominator)
        throw new ArgumentOutOfRangeException(nameof(numerator), "Proposed Math UTC profile.");
    var total = Nanoseconds(numerator, denominator);
    var seconds = BigInteger.DivRem(total, 1000000000, out var fraction);
    if (fraction.Sign < 0) { seconds -= BigInteger.One; fraction += 1000000000; }
    return Instant.FromUnixTimeSeconds(checked((long)seconds)).PlusNanoseconds(checked((long)fraction));
}
static BigInteger Export(Instant instant)
{
    var (seconds, nanos) = instant.ToUnixTimeSecondsAndNanoseconds();
    Need(nanos >= 0 && nanos < 1000000000, "Candidate fractional seconds out of range");
    return (BigInteger)seconds * 1000000000 + nanos;
}
static LocalDateTime ImportLocal(int year, int month, int day, BigInteger numerator, BigInteger denominator)
{
    if (year < 1 || year > 9999) throw new ArgumentOutOfRangeException(nameof(year));
    var total = Nanoseconds(numerator, denominator);
    if (total.Sign < 0 || total >= 86400000000000L) throw new ArgumentOutOfRangeException(nameof(numerator));
    return new LocalDate(year, month, day).At(LocalTime.FromNanosecondsSinceMidnight(checked((long)total)));
}
static bool Refuse<T>(Action action) where T : Exception
{
    try { action(); return false; }
    catch (T error) { return error.GetType() == typeof(T); }
}
static BigInteger Literal(string text) => BigInteger.Parse(text, CultureInfo.InvariantCulture);
void Check(string id, Func<TzdbDateTimeZoneSource, bool> check)
{
    Need(check(first), "Candidate/bridge observation differs: " + id);
    Need(check(replay), "Explicit reloaded observation differs: " + id);
    Need(check(builtIn), "Built-in observation differs: " + id);
    Console.WriteLine("MATH-RS841-ORACLE|id=" + id + "|PASS");
}
static bool BoundaryProjection(TzdbDateTimeZoneSource source, BigInteger numerator, BigInteger denominator,
    BigInteger expectedNs, int y, int m, int d, long localNs)
{
    var instant = Import(numerator, denominator);
    var local = instant.InZone(source.ForId("Etc/UTC"));
    return Export(instant) == expectedNs && local.Offset.Seconds == 0 &&
        local.LocalDateTime.Date == new LocalDate(y, m, d) && local.LocalDateTime.TimeOfDay.NanosecondOfDay == localNs &&
        local.ToInstant() == instant;
}
static bool WiderProviderBoundary()
{
    var native = new OffsetDateTime(new LocalDateTime(1, 1, 1, 0, 0), Offset.FromSeconds(3600)).ToInstant();
    return Export(native) == Literal("-62135600400000000000") &&
        Refuse<ArgumentOutOfRangeException>(() => Import(-62135600400L, 1));
}
Check("R01", s =>
{
    var instant = Import(1, 1000000000);
    var zone = s.ForId("Europe/Brussels");
    var local = instant.InZone(zone);
    var label = ImportLocal(1970, 1, 1, 3600000000001L, 1000000000);
    var mapping = zone.MapLocal(label);
    return Export(instant) == 1 && local.Offset.Seconds == 3600 &&
        local.LocalDateTime == label && local.LocalDateTime.TimeOfDay.NanosecondOfDay == 3600000000001L &&
        mapping.Count == 1 && Export(mapping.Single().ToInstant()) == 1;
});
Check("R02", _ => Refuse<ArithmeticException>(() => Import(1, 3)));
Check("R03", _ => Refuse<ArithmeticException>(() => ImportLocal(1970, 1, 1, 1, 10000000000L)));
Check("R04", _ => Refuse<ArgumentOutOfRangeException>(() => Import(BigInteger.One << 2047, 1)));
Check("R05", _ => WiderProviderBoundary());
Check("R07", s => BoundaryProjection(s, -62135596800L, 1, Literal("-62135596800000000000"), 1, 1, 1, 0));
Check("R08", _ => Refuse<ArgumentOutOfRangeException>(() => Import(Literal("-62135596800000000001"), 1000000000)));
Check("R09", s => BoundaryProjection(s, Literal("253402300799999999999"), 1000000000, Literal("253402300799999999999"),
    9999, 12, 31, 86399999999999L));
Check("R10", _ => Refuse<ArgumentOutOfRangeException>(() => Import(253402300800L, 1)));
Check("R11", _ => WiderProviderBoundary());
Check("R12", _ => Export(Import(1, 1000000000)) == 1 && Export(Import(-1, 2)) == -500000000 &&
    Refuse<ArithmeticException>(() => Import(1, 3)) &&
    Refuse<ArithmeticException>(() => Import(1, 10000000000L)));

var negative = Import(-1, 1000000000);
Need(negative.ToUnixTimeSecondsAndNanoseconds() == (-1L, 999999999) && Export(negative) == -1 &&
    negative.InZone(first.ForId("Etc/UTC")).LocalDateTime.Date == new LocalDate(1969, 12, 31) &&
    negative.InZone(first.ForId("Etc/UTC")).LocalDateTime.TimeOfDay.NanosecondOfDay == 86399999999999L,
    "Negative fractional floor control differs");
var lastLocal = ImportLocal(9999, 12, 31, 86399999999999L, 1000000000);
Need(lastLocal.Date == new LocalDate(9999, 12, 31) && lastLocal.TimeOfDay.NanosecondOfDay == 86399999999999L &&
    Refuse<ArgumentOutOfRangeException>(() => ImportLocal(9999, 12, 31, 86400, 1)),
    "Local day exclusive boundary differs");
Console.WriteLine("MATH-RS841-BRIDGE-CONTROLS|negativeFloor=true|localDayBoundary=true|PASS");
Need(Hash(File.ReadAllBytes("tzdb.nzd")) == dataHash && Hash(File.ReadAllBytes("windows-mapping.json")) == mappingHash,
    "Observed artifacts changed");
Console.WriteLine("MATH-RS841-BRIDGE-OBSERVATION|frozenBridgeRows=11|sourceInstances=3|profileRefusalsAreProbePolicy=true|productOracles=0|PASS");
