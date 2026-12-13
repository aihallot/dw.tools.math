using System.Numerics;
using dw.quantities;
using Dw.Tools.Math.Temporal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Temporal.Zones.Tests;

/// <summary>Composition witnesses derived from frozen literal transition coordinates, not provider outputs.</summary>
[TestClass]
public sealed class M14IndependentVersionedZoneCompositionTests
{
    private static readonly ZoneRulesetIdentity Rules = new("iana-tzdb-nzd", "2026f",
        "b17c31650e9163761b50645b4ab3806649deb24be55c790857fdd004b5611be3");
    private static readonly WindowsZoneMappingIdentity Mapping = new("49", "2021a",
        "03428be03201686ee7fceb73a8eda7c68f1dec81325ab53176fbf6d1c602bb76");
    private const int Billion = 1000000000;
    private static TemporalInstant Point(long seconds, int nanos) =>
        new(TemporalInstant.UniformUnixSecondsScaleId, new ExactRational(new BigInteger(seconds) * Billion + nanos, Billion));
    private static CivilDateTime Label(int year, int month, int day, int seconds, int nanos) =>
        new(new CivilDate(year, month, day), new CivilTime(new ExactRational(new BigInteger(seconds) * Billion + nanos, Billion)));

    [TestMethod]
    [DataRow("B11-ns", "Europe/Brussels", 1711846799L, 999999999, 2024, 3, 31, 7199, 3600, 0, 0L, 0)]
    [DataRow("B12-ns", "Europe/Brussels", 1711846800L, 1, 2024, 3, 31, 10800, 7200, 0, 0L, 0)]
    [DataRow("B13-ns", "Europe/Brussels", 1729990799L, 999999999, 2024, 10, 27, 10799, 7200, 1, 1729994399L, 3600)]
    [DataRow("B14-ns", "Europe/Brussels", 1729990800L, 1, 2024, 10, 27, 7200, 3600, 2, 1729987200L, 7200)]
    [DataRow("H01-ns", "Europe/Paris", -2208988800L, 1, 1900, 1, 1, 561, 561, 0, 0L, 0)]
    [DataRow("H02-ns", "Asia/Kathmandu", -2208988800L, 1, 1900, 1, 1, 20476, 20476, 0, 0L, 0)]
    public void LiteralProjectionComposesWithCompleteInverse(string id, string zoneName, long epoch, int nanos,
        int year, int month, int day, int localSeconds, int offset, int foldPosition, long otherEpoch, int otherOffset)
    {
        var zone = new VersionedZoneId(Rules, zoneName);
        var instant = Point(epoch, nanos);
        var label = Label(year, month, day, localSeconds, nanos);
        var forwardProjection = VersionedZoneSource.Open(Rules, Mapping).AtInstant(zone, instant);
        Assert.AreEqual(zone, forwardProjection.Zone, id);
        Assert.AreEqual(instant, forwardProjection.Instant, id);
        Assert.AreEqual(label, forwardProjection.OffsetLabel.LocalDateTime, id);
        Assert.AreEqual(offset, forwardProjection.OffsetLabel.Offset.Seconds, id);
        var inverseSource = VersionedZoneSource.Open(Rules, Mapping);
        var inverse = inverseSource.MapLocal(zone, label);
        Assert.AreEqual(zone, inverse.Zone, id);
        Assert.AreEqual(label, inverse.LocalDateTime, id);
        if (foldPosition == 0)
        {
            Assert.AreEqual(1, inverse.Count, id);
            Assert.IsNull(inverse.Second, id);
            Assert.AreEqual(expected: forwardProjection, actual: inverse.Resolve(ZoneLocalResolutionPolicy.Strict), message: id);
            return;
        }
        Assert.AreEqual(2, inverse.Count, id);
        Assert.ThrowsExactly<InvalidOperationException>(() => inverse.Resolve(ZoneLocalResolutionPolicy.Strict), id);
        var selected = inverse.Resolve(foldPosition == 1 ? ZoneLocalResolutionPolicy.Earlier : ZoneLocalResolutionPolicy.Later);
        var other = inverse.Resolve(foldPosition == 1 ? ZoneLocalResolutionPolicy.Later : ZoneLocalResolutionPolicy.Earlier);
        Assert.AreEqual(expected: forwardProjection, actual: selected, message: id);
        Assert.AreEqual(Point(otherEpoch, nanos), other.Instant, id);
        Assert.AreEqual(otherOffset, other.OffsetLabel.Offset.Seconds, id);
        Assert.AreEqual(label, other.OffsetLabel.LocalDateTime, id);
        Assert.AreEqual(zone, other.Zone, id);
        Assert.AreEqual(other, inverseSource.AtInstant(zone, Point(otherEpoch, nanos)), id);
        Assert.IsNotNull(inverse.First, id);
        Assert.IsNotNull(inverse.Second, id);
        Assert.AreEqual(new ExactRational(3600, 1), inverse.Second!.Instant.DifferenceFrom(inverse.First!.Instant).Seconds, id);
    }

    [TestMethod]
    [DataRow("B02-ns", "Europe/Brussels", 2024, 3, 31, 7200, 1)]
    [DataRow("H06-ns", "Asia/Kathmandu", 1986, 1, 1, 899, 999999999)]
    public void FractionalGapNeverSilentlyNormalizes(string id, string zoneName, int year, int month, int day, int second, int nanos)
    {
        var zone = new VersionedZoneId(Rules, zoneName);
        var label = Label(year, month, day, second, nanos);
        var mapping = VersionedZoneSource.Open(Rules, Mapping).MapLocal(zone, label);
        Assert.AreEqual(zone, mapping.Zone, id);
        Assert.AreEqual(label, mapping.LocalDateTime, id);
        Assert.AreEqual(0, mapping.Count, id);
        Assert.IsNull(mapping.First, id);
        Assert.IsNull(mapping.Second, id);
        foreach (var policy in new[] { ZoneLocalResolutionPolicy.Strict, ZoneLocalResolutionPolicy.Earlier, ZoneLocalResolutionPolicy.Later })
            Assert.ThrowsExactly<InvalidOperationException>(() => mapping.Resolve(policy), id);
    }
}
