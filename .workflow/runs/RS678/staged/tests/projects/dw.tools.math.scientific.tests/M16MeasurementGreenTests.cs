using System.Numerics;
using System.Reflection;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

[TestClass]
public sealed class M16MeasurementGreenTests
{
    private static Quantity Length(long n, long d = 1) =>
        new(new ExactRational(n, d), DimensionVector.LengthDimension);

    [TestMethod]
    public void RetainsSignedExactValueUncertaintyAndDeclaredMetadata()
    {
        var measurement = new QuantityWithStandardUncertainty(Length(-13, 7), Length(2, 9),
            "Length.sensor_1", " caller source ");
        Assert.AreEqual(Length(-13, 7), measurement.Value);
        Assert.AreEqual(Length(2, 9), measurement.StandardUncertainty);
        Assert.AreEqual("Length.sensor_1", measurement.QuantityKind);
        Assert.AreEqual(" caller source ", measurement.Provenance);
        Console.WriteLine("MATH-RS678-EXACT|signed=true|metadataRetained=true|PASS");
    }

    [TestMethod]
    public void AdmitsZeroValueAndDeclaredZeroUncertainty()
    {
        var measurement = new QuantityWithStandardUncertainty(Length(0), Length(0), "length", "declared");
        Assert.AreEqual(Length(0), measurement.Value);
        Assert.AreEqual(Length(0), measurement.StandardUncertainty);
        var nonzero = new QuantityWithStandardUncertainty(Length(7), Length(0), "length", "declared");
        Assert.AreEqual(Length(7), nonzero.Value);
        Assert.AreEqual(Length(0), nonzero.StandardUncertainty);
    }

    [TestMethod]
    public void UsesExplicitExistingVoltageBridgeWithoutInferringKind()
    {
        var voltage = new Voltage(new ExactRational(-7, 3));
        var magnitude = voltage.ToQuantity();
        var uncertainty = new Quantity(new ExactRational(1, 25), new DimensionVector(2, 1, -3, -1, 0, 0, 0));
        var measurement = new QuantityWithStandardUncertainty(magnitude, uncertainty, "voltage", "test source");
        Assert.AreEqual(voltage, Voltage.FromQuantity(measurement.Value, measurement.QuantityKind, measurement.Provenance));
        Assert.AreEqual(new ExactRational(1, 25), measurement.StandardUncertainty.Value);
    }

    [TestMethod]
    public void EqualDimensionsDoNotCollapseDeclaredKinds()
    {
        var dimension = new DimensionVector(2, 1, -2, 0, 0, 0, 0);
        var magnitude = new Quantity(new ExactRational(3, 2), dimension);
        var uncertainty = new Quantity(new ExactRational(1, 10), dimension);
        var energy = new QuantityWithStandardUncertainty(magnitude, uncertainty, "energy", "fixture");
        var torque = new QuantityWithStandardUncertainty(magnitude, uncertainty, "torque", "fixture");
        Assert.AreEqual(energy.Value, torque.Value);
        Assert.AreEqual(energy.StandardUncertainty, torque.StandardUncertainty);
        Assert.AreNotEqual(energy.QuantityKind, torque.QuantityKind);
        Console.WriteLine("MATH-RS678-KIND|equalDimensionKindsRemainDistinct=true|PASS");
    }

    [TestMethod]
    public void RejectsMismatchedDimensionEvenForZeroAndNegativeUncertainty()
    {
        var scalarZero = new Quantity(ExactRational.Zero, DimensionVector.Scalar);
        var time = new Quantity(ExactRational.One, DimensionVector.TimeDimension);
        Assert.ThrowsExactly<ArgumentException>(() =>
            new QuantityWithStandardUncertainty(Length(1), scalarZero, "length", "test"));
        Assert.ThrowsExactly<ArgumentException>(() =>
            new QuantityWithStandardUncertainty(Length(1), time, "length", "test"));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            new QuantityWithStandardUncertainty(Length(1), Length(-1, 2), "length", "test"));
    }

    [TestMethod]
    public void EnforcesOrdinalAsciiKindGrammarAndLength()
    {
        Assert.ThrowsExactly<ArgumentNullException>(() =>
            new QuantityWithStandardUncertainty(Length(1), Length(0), null!, "test"));
        foreach (var kind in new[] { "", " ", "length space", "length/slash", "longueur-é", new string('a', 129) })
            Assert.ThrowsExactly<ArgumentException>(() =>
                new QuantityWithStandardUncertainty(Length(1), Length(0), kind, "test"));
        var longest = new string('A', 128);
        var measurement = new QuantityWithStandardUncertainty(Length(1), Length(0), longest, "test");
        Assert.AreEqual(longest, measurement.QuantityKind);
    }

    [TestMethod]
    public void EnforcesBoundedNonblankProvenanceWithoutNormalizing()
    {
        Assert.ThrowsExactly<ArgumentNullException>(() =>
            new QuantityWithStandardUncertainty(Length(1), Length(0), "length", null!));
        foreach (var provenance in new[] { "", " \t", new string('p', 1025) })
            Assert.ThrowsExactly<ArgumentException>(() =>
                new QuantityWithStandardUncertainty(Length(1), Length(0), "length", provenance));
        var longest = new string('p', 1024);
        var measurement = new QuantityWithStandardUncertainty(Length(1), Length(0), "length", longest);
        Assert.AreEqual(longest, measurement.Provenance);
    }

    [TestMethod]
    public void RejectsUntaggedPureTemperatureButAdmitsCompoundTemperature()
    {
        var kelvin = new Quantity(new ExactRational(27315, 100), DimensionVector.TemperatureDimension);
        var delta = new Quantity(ExactRational.One, DimensionVector.TemperatureDimension);
        Assert.ThrowsExactly<ArgumentException>(() =>
            new QuantityWithStandardUncertainty(kelvin, delta, "temperature", "test"));
        var dimension = new DimensionVector(2, 1, -2, 0, -1, 0, 0);
        var magnitude = new Quantity(new ExactRational(3, 2), dimension);
        var uncertainty = new Quantity(new ExactRational(1, 10), dimension);
        var measurement = new QuantityWithStandardUncertainty(magnitude, uncertainty, "heat-capacity", "test");
        Assert.AreEqual(magnitude, measurement.Value);
        Assert.AreEqual(uncertainty, measurement.StandardUncertainty);
    }

    [TestMethod]
    public void BoundsEveryDimensionExponentIndependently()
    {
        var edge = new DimensionVector(-32, 32, -32, 32, -32, 32, -32, 32);
        var value = new Quantity(ExactRational.One, edge);
        var uncertainty = new Quantity(ExactRational.Zero, edge);
        var admitted = new QuantityWithStandardUncertainty(value, uncertainty, "compound", "test");
        Assert.AreEqual(edge, admitted.Value.Dimension);
        foreach (var dimension in new[]
        {
            edge with { Length = -33 }, edge with { Mass = 33 },
            edge with { Time = -33 }, edge with { ElectricCurrent = 33 },
            edge with { Temperature = -33 }, edge with { AmountOfSubstance = 33 },
            edge with { LuminousIntensity = -33 }, edge with { Information = 33 }
        })
        {
            var outside = new Quantity(ExactRational.One, dimension);
            var zero = new Quantity(ExactRational.Zero, dimension);
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
                new QuantityWithStandardUncertainty(outside, zero, "compound", "test"));
        }
    }

    [TestMethod]
    public void BoundsNormalizedNumeratorMagnitudeAndDenominatorForBothOperands()
    {
        var edge = BigInteger.One << 4095;
        var outside = BigInteger.One << 4096;
        Quantity Scalar(BigInteger n, BigInteger d) => new(new ExactRational(n, d), DimensionVector.Scalar);
        var signed = Scalar(-edge, BigInteger.One);
        var small = Scalar(BigInteger.One, edge);
        var admitted = new QuantityWithStandardUncertainty(signed, small, "scalar", "test");
        Assert.AreEqual(signed, admitted.Value);
        Assert.AreEqual(small, admitted.StandardUncertainty);
        var zero = Scalar(BigInteger.Zero, BigInteger.One);
        foreach (var operand in new[]
        {
            Scalar(outside, BigInteger.One), Scalar(-outside, BigInteger.One), Scalar(BigInteger.One, outside)
        })
            Assert.ThrowsExactly<ArithmeticException>(() =>
                new QuantityWithStandardUncertainty(operand, zero, "scalar", "test"));
        foreach (var operand in new[] { Scalar(outside, BigInteger.One), Scalar(BigInteger.One, outside) })
            Assert.ThrowsExactly<ArithmeticException>(() =>
                new QuantityWithStandardUncertainty(zero, operand, "scalar", "test"));
        Console.WriteLine("MATH-RS678-BUDGET|normalizedBits=4096|bothOperands=true|PASS");
    }

    [TestMethod]
    public void ExposesOnlyExplicitImmutableMeasurementShape()
    {
        var type = typeof(QuantityWithStandardUncertainty);
        Assert.IsTrue(type.IsSealed);
        Assert.IsFalse(type.IsValueType);
        var properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);
        CollectionAssert.AreEqual(new[] { "Provenance", "QuantityKind", "StandardUncertainty", "Value" },
            properties.Select(p => p.Name).Order(StringComparer.Ordinal).ToArray());
        Assert.IsFalse(properties.Any(p => p.SetMethod is not null));
        CollectionAssert.AreEqual(new[] { typeof(Quantity), typeof(Quantity), typeof(string), typeof(string) },
            type.GetConstructors().Single().GetParameters().Select(p => p.ParameterType).ToArray());
        Assert.IsFalse(type.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly)
            .Any(m => m.Name.StartsWith("op_", StringComparison.Ordinal)));
        Console.WriteLine("MATH-RS678-SHAPE|sealedReference=true|immutable=true|implicitConversions=false|PASS");
    }
}
