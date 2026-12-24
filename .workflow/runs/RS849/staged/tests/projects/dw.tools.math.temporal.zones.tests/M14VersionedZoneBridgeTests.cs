using System.Globalization;
using System.Numerics;
using dw.quantities;
using Dw.Tools.Math.Temporal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Temporal.Zones.Tests;

[TestClass]
public sealed class M14VersionedZoneBridgeTests
{
    private static readonly ZoneRulesetIdentity Rules = new("iana-tzdb-nzd", "2026f",
        "b17c31650e9163761b50645b4ab3806649deb24be55c790857fdd004b5611be3");
    private static readonly WindowsZoneMappingIdentity Mapping = new("49", "2021a",
        "03428be03201686ee7fceb73a8eda7c68f1dec81325ab53176fbf6d1c602bb76");
    private static VersionedZoneSource Open() => VersionedZoneSource.Open(Rules, Mapping);
    private static VersionedZoneId Zone(string id) => new(Rules, id);
    private static TemporalInstant Point(long n, long d = 1) => new(TemporalInstant.UniformUnixSecondsScaleId, new ExactRational(n, d));
    private static TemporalInstant Large(string n, long d) => new(TemporalInstant.UniformUnixSecondsScaleId,
        new ExactRational(BigInteger.Parse(n, CultureInfo.InvariantCulture), d));
    private static CivilDateTime Label(int y, int m, int d, long n, long denominator = 1) =>
        new(new CivilDate(y, m, d), new CivilTime(new ExactRational(n, denominator)));

    [TestMethod]
    public void BrusselsGapFoldAndUniqueRetainExactOrderedCandidates()
    {
        var source = Open();
        var zone = Zone("Europe/Brussels");
        var gap = source.MapLocal(zone, Label(2024, 3, 31, 9000));
        Assert.AreEqual(0, gap.Count);
        Assert.IsNull(gap.First);
        Assert.IsNull(gap.Second);
        foreach (var policy in new[] { ZoneLocalResolutionPolicy.Strict, ZoneLocalResolutionPolicy.Earlier, ZoneLocalResolutionPolicy.Later })
            Assert.ThrowsExactly<InvalidOperationException>(() => gap.Resolve(policy));
        var fold = source.MapLocal(zone, Label(2024, 10, 27, 9000));
        Assert.AreEqual(2, fold.Count);
        var earlier = fold.Resolve(ZoneLocalResolutionPolicy.Earlier);
        var later = fold.Resolve(ZoneLocalResolutionPolicy.Later);
        Assert.AreEqual(Point(1729989000), earlier.Instant);
        Assert.AreEqual(Point(1729992600), later.Instant);
        Assert.AreEqual(7200, earlier.OffsetLabel.Offset.Seconds);
        Assert.AreEqual(3600, later.OffsetLabel.Offset.Seconds);
        Assert.AreEqual(earlier, source.AtInstant(zone, earlier.Instant));
        Assert.AreEqual(later, source.AtInstant(zone, later.Instant));
        Assert.ThrowsExactly<InvalidOperationException>(() => fold.Resolve(ZoneLocalResolutionPolicy.Strict));
        var unique = source.MapLocal(zone, Label(2024, 3, 31, 10800));
        Assert.AreEqual(1, unique.Count);
        Assert.AreEqual(Point(1711846800), unique.Resolve(ZoneLocalResolutionPolicy.Strict).Instant);
        Assert.AreEqual(7200, unique.Resolve(ZoneLocalResolutionPolicy.Strict).OffsetLabel.Offset.Seconds);
        Assert.IsNull(unique.Second);
    }

    [TestMethod]
    public void CivilDayElapsedUsesResolvedMidnightsRatherThanFixedDayDuration()
    {
        var source = Open();
        var zone = Zone("Europe/Brussels");
        foreach (var row in new[] { (Month:3, Day:31, Seconds:82800), (Month:10, Day:27, Seconds:90000), (Month:2, Day:1, Seconds:86400) })
        {
            var start = Label(2024, row.Month, row.Day, 0);
            var end = new CivilDateTime(start.Date.AddDays(1), new CivilTime(ExactRational.Zero));
            var a = source.MapLocal(zone, start).Resolve(ZoneLocalResolutionPolicy.Strict).Instant;
            var b = source.MapLocal(zone, end).Resolve(ZoneLocalResolutionPolicy.Strict).Instant;
            Assert.AreEqual(new ExactRational(row.Seconds, 1), b.DifferenceFrom(a).Seconds);
        }
    }

    [TestMethod]
    public void HistoricalSecondOffsetsAndAliasesRemainExact()
    {
        var source = Open();
        var paris = source.AtInstant(Zone("Europe/Paris"), Point(-2208988800L));
        Assert.AreEqual(561, paris.OffsetLabel.Offset.Seconds);
        Assert.AreEqual(Label(1900, 1, 1, 561), paris.OffsetLabel.LocalDateTime);
        var alias = Zone("Asia/Katmandu");
        var canonical = Zone("Asia/Kathmandu");
        var historic = source.AtInstant(alias, Point(-2208988800L));
        Assert.AreEqual(alias, historic.Zone);
        Assert.AreEqual(20476, historic.OffsetLabel.Offset.Seconds);
        Assert.AreEqual(Label(1900, 1, 1, 20476), historic.OffsetLabel.LocalDateTime);
        Assert.AreEqual(historic, source.MapLocal(alias, historic.OffsetLabel.LocalDateTime).Resolve(ZoneLocalResolutionPolicy.Strict));
        var other = source.AtInstant(canonical, historic.Instant);
        Assert.AreNotEqual(historic, other);
        Assert.AreEqual(historic.Instant, other.Instant);
        Assert.AreEqual(0, source.MapLocal(canonical, Label(1986, 1, 1, 0)).Count);
        var after = source.MapLocal(canonical, Label(1986, 1, 1, 900)).Resolve(ZoneLocalResolutionPolicy.Strict);
        Assert.AreEqual(20700, after.OffsetLabel.Offset.Seconds);
        Assert.AreEqual(Point(504901800), after.Instant);
    }

    [TestMethod]
    public void NanosecondFloorAndFiniteUtcCivilBoundariesRoundTrip()
    {
        var source = Open();
        var utc = Zone("Etc/UTC");
        foreach (var row in new[]
        {
            (Point(-1, 1000000000), Label(1969, 12, 31, 86399999999999L, 1000000000)),
            (Point(-1, 2), Label(1969, 12, 31, 172799, 2)),
            (Point(1, 1000000000), Label(1970, 1, 1, 1, 1000000000)),
            (Point(-62135596800L), Label(1, 1, 1, 0)),
            (Large("253402300799999999999", 1000000000), Label(9999, 12, 31, 86399999999999L, 1000000000))
        })
        {
            var value = source.AtInstant(utc, row.Item1);
            Assert.AreEqual(row.Item1, value.Instant);
            Assert.AreEqual(row.Item2, value.OffsetLabel.LocalDateTime);
            Assert.AreEqual(0, value.OffsetLabel.Offset.Seconds);
            Assert.AreEqual(value, source.MapLocal(utc, row.Item2).Resolve(ZoneLocalResolutionPolicy.Strict));
        }
        var brussels = source.AtInstant(Zone("Europe/Brussels"), Point(1, 1000000000));
        Assert.AreEqual(Label(1970, 1, 1, 3600000000001L, 1000000000), brussels.OffsetLabel.LocalDateTime);
        Assert.AreEqual(brussels, source.MapLocal(brussels.Zone, brussels.OffsetLabel.LocalDateTime).Resolve(ZoneLocalResolutionPolicy.Strict));
    }

    [TestMethod]
    public void ExactRangePrecisionAndUnknownAuthoritiesRefuseWithoutCoreNarrowing()
    {
        var source = Open();
        var utc = Zone("Etc/UTC");
        foreach (var point in new[] { Point(1, 3), Point(1, 10000000000L) })
            Assert.ThrowsExactly<ArithmeticException>(() => source.AtInstant(utc, point));
        Assert.ThrowsExactly<ArithmeticException>(() => source.MapLocal(utc, Label(1970, 1, 1, 1, 10000000000L)));
        foreach (var point in new[] { Point(-62135596801L), Large("-62135596800000000001", 1000000000),
            Point(253402300800L), new TemporalInstant(TemporalInstant.UniformUnixSecondsScaleId, new ExactRational(BigInteger.One << 2047, 1)) })
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => source.AtInstant(utc, point));
        // IANA Etc/GMT sign is deliberately reversed: GMT-1 denotes +01:00, GMT+1 denotes -01:00.
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => source.MapLocal(Zone("Etc/GMT-1"), Label(1, 1, 1, 0)));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => source.AtInstant(Zone("Etc/GMT+1"), Point(-62135596800L)));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => source.AtInstant(Zone("Etc/GMT-1"), Large("253402300799999999999", 1000000000)));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => source.MapLocal(Zone("Etc/GMT+1"), Label(9999, 12, 31, 86399)));
        var wide = new OffsetCivilDateTime(Label(1, 1, 1, 0), new FixedUtcOffset(3600)).ToInstant(TemporalInstant.UniformUnixSecondsScaleId);
        Assert.AreEqual(Point(-62135600400L), wide);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => source.AtInstant(utc, wide));
        var unknown = Zone("europe/brussels");
        Assert.ThrowsExactly<KeyNotFoundException>(() => source.AtInstant(unknown, Point(0)));
        Assert.ThrowsExactly<KeyNotFoundException>(() => source.MapLocal(unknown, Label(1970, 1, 1, 0)));
        var wrong = new VersionedZoneId(new ZoneRulesetIdentity(Rules.DatasetId, Rules.Version, new string('a',64)), "Etc/UTC");
        Assert.ThrowsExactly<NotSupportedException>(() => source.AtInstant(wrong, Point(0)));
        Assert.ThrowsExactly<NotSupportedException>(() => source.MapLocal(wrong, Label(1970, 1, 1, 0)));
        Assert.ThrowsExactly<ArgumentNullException>(() => source.AtInstant(null!, Point(0)));
        Assert.ThrowsExactly<ArgumentNullException>(() => source.AtInstant(utc, null!));
        Assert.ThrowsExactly<ArgumentNullException>(() => source.MapLocal(null!, Label(1970, 1, 1, 0)));
        Assert.ThrowsExactly<ArgumentNullException>(() => source.MapLocal(utc, null!));
    }
}
