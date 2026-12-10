using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;

const string fixture = "docs/planning/evidence/m14-bcl-temporal-oracles-rs787.json";
const string baseline = "8d06a0c344cbbcae11ac393ce3b2d534ba435463";
var invariant = CultureInfo.InvariantCulture;
static string Bool(bool value) => value ? "true" : "false";
static string Number(long value) => value.ToString(CultureInfo.InvariantCulture);
static string Date(DateOnly value) => value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
static string Utc(DateTimeOffset value) => value.UtcDateTime.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture);
static string Refusal(Action action)
{
    try { action(); return "accepted"; }
    catch (ArgumentException) { return "refused"; }
}

byte[] bytes = File.ReadAllBytes(fixture);
using var json = JsonDocument.Parse(bytes);
var root = json.RootElement;
if (root.GetProperty("schemaVersion").GetInt32() != 1 || root.GetProperty("baseline").GetString() != baseline)
    throw new InvalidOperationException("Oracle identity mismatch.");
var expected = new Dictionary<string, string>(StringComparer.Ordinal);
foreach (var row in root.GetProperty("rows").EnumerateArray())
    expected.Add(row.GetProperty("id").GetString()!, row.GetProperty("expected").GetString()!);
var observed = new HashSet<string>(StringComparer.Ordinal);
int failures = 0;
void Check(string id, Func<string> observation)
{
    if (!expected.TryGetValue(id, out string? target) || !observed.Add(id))
        throw new InvalidOperationException("Unknown or duplicate observation " + id);
    string actual;
    try { actual = observation(); }
    catch (Exception exception) { actual = "unexpected:" + exception.GetType().FullName; }
    bool pass = StringComparer.Ordinal.Equals(target, actual);
    if (!pass) failures++;
    Console.WriteLine($"row={id} expected={target} actual={actual} outcome={(pass ? "PASS" : "FAIL")}");
}
Console.WriteLine("oracleSha256=" + Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant());
Console.WriteLine("runtime=" + RuntimeInformation.FrameworkDescription + "; os=" + RuntimeInformation.OSDescription +
    "; architecture=" + RuntimeInformation.ProcessArchitecture);
Check("T01a", () => Date(new DateOnly(2000, 2, 29)));
Check("T01b", () => Refusal(() => { _ = new DateOnly(1900, 2, 29); }));
Check("T01c", () => Date(new DateOnly(2000, 2, 28).AddDays(1)));
Check("T02a", () => Date(new DateOnly(2024, 1, 31).AddMonths(1)));
Check("T02b", () => Date(new DateOnly(2023, 1, 31).AddMonths(1)));
var epoch = new DateTimeOffset(1970, 1, 1, 0, 0, 0, TimeSpan.Zero);
var before = new DateTimeOffset(1969, 12, 31, 23, 59, 59, TimeSpan.Zero);
Check("T03a", () => Number(epoch.ToUnixTimeSeconds()));
Check("T03b", () => Number(before.ToUnixTimeSeconds()));
Check("T03c", () => Number((before - epoch).Ticks));
var offset = new DateTimeOffset(2024, 1, 1, 0, 0, 0, TimeSpan.FromHours(2));
var utc = new DateTimeOffset(2023, 12, 31, 22, 0, 0, TimeSpan.Zero);
Check("T04a", () => Bool(offset == utc));
Check("T04b", () => Bool(offset.EqualsExact(utc)));
Check("T04c", () => Number(offset.Offset.Ticks / TimeSpan.TicksPerMinute));
Check("T05a", () => Number(TimeSpan.FromSeconds(1).Ticks));
Check("T05b", () => Number(TimeSpan.FromTicks(1).Ticks));
Check("T05c", () => Number(TimeSpan.FromTicks(-1).Ticks));
Check("T05d", () => Bool(1L % 100L == 0L)); // Integer representability, not an adapter observation.

var start = TimeZoneInfo.TransitionTime.CreateFixedDateRule(new DateTime(1, 1, 1, 2, 0, 0), 3, 31);
var end = TimeZoneInfo.TransitionTime.CreateFixedDateRule(new DateTime(1, 1, 1, 3, 0, 0), 10, 27);
var rule = TimeZoneInfo.AdjustmentRule.CreateAdjustmentRule(new DateTime(2024, 1, 1), new DateTime(2024, 12, 31), TimeSpan.FromHours(1), start, end);
var zone = TimeZoneInfo.CreateCustomTimeZone("RS787-Synthetic", TimeSpan.FromHours(1), "RS787 synthetic", "standard", "daylight", new[] { rule });
var gap = new DateTime(2024, 3, 31, 2, 30, 0, DateTimeKind.Unspecified);
var fold = new DateTime(2024, 10, 27, 2, 30, 0, DateTimeKind.Unspecified);
Check("T06a", () => Bool(zone.IsInvalidTime(gap)));
Check("T06b", () => Bool(zone.IsAmbiguousTime(fold)));
Check("T06c", () => string.Join(";", zone.GetAmbiguousTimeOffsets(fold).Select(value => Utc(new DateTimeOffset(fold, value))).OrderBy(value => value, StringComparer.Ordinal)));
Check("T06d", () => Refusal(() => { _ = TimeZoneInfo.ConvertTimeToUtc(gap, zone); }));
Check("T06e", () => Utc(new DateTimeOffset(fold, TimeSpan.FromHours(2))));
Check("T07a", () => Date(DateOnly.MinValue));
Check("T07b", () => Date(DateOnly.MaxValue));
Check("T07c", () => Refusal(() => { _ = DateOnly.MinValue.AddDays(-1); }));
Check("T07d", () => Refusal(() => { _ = DateOnly.MaxValue.AddDays(1); }));
Check("T07e", () => Number(new DateTimeOffset(2024, 1, 1, 0, 0, 0, TimeSpan.FromHours(14)).Offset.Ticks / TimeSpan.TicksPerMinute));
Check("T07f", () => Refusal(() => { _ = new DateTimeOffset(2024, 1, 1, 0, 0, 0, TimeSpan.FromMinutes(841)); }));
Check("T07g", () => Refusal(() => { _ = new DateTimeOffset(1, 1, 1, 0, 0, 0, TimeSpan.FromHours(14)); }));
Check("T07h", () => Refusal(() => { _ = new DateTimeOffset(9999, 12, 31, 23, 59, 59, TimeSpan.FromHours(-14)); }));
Check("T07i", () => Number(TimeSpan.MinValue.Ticks));
Check("T07j", () => Number(TimeSpan.MaxValue.Ticks));

bool leap = DateTimeOffset.TryParseExact("2016-12-31T23:59:60Z", "yyyy-MM-dd'T'HH:mm:ss'Z'", invariant,
    DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out DateTimeOffset parsed);
Console.WriteLine("T08 raw-leap-parser=" + (leap ? "accepted:" + Utc(parsed) : "refused") +
    "; informational only; proposed unsupported scale/leap contract not implemented or validated.");
Console.WriteLine("T09 deferred: retained physical Duration and financial alias regression; no new temporal adapter.");
if (observed.Count != expected.Count || observed.Count != 30 || failures != 0)
{
    Console.Error.WriteLine($"RS787 BCL oracle FAIL observed={observed.Count} expected={expected.Count} mismatches={failures}");
    return 1;
}
Console.WriteLine($"RS787 BCL oracle PASS rows={observed.Count} mismatches={failures}");
return 0;
