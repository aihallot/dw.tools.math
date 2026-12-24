using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using NodaTime;
using NodaTime.Text;
using NodaTime.TimeZones;

const string expectedDll = "65ac20e37ed7c2dcd058588ffa36d50ad26ea22a25eb46c416f7b7a6021867ac";
var assembly = typeof(Instant).Assembly;
using (var dll = File.OpenRead(assembly.Location))
{
    if (Convert.ToHexStringLower(SHA256.HashData(dll)) != expectedDll)
        throw new InvalidOperationException("Loaded candidate DLL differs from RS791");
}
var provider = DateTimeZoneProviders.Tzdb;
string release = TzdbDateTimeZoneSource.Default.TzdbVersion;
if (provider.VersionId != "TZDB: 2026f (mapping: 49)" || release != "2026f")
    throw new InvalidOperationException("Pinned TZDB identity mismatch");
Console.WriteLine($"assembly={assembly.FullName}; loadedDllSha256={expectedDll}; tzdbProvider={provider.VersionId}; tzdbRelease={release}");
Console.WriteLine($"runtime={RuntimeInformation.FrameworkDescription}; os={RuntimeInformation.OSDescription}; architecture={RuntimeInformation.ProcessArchitecture}");

int count = 0, failures = 0;
var ids = new HashSet<string>(StringComparer.Ordinal);
void Check(string id, string expected, Func<string> observe)
{
    if (!ids.Add(id)) throw new InvalidOperationException("Duplicate row " + id);
    count++;
    string actual;
    try { actual = observe(); }
    catch (Exception ex) { actual = "unexpected:" + ex.GetType().FullName; }
    bool pass = StringComparer.Ordinal.Equals(expected, actual);
    if (!pass) failures++;
    Console.WriteLine($"row={id} expected={expected} actual={actual} outcome={(pass ? "PASS" : "FAIL")}");
}
static string U(Instant value) => InstantPattern.ExtendedIso.Format(value);
static string Mapping(DateTimeZone zone, LocalDateTime local)
{
    var m = zone.MapLocal(local);
    return m.Count switch
    {
        0 => "0",
        1 => "1|" + U(m.Single().ToInstant()),
        2 => "2|" + U(m.First().ToInstant()) + "|" + U(m.Last().ToInstant()),
        _ => throw new InvalidOperationException("Unknown mapping cardinality")
    };
}
static string Refusal(Action action)
{
    try { action(); return "accepted"; }
    catch (SkippedTimeException) { return "skipped"; }
    catch (AmbiguousTimeException) { return "ambiguous"; }
}
static LocalDateTime Spring(int h, int m = 0, int s = 0) => new(2024, 3, 31, h, m, s);
static LocalDateTime Autumn(int h, int m = 0, int s = 0) => new(2024, 10, 27, h, m, s);
var gap = Spring(2, 30);
var fold = Autumn(2, 30);
var earlier = Resolvers.CreateMappingResolver(Resolvers.ReturnEarlier, Resolvers.ThrowWhenSkipped);
var later = Resolvers.CreateMappingResolver(Resolvers.ReturnLater, Resolvers.ThrowWhenSkipped);
void Observe(string prefix, DateTimeZone zone)
{
    Check(prefix + "-S-before", "1|2024-03-31T00:59:59Z", () => Mapping(zone, Spring(1, 59, 59)));
    Check(prefix + "-S-start", "0", () => Mapping(zone, Spring(2)));
    Check(prefix + "-S-middle", "0", () => Mapping(zone, gap));
    Check(prefix + "-S-end", "0", () => Mapping(zone, Spring(2, 59, 59)));
    Check(prefix + "-S-after", "1|2024-03-31T01:00:00Z", () => Mapping(zone, Spring(3)));
    Check(prefix + "-A-before", "1|2024-10-26T23:59:59Z", () => Mapping(zone, Autumn(1, 59, 59)));
    Check(prefix + "-A-start", "2|2024-10-27T00:00:00Z|2024-10-27T01:00:00Z", () => Mapping(zone, Autumn(2)));
    Check(prefix + "-A-middle", "2|2024-10-27T00:30:00Z|2024-10-27T01:30:00Z", () => Mapping(zone, fold));
    Check(prefix + "-A-end", "2|2024-10-27T00:59:59Z|2024-10-27T01:59:59Z", () => Mapping(zone, Autumn(2, 59, 59)));
    Check(prefix + "-A-after", "1|2024-10-27T02:00:00Z", () => Mapping(zone, Autumn(3)));
    Check(prefix + "-strict-gap", "skipped", () => Refusal(() => { _ = zone.AtStrictly(gap); }));
    Check(prefix + "-strict-fold", "ambiguous", () => Refusal(() => { _ = zone.AtStrictly(fold); }));
    Check(prefix + "-explicit-earlier", "2024-10-27T00:30:00Z", () => U(zone.ResolveLocal(fold, earlier).ToInstant()));
    Check(prefix + "-explicit-later", "2024-10-27T01:30:00Z", () => U(zone.ResolveLocal(fold, later).ToInstant()));
    Check(prefix + "-earlier-gap-refusal", "skipped", () => Refusal(() => { _ = zone.ResolveLocal(gap, earlier); }));
    Check(prefix + "-later-gap-refusal", "skipped", () => Refusal(() => { _ = zone.ResolveLocal(gap, later); }));
    Check(prefix + "-native-lenient-gap", "2024-03-31T01:30:00Z", () => U(zone.AtLeniently(gap).ToInstant()));
    Check(prefix + "-native-lenient-fold", "2024-10-27T00:30:00Z", () => U(zone.AtLeniently(fold).ToInstant()));
    Check(prefix + "-S-utc-before", "3600", () => zone.GetUtcOffset(Instant.FromUtc(2024, 3, 31, 0, 59, 59)).Seconds.ToString(CultureInfo.InvariantCulture));
    Check(prefix + "-S-utc-at", "7200", () => zone.GetUtcOffset(Instant.FromUtc(2024, 3, 31, 1, 0)).Seconds.ToString(CultureInfo.InvariantCulture));
    Check(prefix + "-A-utc-before", "7200", () => zone.GetUtcOffset(Instant.FromUtc(2024, 10, 27, 0, 59, 59)).Seconds.ToString(CultureInfo.InvariantCulture));
    Check(prefix + "-A-utc-at", "3600", () => zone.GetUtcOffset(Instant.FromUtc(2024, 10, 27, 1, 0)).Seconds.ToString(CultureInfo.InvariantCulture));
}
Observe("T06-synthetic", new LiteralTransitionZone());
var brussels = provider["Europe/Brussels"];
if (brussels.Id != "Europe/Brussels")
    throw new InvalidOperationException("Named-zone identity mismatch");
Observe("T06-brussels-2026f", brussels);
var fixedOffset = DateTimeZone.ForOffset(Offset.FromHours(2));
Check("T06-fixed-offset-gap", "1|2024-03-31T00:30:00Z", () => Mapping(fixedOffset, gap));
Check("T06-fixed-offset-fold", "1|2024-10-27T00:30:00Z", () => Mapping(fixedOffset, fold));
if (count != 46 || failures != 0)
{
    Console.Error.WriteLine($"MATH-RS792-NODATIME-ZONES|rows={count}|mismatches={failures}|FAIL");
    return 1;
}
Console.WriteLine("MATH-RS792-NODATIME-ZONES|rows=46|mismatches=0|PASS");
return 0;

sealed class LiteralTransitionZone : DateTimeZone
{
    private static readonly Instant SpringBoundary = Instant.FromUtc(2024, 3, 31, 1, 0);
    private static readonly Instant AutumnBoundary = Instant.FromUtc(2024, 10, 27, 1, 0);
    private readonly ZoneInterval before = new("Synthetic-standard-before", null, SpringBoundary, Offset.FromHours(1), Offset.Zero);
    private readonly ZoneInterval summer = new("Synthetic-daylight", SpringBoundary, AutumnBoundary, Offset.FromHours(2), Offset.FromHours(1));
    private readonly ZoneInterval after = new("Synthetic-standard-after", AutumnBoundary, null, Offset.FromHours(1), Offset.Zero);

    public LiteralTransitionZone() : base("RS792-Synthetic", false, Offset.FromHours(1), Offset.FromHours(2)) { }

    public override ZoneInterval GetZoneInterval(Instant instant) =>
        instant < SpringBoundary ? before : instant < AutumnBoundary ? summer : after;
}
