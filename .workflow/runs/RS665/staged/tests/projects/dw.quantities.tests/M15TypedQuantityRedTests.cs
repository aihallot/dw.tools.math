using System.Reflection;
using dw.quantities;
using dw.quantities.standard;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Quantities.Tests;

/// <summary>RED: observe the existing kernel, not disposable typed stand-ins.</summary>
[TestClass]
public sealed class M15TypedQuantityRedTests
{
    [TestMethod]
    public void ObserveMissingNominalCoreAndLegacyQuantityShape()
    {
        var core = typeof(Quantity).Assembly;
        foreach (var name in new[] { "Resistance", "ElectricCurrent", "Voltage", "Energy", "Torque" })
        {
            Assert.IsNull(core.GetType("dw.quantities." + name, throwOnError: false, ignoreCase: false),
                "Expected missing nominal contract: " + name);
        }
        var properties = typeof(Quantity).GetProperties(
            BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);
        CollectionAssert.AreEqual(new[] { "Dimension", "Value" },
            properties.Select(property => property.Name).Order(StringComparer.Ordinal).ToArray());
        Assert.AreEqual(typeof(ExactRational), properties.Single(p => p.Name == "Value").PropertyType);
        Assert.AreEqual(typeof(DimensionVector), properties.Single(p => p.Name == "Dimension").PropertyType);
        Console.WriteLine("MATH-RS665-TYPED-API|absentNominalTypes=5|legacyMagnitude=exact-rational|legacyKind=false|PASS");
    }

    [TestMethod]
    public void ObserveExactDynamicOhmLawAndBothInverseControls()
    {
        var resistanceDimension = new DimensionVector(2, 1, -3, -2, 0, 0, 0, 0);
        var currentDimension = new DimensionVector(0, 0, 0, 1, 0, 0, 0, 0);
        var voltageDimension = new DimensionVector(2, 1, -3, -1, 0, 0, 0, 0);
        Assert.AreEqual(resistanceDimension, ElectrochemicalUnitProfile.Ohm.Dimension);
        Assert.AreEqual(currentDimension, ElectrochemicalUnitProfile.Ampere.Dimension);
        Assert.AreEqual(voltageDimension, ElectrochemicalUnitProfile.Volt.Dimension);
        var resistance = BaseQuantity(new ExactRational(3, 2), ElectrochemicalUnitProfile.Ohm);
        var current = BaseQuantity(new ExactRational(4, 3), ElectrochemicalUnitProfile.Ampere);
        var expected = new Quantity(new ExactRational(2, 1), voltageDimension);
        Assert.AreEqual(expected, resistance.Multiply(current));
        Assert.AreEqual(expected, current.Multiply(resistance));
        Assert.AreEqual(current, expected.Divide(resistance));
        Assert.AreEqual(resistance, expected.Divide(current));
        Assert.ThrowsExactly<DivideByZeroException>(() =>
            expected.Divide(new Quantity(ExactRational.Zero, resistanceDimension)));
        Assert.ThrowsExactly<DivideByZeroException>(() =>
            expected.Divide(new Quantity(ExactRational.Zero, currentDimension)));
        Console.WriteLine("MATH-RS665-OHM|resistance=3/2|current=4/3|voltage=2|inverseControls=2|zeroRefusals=2|PASS");
    }

    [TestMethod]
    public void ObserveExplicitCatalogueKindAndLegacyEqualDimensionAddition()
    {
        Assert.IsTrue(ExactPrefixUnitCatalog.TryGetPrefixed("si.ohm", "k", out var kiloohm));
        Assert.IsNotNull(kiloohm);
        Assert.IsTrue(ExactPrefixUnitCatalog.TryGetPrefixed("si.ampere", "m", out var milliampere));
        Assert.IsNotNull(milliampere);
        Assert.AreEqual("si.kiloohm", kiloohm.Definition.Id);
        Assert.AreEqual("si.milliampere", milliampere.Definition.Id);
        Assert.AreEqual("resistance", kiloohm.QuantityKind);
        Assert.AreEqual("electric-current", milliampere.QuantityKind);
        Assert.AreEqual(new DimensionVector(2, 1, -3, -2, 0, 0, 0, 0), kiloohm.Definition.Dimension);
        Assert.AreEqual(new DimensionVector(0, 0, 0, 1, 0, 0, 0, 0), milliampere.Definition.Dimension);
        var resistance = BaseQuantity(new ExactRational(2, 1), kiloohm.Definition);
        var current = BaseQuantity(new ExactRational(3, 1), milliampere.Definition);
        Assert.AreEqual(new ExactRational(2000, 1), resistance.Value);
        Assert.AreEqual(new ExactRational(3, 1000), current.Value);
        var voltage = resistance.Multiply(current);
        Assert.AreEqual(new Quantity(new ExactRational(6, 1),
            new DimensionVector(2, 1, -3, -1, 0, 0, 0, 0)), voltage);
        Assert.AreEqual(new ExactRational(6, 1), ElectrochemicalUnitProfile.Volt.FromBase(voltage.Value));

        Assert.IsTrue(ExactLinearUnitCatalog.SiV1.TryGetById("si.joule", out var joule));
        Assert.IsNotNull(joule);
        Assert.AreEqual("energy", joule.QuantityKind);
        var sharedDimension = new DimensionVector(2, 1, -2, 0, 0, 0, 0, 0);
        Assert.AreEqual(sharedDimension, joule.Definition.Dimension);
        var energy = BaseQuantity(new ExactRational(2, 1), joule.Definition);
        // Torque is a contextual test label; the legacy value does not carry kind provenance.
        var torqueContext = new Quantity(new ExactRational(3, 1), sharedDimension);
        Assert.IsTrue(energy.TryAdd(torqueContext, out var sum));
        Assert.AreEqual(new Quantity(new ExactRational(5, 1), sharedDimension), sum);
        Assert.AreEqual(energy, new Quantity(new ExactRational(2, 1), sharedDimension));
        Console.WriteLine("MATH-RS665-KIND|kiloohm=2000|milliampere=3/1000|voltage=6|energyTorqueLegacySum=5|kindAwareAdmission=false|PASS");
    }

    [TestMethod]
    public void ObserveExactDecimalBinaryAndExplicitApproximateAngleContracts()
    {
        var decimalExact = ExactRational.ParseInvariantDecimal("0.1");
        var binaryExact = ExactBinaryNumber.FromDouble(0.1d);
        Assert.AreEqual(new ExactRational(1, 10), decimalExact);
        Assert.AreEqual(new ExactRational(3602879701896397L, 36028797018963968L), binaryExact);
        Assert.AreNotEqual(decimalExact, binaryExact);
        var result = ApproximateUnitCatalog64.V1.Convert(180d, "angle.degree", "si.radian");
        Assert.AreEqual(3.141592653589793d, result.Value, 1e-14);
        Assert.AreEqual("math.approximate-unit64", result.CatalogId);
        Assert.AreEqual("2026-12-approximate-v1", result.CatalogVersion);
        Assert.AreEqual("angle.degree", result.SourceId);
        Assert.AreEqual("si.radian", result.TargetId);
        Assert.AreEqual("plane-angle", result.QuantityKind);
        Assert.AreEqual("math.binary64-bounded-unit-v1", result.PolicyId);
        Assert.IsFalse(result.ErrorBoundGuaranteed);
        Assert.AreEqual(typeof(double), typeof(ApproximateUnitConversion64)
            .GetProperty(nameof(ApproximateUnitConversion64.Value))?.PropertyType);
        Console.WriteLine("MATH-RS665-NUMERIC|decimal=1/10|binary64=3602879701896397/36028797018963968|approximateAnglePolicy=math.binary64-bounded-unit-v1|certifiedErrorBound=false|PASS");
    }

    [TestMethod]
    public void ObserveLegacyDefaultRationalAndDynamicQuantity()
    {
        var rational = default(ExactRational);
        Assert.AreEqual(new ExactRational(0, 1), rational);
        Assert.AreEqual("0", rational.ToFractionString());
        var quantity = default(Quantity);
        Assert.AreEqual(new Quantity(ExactRational.Zero, DimensionVector.Scalar), quantity);
        var scalar = new Quantity(new ExactRational(7, 3), DimensionVector.Scalar);
        Assert.IsTrue(quantity.TryAdd(scalar, out var sum));
        Assert.AreEqual(scalar, sum);
        Assert.IsFalse(quantity.TryAdd(new Quantity(ExactRational.Zero,
            new DimensionVector(2, 1, -3, -2, 0, 0, 0, 0)), out var refused));
        Assert.AreEqual(default(Quantity), refused);
        Console.WriteLine("MATH-RS665-DEFAULT|rational=0/1|dynamic=scalar-zero|typedDefaultAdmitted=false|PASS");
    }

    private static Quantity BaseQuantity(ExactRational value, UnitDefinition unit) =>
        new(unit.ToBase(value), unit.Dimension);
}
