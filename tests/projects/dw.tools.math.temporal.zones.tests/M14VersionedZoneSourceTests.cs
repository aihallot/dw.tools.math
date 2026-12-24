using System.Security.Cryptography;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NodaTime;

namespace Dw.Tools.Math.Temporal.Zones.Tests;

[TestClass]
public sealed class M14VersionedZoneSourceTests
{
    private static readonly ZoneRulesetIdentity Rules = new("iana-tzdb-nzd", "2026f",
        "b17c31650e9163761b50645b4ab3806649deb24be55c790857fdd004b5611be3");
    private static readonly WindowsZoneMappingIdentity Mapping = new("49", "2021a",
        "03428be03201686ee7fceb73a8eda7c68f1dec81325ab53176fbf6d1c602bb76");
    private static readonly string Wrong = new('a', 64);

    [TestMethod]
    public void OpenRequiresExactPairAndLoadsTheRetainedProviderAsset()
    {
        var opened = VersionedZoneSource.Open(Rules, Mapping);
        Assert.AreEqual(Rules, opened.Ruleset);
        Assert.AreEqual(Mapping, opened.WindowsMapping);
        Assert.AreEqual("65ac20e37ed7c2dcd058588ffa36d50ad26ea22a25eb46c416f7b7a6021867ac",
            Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(typeof(Instant).Assembly.Location))));
        Assert.ThrowsExactly<NotSupportedException>(() => VersionedZoneSource.Open(new(Rules.DatasetId, "2025a", Rules.ContentSha256), Mapping));
        Assert.ThrowsExactly<NotSupportedException>(() => VersionedZoneSource.Open(new(Rules.DatasetId, Rules.Version, Wrong), Mapping));
        Assert.ThrowsExactly<NotSupportedException>(() => VersionedZoneSource.Open(Rules, new("50", Mapping.MappingTzdbVersion, Mapping.ContentSha256)));
        Assert.ThrowsExactly<NotSupportedException>(() => VersionedZoneSource.Open(Rules, new(Mapping.Version, "2026f", Mapping.ContentSha256)));
        Assert.ThrowsExactly<NotSupportedException>(() => VersionedZoneSource.Open(Rules, new(Mapping.Version, Mapping.MappingTzdbVersion, Wrong)));
        Assert.ThrowsExactly<ArgumentNullException>(() => VersionedZoneSource.Open(null!, Mapping));
        Assert.ThrowsExactly<ArgumentNullException>(() => VersionedZoneSource.Open(Rules, null!));
    }

    [TestMethod]
    public void TamperedAndTruncatedDataRefuseBeforeParsing()
    {
        using var stream = typeof(Instant).Assembly.GetManifestResourceStream("NodaTime.TimeZones.Tzdb.nzd")!;
        var bytes = new byte[132773];
        stream.ReadExactly(bytes);
        var opened = VersionedZoneSource.LoadVerified(Rules, Mapping, bytes);
        bytes[0] ^= 1;
        Assert.ThrowsExactly<InvalidDataException>(() => VersionedZoneSource.LoadVerified(Rules, Mapping, bytes));
        Assert.ThrowsExactly<InvalidDataException>(() => VersionedZoneSource.LoadVerified(Rules, Mapping, bytes[..^1]));
        Assert.AreEqual("Asia/Kathmandu", opened.Canonicalize(new(Rules, "Asia/Katmandu")).ZoneId);
    }

    [TestMethod]
    public void CanonicalizationIsExplicitOrdinalAndBoundToTheRuleset()
    {
        var opened = VersionedZoneSource.Open(Rules, Mapping);
        var alias = new VersionedZoneId(Rules, "Asia/Katmandu");
        var canonical = opened.Canonicalize(alias);
        Assert.AreEqual(new VersionedZoneId(Rules, "Asia/Kathmandu"), canonical);
        Assert.AreNotEqual(alias, canonical);
        Assert.AreEqual("Asia/Katmandu", alias.ZoneId);
        Assert.AreEqual(new VersionedZoneId(Rules, "Europe/Brussels"), opened.Canonicalize(new(Rules, "Europe/Brussels")));
        Assert.ThrowsExactly<KeyNotFoundException>(() => opened.Canonicalize(new(Rules, "europe/brussels")));
        Assert.ThrowsExactly<KeyNotFoundException>(() => opened.Canonicalize(new(Rules, "Unknown/Zone")));
        Assert.ThrowsExactly<NotSupportedException>(() => opened.Canonicalize(new(new(Rules.DatasetId, Rules.Version, Wrong), "Europe/Brussels")));
        Assert.ThrowsExactly<ArgumentNullException>(() => opened.Canonicalize(null!));
    }

    [TestMethod]
    public void ExactTerritoryReturnsAllRawCandidatesWithoutFallbackOrCanonicalization()
    {
        var opened = VersionedZoneSource.Open(Rules, Mapping);
        var be = opened.MapWindows(Mapping, "Romance Standard Time", "BE");
        Assert.AreEqual(Rules, be.Ruleset);
        Assert.AreEqual(Mapping, be.Mapping);
        Assert.AreEqual("Romance Standard Time", be.WindowsId);
        Assert.AreEqual("BE", be.Territory);
        CollectionAssert.AreEqual(new[] { "Europe/Brussels" }, be.RawZoneIds.ToArray());
        CollectionAssert.AreEqual(new[] { "Europe/Paris" }, opened.MapWindows(Mapping, "Romance Standard Time", "001").RawZoneIds.ToArray());
        var es = opened.MapWindows(Mapping, "Romance Standard Time", "ES");
        CollectionAssert.AreEqual(new[] { "Europe/Madrid", "Africa/Ceuta" }, es.RawZoneIds.ToArray());
        CollectionAssert.AreEqual(new[] { "Asia/Katmandu" }, opened.MapWindows(Mapping, "Nepal Standard Time", "NP").RawZoneIds.ToArray());
        Assert.ThrowsExactly<NotSupportedException>(() => ((IList<string>)es.RawZoneIds)[0] = "Europe/Paris");
        Assert.ThrowsExactly<KeyNotFoundException>(() => opened.MapWindows(Mapping, "Romance Standard Time", "US"));
        Assert.ThrowsExactly<KeyNotFoundException>(() => opened.MapWindows(Mapping, "romance standard time", "BE"));
        Assert.ThrowsExactly<KeyNotFoundException>(() => opened.MapWindows(Mapping, "Unknown Windows Zone", "001"));
        Assert.ThrowsExactly<NotSupportedException>(() => opened.MapWindows(new(Mapping.Version, Mapping.MappingTzdbVersion, Wrong), "Romance Standard Time", "BE"));
    }

    [TestMethod]
    public void MalformedIdentityAndMappingKeyRefuseAndResultSnapshotsInput()
    {
        var opened = VersionedZoneSource.Open(Rules, Mapping);
        Assert.ThrowsExactly<ArgumentException>(() => new WindowsZoneMappingIdentity(" 49", "2021a", Mapping.ContentSha256));
        Assert.ThrowsExactly<ArgumentException>(() => new WindowsZoneMappingIdentity("49", "", Mapping.ContentSha256));
        Assert.ThrowsExactly<ArgumentException>(() => new WindowsZoneMappingIdentity("49", "2021a", new string('A', 64)));
        foreach (var territory in new[] { "", "be", " BE", "01", "ZZZ" })
            Assert.ThrowsExactly<ArgumentException>(() => opened.MapWindows(Mapping, "Romance Standard Time", territory));
        foreach (var id in new[] { "", " Romance Standard Time", "Romance Standard Time ", "A\nB", new string('x', 256) })
            Assert.ThrowsExactly<ArgumentException>(() => opened.MapWindows(Mapping, id, "BE"));
        Assert.ThrowsExactly<ArgumentNullException>(() => opened.MapWindows(null!, "Romance Standard Time", "BE"));
        Assert.ThrowsExactly<ArgumentNullException>(() => opened.MapWindows(Mapping, null!, "BE"));
        Assert.ThrowsExactly<ArgumentNullException>(() => opened.MapWindows(Mapping, "Romance Standard Time", null!));
        string[] input = ["Europe/Madrid", "Africa/Ceuta"];
        var result = new WindowsZoneMappingResult(Rules, Mapping, "Romance Standard Time", "ES", input);
        input[0] = "Europe/Paris";
        CollectionAssert.AreEqual(new[] { "Europe/Madrid", "Africa/Ceuta" }, result.RawZoneIds.ToArray());
    }
}
