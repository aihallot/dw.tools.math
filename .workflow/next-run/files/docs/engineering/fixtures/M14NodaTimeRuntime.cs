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
        throw new InvalidOperationException("Loaded candidate DLL differs from RS790");
}
string tzdb = DateTimeZoneProviders.Tzdb.VersionId;
string tzdbRelease = TzdbDateTimeZoneSource.Default.TzdbVersion;
if (string.IsNullOrWhiteSpace(tzdb) || string.IsNullOrWhiteSpace(tzdbRelease))
    throw new InvalidOperationException("TZDB identity missing");
Console.WriteLine($"assembly={assembly.FullName}; loadedDllSha256={expectedDll}; tzdbProvider={tzdb}; tzdbRelease={tzdbRelease}");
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
static string B(bool value) => value ? "true" : "false";
static string I(long value) => value.ToString(CultureInfo.InvariantCulture);
static string Ns(Duration duration) => duration.ToBigIntegerNanoseconds().ToString(CultureInfo.InvariantCulture);
static string Date(LocalDate date) => LocalDatePattern.Iso.Format(date);
static string Refusal(Action action)
{
    try { action(); return "accepted"; }
    catch (ArgumentException) { return "refused"; }
    catch (OverflowException) { return "refused"; }
    catch (InvalidOperationException) { return "refused"; }
}

Check("T01a", "2000-02-29", () => Date(new LocalDate(2000, 2, 29)));
Check("T01b", "refused", () => Refusal(() => { _ = new LocalDate(1900, 2, 29); }));
Check("T01c", "2000-02-29", () => Date(new LocalDate(2000, 2, 28).PlusDays(1)));
Check("T02a", "2024-02-29", () => Date(new LocalDate(2024, 1, 31) + Period.FromMonths(1)));
Check("T02b", "2023-02-28", () => Date(new LocalDate(2023, 1, 31) + Period.FromMonths(1)));
var epoch = Instant.FromUtc(1970, 1, 1, 0, 0);
var before = Instant.FromUtc(1969, 12, 31, 23, 59, 59);
Check("T03a", "0", () => I(epoch.ToUnixTimeSeconds()));
Check("T03b", "-1", () => I(before.ToUnixTimeSeconds()));
Check("T03c-ns", "-1000000000", () => Ns(before - epoch));
var a = new OffsetDateTime(new LocalDateTime(2024, 1, 1, 0, 0), Offset.FromHours(2));
var b = new OffsetDateTime(new LocalDateTime(2023, 12, 31, 22, 0), Offset.Zero);
Check("T04a", "true", () => B(a.ToInstant() == b.ToInstant()));
Check("T04b", "false", () => B(a.Equals(b)));
Check("T04c-seconds", "7200", () => I(a.Offset.Seconds));
Check("T05a-ns", "1000000000", () => Ns(Duration.FromSeconds(1)));
Check("T05b-ns", "100", () => Ns(Duration.FromNanoseconds(100)));
Check("T05c-ns", "-100", () => Ns(Duration.FromNanoseconds(-100)));
Check("T05d-ns", "1", () => Ns((epoch + Duration.FromNanoseconds(1)) - epoch));
Check("T05e-native-loss-ns", "1", () =>
{
    var value = epoch + Duration.FromNanoseconds(1);
    return Ns(value - Instant.FromDateTimeOffset(value.ToDateTimeOffset()));
});
Check("T05f-tick-exact", "100", () =>
{
    var value = epoch + Duration.FromNanoseconds(100);
    return Ns(Instant.FromDateTimeOffset(value.ToDateTimeOffset()) - epoch);
});
Check("T07a-iso-min", "true", () => B(new LocalDate(-9998, 1, 1) == LocalDate.MinIsoValue));
Check("T07b-iso-max", "true", () => B(new LocalDate(9999, 12, 31) == LocalDate.MaxIsoValue));
Check("T07c-iso-under", "refused", () => Refusal(() => { _ = new LocalDate(-9999, 1, 1); }));
Check("T07d-iso-over", "refused", () => Refusal(() => { _ = new LocalDate(10000, 1, 1); }));
Check("T07e-offset-max", "64800", () => I(Offset.FromHours(18).Seconds));
Check("T07f-offset-over", "refused", () => Refusal(() => { _ = Offset.FromSeconds(64801); }));
Check("T07g-offset-min", "-64800", () => I(Offset.FromHours(-18).Seconds));
Check("T07h-offset-under", "refused", () => Refusal(() => { _ = Offset.FromSeconds(-64801); }));
Check("T07i-instant-min", "true", () => B(Instant.MinValue == Instant.FromUtc(-9998, 1, 1, 0, 0)));
Check("T07j-instant-max", "true", () => B(Instant.MaxValue == Instant.FromUtc(9999, 12, 31, 23, 59, 59) + Duration.FromNanoseconds(999999999)));
Check("T07k-instant-under", "refused", () => Refusal(() => { _ = Instant.MinValue - Duration.FromNanoseconds(1); }));
Check("T07l-instant-over", "refused", () => Refusal(() => { _ = Instant.MaxValue + Duration.FromNanoseconds(1); }));
Check("T07m-duration-min", "-1449551462400000000000", () => Ns(Duration.MinValue));
Check("T07n-duration-max", "1449551462399999999999", () => Ns(Duration.MaxValue));
Check("T08-raw-parser", "false", () => B(InstantPattern.ExtendedIso.Parse("2016-12-31T23:59:60Z").Success));
Console.WriteLine("T06 deferred: synthetic and named-zone transition observations; no zone mapping policy admitted.");
Console.WriteLine("T09 retained: RS788 physical and financial regression; no temporal adapter.");
if (count != 32 || failures != 0)
{
    Console.Error.WriteLine($"MATH-RS791-NODATIME-ORACLES|rows={count}|mismatches={failures}|FAIL");
    return 1;
}
Console.WriteLine("MATH-RS791-NODATIME-ORACLES|rows=32|mismatches=0|PASS");
return 0;
