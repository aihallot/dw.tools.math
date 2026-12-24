using System.Numerics;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

[TestClass]
public sealed class M16StandardUncertaintyRootGreenTests
{
    [TestMethod]
    public void PreservesExactRationalSquareAndZeroWithoutInventingPhysicalExactness()
    {
        var fractional = FromSensitivity(new ExactRational(-7, 9));
        Assert.IsTrue(fractional.IsRational);
        Assert.AreEqual<Quantity?>(Scalar("7/9"), fractional.ExactRationalValue);
        Assert.AreEqual(Scalar("49/81"), fractional.Radicand);
        var zero = FromSensitivity(ExactRational.Zero);
        Assert.IsTrue(zero.IsRational);
        Assert.AreEqual<Quantity?>(Scalar("0"), zero.ExactRationalValue);
        Assert.AreEqual(Scalar("0"), zero.Radicand);
        Console.WriteLine("MATH-RS682-RATIONAL|exactFraction=true|zero=true|principalNonnegative=true|PASS");
    }

    [TestMethod]
    public void RetainsNonSquareVarianceAsExactRadicalAndOriginalModel()
    {
        var propagation = VarianceInZeroToFour(new ExactRational(2, 1));
        var root = StandardUncertaintyRoot.FromVariance(propagation);
        Assert.AreSame(propagation, root.Propagation);
        Assert.AreEqual("model", root.Propagation.ModelId);
        Assert.AreEqual("caller declaration", root.Propagation.Provenance);
        Assert.AreEqual("scalar", root.QuantityKind);
        Assert.AreEqual(DimensionVector.Scalar, root.Dimension);
        Assert.AreEqual(Scalar("2"), root.Radicand);
        Assert.IsFalse(root.IsRational);
        Assert.IsNull(root.ExactRationalValue);
        Console.WriteLine("MATH-RS682-RADICAL|nonSquareRetained=true|provenanceRetained=true|PASS");
    }

    [TestMethod]
    public void MixedElectricalVarianceProducesVoltageRootAndExplicitRoundedPresentation()
    {
        var resistance = new DimensionVector(2, 1, -3, -2, 0, 0, 0, 0);
        var current = new DimensionVector(0, 0, 0, 1, 0, 0, 0, 0);
        var voltage = resistance + current;
        var inputs = new[] { Measure(new ExactRational(1, 10), resistance), Measure(new ExactRational(1, 5), current) };
        Quantity[,] matrix =
        {
            { new(new ExactRational(1, 100), resistance + resistance), new(new ExactRational(1, 100), resistance + current) },
            { new(new ExactRational(1, 100), current + resistance), new(new ExactRational(1, 25), current + current) }
        };
        Quantity[] sensitivities = [new(new ExactRational(3, 1), current), new(new ExactRational(2, 1), resistance)];
        var propagation = LinearizedVariancePropagation.Propagate(inputs, matrix, sensitivities, voltage,
            "voltage", "ohm-law", "reference fixture");
        var root = StandardUncertaintyRoot.FromVariance(propagation);
        Assert.AreEqual(new Quantity(new ExactRational(37, 100), voltage + voltage), root.Radicand);
        Assert.AreEqual(voltage, root.Dimension);
        Assert.AreEqual("voltage", root.QuantityKind);
        Assert.IsNull(root.ExactRationalValue);
        var presentation = root.ReportDecimalPlaces(4, DecimalRoundingMode.HalfEven);
        Assert.AreSame(root, presentation.Root);
        Assert.AreEqual("0.6083", presentation.Lexeme);
        Assert.AreEqual(new Quantity(new ExactRational(6083, 10000), voltage), presentation.RoundedValue);
        Assert.IsFalse(presentation.IsExact);
        matrix[0, 1] = new(ExactRational.Zero, resistance + current);
        matrix[1, 0] = new(ExactRational.Zero, current + resistance);
        var independent = StandardUncertaintyRoot.FromVariance(LinearizedVariancePropagation.Propagate(
            inputs, matrix, sensitivities, voltage, "voltage", "ohm-law", "explicit zero covariance"));
        Assert.AreEqual<Quantity?>(new Quantity(new ExactRational(1, 2), voltage), independent.ExactRationalValue);
        Assert.AreEqual("0.5000", independent.ReportDecimalPlaces(4, DecimalRoundingMode.HalfEven).Lexeme);
        Console.WriteLine("MATH-RS682-DIMENSION|mixedElectrical=true|rootDimension=voltage|PASS");
    }

    [TestMethod]
    public void RoundsIrrationalRootExplicitlyAcrossAllFiveModes()
    {
        var root = StandardUncertaintyRoot.FromVariance(VarianceInZeroToFour(new ExactRational(2, 1)));
        (DecimalRoundingMode Mode, string Expected)[] rows =
        [
            (DecimalRoundingMode.HalfEven, "1.4142"),
            (DecimalRoundingMode.HalfAwayFromZero, "1.4142"),
            (DecimalRoundingMode.Floor, "1.4142"),
            (DecimalRoundingMode.Ceiling, "1.4143"),
            (DecimalRoundingMode.TowardZero, "1.4142")
        ];
        foreach (var (mode, expected) in rows)
        {
            var result = root.ReportDecimalPlaces(4, mode);
            Assert.AreEqual(expected, result.Lexeme);
            Assert.AreEqual(Scalar(expected), result.RoundedValue);
            Assert.AreEqual(mode, result.Rounding);
            Assert.AreEqual(4, result.DecimalPlaces);
            Assert.IsFalse(result.IsExact);
        }
        Assert.IsFalse(root.IsRational);
        Assert.AreEqual(Scalar("2"), root.Radicand);
    }

    [TestMethod]
    public void ExactHalfwayAndAdjacentRadicandsDistinguishTiesAndDirection()
    {
        var root = FromSensitivity(new ExactRational(5, 4));
        Assert.AreEqual("1.2", root.ReportDecimalPlaces(1, DecimalRoundingMode.HalfEven).Lexeme);
        Assert.AreEqual("1.3", root.ReportDecimalPlaces(1, DecimalRoundingMode.HalfAwayFromZero).Lexeme);
        Assert.IsFalse(root.ReportDecimalPlaces(1, DecimalRoundingMode.HalfEven).IsExact);
        var odd = FromSensitivity(new ExactRational(27, 20));
        Assert.AreEqual("1.4", odd.ReportDecimalPlaces(1, DecimalRoundingMode.HalfEven).Lexeme);
        var below = StandardUncertaintyRoot.FromVariance(VarianceInZeroToFour(new ExactRational(156249, 100000)));
        var above = StandardUncertaintyRoot.FromVariance(VarianceInZeroToFour(new ExactRational(156251, 100000)));
        Assert.AreEqual("1.2", below.ReportDecimalPlaces(1, DecimalRoundingMode.HalfEven).Lexeme);
        Assert.AreEqual("1.3", above.ReportDecimalPlaces(1, DecimalRoundingMode.HalfEven).Lexeme);
        Console.WriteLine("MATH-RS682-TIES|exactMidpointComparison=true|adjacentCases=true|PASS");
    }

    [TestMethod]
    public void ExactDisplayAndRoundedZeroRemainDistinguished()
    {
        var root = FromSensitivity(new ExactRational(1, 2));
        var exact = root.ReportDecimalPlaces(4, DecimalRoundingMode.HalfEven);
        Assert.AreEqual("0.5000", exact.Lexeme);
        Assert.IsTrue(exact.IsExact);
        Assert.AreEqual(Scalar("1/2"), exact.RoundedValue);
        var tiny = FromSensitivity(new ExactRational(1, 1000));
        var rounded = tiny.ReportDecimalPlaces(2, DecimalRoundingMode.HalfEven);
        Assert.AreEqual("0.00", rounded.Lexeme);
        Assert.IsFalse(rounded.IsExact);
        Assert.AreEqual("0.01", tiny.ReportDecimalPlaces(2, DecimalRoundingMode.Ceiling).Lexeme);
        var zero = FromSensitivity(ExactRational.Zero).ReportDecimalPlaces(3, DecimalRoundingMode.HalfEven);
        Assert.AreEqual("0.000", zero.Lexeme);
        Assert.IsTrue(zero.IsExact);
    }

    [TestMethod]
    public void SupportsHundredPlacesAndLargeAndSmallAdmittedMagnitudes()
    {
        var root = FromSensitivity(new ExactRational(1, 8));
        var result = root.ReportDecimalPlaces(100, DecimalRoundingMode.HalfEven);
        Assert.AreEqual("0.125" + new string('0', 97), result.Lexeme);
        Assert.IsTrue(result.IsExact);
        var large = new ExactRational(BigInteger.One << 2046, BigInteger.One);
        var largeRoot = FromSensitivity(large);
        Assert.AreEqual<Quantity?>(new Quantity(large, DimensionVector.Scalar), largeRoot.ExactRationalValue);
        Assert.IsTrue(largeRoot.ReportDecimalPlaces(100, DecimalRoundingMode.HalfEven).IsExact);
        var small = new ExactRational(BigInteger.One, BigInteger.One << 2046);
        var tinyRoot = FromSensitivity(small);
        Assert.AreEqual<Quantity?>(new Quantity(small, DimensionVector.Scalar), tinyRoot.ExactRationalValue);
        Assert.AreEqual("0." + new string('0', 100),
            tinyRoot.ReportDecimalPlaces(100, DecimalRoundingMode.TowardZero).Lexeme);
    }

    [TestMethod]
    public void RefusesMissingPropagationInvalidPrecisionAndUnknownRounding()
    {
        Assert.ThrowsExactly<ArgumentNullException>(() => StandardUncertaintyRoot.FromVariance(null!));
        var root = FromSensitivity(ExactRational.One);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => root.ReportDecimalPlaces(-1, DecimalRoundingMode.HalfEven));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => root.ReportDecimalPlaces(101, DecimalRoundingMode.HalfEven));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => root.ReportDecimalPlaces(2, (DecimalRoundingMode)99));
    }

    private static StandardUncertaintyRoot FromSensitivity(ExactRational sensitivity)
    {
        var propagation = LinearizedVariancePropagation.Propagate([Measure(ExactRational.One, DimensionVector.Scalar)],
            new Quantity[,] { { Scalar("1") } }, [new Quantity(sensitivity, DimensionVector.Scalar)],
            DimensionVector.Scalar, "scalar", "model", "caller declaration");
        return StandardUncertaintyRoot.FromVariance(propagation);
    }

    // With unit diagonal and unit sensitivities, covariance v/2 - 1 produces v in [0,4].
    private static LinearizedVarianceResult VarianceInZeroToFour(ExactRational variance)
    {
        var covariance = new Quantity(variance / new ExactRational(2, 1) - ExactRational.One, DimensionVector.Scalar);
        return LinearizedVariancePropagation.Propagate(
            [Measure(ExactRational.One, DimensionVector.Scalar), Measure(ExactRational.One, DimensionVector.Scalar)],
            new Quantity[,] { { Scalar("1"), covariance }, { covariance, Scalar("1") } },
            [Scalar("1"), Scalar("1")], DimensionVector.Scalar, "scalar", "model", "caller declaration");
    }

    private static QuantityWithStandardUncertainty Measure(ExactRational uncertainty, DimensionVector dimension) =>
        new(new Quantity(ExactRational.One, dimension), new Quantity(uncertainty, dimension), "input", "test fixture");

    private static Quantity Scalar(string value) => new(ExactRational.ParseInvariant(value), DimensionVector.Scalar);
}
