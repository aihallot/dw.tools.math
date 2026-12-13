using dw.quantities;
using Dw.Tools.Math.Temporal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Temporal.Zones.Tests;

/// <summary>Independent literal rows from the frozen RS836 corpus, not provider-generated expectations.</summary>
[TestClass]
public sealed class M14IndependentVersionedZoneTransitionTests
{
    private static readonly ZoneRulesetIdentity Rules = new("iana-tzdb-nzd", "2026f",
        "b17c31650e9163761b50645b4ab3806649deb24be55c790857fdd004b5611be3");
    private static readonly WindowsZoneMappingIdentity Mapping = new("49", "2021a",
        "03428be03201686ee7fceb73a8eda7c68f1dec81325ab53176fbf6d1c602bb76");
    private static VersionedZoneSource Open() => VersionedZoneSource.Open(Rules, Mapping);
    private static VersionedZoneId Zone(string id) => new(Rules, id);
    private static TemporalInstant Point(long seconds) =>
        new(TemporalInstant.UniformUnixSecondsScaleId, new ExactRational(seconds, 1));
    private static CivilDateTime Label(int y, int m, int d, int seconds) =>
        new(new CivilDate(y, m, d), new CivilTime(new ExactRational(seconds, 1)));

    private static void Candidate(string id, ZonedTemporalValue? value, VersionedZoneId zone,
        CivilDateTime label, long seconds, int offset)
    {
        Assert.IsNotNull(value, id);
        Assert.AreEqual(zone, value!.Zone, id);
        Assert.AreEqual(label, value.OffsetLabel.LocalDateTime, id);
        Assert.AreEqual(offset, value.OffsetLabel.Offset.Seconds, id);
        Assert.AreEqual(Point(seconds), value.Instant, id);
    }

    [TestMethod]
    [DataRow("B01", 3, 31, 7199, 1, 1711846799L, 3600, 0L, 0)]
    [DataRow("B02", 3, 31, 7200, 0, 0L, 0, 0L, 0)]
    [DataRow("B03", 3, 31, 9000, 0, 0L, 0, 0L, 0)]
    [DataRow("B04", 3, 31, 10799, 0, 0L, 0, 0L, 0)]
    [DataRow("B05", 3, 31, 10800, 1, 1711846800L, 7200, 0L, 0)]
    [DataRow("B06", 10, 27, 7199, 1, 1729987199L, 7200, 0L, 0)]
    [DataRow("B07", 10, 27, 7200, 2, 1729987200L, 7200, 1729990800L, 3600)]
    [DataRow("B08", 10, 27, 9000, 2, 1729989000L, 7200, 1729992600L, 3600)]
    [DataRow("B09", 10, 27, 10799, 2, 1729990799L, 7200, 1729994399L, 3600)]
    [DataRow("B10", 10, 27, 10800, 1, 1729994400L, 3600, 0L, 0)]
    public void BrusselsLocalBoundary(string id, int month, int day, int second, int count,
        long first, int firstOffset, long secondInstant, int secondOffset)
    {
        var zone = Zone("Europe/Brussels");
        var label = Label(2024, month, day, second);
        var actual = Open().MapLocal(zone, label);
        Assert.AreEqual(zone, actual.Zone, id);
        Assert.AreEqual(label, actual.LocalDateTime, id);
        Assert.AreEqual(count, actual.Count, id);
        if (count == 0) Assert.IsNull(actual.First, id);
        else Candidate(id, actual.First, zone, label, first, firstOffset);
        if (count < 2) Assert.IsNull(actual.Second, id);
        else Candidate(id, actual.Second, zone, label, secondInstant, secondOffset);
        if (count == 2) Assert.IsTrue(actual.First!.Instant.CompareTo(actual.Second!.Instant) < 0, id);
    }

    [TestMethod]
    [DataRow("B11", "Europe/Brussels", 1711846799L, 3600, 2024, 3, 31, 7199)]
    [DataRow("B12", "Europe/Brussels", 1711846800L, 7200, 2024, 3, 31, 10800)]
    [DataRow("B13", "Europe/Brussels", 1729990799L, 7200, 2024, 10, 27, 10799)]
    [DataRow("B14", "Europe/Brussels", 1729990800L, 3600, 2024, 10, 27, 7200)]
    [DataRow("H01", "Europe/Paris", -2208988800L, 561, 1900, 1, 1, 561)]
    [DataRow("H02", "Asia/Kathmandu", -2208988800L, 20476, 1900, 1, 1, 20476)]
    [DataRow("H03", "Asia/Kathmandu", 504901799L, 19800, 1985, 12, 31, 86399)]
    [DataRow("H04", "Asia/Kathmandu", 504901800L, 20700, 1986, 1, 1, 900)]
    [DataRow("H08", "Asia/Kathmandu", 1704067200L, 20700, 2024, 1, 1, 20700)]
    public void ExactInstantProjection(string id, string zoneId, long epoch, int offset,
        int year, int month, int day, int second)
    {
        var zone = Zone(zoneId);
        Candidate(id, Open().AtInstant(zone, Point(epoch)), zone, Label(year, month, day, second), epoch, offset);
    }

    [TestMethod]
    [DataRow("H05", 0, 0)]
    [DataRow("H06", 899, 0)]
    [DataRow("H07", 900, 1)]
    public void KathmanduLocalBoundary(string id, int seconds, int count)
    {
        var zone = Zone("Asia/Kathmandu");
        var label = Label(1986, 1, 1, seconds);
        var actual = Open().MapLocal(zone, label);
        Assert.AreEqual(count, actual.Count, id);
        Assert.AreEqual(zone, actual.Zone, id);
        Assert.AreEqual(label, actual.LocalDateTime, id);
        Assert.IsNull(actual.Second, id);
        if (count == 0) Assert.IsNull(actual.First, id);
        else Candidate(id, actual.First, zone, label, 504901800L, 20700);
    }

    [TestMethod]
    [DataRow("D01", 3, 31, 1711839600L, 1711922400L, 82800)]
    [DataRow("D02", 10, 27, 1729980000L, 1730070000L, 90000)]
    [DataRow("D03", 2, 1, 1706742000L, 1706828400L, 86400)]
    [DataRow("D04", 3, 31, 1711839600L, 1711926000L, 86400)]
    public void CivilDayEndpoints(string id, int month, int day, long startEpoch, long endEpoch, int elapsed)
    {
        var first = Label(2024, month, day, 0);
        var last = new CivilDateTime(first.Date.AddDays(1), new CivilTime(ExactRational.Zero));
        TemporalInstant a;
        TemporalInstant b;
        if (id == "D04")
        {
            var offset = new FixedUtcOffset(3600);
            a = new OffsetCivilDateTime(first, offset).ToInstant(TemporalInstant.UniformUnixSecondsScaleId);
            b = new OffsetCivilDateTime(last, offset).ToInstant(TemporalInstant.UniformUnixSecondsScaleId);
        }
        else
        {
            var source = Open();
            var zone = Zone("Europe/Brussels");
            a = source.MapLocal(zone, first).Resolve(ZoneLocalResolutionPolicy.Strict).Instant;
            b = source.MapLocal(zone, last).Resolve(ZoneLocalResolutionPolicy.Strict).Instant;
        }
        Assert.AreEqual(Point(startEpoch), a, id);
        Assert.AreEqual(Point(endEpoch), b, id);
        Assert.AreEqual(new ExactRational(elapsed, 1), b.DifferenceFrom(a).Seconds, id);
    }

    [TestMethod]
    [DataRow("P01", 3, 31, 1, 0L, 0)]
    [DataRow("P02", 10, 27, 1, 0L, 0)]
    [DataRow("P03", 10, 27, 2, 1729989000L, 7200)]
    [DataRow("P04", 10, 27, 3, 1729992600L, 3600)]
    [DataRow("P05", 3, 31, 2, 0L, 0)]
    [DataRow("P06", 3, 31, 3, 0L, 0)]
    [DataRow("P07", 3, 31, 4, 0L, 0)]
    public void ExplicitResolutionPolicy(string id, int month, int day, int policyValue, long epoch, int offset)
    {
        var zone = Zone("Europe/Brussels");
        var label = Label(2024, month, day, 9000);
        var actual = Open().MapLocal(zone, label);
        var policy = (ZoneLocalResolutionPolicy)policyValue;
        if (id == "P07")
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => actual.Resolve(policy), id);
        else if (epoch == 0)
            Assert.ThrowsExactly<InvalidOperationException>(() => actual.Resolve(policy), id);
        else
            Candidate(id, actual.Resolve(policy), zone, label, epoch, offset);
    }
}
