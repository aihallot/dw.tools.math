using System.Globalization;
using System.Numerics;
using dw.quantities;
using Dw.Tools.Math.Temporal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Temporal.Zones.Tests;

[TestClass]
public sealed class M14VersionedZoneValueTests
{
    private static readonly string DigestA = new('a', 64);
    private static readonly string DigestB = new('b', 64);
    private static ZoneRulesetIdentity Rules(string digest) => new("synthetic-zone-v1", "A", digest);
    private static VersionedZoneId Zone() => new(Rules(DigestA), "Europe/Brussels");
    private static CivilDateTime Label(int y, int m, int d, long numerator, long denominator = 1) =>
        new(new CivilDate(y, m, d), new CivilTime(new ExactRational(numerator, denominator)));
    private static ZonedTemporalValue Candidate(VersionedZoneId zone, CivilDateTime label, int seconds) =>
        new(zone, new OffsetCivilDateTime(label, new FixedUtcOffset(seconds)));

    [TestMethod]
    public void AuthorityIdentityIsOrdinalAndDoesNotNormalizeOrConflateDigests()
    {
        var a = Rules(DigestA);
        var same = Rules(DigestA);
        var different = Rules(DigestB);
        Assert.AreEqual(a, same);
        Assert.AreNotEqual(a, different);
        Assert.AreEqual("synthetic-zone-v1", a.DatasetId);
        Assert.AreEqual("A", a.Version);
        Assert.AreEqual(DigestA, a.ContentSha256);
        Assert.AreNotEqual(a, new ZoneRulesetIdentity(a.DatasetId, "a", a.ContentSha256));
        var zone = new VersionedZoneId(a, "Europe/Brussels");
        Assert.AreEqual(zone, new VersionedZoneId(same, "Europe/Brussels"));
        Assert.AreNotEqual(zone, new VersionedZoneId(different, "Europe/Brussels"));
        Assert.AreNotEqual(zone, new VersionedZoneId(a, "europe/brussels"));
        Assert.AreEqual("Europe/Brussels", zone.ZoneId);
        Assert.AreEqual(a, zone.Ruleset);
        Assert.AreNotEqual(new VersionedZoneId(a, "Asia/Katmandu"), new VersionedZoneId(a, "Asia/Kathmandu"));
    }

    [TestMethod]
    public void MalformedIdentityAndZoneTokensRefuseWithoutLookup()
    {
        foreach (string token in new[] { "", " a", "a ", "a/b", "é", new string('x', 129) })
        {
            Assert.ThrowsExactly<ArgumentException>(() => new ZoneRulesetIdentity(token, "A", DigestA));
            Assert.ThrowsExactly<ArgumentException>(() => new ZoneRulesetIdentity("data", token, DigestA));
        }
        foreach (string digest in new[] { "", new string('A', 64), new string('g', 64), new string('a', 63), new string('a', 65) })
            Assert.ThrowsExactly<ArgumentException>(() => Rules(digest));
        Assert.ThrowsExactly<ArgumentNullException>(() => new ZoneRulesetIdentity(null!, "A", DigestA));
        Assert.ThrowsExactly<ArgumentNullException>(() => new ZoneRulesetIdentity("data", null!, DigestA));
        Assert.ThrowsExactly<ArgumentNullException>(() => Rules(null!));
        var rules = Rules(DigestA);
        foreach (string id in new[] { "", "/Europe", "Europe/", "Europe//Brussels", "Europe/.", "Europe/..",
            " Europe/Brussels", "Romance Standard Time", "Europe/Brüssels", new string('a', 256) })
            Assert.ThrowsExactly<ArgumentException>(() => new VersionedZoneId(rules, id));
        Assert.ThrowsExactly<ArgumentNullException>(() => new VersionedZoneId(null!, "Europe/Brussels"));
        Assert.ThrowsExactly<ArgumentNullException>(() => new VersionedZoneId(rules, null!));
        var bounded = new VersionedZoneId(new ZoneRulesetIdentity(new string('x', 128), "v+1.0", DigestA), new string('z', 255));
        Assert.AreEqual(255, bounded.ZoneId.Length);
        Assert.AreEqual(128, bounded.Ruleset.DatasetId.Length);
    }

    [TestMethod]
    public void ExplicitGapUniqueAndFoldResolutionUsesCompleteOrderedCandidates()
    {
        var zone = Zone();
        var label = Label(2024, 10, 27, 9000);
        var earlier = Candidate(zone, label, 7200);
        var later = Candidate(zone, label, 3600);
        var gap = new ZoneLocalMapping(zone, Label(2024, 3, 31, 9000), null, null);
        var unique = new ZoneLocalMapping(zone, label, earlier, null);
        var fold = new ZoneLocalMapping(zone, label, earlier, later);
        Assert.AreEqual(0, gap.Count);
        Assert.IsNull(gap.First);
        Assert.IsNull(gap.Second);
        Assert.AreEqual(1, unique.Count);
        Assert.AreSame(earlier, unique.First);
        Assert.IsNull(unique.Second);
        Assert.AreEqual(2, fold.Count);
        Assert.AreSame(earlier, fold.First);
        Assert.AreSame(later, fold.Second);
        Assert.AreEqual(zone, fold.Zone);
        Assert.AreEqual(label, fold.LocalDateTime);
        Assert.AreEqual(new ExactRational(1729989000L, 1), earlier.Instant.EpochSeconds);
        Assert.AreEqual(new ExactRational(1729992600L, 1), later.Instant.EpochSeconds);
        foreach (var policy in new[] { ZoneLocalResolutionPolicy.Strict, ZoneLocalResolutionPolicy.Earlier, ZoneLocalResolutionPolicy.Later })
        {
            Assert.ThrowsExactly<InvalidOperationException>(() => gap.Resolve(policy));
            Assert.AreSame(earlier, unique.Resolve(policy));
        }
        Assert.ThrowsExactly<InvalidOperationException>(() => fold.Resolve(ZoneLocalResolutionPolicy.Strict));
        Assert.AreSame(earlier, fold.Resolve(ZoneLocalResolutionPolicy.Earlier));
        Assert.AreSame(later, fold.Resolve(ZoneLocalResolutionPolicy.Later));
        foreach (var invalid in new[] { (ZoneLocalResolutionPolicy)0, (ZoneLocalResolutionPolicy)int.MaxValue })
            foreach (var mapping in new[] { gap, unique, fold })
                Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => mapping.Resolve(invalid));
    }

    [TestMethod]
    public void InvalidMappingCardinalityIdentityLabelAndOrderRefuse()
    {
        var zone = Zone();
        var label = Label(2024, 10, 27, 9000);
        var earlier = Candidate(zone, label, 7200);
        var later = Candidate(zone, label, 3600);
        var wrongRules = Candidate(new VersionedZoneId(Rules(DigestB), zone.ZoneId), label, 3600);
        var wrongZone = Candidate(new VersionedZoneId(zone.Ruleset, "Europe/Paris"), label, 3600);
        var wrongLabel = Candidate(zone, Label(2024, 10, 27, 9001), 3600);
        Assert.ThrowsExactly<ArgumentException>(() => new ZoneLocalMapping(zone, label, null, later));
        Assert.ThrowsExactly<ArgumentException>(() => new ZoneLocalMapping(zone, label, earlier, wrongRules));
        Assert.ThrowsExactly<ArgumentException>(() => new ZoneLocalMapping(zone, label, wrongZone, null));
        Assert.ThrowsExactly<ArgumentException>(() => new ZoneLocalMapping(zone, label, earlier, wrongLabel));
        Assert.ThrowsExactly<ArgumentException>(() => new ZoneLocalMapping(zone, label, later, earlier));
        Assert.ThrowsExactly<ArgumentException>(() => new ZoneLocalMapping(zone, label, earlier, earlier));
        Assert.ThrowsExactly<ArgumentNullException>(() => new ZoneLocalMapping(null!, label, null, null));
        Assert.ThrowsExactly<ArgumentNullException>(() => new ZoneLocalMapping(zone, null!, null, null));
        Assert.ThrowsExactly<ArgumentNullException>(() => new ZonedTemporalValue(null!, earlier.OffsetLabel));
        Assert.ThrowsExactly<ArgumentNullException>(() => new ZonedTemporalValue(zone, null!));
    }

    [TestMethod]
    public void ExactRepresentationEqualityRetainsRulesEvenAtSameInstant()
    {
        var zone = Zone();
        var label = Label(2024, 1, 15, 43200);
        var a = Candidate(zone, label, 3600);
        var b = Candidate(new VersionedZoneId(Rules(DigestB), zone.ZoneId), label, 3600);
        var equal = Candidate(new VersionedZoneId(Rules(DigestA), zone.ZoneId), label, 3600);
        Assert.AreEqual(a, equal);
        Assert.AreNotEqual(a, b);
        Assert.AreEqual(a.Instant, b.Instant);
        Assert.AreEqual(a.OffsetLabel, b.OffsetLabel);
        Assert.AreEqual(new ExactRational(1705316400, 1), a.Instant.EpochSeconds);
    }

    [TestMethod]
    public void ExactZoneProfileAdmitsBoundaryNanosecondsWithoutNarrowingCore()
    {
        var zone = Zone();
        var lower = Label(1, 1, 1, 0);
        var upper = Label(9999, 12, 31, 86399999999999L, 1000000000);
        var min = Candidate(zone, lower, 0);
        var max = Candidate(zone, upper, 0);
        Assert.AreEqual(new ExactRational(-62135596800L, 1), min.Instant.EpochSeconds);
        Assert.AreEqual(new ExactRational(BigInteger.Parse("253402300799999999999", CultureInfo.InvariantCulture), 1000000000), max.Instant.EpochSeconds);
        var oneNs = Candidate(zone, Label(1970, 1, 1, 1, 1000000000), 0);
        Assert.AreEqual(new ExactRational(1, 1000000000), oneNs.Instant.EpochSeconds);
        var negativeNs = Candidate(zone, Label(1969, 12, 31, 86399999999999L, 1000000000), 0);
        Assert.AreEqual(new ExactRational(-1, 1000000000), negativeNs.Instant.EpochSeconds);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Candidate(zone, lower, 1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Candidate(zone, Label(9999, 12, 31, 86399), -1));
        Assert.ThrowsExactly<ArithmeticException>(() => Candidate(zone, Label(1970, 1, 1, 1, 3), 0));
        Assert.ThrowsExactly<ArithmeticException>(() => Candidate(zone, Label(1970, 1, 1, 1, 10000000000L), 0));
        Assert.ThrowsExactly<ArithmeticException>(() => new ZoneLocalMapping(zone, Label(1970, 1, 1, 1, 3), null, null));
        var wide = new OffsetCivilDateTime(lower, new FixedUtcOffset(3600)).ToInstant(TemporalInstant.UniformUnixSecondsScaleId);
        Assert.AreEqual(new ExactRational(-62135600400L, 1), wide.EpochSeconds);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ZonedTemporalValue.RequireInstantProfile(wide));
    }
}
