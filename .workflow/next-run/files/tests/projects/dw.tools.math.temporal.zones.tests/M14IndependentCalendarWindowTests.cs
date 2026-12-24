using dw.quantities;
using Dw.Tools.Math.Temporal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Temporal.Zones.Tests;

/// <summary>Frozen window identities and an independent explicit-offset calendar oracle.</summary>
[TestClass]
public sealed class M14IndependentCalendarWindowTests
{
    private static readonly ZoneRulesetIdentity Rules = new("iana-tzdb-nzd", "2026f",
        "b17c31650e9163761b50645b4ab3806649deb24be55c790857fdd004b5611be3");
    private static readonly WindowsZoneMappingIdentity Mapping = new("49", "2021a",
        "03428be03201686ee7fceb73a8eda7c68f1dec81325ab53176fbf6d1c602bb76");
    private const ZoneLocalResolutionPolicy Strict = ZoneLocalResolutionPolicy.Strict;
    private static VersionedZoneSource Open() => VersionedZoneSource.Open(Rules, Mapping);
    private static VersionedZoneId Zone(string id = "Etc/UTC") => new(Rules, id);
    private static CivilDateTime Label(int y, int m, int d, long s = 0, long denominator = 1) =>
        new(new CivilDate(y, m, d), new CivilTime(new ExactRational(s, denominator)));
    private static CivilDateTime Label(DateTime d) => Label(d.Year, d.Month, d.Day, (long)d.TimeOfDay.TotalSeconds);
    private static CivilDateTime Utc(long s) => Label(1970, 1, 1, s);
    private static TemporalInstant Point(long n, long d = 1) =>
        new(TemporalInstant.UniformUnixSecondsScaleId, new ExactRational(n, d));
    private static long Epoch(DateTime local, int offset) =>
        new DateTimeOffset(local, TimeSpan.FromSeconds(offset)).ToUnixTimeSeconds();
    private static void Pass(string id) => Console.WriteLine($"MATH-RS914-REFERENCE|id={id}|PASS");
    private static void Endpoint(ZonedTemporalValue boundary, VersionedZoneId zone, CivilDateTime label, long epoch, int offset)
    {
        Assert.AreEqual(zone, boundary.Zone);
        Assert.AreEqual(label, boundary.OffsetLabel.LocalDateTime);
        Assert.AreEqual(offset, boundary.OffsetLabel.Offset.Seconds);
        Assert.AreEqual(Point(epoch), boundary.Instant);
    }
    private static void CheckWindow(ZonedCalendarWindow window, VersionedZoneId zone,
        CivilDateTime a, CivilDateTime b, long start, long end, int offsetA, int offsetB)
    {
        Endpoint(window.Start, zone, a, start, offsetA);
        Endpoint(window.End, zone, b, end, offsetB);
        Assert.AreEqual(Point(start), window.Interval.Start);
        Assert.AreEqual(Point(end), window.Interval.End);
        Assert.AreEqual(new ExactRational(end - start, 1), window.Interval.End.DifferenceFrom(window.Interval.Start).Seconds);
        Assert.IsTrue(window.Interval.Contains(Point(start)));
        Assert.IsFalse(window.Interval.Contains(Point(end)));
    }

    [TestMethod]
    [DataRow("W01", 3, 31, 4, 1, 3600, 7200, 82800)]
    [DataRow("W02", 10, 27, 10, 28, 7200, 3600, 90000)]
    public void LiteralCivilDay(string id, int m, int d, int m2, int d2, int offsetA, int offsetB, int elapsed)
    {
        var a = new DateTime(2024, m, d); var b = new DateTime(2024, m2, d2);
        var zone = Zone("Europe/Brussels");
        var windows = ZonedCalendarWindowOperations.Build(Open(), zone, [Label(a), Label(b)], Strict, 1);
        Assert.AreEqual(1, windows.Count);
        long start = Epoch(a, offsetA), end = Epoch(b, offsetB);
        Assert.AreEqual((long)elapsed, end - start);
        CheckWindow(windows[0], zone, Label(a), Label(b), start, end, offsetA, offsetB);
        Pass(id);
    }

    [TestMethod]
    public void W03_W04_StrictGapAndFoldCandidates()
    {
        var source = Open(); var zone = Zone("Europe/Brussels");
        var gap = Label(2024, 3, 31, 9000);
        Assert.AreEqual(0, source.MapLocal(zone, gap).Count);
        Assert.ThrowsExactly<InvalidOperationException>(() => ZonedCalendarWindowOperations.Build(source, zone,
            [gap, Label(2024, 3, 31, 12600)], Strict, 1));
        Pass("W03");
        var fold = Label(2024, 10, 27, 9000);
        var candidates = source.MapLocal(zone, fold);
        Assert.AreEqual(2, candidates.Count);
        Endpoint(candidates.First!, zone, fold, 1729989000L, 7200);
        Endpoint(candidates.Second!, zone, fold, 1729992600L, 3600);
        Assert.ThrowsExactly<InvalidOperationException>(() => ZonedCalendarWindowOperations.Build(source, zone,
            [fold, Label(2024, 10, 27, 12600)], Strict, 1));
        Pass("W04");
    }

    [TestMethod]
    public void W05_W06_W07_W08_ExplicitBoundaries()
    {
        var source = Open(); var zone = Zone();
        var windows = ZonedCalendarWindowOperations.Build(source, zone, [Utc(0), Utc(10), Utc(20)], Strict, 2);
        Assert.AreEqual(1, windows.Count(w => w.Interval.Contains(Point(10))));
        Assert.IsTrue(windows[1].Interval.Contains(Point(10)));
        Pass("W05");
        Assert.IsFalse(windows[0].Interval.Contains(Point(10)));
        Pass("W06");
        Assert.ThrowsExactly<ArgumentException>(() => new InstantInterval(Point(10), Point(0)));
        Pass("W07");
        Assert.ThrowsExactly<ArgumentNullException>(() => ZonedCalendarWindowOperations.Build(null!, zone, [Utc(0), Utc(10)], Strict, 1));
        Assert.ThrowsExactly<ArgumentNullException>(() => ZonedCalendarWindowOperations.Build(source, null!, [Utc(0), Utc(10)], Strict, 1));
        Pass("W08");
    }

    [TestMethod]
    [DataRow("CW01", 3, 30, 4, 1, 3600, 7200, 82800)]
    [DataRow("CW02", 10, 26, 10, 28, 7200, 3600, 90000)]
    public void AdjacentFrozenDays(string id, int m, int d, int m2, int d2, int oldOffset, int newOffset, int lastDuration)
    {
        var a = new DateTime(2024, m, d); var b = a.AddDays(1); var c = new DateTime(2024, m2, d2);
        var zone = Zone("Europe/Brussels");
        var windows = ZonedCalendarWindowOperations.Build(Open(), zone, [Label(a), Label(b), Label(c)], Strict, 2);
        Assert.AreEqual(2, windows.Count);
        long start = Epoch(a, oldOffset), middle = Epoch(b, oldOffset), end = Epoch(c, newOffset);
        Assert.AreEqual(86400L, middle - start);
        Assert.AreEqual((long)lastDuration, end - middle);
        CheckWindow(windows[0], zone, Label(a), Label(b), start, middle, oldOffset, oldOffset);
        CheckWindow(windows[1], zone, Label(b), Label(c), middle, end, oldOffset, newOffset);
        Assert.AreSame(windows[0].End, windows[1].Start);
        Pass(id);
    }

    [TestMethod]
    [DataRow("CW03", 2, 7200, 7200)]
    [DataRow("CW04", 3, 3600, 3600)]
    public void FrozenFold(string id, int policy, int offset, int elapsed)
    {
        var a = new DateTime(2024, 10, 27, 2, 30, 0); var b = a.AddHours(1);
        var zone = Zone("Europe/Brussels");
        var window = ZonedCalendarWindowOperations.Build(Open(), zone, [Label(a), Label(b)],
            (ZoneLocalResolutionPolicy)policy, 1).Single();
        var start = Epoch(a, offset); var end = Epoch(b, 3600);
        Assert.AreEqual((long)elapsed, end - start);
        CheckWindow(window, zone, Label(a), Label(b), start, end, offset, 3600);
        Pass(id);
    }

    [TestMethod]
    public void CW05_CW06_AtomicRefusals()
    {
        var source = Open(); var zone = Zone("Europe/Brussels");
        Assert.ThrowsExactly<InvalidOperationException>(() => ZonedCalendarWindowOperations.Build(source, zone,
            [Label(2024, 10, 27, 9000), Label(2024, 10, 27, 12600)], Strict, 1));
        Pass("CW05");
        foreach (var policy in new[] { Strict, ZoneLocalResolutionPolicy.Earlier, ZoneLocalResolutionPolicy.Later })
            Assert.ThrowsExactly<InvalidOperationException>(() => ZonedCalendarWindowOperations.Build(source, zone,
                [Label(2024, 3, 31, 5400), Label(2024, 3, 31, 9000), Label(2024, 3, 31, 12600)], policy, 2));
        Pass("CW06");
    }

    [TestMethod]
    public void CW07_CW08_ExactSubsecond()
    {
        var source = Open(); var zone = Zone();
        var window = ZonedCalendarWindowOperations.Build(source, zone, [Label(2024, 1, 1), Label(2024, 1, 1, 1, 1000000000)], Strict, 1).Single();
        Assert.AreEqual(Point(1704067200L), window.Interval.Start);
        Assert.AreEqual(Point(1704067200000000001L, 1000000000L), window.Interval.End);
        Assert.AreEqual(new ExactRational(1, 1000000000), window.Interval.End.DifferenceFrom(window.Interval.Start).Seconds);
        Pass("CW07");
        Assert.ThrowsExactly<ArithmeticException>(() => ZonedCalendarWindowOperations.Build(source, zone,
            [Label(2024, 1, 1), Label(2024, 1, 1, 1, 3)], Strict, 1));
        Pass("CW08");
    }

    [TestMethod]
    public void CW09_Through_CW17_RefusalsAndSnapshots()
    {
        var source = Open(); var zone = Zone();
        CivilDateTime[] labels = [Utc(0), Utc(10), Utc(20)];
        var windows = ZonedCalendarWindowOperations.Build(source, zone, labels, Strict, 2);
        Assert.AreEqual(2, windows.Count);
        CheckWindow(windows[0], zone, labels[0], labels[1], 0, 10, 0, 0);
        CheckWindow(windows[1], zone, labels[1], labels[2], 10, 20, 0, 0);
        Assert.AreSame(windows[0].End, windows[1].Start);
        Pass("CW09");
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ZonedCalendarWindowOperations.Build(source, zone, labels, Strict, 1));
        Pass("CW10");
        foreach (int budget in new[] { 0, 4097 })
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ZonedCalendarWindowOperations.Build(source, zone, [Utc(0), Utc(10)], Strict, budget));
        Pass("CW11");
        foreach (CivilDateTime[] shortLabels in new CivilDateTime[][] { [], [Utc(0)] })
            Assert.ThrowsExactly<ArgumentException>(() => ZonedCalendarWindowOperations.Build(source, zone, shortLabels, Strict, 1));
        Pass("CW12");
        foreach (long end in new long[] { 9, 10 })
            Assert.ThrowsExactly<ArgumentException>(() => ZonedCalendarWindowOperations.Build(source, zone, [Utc(10), Utc(end)], Strict, 1));
        Pass("CW13");
        var old = new ZoneRulesetIdentity("iana-tzdb-nzd", "2025a", Rules.ContentSha256);
        Assert.ThrowsExactly<KeyNotFoundException>(() => ZonedCalendarWindowOperations.Build(source, Zone("Unknown/Zone"), labels, Strict, 2));
        Assert.ThrowsExactly<NotSupportedException>(() => ZonedCalendarWindowOperations.Build(source, new VersionedZoneId(old, "Etc/UTC"), labels, Strict, 2));
        Pass("CW14");
        foreach (int policy in new[] { 0, 4 })
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ZonedCalendarWindowOperations.Build(source, zone, labels, (ZoneLocalResolutionPolicy)policy, 2));
        Pass("CW15");
        labels[1] = Utc(5);
        CheckWindow(windows[0], zone, Utc(0), Utc(10), 0, 10, 0, 0);
        CheckWindow(windows[1], zone, Utc(10), Utc(20), 10, 20, 0, 0);
        Assert.ThrowsExactly<NotSupportedException>(() => ((IList<ZonedCalendarWindow>)windows)[0] = windows[1]);
        Pass("CW16");
        Assert.ThrowsExactly<ArgumentNullException>(() => ZonedCalendarWindowOperations.Build(source, Zone("Unknown/Zone"), [Utc(0), null!, Utc(20)], Strict, 2));
        Pass("CW17");
    }

    [TestMethod]
    public void CW18_RealBrusselsExclusiveEnd()
    {
        var window = ZonedCalendarWindowOperations.Build(Open(), Zone("Europe/Brussels"),
            [Label(2024, 3, 31), Label(2024, 4, 1)], Strict, 1).Single();
        Assert.IsTrue(window.Interval.Contains(Point(1711922399)));
        Assert.IsFalse(window.Interval.Contains(Point(1711922400)));
        Pass("CW18");
    }

    [TestMethod]
    public void IndependentFullYearMidnightScan()
    {
        // Frozen 2024 Brussels transitions; no provider/OS timezone used in expectations.
        var source = Open(); var zone = Zone("Europe/Brussels");
        var first = new DateTime(2024, 1, 1);
        var dates = Enumerable.Range(0, 367).Select(i => first.AddDays(i)).ToArray();
        int Offset(DateTime date) => date >= new DateTime(2024, 4, 1) && date < new DateTime(2024, 10, 28) ? 7200 : 3600;
        var windows = ZonedCalendarWindowOperations.Build(source, zone, dates.Select(Label).ToArray(), Strict, 366);
        Assert.AreEqual(366, windows.Count);
        long total = 0;
        for (int i = 0; i < windows.Count; i++)
        {
            var a = dates[i]; var b = dates[i + 1]; int oa = Offset(a), ob = Offset(b);
            long start = Epoch(a, oa), end = Epoch(b, ob);
            CheckWindow(windows[i], zone, Label(a), Label(b), start, end, oa, ob);
            if (i > 0) Assert.AreSame(windows[i - 1].End, windows[i].Start);
            total += end - start;
        }
        Assert.AreEqual(366L * 86400, total);
        Console.WriteLine("MATH-RS914-INDEPENDENT-SCAN|windows=366|PASS");
    }
}
