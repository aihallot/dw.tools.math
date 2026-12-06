using System.Text;
using dw.quantities;
using dw.quantities.standard;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Quantities.Tests;

[TestClass]
public sealed class M15ApproximateCatalogGreenTests
{
    // Test thresholds, not a certified provider error bound. Use the existing
    // exact comparison of represented binary64 values against decimal oracles.
    private static readonly ApproximationTolerance AngleAndLevelTolerance = new(
        ExactRational.ParseInvariantDecimal("0.000000000001"),
        ExactRational.ParseInvariantDecimal("0.0000000000002"));
    private static readonly ApproximationTolerance RelativeTolerance = new(
        ExactRational.Zero, ExactRational.ParseInvariantDecimal("0.0000000000002"));

    [TestMethod]
    public void RosterRetainsExplicitKindTransformAndReference()
    {
        var catalog = ApproximateUnitCatalog64.V1;
        Assert.AreEqual("math.approximate-unit64", catalog.CatalogId);
        Assert.AreEqual("2026-12-approximate-v1", catalog.Version);
        Assert.AreEqual("math.binary64-bounded-unit-v1", catalog.PolicyId);
        var rows = new (string Id, string Symbol, string Kind, string Transform, string Reference, string Provenance)[]
        {
            ("si.radian","rad","plane-angle","binary64-linear","none","math.rs661.angle"),
            ("angle.degree","deg","plane-angle","binary64-pi-scale","none","math.rs661.angle"),
            ("angle.turn","turn","plane-angle","binary64-pi-scale","none","math.rs661.angle"),
            ("ratio.power","ratio","power-ratio","normalized-ratio","normalized-reference-unity","math.rs661.relative-log"),
            ("log.power-decibel","dB","power-ratio","log10-power","normalized-reference-unity","math.rs661.relative-log"),
            ("ratio.amplitude","ratio","amplitude-ratio","normalized-ratio","normalized-reference-unity","math.rs661.relative-log"),
            ("log.amplitude-decibel","dB","amplitude-ratio","log10-amplitude","normalized-reference-unity","math.rs661.relative-log")
        };
        Assert.AreEqual(rows.Length, catalog.Entries.Length);
        Assert.AreEqual(rows.Length, catalog.Entries.Select(e => e.Id).Distinct(StringComparer.Ordinal).Count());
        foreach (var row in rows)
        {
            Assert.IsTrue(catalog.TryGetById(row.Id, out var entry), row.Id);
            Assert.IsNotNull(entry);
            Assert.AreEqual(row.Id, entry.Id);
            Assert.AreEqual(row.Symbol, entry.Symbol);
            Assert.AreEqual(row.Kind, entry.QuantityKind);
            Assert.AreEqual(row.Transform, entry.Transform);
            Assert.AreEqual(row.Reference, entry.ReferenceConvention);
            Assert.AreEqual(row.Provenance, entry.Provenance);
            Assert.AreEqual(new DimensionVector(0,0,0,0,0,0,0,0), entry.Dimension);
        }
        Console.WriteLine("MATH-RS661-ROSTER|entries=7|distinctIds=7|kinds=3|referenceExplicit=true|PASS");
    }

    [TestMethod]
    public void AngleGoldenConversionsAndInversesRemainApproximate()
    {
        var catalog = ApproximateUnitCatalog64.V1;
        var rows = new (double Input, string InputText, string Source, string Target, string Expected)[]
        {
            (180d,"180","angle.degree","si.radian","3.141592653589793238462643383279"),
            (90d,"90","angle.degree","si.radian","1.570796326794896619231321691640"),
            (-30d,"-30","angle.degree","si.radian","-0.523598775598298873077107230547"),
            (1d,"1","angle.turn","si.radian","6.283185307179586476925286766559"),
            (0.25d,"0.25","angle.turn","angle.degree","90"),
            (720d,"720","angle.degree","angle.turn","2"),
            (1d,"1","si.radian","angle.degree","57.295779513082320876798154814105"),
            (0d,"0","si.radian","angle.degree","0")
        };
        foreach (var row in rows)
        {
            var result = catalog.Convert(row.Input, row.Source, row.Target);
            CheckResult(result, row.Source, row.Target, "plane-angle");
            Near(row.Expected, result.Value, AngleAndLevelTolerance);
            Near(row.InputText, catalog.Convert(result.Value, row.Target, row.Source).Value, AngleAndLevelTolerance);
        }
        var tiny = catalog.Convert(1e-90, "si.radian", "angle.degree");
        Near("0.00000000000000000000000000000000000000000000000000000000000000000000000000000000000000005729577951308232",
            tiny.Value, RelativeTolerance);
        Assert.IsTrue(tiny.Value > 0d);
        Console.WriteLine("MATH-RS661-ANGLE|golden=8|inverse=8|tinyRelative=true|noWrap=true|PASS");
    }

    [TestMethod]
    public void PowerDecibelsUseTenLogarithmOfNormalizedRatio()
    {
        CheckLogRows("ratio.power", "log.power-decibel", "power-ratio",
            [
                (1d,"1","0"), (10d,"10","10"), (100d,"100","20"),
                (0.1d,"0.1","-10"), (2d,"2","3.010299956639811952137388947245"),
                (1e-12,"0.000000000001","-120"), (1e12,"1000000000000","120")
            ]);
        Console.WriteLine("MATH-RS661-POWER|golden=7|inverse=7|relativeReferenceUnity=true|PASS");
    }

    [TestMethod]
    public void AmplitudeDecibelsUseTwentyLogarithmOfNormalizedRatio()
    {
        CheckLogRows("ratio.amplitude", "log.amplitude-decibel", "amplitude-ratio",
            [
                (1d,"1","0"), (10d,"10","20"), (100d,"100","40"),
                (0.1d,"0.1","-20"), (2d,"2","6.020599913279623904274777894490"),
                (1e-12,"0.000000000001","-240"), (1e12,"1000000000000","240")
            ]);
        Console.WriteLine("MATH-RS661-AMPLITUDE|golden=7|inverse=7|relativeReferenceUnity=true|PASS");
    }

    [TestMethod]
    public void EqualDimensionsDoNotAuthorizeOtherKindsOrReferenceLevels()
    {
        var catalog = ApproximateUnitCatalog64.V1;
        foreach (var row in new (string Source, string Target)[]
        {
            ("ratio.power","ratio.amplitude"),
            ("log.power-decibel","log.amplitude-decibel"),
            ("ratio.power","log.amplitude-decibel"),
            ("si.radian","ratio.power")
        })
        {
            Assert.ThrowsExactly<ArgumentException>(() => catalog.Convert(1d, row.Source, row.Target));
            Assert.ThrowsExactly<ArgumentException>(() => catalog.Convert(1d, row.Target, row.Source));
        }
        foreach (var id in new[] { "rad", "deg", "dB", "ratio", "dBm", "dBV", "LOG.POWER-DECIBEL", "si.metre" })
            Assert.IsFalse(catalog.TryGetById(id, out _), id);
        Assert.ThrowsExactly<KeyNotFoundException>(() => catalog.Convert(1d, "dB", "ratio.power"));
        Assert.ThrowsExactly<KeyNotFoundException>(() => catalog.Convert(1d, "ratio.power", "dBm"));
        Console.WriteLine("MATH-RS661-KIND|crossKindRefusals=8|lookupRefusals=8|missingConversionRefusals=2|PASS");
    }

    [TestMethod]
    public void DomainChecksRejectNonFiniteZeroRatiosAndOutsidePolicy()
    {
        var catalog = ApproximateUnitCatalog64.V1;
        foreach (var id in new[] { "ratio.power", "ratio.amplitude" })
            foreach (var value in new[] { 0d, -1d, double.NaN, double.PositiveInfinity, double.NegativeInfinity, 1e-13, 1e13 })
                Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => catalog.Convert(value, id, id), id);
        foreach (var value in new[] { double.NaN, double.PositiveInfinity, double.NegativeInfinity, 1e7, -1e7, double.Epsilon })
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => catalog.Convert(value, "si.radian", "si.radian"));
        foreach (var value in new[] { -121d, 121d })
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => catalog.Convert(value, "log.power-decibel", "ratio.power"));
        foreach (var value in new[] { -241d, 241d })
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => catalog.Convert(value, "log.amplitude-decibel", "ratio.amplitude"));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => catalog.Convert(1e6, "angle.turn", "angle.degree"));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => catalog.Convert(1e-100, "si.radian", "angle.turn"));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => catalog.TryGetById(new string('a',129), out _));
        var identity = catalog.Convert(1e6, "angle.degree", "angle.degree");
        Assert.AreEqual(1000000d, identity.Value);
        Assert.IsFalse(identity.ErrorBoundGuaranteed);
        Console.WriteLine("MATH-RS661-DOMAIN|ratioRefusals=14|angleRefusals=6|levelRefusals=4|outputRefusals=2|oversizeIdRefusals=1|PASS");
    }

    [TestMethod]
    public void ExistingExactCataloguesAndWireDoNotEnrolApproximateUnits()
    {
        var exact = ExactLinearUnitCatalog.SiV1;
        Assert.AreEqual(11, exact.Entries.Length);
        Assert.AreEqual(371, ExactPrefixUnitCatalog.V1.Entries.Length);
        Assert.AreEqual(29, ExactImperialUnitCatalog.V1.Entries.Length);
        Assert.AreEqual(4, ExactTemperatureUnitCatalog.V1.Units.Length);
        Assert.AreEqual(14, StandardUnitCatalog.All.Length);
        Assert.AreEqual(58, InheritedStandardUnitCatalog.All.Length);
        Assert.AreEqual(6, ElectrochemicalUnitProfile.All.Length);
        Assert.IsFalse(exact.TryGetById("angle.degree", out _));
        Assert.IsFalse(exact.TryGetById("log.power-decibel", out _));
        Assert.AreEqual(new ExactRational(1,4),
            exact.Convert(new ExactRational(250,1), "si.milliradian", "si.radian"));
        var catalog = ApproximateUnitCatalog64.V1;
        var candidate = new ExactQuantityWireValue(
            new Quantity(ExactRational.One, DimensionVector.Scalar),
            catalog.CatalogId, catalog.Version, "si", "si.radian", "unknown");
        Assert.ThrowsExactly<ArgumentException>(() => ExactQuantityWireCodec.Encode(candidate));
        const string wire = """
            {"version":"math-quantity/1","base":{"version":"math-rational/1","numerator":"1","denominator":"1"},"dimensions":[0,0,0,0,0,0,0,0],"catalogue":"math.approximate-unit64","catalogueVersion":"2026-12-approximate-v1","profile":"si","unit":"si.radian","kind":"unknown"}
            """;
        Assert.ThrowsExactly<FormatException>(() => ExactQuantityWireCodec.Decode(Encoding.UTF8.GetBytes(wire)));
        Console.WriteLine("MATH-RS661-SEPARATION|historicalIds=78|exactSnapshotsUnchanged=true|wireRefusals=2|PASS");
    }

    private static void CheckLogRows(string ratioId, string levelId, string kind,
        (double Input, string InputText, string Expected)[] rows)
    {
        var catalog = ApproximateUnitCatalog64.V1;
        foreach (var row in rows)
        {
            var result = catalog.Convert(row.Input, ratioId, levelId);
            CheckResult(result, ratioId, levelId, kind);
            Near(row.Expected, result.Value, AngleAndLevelTolerance);
            var inverse = catalog.Convert(result.Value, levelId, ratioId);
            CheckResult(inverse, levelId, ratioId, kind);
            Near(row.InputText, inverse.Value, RelativeTolerance);
        }
    }

    private static void CheckResult(ApproximateUnitConversion64 result, string source, string target, string kind)
    {
        Assert.IsTrue(double.IsFinite(result.Value));
        Assert.AreEqual("math.approximate-unit64", result.CatalogId);
        Assert.AreEqual("2026-12-approximate-v1", result.CatalogVersion);
        Assert.AreEqual("math.binary64-bounded-unit-v1", result.PolicyId);
        Assert.AreEqual(source, result.SourceId);
        Assert.AreEqual(target, result.TargetId);
        Assert.AreEqual(kind, result.QuantityKind);
        Assert.IsFalse(result.ErrorBoundGuaranteed);
    }

    private static void Near(string expected, double observed, ApproximationTolerance tolerance)
    {
        Assert.IsTrue(double.IsFinite(observed));
        var oracle = ExactRational.ParseInvariantDecimal(expected);
        var represented = ExactBinaryNumber.FromDouble(observed);
        Assert.IsTrue(ApproximateEquivalence.AreEquivalent(oracle, represented, tolerance),
            "Expected " + expected + ", observed " + represented.ToFractionString());
    }
}
