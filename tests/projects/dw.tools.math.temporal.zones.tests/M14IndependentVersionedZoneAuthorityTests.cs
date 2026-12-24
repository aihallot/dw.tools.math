using System.Globalization;
using System.Numerics;
using dw.quantities;
using Dw.Tools.Math.Temporal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Temporal.Zones.Tests;

/// <summary>Individually named references from the frozen RS836 and RS837 corpora.</summary>
[TestClass]
public sealed class M14IndependentVersionedZoneAuthorityTests
{
    private static readonly ZoneRulesetIdentity Rules = new("iana-tzdb-nzd", "2026f",
        "b17c31650e9163761b50645b4ab3806649deb24be55c790857fdd004b5611be3");
    private static readonly WindowsZoneMappingIdentity Mapping = new("49", "2021a",
        "03428be03201686ee7fceb73a8eda7c68f1dec81325ab53176fbf6d1c602bb76");
    private static readonly string OtherDigest = new('a', 64);
    private const string Scale = TemporalInstant.UniformUnixSecondsScaleId;
    private static VersionedZoneSource Open() => VersionedZoneSource.Open(Rules, Mapping);
    private static VersionedZoneId Zone(string id) => new(Rules, id);
    private static TemporalInstant Point(BigInteger n, long d = 1) => new(Scale, new ExactRational(n, d));
    private static CivilDateTime Label(int y, int m, int d, long n, long denominator = 1) =>
        new(new CivilDate(y, m, d), new CivilTime(new ExactRational(n, denominator)));

    [TestMethod]
    [DataRow("W01", "Romance Standard Time", "BE", "Europe/Brussels")]
    [DataRow("W02", "Romance Standard Time", "001", "Europe/Paris")]
    [DataRow("W03", "Romance Standard Time", "ES", "Europe/Madrid|Africa/Ceuta")]
    [DataRow("W07", "Nepal Standard Time", "NP", "Asia/Katmandu")]
    public void WindowsLiteralRows(string id, string windowsId, string territory, string expected)
    {
        var source = Open();
        var result = source.MapWindows(Mapping, windowsId, territory);
        Assert.AreEqual(Rules, result.Ruleset, id);
        Assert.AreEqual(Mapping, result.Mapping, id);
        Assert.AreEqual(windowsId, result.WindowsId, id);
        Assert.AreEqual(territory, result.Territory, id);
        CollectionAssert.AreEqual(expected.Split('|'), result.RawZoneIds.ToArray(), id);
        if (id == "W07")
        {
            var alias = Zone(result.RawZoneIds[0]);
            Assert.AreEqual("Asia/Katmandu", alias.ZoneId);
            Assert.AreEqual(Zone("Asia/Kathmandu"), source.Canonicalize(alias));
        }
    }

    [TestMethod]
    [DataRow("W04")]
    [DataRow("W05")]
    [DataRow("W06")]
    public void WindowsAuthorityRefusals(string id)
    {
        var source = Open();
        switch (id)
        {
            case "W04":
                Assert.ThrowsExactly<ArgumentNullException>(() => source.MapWindows(Mapping, "Romance Standard Time", null!));
                Assert.ThrowsExactly<ArgumentException>(() => source.MapWindows(Mapping, "Romance Standard Time", ""));
                break;
            case "W05":
                Assert.ThrowsExactly<KeyNotFoundException>(() => source.MapWindows(Mapping, "Unknown Windows Zone", "BE"));
                break;
            case "W06":
                var unavailable = new WindowsZoneMappingIdentity("50", "2021a", Mapping.ContentSha256);
                Assert.ThrowsExactly<NotSupportedException>(() => source.MapWindows(unavailable, "Romance Standard Time", "BE"));
                break;
            default: throw new InvalidOperationException(id);
        }
    }

    [TestMethod]
    [DataRow("V01")]
    [DataRow("V02")]
    [DataRow("V03")]
    [DataRow("V06")]
    [DataRow("V07")]
    public void VersionIdentityAndReplay(string id)
    {
        var source = Open();
        switch (id)
        {
            case "V01":
                var zone = Zone("Europe/Brussels");
                var label = Label(2024, 10, 27, 9000);
                var a = source.MapLocal(zone, label);
                var b = Open().MapLocal(zone, label);
                Assert.AreEqual(2, a.Count);
                Assert.AreEqual(2, b.Count);
                Assert.AreEqual(zone, a.Zone);
                Assert.AreEqual(zone, b.Zone);
                Assert.AreEqual(Point(1729989000), a.First!.Instant);
                Assert.AreEqual(Point(1729992600), a.Second!.Instant);
                Assert.AreEqual(a.First, b.First);
                Assert.AreEqual(a.Second, b.Second);
                break;
            case "V02":
                Assert.ThrowsExactly<ArgumentException>(() => new ZoneRulesetIdentity(Rules.DatasetId, "", Rules.ContentSha256));
                Assert.ThrowsExactly<ArgumentNullException>(() => VersionedZoneSource.Open(null!, Mapping));
                break;
            case "V03":
                var old = new ZoneRulesetIdentity(Rules.DatasetId, "2025a", Rules.ContentSha256);
                Assert.ThrowsExactly<NotSupportedException>(() => VersionedZoneSource.Open(old, Mapping));
                Assert.ThrowsExactly<NotSupportedException>(() => source.AtInstant(new(old, "Europe/Brussels"), Point(0)));
                break;
            case "V06":
                Assert.ThrowsExactly<KeyNotFoundException>(() => source.AtInstant(Zone("Unknown/Zone"), Point(0)));
                Assert.ThrowsExactly<KeyNotFoundException>(() => source.MapLocal(Zone("Unknown/Zone"), Label(1970, 1, 1, 0)));
                break;
            case "V07":
                var alias = source.AtInstant(Zone("Asia/Katmandu"), Point(0));
                var canonical = source.AtInstant(Zone("Asia/Kathmandu"), Point(0));
                Assert.AreEqual(alias.OffsetLabel, canonical.OffsetLabel);
                Assert.AreEqual(alias.Instant, canonical.Instant);
                Assert.AreNotEqual(alias, canonical);
                // Friend-only construction tests representation equality, not admission of another ruleset.
                var distinct = new ZonedTemporalValue(new(new(Rules.DatasetId, Rules.Version, OtherDigest), alias.Zone.ZoneId), alias.OffsetLabel);
                Assert.AreEqual(alias.Instant, distinct.Instant);
                Assert.AreEqual(alias.OffsetLabel, distinct.OffsetLabel);
                Assert.AreNotEqual(alias, distinct);
                break;
            default: throw new InvalidOperationException(id);
        }
    }

    [TestMethod]
    [DataRow("A01")]
    [DataRow("A02")]
    [DataRow("A03")]
    [DataRow("A04")]
    [DataRow("A05")]
    [DataRow("A06")]
    public void OrdinalAuthoritySyntax(string id)
    {
        switch (id)
        {
            case "A01":
                Assert.AreEqual(Rules, new ZoneRulesetIdentity(Rules.DatasetId, Rules.Version, Rules.ContentSha256));
                var unadmitted = new ZoneRulesetIdentity("synthetic", "A", OtherDigest);
                Assert.AreEqual(unadmitted, new ZoneRulesetIdentity("synthetic", "A", OtherDigest));
                Assert.ThrowsExactly<NotSupportedException>(() => VersionedZoneSource.Open(unadmitted, Mapping));
                break;
            case "A02":
                var other = new ZoneRulesetIdentity(Rules.DatasetId, Rules.Version, OtherDigest);
                Assert.AreNotEqual(Rules, other);
                Assert.ThrowsExactly<NotSupportedException>(() => VersionedZoneSource.Open(other, Mapping));
                break;
            case "A03":
                Assert.ThrowsExactly<ArgumentException>(() => new ZoneRulesetIdentity(Rules.DatasetId, "", Rules.ContentSha256));
                Assert.ThrowsExactly<ArgumentNullException>(() => new ZoneRulesetIdentity(Rules.DatasetId, Rules.Version, null!));
                foreach (var digest in new[] { "", new string('g', 64), new string('A', 64), new string('a', 63), new string('a', 65) })
                    Assert.ThrowsExactly<ArgumentException>(() => new ZoneRulesetIdentity(Rules.DatasetId, Rules.Version, digest));
                break;
            case "A04":
                Assert.AreNotEqual(Zone("Europe/Brussels"), Zone("europe/brussels"));
                Assert.ThrowsExactly<KeyNotFoundException>(() => Open().Canonicalize(Zone("europe/brussels")));
                break;
            case "A05":
                foreach (var malformed in new[] { " Europe/Brussels", "Europe//Brussels", "Europe/.", "Europe/..", new string('x', 256) })
                    Assert.ThrowsExactly<ArgumentException>(() => Zone(malformed));
                break;
            case "A06":
                Assert.ThrowsExactly<ArgumentException>(() => Zone("Romance Standard Time"));
                Assert.ThrowsExactly<KeyNotFoundException>(() => Open().Canonicalize(Zone("BE")));
                Assert.AreEqual("Europe/Brussels", Open().MapWindows(Mapping, "Romance Standard Time", "BE").RawZoneIds[0]);
                break;
            default: throw new InvalidOperationException(id);
        }
    }

    [TestMethod]
    [DataRow("L01")]
    [DataRow("L02")]
    [DataRow("L03")]
    [DataRow("L04")]
    [DataRow("L05")]
    public void MappingInvariants(string id)
    {
        var source = Open();
        var zone = Zone("Europe/Brussels");
        var gap = source.MapLocal(zone, Label(2024, 3, 31, 9000));
        var unique = source.MapLocal(zone, Label(2024, 3, 31, 10800));
        var fold = source.MapLocal(zone, Label(2024, 10, 27, 9000));
        var policies = new[] { ZoneLocalResolutionPolicy.Strict, ZoneLocalResolutionPolicy.Earlier, ZoneLocalResolutionPolicy.Later };
        switch (id)
        {
            case "L01":
                Assert.AreEqual(0, gap.Count);
                Assert.IsNull(gap.First);
                Assert.IsNull(gap.Second);
                foreach (var policy in policies)
                    Assert.ThrowsExactly<InvalidOperationException>(() => gap.Resolve(policy));
                break;
            case "L02":
                Assert.AreEqual(1, unique.Count);
                Assert.IsNotNull(unique.First);
                Assert.IsNull(unique.Second);
                foreach (var policy in policies)
                    Assert.AreEqual(unique.First, unique.Resolve(policy));
                break;
            case "L03":
                Assert.AreEqual(2, fold.Count);
                Assert.AreEqual(Point(1729989000), fold.First!.Instant);
                Assert.AreEqual(Point(1729992600), fold.Second!.Instant);
                Assert.AreEqual(7200, fold.First.OffsetLabel.Offset.Seconds);
                Assert.AreEqual(3600, fold.Second.OffsetLabel.Offset.Seconds);
                Assert.ThrowsExactly<InvalidOperationException>(() => fold.Resolve(ZoneLocalResolutionPolicy.Strict));
                break;
            case "L04":
                // Exercise actual internal representation invariants; public fabrication was separately refused in RS850.
                var first = fold.First!;
                var wrongRules = new ZonedTemporalValue(new(new(Rules.DatasetId, Rules.Version, OtherDigest), zone.ZoneId), first.OffsetLabel);
                var wrongLabel = new ZonedTemporalValue(zone, new OffsetCivilDateTime(Label(2024, 10, 27, 9001), new FixedUtcOffset(3600)));
                Assert.ThrowsExactly<ArgumentException>(() => new ZoneLocalMapping(zone, fold.LocalDateTime, first, wrongRules));
                Assert.ThrowsExactly<ArgumentException>(() => new ZoneLocalMapping(zone, fold.LocalDateTime, first, wrongLabel));
                Assert.ThrowsExactly<ArgumentException>(() => new ZoneLocalMapping(zone, fold.LocalDateTime, first, first));
                var constructors = typeof(ZoneLocalMapping).GetConstructors(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                Assert.AreEqual(1, constructors.Length);
                Assert.AreEqual(4, constructors[0].GetParameters().Length);
                break;
            case "L05":
                foreach (var value in new[] { 0, int.MaxValue })
                    foreach (var mapping in new[] { gap, unique, fold })
                        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => mapping.Resolve((ZoneLocalResolutionPolicy)value));
                break;
            default: throw new InvalidOperationException(id);
        }
    }

    [TestMethod]
    [DataRow("R01")]
    [DataRow("R02")]
    [DataRow("R03")]
    [DataRow("R04")]
    [DataRow("R05")]
    [DataRow("R06")]
    [DataRow("R07")]
    [DataRow("R08")]
    [DataRow("R09")]
    [DataRow("R10")]
    [DataRow("R11")]
    [DataRow("R12")]
    public void ExactProfile(string id)
    {
        var source = Open();
        var utc = Zone("Etc/UTC");
        switch (id)
        {
            case "R01":
                var value = source.AtInstant(Zone("Europe/Brussels"), Point(1, 1000000000));
                Assert.AreEqual(Point(1, 1000000000), value.Instant);
                Assert.AreEqual(Label(1970, 1, 1, 3600000000001L, 1000000000), value.OffsetLabel.LocalDateTime);
                Assert.AreEqual(value, source.MapLocal(value.Zone, value.OffsetLabel.LocalDateTime).Resolve(ZoneLocalResolutionPolicy.Strict));
                break;
            case "R02":
                Assert.ThrowsExactly<ArithmeticException>(() => source.AtInstant(utc, Point(1, 3)));
                break;
            case "R03":
                Assert.ThrowsExactly<ArithmeticException>(() => source.MapLocal(utc, Label(1970, 1, 1, 1, 10000000000L)));
                break;
            case "R04":
                var huge = Point(BigInteger.One << 2047);
                Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => source.AtInstant(utc, huge));
                Assert.AreEqual(new ExactRational(BigInteger.One << 2047, 1), huge.EpochSeconds);
                break;
            case "R05":
            case "R11":
                var lower = Label(1, 1, 1, 0);
                var wide = new OffsetCivilDateTime(lower, new FixedUtcOffset(3600)).ToInstant(Scale);
                Assert.AreEqual(Point(-62135600400L), wide);
                Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => source.MapLocal(Zone("Etc/GMT-1"), lower));
                break;
            case "R06":
                // The core refuses unsupported scales before an instant can reach the zone API.
                foreach (var scale in new[] { "GPS", "TAI", "UTC", "leap-aware-utc" })
                    Assert.ThrowsExactly<ArgumentException>(() => new TemporalInstant(scale, ExactRational.Zero));
                break;
            case "R07":
                var minimum = source.AtInstant(utc, Point(-62135596800L));
                Assert.AreEqual(Label(1, 1, 1, 0), minimum.OffsetLabel.LocalDateTime);
                Assert.AreEqual(0, minimum.OffsetLabel.Offset.Seconds);
                Assert.AreEqual(Point(-62135596800L), minimum.Instant);
                break;
            case "R08":
                Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => source.AtInstant(utc, Point(BigInteger.Parse("-62135596800000000001", CultureInfo.InvariantCulture), 1000000000)));
                break;
            case "R09":
                var upper = Point(BigInteger.Parse("253402300799999999999", CultureInfo.InvariantCulture), 1000000000);
                var maximum = source.AtInstant(utc, upper);
                Assert.AreEqual(Label(9999, 12, 31, 86399999999999L, 1000000000), maximum.OffsetLabel.LocalDateTime);
                Assert.AreEqual(0, maximum.OffsetLabel.Offset.Seconds);
                Assert.AreEqual(upper, maximum.Instant);
                break;
            case "R10":
                Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => source.AtInstant(utc, Point(253402300800L)));
                break;
            case "R12":
                foreach (var exact in new[] { Point(1, 1000000000), Point(-1, 2) })
                    Assert.AreEqual(exact, source.AtInstant(utc, exact).Instant);
                foreach (var nonexact in new[] { Point(1, 3), Point(1, 10000000000L) })
                {
                    Assert.ThrowsExactly<ArithmeticException>(() => source.AtInstant(utc, nonexact));
                    Assert.AreEqual(nonexact, new TemporalInstant(Scale, nonexact.EpochSeconds));
                }
                break;
            default: throw new InvalidOperationException(id);
        }
    }
}
