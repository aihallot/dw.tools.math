using System.Reflection;
using dw.quantities;
using Dw.Tools.Math.Temporal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Temporal.Zones.Tests;

[TestClass]
public sealed class M14ZonedCalendarWindowTests
{
    private static readonly ZoneRulesetIdentity Rules = new("iana-tzdb-nzd", "2026f",
        "b17c31650e9163761b50645b4ab3806649deb24be55c790857fdd004b5611be3");
    private static readonly WindowsZoneMappingIdentity Mapping = new("49", "2021a",
        "03428be03201686ee7fceb73a8eda7c68f1dec81325ab53176fbf6d1c602bb76");
    private const ZoneLocalResolutionPolicy Strict = ZoneLocalResolutionPolicy.Strict;

    private static VersionedZoneSource Open() => VersionedZoneSource.Open(Rules, Mapping);
    private static VersionedZoneId Zone(string id = "Etc/UTC") => new(Rules, id);
    private static CivilDateTime Label(int y, int m, int d, long second = 0, long denominator = 1) =>
        new(new CivilDate(y, m, d), new CivilTime(new ExactRational(second, denominator)));
    private static CivilDateTime Utc(long second) => Label(1970, 1, 1, second);
    private static TemporalInstant Point(long seconds) =>
        new(TemporalInstant.UniformUnixSecondsScaleId, new ExactRational(seconds, 1));
    private static ExactRational Length(ZonedCalendarWindow window) =>
        window.Interval.End.DifferenceFrom(window.Interval.Start).Seconds;

    [TestMethod]
    [DataRow("CW01", 3, 30, 31, 4, 1, 1711753200L, 1711839600L, 1711922400L, 82800)]
    [DataRow("CW02", 10, 26, 27, 10, 28, 1729893600L, 1729980000L, 1730070000L, 90000)]
    public void AdjacentCivilDays(string id, int month, int day, int next, int lastMonth, int lastDay,
        long firstEpoch, long secondEpoch, long lastEpoch, int lastLength)
    {
        var zone = Zone("Europe/Brussels");
        CivilDateTime[] labels = [Label(2024, month, day), Label(2024, month, next), Label(2024, lastMonth, lastDay)];
        var actual = ZonedCalendarWindowOperations.Build(Open(), zone, labels, Strict, 2);
        Assert.AreEqual(2, actual.Count, id);
        Assert.AreEqual(new ExactRational(86400, 1), Length(actual[0]), id);
        Assert.AreEqual(new ExactRational(lastLength, 1), Length(actual[1]), id);
        Assert.AreEqual(Point(firstEpoch), actual[0].Interval.Start, id);
        Assert.AreEqual(Point(secondEpoch), actual[0].Interval.End, id);
        Assert.AreEqual(Point(lastEpoch), actual[1].Interval.End, id);
        Assert.AreSame(actual[0].End, actual[1].Start, id);
        for (int i = 0; i < actual.Count; i++)
        {
            Assert.AreEqual(zone, actual[i].Start.Zone, id);
            Assert.AreEqual(zone, actual[i].End.Zone, id);
            Assert.AreEqual(labels[i], actual[i].Start.OffsetLabel.LocalDateTime, id);
            Assert.AreEqual(labels[i + 1], actual[i].End.OffsetLabel.LocalDateTime, id);
            Assert.AreEqual(actual[i].Start.Instant, actual[i].Interval.Start, id);
            Assert.AreEqual(actual[i].End.Instant, actual[i].Interval.End, id);
        }
        Assert.IsFalse(actual[0].Interval.Contains(actual[0].Interval.End), id);
        Assert.IsTrue(actual[1].Interval.Contains(actual[0].Interval.End), id);
        Assert.IsFalse(actual[1].Interval.Contains(actual[1].Interval.End), id);
    }

    [TestMethod]
    [DataRow("CW03", 2, 1729989000L, 7200, 7200)]
    [DataRow("CW04", 3, 1729992600L, 3600, 3600)]
    public void FoldSelection(string id, int policy, long epoch, int offset, int elapsed)
    {
        var zone = Zone("Europe/Brussels");
        CivilDateTime[] labels = [Label(2024, 10, 27, 9000), Label(2024, 10, 27, 12600)];
        var actual = ZonedCalendarWindowOperations.Build(Open(), zone, labels, (ZoneLocalResolutionPolicy)policy, 1);
        Assert.AreEqual(1, actual.Count, id);
        Assert.AreEqual(Point(epoch), actual[0].Interval.Start, id);
        Assert.AreEqual(Point(1729996200L), actual[0].Interval.End, id);
        Assert.AreEqual(offset, actual[0].Start.OffsetLabel.Offset.Seconds, id);
        Assert.AreEqual(new ExactRational(elapsed, 1), Length(actual[0]), id);
    }

    [TestMethod]
    public void CW05_StrictFold()
    {
        var zone = Zone("Europe/Brussels");
        Assert.ThrowsExactly<InvalidOperationException>(() => ZonedCalendarWindowOperations.Build(Open(), zone,
            [Label(2024, 10, 27, 9000), Label(2024, 10, 27, 12600)], Strict, 1));
    }

    [TestMethod]
    [DataRow(1)]
    [DataRow(2)]
    [DataRow(3)]
    public void CW06_AllPoliciesRefuseMiddleGap(int policy)
    {
        Assert.ThrowsExactly<InvalidOperationException>(() => ZonedCalendarWindowOperations.Build(Open(), Zone("Europe/Brussels"),
            [Label(2024, 3, 31, 5400), Label(2024, 3, 31, 9000), Label(2024, 3, 31, 12600)],
            (ZoneLocalResolutionPolicy)policy, 2));
    }

    [TestMethod]
    public void CW07_ExactNanosecond()
    {
        var actual = ZonedCalendarWindowOperations.Build(Open(), Zone(),
            [Label(2024, 1, 1), Label(2024, 1, 1, 1, 1000000000)], Strict, 1);
        Assert.AreEqual(new ExactRational(1, 1000000000), Length(actual[0]));
        Assert.AreEqual(Point(1704067200L), actual[0].Interval.Start);
    }

    [TestMethod]
    public void CW08_FractionalNanosecondRefusal()
    {
        Assert.ThrowsExactly<ArithmeticException>(() => ZonedCalendarWindowOperations.Build(Open(), Zone(),
            [Label(2024, 1, 1), Label(2024, 1, 1, 1, 3)], Strict, 1));
    }

    [TestMethod]
    public void CW09_CW18_W05_W06_HalfOpenMembership()
    {
        var actual = ZonedCalendarWindowOperations.Build(Open(), Zone(), [Utc(0), Utc(10), Utc(20)], Strict, 2);
        Assert.AreEqual(2, actual.Count);
        Assert.AreSame(actual[0].End, actual[1].Start);
        Assert.AreEqual(Point(0), actual[0].Interval.Start);
        Assert.AreEqual(Point(10), actual[0].Interval.End);
        Assert.AreEqual(Point(20), actual[1].Interval.End);
        Assert.IsTrue(actual[0].Interval.Contains(Point(0)));
        Assert.IsFalse(actual[0].Interval.Contains(Point(10)));
        Assert.IsTrue(actual[1].Interval.Contains(Point(10)));
        Assert.IsFalse(actual[1].Interval.Contains(Point(20)));
    }

    [TestMethod]
    public void CW10_RawCountExceedsBudget()
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ZonedCalendarWindowOperations.Build(Open(), Zone(),
            [Utc(0), Utc(10), Utc(20)], Strict, 1));
    }

    [TestMethod]
    [DataRow(0)]
    [DataRow(4097)]
    public void CW11_InvalidBudget(int budget)
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ZonedCalendarWindowOperations.Build(Open(), Zone(), [Utc(0), Utc(10)], Strict, budget));
    }

    [TestMethod]
    [DataRow(0)]
    [DataRow(1)]
    public void CW12_InsufficientCount(int count)
    {
        CivilDateTime[] labels = Enumerable.Range(0, count).Select(i => Utc(i)).ToArray();
        Assert.ThrowsExactly<ArgumentException>(() => ZonedCalendarWindowOperations.Build(Open(), Zone(), labels, Strict, 1));
    }

    [TestMethod]
    [DataRow(10)]
    [DataRow(9)]
    public void CW13_NonIncreasingCivilOrder(int end)
    {
        Assert.ThrowsExactly<ArgumentException>(() => ZonedCalendarWindowOperations.Build(Open(), Zone(), [Utc(10), Utc(end)], Strict, 1));
    }

    [TestMethod]
    public void CW14_UnrecognizedAuthority()
    {
        var source = Open();
        CivilDateTime[] labels = [Utc(0), Utc(10)];
        var old = new ZoneRulesetIdentity("iana-tzdb-nzd", "2025a", Rules.ContentSha256);
        Assert.ThrowsExactly<KeyNotFoundException>(() => ZonedCalendarWindowOperations.Build(source, Zone("Unknown/Zone"), labels, Strict, 1));
        Assert.ThrowsExactly<NotSupportedException>(() => ZonedCalendarWindowOperations.Build(source, new VersionedZoneId(old, "Etc/UTC"), labels, Strict, 1));
    }

    [TestMethod]
    [DataRow(0)]
    [DataRow(4)]
    public void CW15_InvalidResolution(int policy)
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ZonedCalendarWindowOperations.Build(Open(), Zone(),
            [Utc(0), Utc(10)], (ZoneLocalResolutionPolicy)policy, 1));
    }

    [TestMethod]
    public void CW16_SnapshotAndReadOnlyResult()
    {
        var source = Open();
        var zone = Zone();
        CivilDateTime[] labels = [Utc(0), Utc(10), Utc(20)];
        var actual = ZonedCalendarWindowOperations.Build(source, zone, labels, Strict, 2);
        labels[1] = Utc(5);
        Assert.AreEqual(Point(10), actual[0].Interval.End);
        Assert.AreEqual(Point(10), actual[1].Interval.Start);
        Assert.AreEqual(Utc(10), actual[0].End.OffsetLabel.LocalDateTime);
        Assert.AreEqual(zone, actual[0].End.Zone);
        Assert.ThrowsExactly<NotSupportedException>(() => ((IList<ZonedCalendarWindow>)actual)[0] = actual[1]);
        var replay = ZonedCalendarWindowOperations.Build(source, zone, [Utc(0), Utc(10), Utc(20)], Strict, 2);
        for (int i = 0; i < actual.Count; i++)
        {
            Assert.AreEqual(actual[i].Start, replay[i].Start);
            Assert.AreEqual(actual[i].End, replay[i].End);
            Assert.AreEqual(actual[i].Interval, replay[i].Interval);
        }
    }

    [TestMethod]
    public void CW17_NullLabelBeforeAnyMapping()
    {
        Assert.ThrowsExactly<ArgumentNullException>(() => ZonedCalendarWindowOperations.Build(Open(), Zone("Unknown/Zone"),
            [Utc(0), null!, Utc(20)], Strict, 2));
    }

    [TestMethod]
    public void W07_W08_ExplicitAuthorityAndReversedInterval()
    {
        var source = Open();
        CivilDateTime[] labels = [Utc(0), Utc(10)];
        Assert.ThrowsExactly<ArgumentNullException>(() => ZonedCalendarWindowOperations.Build(null!, Zone(), labels, Strict, 1));
        Assert.ThrowsExactly<ArgumentNullException>(() => ZonedCalendarWindowOperations.Build(source, null!, labels, Strict, 1));
        Assert.ThrowsExactly<ArgumentNullException>(() => ZonedCalendarWindowOperations.Build(source, Zone(), null!, Strict, 1));
        Assert.ThrowsExactly<ArgumentException>(() => new InstantInterval(Point(10), Point(0)));
    }

    [TestMethod]
    public void MaximumWindowBudget()
    {
        CivilDateTime[] labels = Enumerable.Range(0, 4097).Select(i => Utc(i)).ToArray();
        var actual = ZonedCalendarWindowOperations.Build(Open(), Zone(), labels, Strict, 4096);
        Assert.AreEqual(4096, actual.Count);
        Assert.AreEqual(Point(0), actual[0].Interval.Start);
        Assert.AreEqual(Point(4096), actual[^1].Interval.End);
        Assert.IsTrue(actual.All(w => Length(w) == new ExactRational(1, 1)));
    }

    [TestMethod]
    public void CompiledApiHasOnlyTheExplicitConstructionBoundary()
    {
        var type = typeof(ZonedCalendarWindow);
        Assert.AreEqual(0, type.GetConstructors().Length);
        var properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);
        CollectionAssert.AreEquivalent(new[] { "Start", "End", "Interval" }, properties.Select(p => p.Name).ToArray());
        Assert.IsTrue(properties.All(p => p.GetMethod?.IsPublic == true && p.SetMethod is null));
        Assert.AreEqual(typeof(ZonedTemporalValue), type.GetProperty("Start")!.PropertyType);
        Assert.AreEqual(typeof(ZonedTemporalValue), type.GetProperty("End")!.PropertyType);
        Assert.AreEqual(typeof(InstantInterval), type.GetProperty("Interval")!.PropertyType);
        var methods = typeof(ZonedCalendarWindowOperations).GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly);
        Assert.AreEqual(1, methods.Length);
        Assert.AreEqual("Build", methods[0].Name);
        Assert.AreEqual(typeof(IReadOnlyList<ZonedCalendarWindow>), methods[0].ReturnType);
        CollectionAssert.AreEqual(new[] { typeof(VersionedZoneSource), typeof(VersionedZoneId), typeof(IReadOnlyList<CivilDateTime>), typeof(ZoneLocalResolutionPolicy), typeof(int) },
            methods[0].GetParameters().Select(p => p.ParameterType).ToArray());
        Assert.IsTrue(methods[0].GetParameters().All(p => !p.IsOptional && !p.HasDefaultValue));
    }
}
