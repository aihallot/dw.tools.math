using System.Reflection;
using dw.quantities;
using dw.quantities.standard;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Quantities.Tests;

/// <summary>RED: observe legacy exact numerical and measurement-adjacent contracts.</summary>
[TestClass]
public sealed class M16MetrologyRedTests
{
    [TestMethod]
    public void ObserveDecimalNormalizationAndDisplayWithoutSignificantFigureMetadata()
    {
        var preciseLexeme = ExactRational.ParseInvariantDecimal("1.2300");
        var shorterLexeme = ExactRational.ParseInvariantDecimal("1.23");
        Assert.AreEqual(new ExactRational(123, 100), preciseLexeme);
        Assert.AreEqual(shorterLexeme, preciseLexeme);
        Assert.AreEqual("123/100", preciseLexeme.ToFractionString());
        Assert.AreEqual("1.23", ExactDecimalFormatter.Format(preciseLexeme, 4, DecimalRoundingMode.HalfEven));
        Assert.AreEqual("1.23", ExactDecimalFormatter.Format(shorterLexeme, 2, DecimalRoundingMode.HalfEven));
        Assert.AreEqual(new ExactRational(123, 100), preciseLexeme);
        Console.WriteLine("MATH-RS675-DECIMAL|normalized=123/100|fourPlaceDisplay=1.23|lexicalTrailingZerosPreserved=false|PASS");
    }

    [TestMethod]
    public void ObserveRoundingPolicyWithoutMutatingTheExactInput()
    {
        var positive = new ExactRational(5, 4);
        var negative = new ExactRational(-5, 4);
        Assert.AreEqual("1.2", ExactDecimalFormatter.Format(positive, 1, DecimalRoundingMode.HalfEven));
        Assert.AreEqual("-1.2", ExactDecimalFormatter.Format(negative, 1, DecimalRoundingMode.HalfEven));
        Assert.AreEqual("1.3", ExactDecimalFormatter.Format(positive, 1, DecimalRoundingMode.HalfAwayFromZero));
        Assert.AreEqual("-1.3", ExactDecimalFormatter.Format(negative, 1, DecimalRoundingMode.HalfAwayFromZero));
        Assert.AreEqual("1.25", ExactDecimalFormatter.Format(positive, 2, DecimalRoundingMode.HalfEven));
        Assert.AreEqual("-1.25", ExactDecimalFormatter.Format(negative, 2, DecimalRoundingMode.HalfEven));
        Assert.AreEqual(new ExactRational(5, 4), positive);
        Assert.AreEqual(new ExactRational(-5, 4), negative);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            ExactDecimalFormatter.Format(positive, -1, DecimalRoundingMode.HalfEven));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            ExactDecimalFormatter.Format(positive, 101, DecimalRoundingMode.HalfEven));
        Console.WriteLine("MATH-RS675-ROUNDING|tieControls=4|exactInputRetained=true|precisionRefusals=2|PASS");
    }

    [TestMethod]
    public void ObserveDecimalAndReceivedBinary64AsDistinctExactMagnitudes()
    {
        var decimalExact = ExactRational.ParseInvariantDecimal("0.1");
        var binaryExact = ExactBinaryNumber.FromDouble(0.1d);
        Assert.AreEqual(new ExactRational(1, 10), decimalExact);
        Assert.AreEqual(new ExactRational(3602879701896397L, 36028797018963968L), binaryExact);
        Assert.AreEqual(new ExactRational(1, 180143985094819840L), binaryExact - decimalExact);
        Assert.AreNotEqual(decimalExact, binaryExact);
        Assert.AreEqual("0.1", ExactDecimalFormatter.Format(decimalExact, 1, DecimalRoundingMode.HalfEven));
        Assert.AreEqual("0.1", ExactDecimalFormatter.Format(binaryExact, 1, DecimalRoundingMode.HalfEven));
        Assert.IsFalse(ApproximateEquivalence.AreEquivalent(decimalExact, binaryExact, ApproximationTolerance.Exact));
        Console.WriteLine("MATH-RS675-NUMERIC|decimal=1/10|binary64=3602879701896397/36028797018963968|equalRoundedDisplay=true|exactDifference=1/180143985094819840|PASS");
    }

    [TestMethod]
    public void ObserveExistingSymmetricToleranceAsComparisonRatherThanUncertainty()
    {
        var dimension = DimensionVector.LengthDimension;
        var q100 = new Quantity(new ExactRational(100, 1), dimension);
        var q102 = new Quantity(new ExactRational(102, 1), dimension);
        var q103 = new Quantity(new ExactRational(103, 1), dimension);
        var absolute = new Quantity(ExactRational.One, dimension);
        var relative = new ExactRational(1, 50);
        var tolerance = QuantityTolerance.FromQuantities(absolute,
            new Quantity(relative, DimensionVector.Scalar));
        Assert.AreEqual(absolute, tolerance.Absolute);
        Assert.AreEqual(relative, tolerance.Relative);
        Assert.IsTrue(ExactQuantityComparison.AreEquivalent(q100, q102, tolerance));
        Assert.IsTrue(ExactQuantityComparison.AreEquivalent(q102, q100, tolerance));
        Assert.IsFalse(ExactQuantityComparison.AreEquivalent(q100, q103, tolerance));
        Assert.IsFalse(ExactQuantityComparison.AreEquivalent(q100, q102,
            new QuantityTolerance(absolute, ExactRational.Zero)));
        Assert.IsTrue(ApproximateEquivalence.AreEquivalent(q100, q102,
            new ApproximationTolerance(ExactRational.One, relative)));
        Assert.IsFalse(ApproximateEquivalence.AreEquivalent(q100, q103,
            new ApproximationTolerance(ExactRational.One, relative)));
        Assert.ThrowsExactly<ArgumentException>(() =>
            ExactQuantityComparison.AreEquivalent(q100,
                new Quantity(q100.Value, DimensionVector.TimeDimension), tolerance));
        Assert.ThrowsExactly<ArgumentException>(() =>
            ExactQuantityComparison.AreEquivalent(q100, q102,
                new QuantityTolerance(new Quantity(ExactRational.One, DimensionVector.MassDimension), relative)));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            ExactQuantityComparison.AreEquivalent(q100, q102,
                new QuantityTolerance(new Quantity(new ExactRational(-1, 1), dimension), relative)));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            ExactQuantityComparison.AreEquivalent(q100, q102,
                new QuantityTolerance(absolute, new ExactRational(-1, 50))));
        Console.WriteLine("MATH-RS675-TOLERANCE|100vs102=true|100vs103=false|symmetric=true|dimensionRefusals=2|negativeRefusals=2|PASS");
    }

    [TestMethod]
    public void ObserveTaggedTemperaturePointsAndIntervalsWithoutUncertaintyInference()
    {
        var catalogue = ExactTemperatureUnitCatalog.V1;
        var zeroC = catalogue.Convert(TemperatureMeasurement.Absolute(ExactRational.Zero),
            "si.celsius", "si.kelvin");
        var thirtyTwoF = catalogue.Convert(TemperatureMeasurement.Absolute(new ExactRational(32, 1)),
            "us.fahrenheit", "si.kelvin");
        var oneKelvinInterval = catalogue.Convert(TemperatureMeasurement.Interval(new ExactRational(9, 5)),
            "us.fahrenheit", "si.kelvin");
        Assert.AreEqual(TemperatureMeasurement.Absolute(new ExactRational(5463, 20)), zeroC);
        Assert.AreEqual(zeroC, thirtyTwoF);
        Assert.AreEqual(TemperatureMeasurement.Interval(ExactRational.One), oneKelvinInterval);
        var next = zeroC.Add(oneKelvinInterval);
        Assert.AreEqual(TemperatureMeasurement.Absolute(new ExactRational(5483, 20)), next);
        Assert.AreEqual(oneKelvinInterval, next.Subtract(zeroC));
        Assert.IsTrue(ExactTemperatureComparison.AreEquivalent(zeroC, next,
            oneKelvinInterval, ExactRational.Zero));
        Assert.IsFalse(ExactTemperatureComparison.AreEquivalent(zeroC, next,
            TemperatureMeasurement.Interval(new ExactRational(99, 100)), ExactRational.Zero));
        Assert.ThrowsExactly<ArgumentException>(() =>
            ExactTemperatureComparison.AreEquivalent(zeroC, oneKelvinInterval,
                oneKelvinInterval, ExactRational.Zero));
        Assert.ThrowsExactly<ArgumentException>(() =>
            ExactTemperatureComparison.AreEquivalent(zeroC, next, zeroC, ExactRational.Zero));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            ExactTemperatureComparison.AreEquivalent(zeroC, next,
                TemperatureMeasurement.Interval(new ExactRational(-1, 1)), ExactRational.Zero));
        Console.WriteLine("MATH-RS675-TEMPERATURE|zeroC=5463/20K|interval=1K|inclusiveComparison=true|tagRefusals=2|negativeToleranceRefused=true|PASS");
    }

    [TestMethod]
    public void ObserveSelectedCompiledValueContractsWithoutMeasurementMetadata()
    {
        // This is a finite observation of existing types, not an inventory of
        // all Math APIs or an admission of future measurement type names.
        var core = typeof(Quantity).Assembly;
        foreach (var (type, expected) in new (Type Type, string[] Properties)[]
        {
            (typeof(ExactRational), new[] { "Denominator", "Numerator" }),
            (typeof(Quantity), new[] { "Dimension", "Value" }),
            (typeof(QuantityTolerance), new[] { "Absolute", "Relative" }),
            (typeof(TemperatureMeasurement), new[] { "Kind", "Value" }),
            (typeof(Voltage), new[] { "BaseValue" }),
            (typeof(PlaneAngle), new[] { "BaseValue" })
        })
        {
            Assert.AreEqual(core, type.Assembly);
            var names = type.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                .Select(p => p.Name).Order(StringComparer.Ordinal).ToArray();
            CollectionAssert.AreEqual(expected, names, type.Name);
            foreach (var name in new[] { "StandardUncertainty", "SignificantFigures", "DecimalResolution", "CoverageFactor" })
                Assert.IsFalse(names.Contains(name, StringComparer.Ordinal), type.Name + "." + name);
        }
        var voltage = new Voltage(new ExactRational(123, 100));
        Assert.AreEqual(voltage, Voltage.FromQuantity(voltage.ToQuantity(), "voltage", "test"));
        var angle = new PlaneAngle(new ExactRational(123, 100));
        var scalar = new DimensionlessScalar(new ExactRational(123, 100));
        Assert.AreEqual(angle.ToQuantity(), scalar.ToQuantity());
        Assert.ThrowsExactly<ArgumentException>(() => PlaneAngle.FromQuantity(scalar.ToQuantity(), "scalar", "test"));
        Assert.ThrowsExactly<ArgumentException>(() => Voltage.FromQuantity(angle.ToQuantity(), "voltage", "test"));
        Console.WriteLine("MATH-RS675-SCOPED-API|inspectedValueTypes=6|selectedMeasurementMetadataAbsent=true|nominalKindRefusals=2|completeApiAccounting=false|PASS");
    }
}
