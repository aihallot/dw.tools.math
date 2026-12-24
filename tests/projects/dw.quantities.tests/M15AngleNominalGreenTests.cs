using dw.quantities;
using dw.quantities.standard;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Quantities.Tests;

[TestClass]
public sealed class M15AngleNominalGreenTests
{
    [TestMethod]
    public void ExactAnglesAndScalarsHaveSeparateSignedArithmetic()
    {
        var angle = new PlaneAngle(new ExactRational(-5, 6));
        var scalar = new DimensionlessScalar(new ExactRational(-5, 6));
        PlaneAngle angleSum = angle + new PlaneAngle(new ExactRational(1, 3));
        PlaneAngle angleDifference = angle - new PlaneAngle(new ExactRational(1, 3));
        DimensionlessScalar scalarSum = scalar + new DimensionlessScalar(new ExactRational(1, 3));
        DimensionlessScalar scalarDifference = scalar - new DimensionlessScalar(new ExactRational(1, 3));
        Assert.AreEqual(new PlaneAngle(new ExactRational(-1, 2)), angleSum);
        Assert.AreEqual(new PlaneAngle(new ExactRational(-7, 6)), angleDifference);
        Assert.AreEqual(new DimensionlessScalar(new ExactRational(-1, 2)), scalarSum);
        Assert.AreEqual(new DimensionlessScalar(new ExactRational(-7, 6)), scalarDifference);
        Assert.AreEqual(new Quantity(new ExactRational(-5, 6), new DimensionVector(0, 0, 0, 0, 0, 0, 0, 0)), angle.ToQuantity());
        Assert.AreEqual(angle.ToQuantity(), scalar.ToQuantity());
        Assert.AreNotEqual(typeof(PlaneAngle), typeof(DimensionlessScalar));
        Assert.AreEqual(new ExactRational(20, 1), new PlaneAngle(new ExactRational(20, 1)).BaseValue);
        Console.WriteLine("MATH-RS669-EXACT|sameKindOperations=4|sameDimension=true|distinctTypes=true|noWrap=true|PASS");
    }

    [TestMethod]
    public void ExactDefaultsAndExplicitKindBridgesPreserveBaseMagnitude()
    {
        Assert.AreEqual(new PlaneAngle(ExactRational.Zero), default(PlaneAngle));
        Assert.AreEqual(new DimensionlessScalar(ExactRational.Zero), default(DimensionlessScalar));
        Assert.AreEqual(default(Quantity), default(PlaneAngle).ToQuantity());
        Assert.AreEqual(default(Quantity), default(DimensionlessScalar).ToQuantity());
        var q = new Quantity(new ExactRational(-13, 7), DimensionVector.Scalar);
        Assert.AreEqual(q.Value, PlaneAngle.FromQuantity(q, "plane-angle", "test").BaseValue);
        Assert.AreEqual(q.Value, DimensionlessScalar.FromQuantity(q, "scalar", "test").BaseValue);
        Assert.AreEqual(q, PlaneAngle.FromQuantity(q, "plane-angle", "test").ToQuantity());
        Assert.AreEqual(q, DimensionlessScalar.FromQuantity(q, "scalar", "test").ToQuantity());
        Console.WriteLine("MATH-RS669-DEFAULT|exactTypedZeros=2|explicitBridges=2|PASS");
    }

    [TestMethod]
    public void ExactBridgesRejectWrongDimensionKindAndProvenance()
    {
        var scalar = new Quantity(ExactRational.One, DimensionVector.Scalar);
        var length = new Quantity(ExactRational.One, DimensionVector.LengthDimension);
        Assert.ThrowsExactly<ArgumentException>(() => PlaneAngle.FromQuantity(scalar, "scalar", "test"));
        Assert.ThrowsExactly<ArgumentException>(() => DimensionlessScalar.FromQuantity(scalar, "plane-angle", "test"));
        Assert.ThrowsExactly<ArgumentException>(() => DimensionlessScalar.FromQuantity(scalar, "power-ratio", "test"));
        Assert.ThrowsExactly<ArgumentException>(() => PlaneAngle.FromQuantity(scalar, "unknown", "test"));
        Assert.ThrowsExactly<ArgumentException>(() => PlaneAngle.FromQuantity(length, "plane-angle", "test"));
        Assert.ThrowsExactly<ArgumentException>(() => DimensionlessScalar.FromQuantity(length, "scalar", "test"));
        Assert.ThrowsExactly<ArgumentException>(() => PlaneAngle.FromQuantity(scalar, "plane-angle", " "));
        Assert.ThrowsExactly<ArgumentNullException>(() => DimensionlessScalar.FromQuantity(scalar, "scalar", null!));
        Console.WriteLine("MATH-RS669-BRIDGE-REFUSAL|kind=4|dimensions=2|provenance=2|PASS");
    }

    [TestMethod]
    public void ExistingRadianAndMilliradianDeclarationsStayExact()
    {
        var catalogue = ExactLinearUnitCatalog.SiV1;
        Assert.IsTrue(catalogue.TryGetById("si.milliradian", out var entry));
        Assert.IsNotNull(entry);
        Assert.AreEqual("plane-angle", entry.QuantityKind);
        var baseValue = entry.Definition.ToBase(new ExactRational(250, 1));
        var q = new Quantity(baseValue, entry.Definition.Dimension);
        var angle = PlaneAngle.FromQuantity(q, entry.QuantityKind, entry.Provenance);
        Assert.AreEqual(new ExactRational(1, 4), angle.BaseValue);
        Assert.AreEqual(new ExactRational(250, 1), entry.Definition.FromBase(angle.BaseValue));
        Assert.AreEqual(new ExactRational(1, 4),
            catalogue.Convert(new ExactRational(250, 1), "si.milliradian", "si.radian"));
        Assert.ThrowsExactly<ArgumentException>(() => DimensionlessScalar.FromQuantity(q, entry.QuantityKind, entry.Provenance));
        Assert.IsFalse(catalogue.TryGetById("angle.degree", out _));
        Console.WriteLine("MATH-RS669-EXACT-CATALOGUE|milliradian=250|radian=1/4|degreeNotExact=true|PASS");
    }

    [TestMethod]
    public void ApproximateAnglesDelegateExplicitPolicyAndConversions()
    {
        var angle = ApproximatePlaneAngle64.FromUnit(180d, "angle.degree");
        Assert.AreEqual(3.141592653589793d, angle.Radians, 1e-14);
        Assert.AreEqual("math.approximate-unit64", angle.CatalogId);
        Assert.AreEqual("2026-12-approximate-v1", angle.CatalogVersion);
        Assert.AreEqual("math.binary64-bounded-unit-v1", angle.PolicyId);
        Assert.IsFalse(angle.ErrorBoundGuaranteed);
        var result = angle.ToUnit("angle.turn");
        Assert.AreEqual(0.5d, result.Value, 1e-14);
        Assert.AreEqual(angle.CatalogId, result.CatalogId);
        Assert.AreEqual(angle.CatalogVersion, result.CatalogVersion);
        Assert.AreEqual(angle.PolicyId, result.PolicyId);
        Assert.AreEqual("si.radian", result.SourceId);
        Assert.AreEqual("angle.turn", result.TargetId);
        Assert.AreEqual("plane-angle", result.QuantityKind);
        Assert.IsFalse(result.ErrorBoundGuaranteed);
        var negative = ApproximatePlaneAngle64.FromUnit(-0.25d, "angle.turn");
        Assert.AreEqual(-1.5707963267948966d, negative.Radians, 1e-14);
        Assert.AreEqual(-90d, negative.ToUnit("angle.degree").Value, 1e-12);
        Assert.AreNotEqual(typeof(PlaneAngle), typeof(ApproximatePlaneAngle64));
        Console.WriteLine("MATH-RS669-APPROX|degrees=180|turn=0.5|signedControl=true|explicitPolicy=true|certifiedErrorBound=false|PASS");
    }

    [TestMethod]
    public void ApproximateDefaultAndIdentityDomainAreExplicit()
    {
        var zero = default(ApproximatePlaneAngle64);
        Assert.AreEqual(0d, zero.Radians);
        Assert.AreEqual(zero, ApproximatePlaneAngle64.FromUnit(0d, "angle.turn"));
        Assert.AreEqual(0d, zero.ToUnit("angle.degree").Value);
        foreach (var value in new[] { -1e6, -1e-100, 1e-100, 1e6 })
        {
            var angle = ApproximatePlaneAngle64.FromUnit(value, "si.radian");
            Assert.AreEqual(value, angle.Radians);
            Assert.AreEqual(value, angle.ToUnit("si.radian").Value);
        }
        Console.WriteLine("MATH-RS669-APPROX-DEFAULT|validZero=true|inclusiveIdentityEndpoints=4|PASS");
    }

    [TestMethod]
    public void ApproximateDomainRefusesNonfiniteAndInvalidInputOrOutput()
    {
        foreach (var value in new[] { double.NaN, double.PositiveInfinity, double.NegativeInfinity,
                     Math.BitIncrement(1e6), Math.BitDecrement(1e-100) })
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ApproximatePlaneAngle64.FromUnit(value, "si.radian"));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ApproximatePlaneAngle64.FromUnit(1e6, "angle.turn"));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ApproximatePlaneAngle64.FromUnit(1e-100, "angle.degree"));
        var large = ApproximatePlaneAngle64.FromUnit(1e6, "si.radian");
        var tiny = ApproximatePlaneAngle64.FromUnit(1e-100, "si.radian");
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => large.ToUnit("angle.degree"));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => tiny.ToUnit("angle.turn"));
        Console.WriteLine("MATH-RS669-APPROX-DOMAIN|invalidInputs=5|invalidOutputs=4|PASS");
    }

    [TestMethod]
    public void ApproximateSelectorsAndRatioKindsCannotMasqueradeAsAngles()
    {
        Assert.ThrowsExactly<ArgumentException>(() => ApproximatePlaneAngle64.FromUnit(1d, "ratio.power"));
        Assert.ThrowsExactly<ArgumentException>(() => ApproximatePlaneAngle64.FromUnit(1d, "ratio.amplitude"));
        Assert.ThrowsExactly<ArgumentException>(() => default(ApproximatePlaneAngle64).ToUnit("log.power-decibel"));
        Assert.ThrowsExactly<KeyNotFoundException>(() => ApproximatePlaneAngle64.FromUnit(1d, "rad"));
        Assert.ThrowsExactly<KeyNotFoundException>(() => ApproximatePlaneAngle64.FromUnit(1d, "SI.RADIAN"));
        Assert.ThrowsExactly<KeyNotFoundException>(() => default(ApproximatePlaneAngle64).ToUnit("si.milliradian"));
        Console.WriteLine("MATH-RS669-APPROX-SELECTOR|kindRefusals=3|identityRefusals=3|PASS");
    }
}
