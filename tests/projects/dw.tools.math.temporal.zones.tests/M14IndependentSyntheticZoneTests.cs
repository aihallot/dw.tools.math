using System.Security.Cryptography;
using System.Text;
using dw.quantities;
using Dw.Tools.Math.Temporal;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NodaTime;
using NodaTime.TimeZones;

namespace Dw.Tools.Math.Temporal.Zones.Tests;

/// <summary>Synthetic reference sources are test-only; the actual Math bridge is shared with the verified facade.</summary>
[TestClass]
public sealed class M14IndependentSyntheticZoneTests
{
    private const string DescriptorA = "schema=synthetic-zone-v1\nzone=Synthetic/Replay\nversion=A\ninitialOffset=3600\n2024-03-31T01:00:00Z=7200\n2024-10-27T01:00:00Z=3600\n";
    private const string DescriptorB = "schema=synthetic-zone-v1\nzone=Synthetic/Replay\nversion=B\ninitialOffset=3600\n";
    private static readonly ZoneRulesetIdentity A = new("synthetic-zone-v1", "A", "7af69fd16ec4d1fa1341546a93edab77bd9fc6663bd73425dbb8cee977608d9a");
    private static readonly ZoneRulesetIdentity B = new("synthetic-zone-v1", "B", "08c5c35650ec870d3e47f28cd7ef569a1a2fb8900947bda351c94f8d5f061375");
    private static readonly WindowsZoneMappingIdentity Mapping = new("49", "2021a", "03428be03201686ee7fceb73a8eda7c68f1dec81325ab53176fbf6d1c602bb76");
    private static VersionedZoneId Id(ZoneRulesetIdentity rules) => new(rules, "Synthetic/Replay");
    private static TemporalInstant Point(long seconds) => new(TemporalInstant.UniformUnixSecondsScaleId, new ExactRational(seconds, 1));
    private static CivilDateTime Label(int y, int m, int d, int seconds) =>
        new(new CivilDate(y, m, d), new CivilTime(new ExactRational(seconds, 1)));

    private static DateTimeZone Load(ZoneRulesetIdentity identity, byte[] bytes)
    {
        if (Convert.ToHexStringLower(SHA256.HashData(bytes)) != identity.ContentSha256)
            throw new InvalidDataException("Synthetic fixture digest mismatch.");
        var descriptor = Encoding.UTF8.GetString(bytes);
        if (identity == A && descriptor == DescriptorA) return new SyntheticReplayZone(true);
        if (identity == B && descriptor == DescriptorB) return new SyntheticReplayZone(false);
        throw new NotSupportedException("Unadmitted synthetic fixture.");
    }

    private static DateTimeZone LoadA() => Load(A, Encoding.UTF8.GetBytes(DescriptorA));
    private static void Candidate(string id, ZonedTemporalValue? value, VersionedZoneId zone, CivilDateTime label, long epoch, int offset)
    {
        Assert.IsNotNull(value, id);
        Assert.AreEqual(zone, value!.Zone, id);
        Assert.AreEqual(label, value.OffsetLabel.LocalDateTime, id);
        Assert.AreEqual(Point(epoch), value.Instant, id);
        Assert.AreEqual(offset, value.OffsetLabel.Offset.Seconds, id);
    }

    [TestMethod]
    [DataRow("S01", 3, 31, 7199, 1, 1711846799L, 3600, 0L, 0)]
    [DataRow("S02", 3, 31, 7200, 0, 0L, 0, 0L, 0)]
    [DataRow("S03", 3, 31, 9000, 0, 0L, 0, 0L, 0)]
    [DataRow("S04", 3, 31, 10799, 0, 0L, 0, 0L, 0)]
    [DataRow("S05", 3, 31, 10800, 1, 1711846800L, 7200, 0L, 0)]
    [DataRow("S06", 10, 27, 7199, 1, 1729987199L, 7200, 0L, 0)]
    [DataRow("S07", 10, 27, 7200, 2, 1729987200L, 7200, 1729990800L, 3600)]
    [DataRow("S08", 10, 27, 9000, 2, 1729989000L, 7200, 1729992600L, 3600)]
    [DataRow("S09", 10, 27, 10799, 2, 1729990799L, 7200, 1729994399L, 3600)]
    [DataRow("S10", 10, 27, 10800, 1, 1729994400L, 3600, 0L, 0)]
    public void SyntheticLocalBoundary(string id, int month, int day, int second, int count,
        long first, int firstOffset, long secondInstant, int secondOffset)
    {
        var zone = Id(A);
        var label = Label(2024, month, day, second);
        var actual = VersionedZoneSource.MapResolvedZone(zone, label, LoadA());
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
    [DataRow("S11", 1711846799L, 3600, 2024, 3, 31, 7199)]
    [DataRow("S12", 1711846800L, 7200, 2024, 3, 31, 10800)]
    [DataRow("S13", 1729990799L, 7200, 2024, 10, 27, 10799)]
    [DataRow("S14", 1729990800L, 3600, 2024, 10, 27, 7200)]
    public void SyntheticInstantBoundary(string id, long epoch, int offset, int year, int month, int day, int second)
    {
        var zone = Id(A);
        Candidate(id, VersionedZoneSource.ProjectResolvedZone(zone, Point(epoch), LoadA()),
            zone, Label(year, month, day, second), epoch, offset);
    }

    [TestMethod]
    [DataRow("V04")]
    [DataRow("V05")]
    public void SyntheticVersionContrastAndReplay(string id)
    {
        byte[] aBytes = Encoding.UTF8.GetBytes(DescriptorA);
        byte[] bBytes = Encoding.UTF8.GetBytes(DescriptorB);
        var available = new Dictionary<ZoneRulesetIdentity, DateTimeZone> { [A] = Load(A, aBytes) };
        DateTimeZone OpenFixture(ZoneRulesetIdentity rules) => available.TryGetValue(rules, out var zone)
            ? zone : throw new NotSupportedException("Exact synthetic fixture unavailable.");
        var label = Label(2024, 3, 31, 9000);
        ZoneLocalMapping Map(ZoneRulesetIdentity rules) => VersionedZoneSource.MapResolvedZone(Id(rules), label, OpenFixture(rules));
        Assert.AreEqual(0, Map(A).Count);
        Assert.ThrowsExactly<NotSupportedException>(() => Map(B));
        available.Add(B, Load(B, bBytes));
        Assert.AreNotEqual(A, B);
        Assert.AreEqual(0, Map(A).Count);
        var b = Map(B);
        Assert.AreEqual(1, b.Count);
        Candidate(id, b.First, Id(B), label, 1711848600L, 3600);
        Assert.ThrowsExactly<NotSupportedException>(() => VersionedZoneSource.Open(A, Mapping));
        Assert.ThrowsExactly<NotSupportedException>(() => VersionedZoneSource.Open(B, Mapping));
        if (id == "V05")
        {
            Assert.IsTrue(available.Remove(A));
            Assert.ThrowsExactly<NotSupportedException>(() => Map(A));
            available.Add(A, Load(A, aBytes));
            Assert.AreEqual(0, Map(A).Count);
            Assert.AreEqual(b.First, Map(B).First);
            byte[] altered = (byte[])aBytes.Clone();
            altered[0] ^= 1;
            Assert.ThrowsExactly<InvalidDataException>(() => Load(A, altered));
        }
    }

    [TestMethod]
    [DataRow("L06")]
    public void PartialFoldRefusesTheCompleteMapping(string id)
    {
        // At year 1 midnight UTC, +01:00 falls back to +00:00.
        // Local 00:30 has two native candidates; the first lies in year 0 UTC.
        var provider = new LowerBoundaryFoldZone();
        var label = Label(1, 1, 1, 1800);
        var native = provider.MapLocal(new LocalDateTime(1, 1, 1, 0, 30));
        Assert.AreEqual(2, native.Count, id);
        Assert.AreEqual(-62135598600L, native.First().ToInstant().ToUnixTimeSeconds(), id);
        Assert.AreEqual(-62135595000L, native.Last().ToInstant().ToUnixTimeSeconds(), id);
        var zone = new VersionedZoneId(new ZoneRulesetIdentity("synthetic-boundary", "A", new string('a', 64)), provider.Id);
        var admitted = VersionedZoneSource.ProjectResolvedZone(zone, Point(-62135595000L), provider);
        Candidate(id, admitted, zone, label, -62135595000L, 0);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => VersionedZoneSource.ProjectResolvedZone(zone, Point(-62135598600L), provider), id);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => VersionedZoneSource.MapResolvedZone(zone, label, provider), id);
    }
}

file sealed class SyntheticReplayZone : DateTimeZone
{
    private static readonly Offset Standard = Offset.FromSeconds(3600);
    private static readonly Offset Summer = Offset.FromSeconds(7200);
    private static readonly Instant Spring = Instant.FromUtc(2024, 3, 31, 1, 0);
    private static readonly Instant Autumn = Instant.FromUtc(2024, 10, 27, 1, 0);
    private readonly bool hasTransitions;
    private readonly ZoneInterval firstInterval;
    private readonly ZoneInterval summerInterval;
    private readonly ZoneInterval lastInterval;

    public SyntheticReplayZone(bool hasTransitions)
        : base("Synthetic/Replay", !hasTransitions, Standard, hasTransitions ? Summer : Standard)
    {
        this.hasTransitions = hasTransitions;
        firstInterval = new ZoneInterval("STD", null, hasTransitions ? Spring : null, Standard, Offset.Zero);
        summerInterval = new ZoneInterval("DST", Spring, Autumn, Summer, Standard);
        lastInterval = new ZoneInterval("STD", Autumn, null, Standard, Offset.Zero);
    }

    public override ZoneInterval GetZoneInterval(Instant instant) =>
        !hasTransitions || instant < Spring ? firstInterval : instant < Autumn ? summerInterval : lastInterval;
}

file sealed class LowerBoundaryFoldZone : DateTimeZone
{
    private static readonly Instant Transition = Instant.FromUtc(1, 1, 1, 0, 0);
    private readonly ZoneInterval first = new("BEFORE", null, Transition, Offset.FromSeconds(3600), Offset.Zero);
    private readonly ZoneInterval last = new("AFTER", Transition, null, Offset.Zero, Offset.Zero);

    public LowerBoundaryFoldZone() : base("Synthetic/LowerBoundary", false, Offset.Zero, Offset.FromSeconds(3600)) { }

    public override ZoneInterval GetZoneInterval(Instant instant) => instant < Transition ? first : last;
}
