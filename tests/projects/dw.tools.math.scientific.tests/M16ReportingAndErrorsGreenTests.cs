using System.Numerics;
using System.Text.Json;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

[TestClass]
public sealed class M16ReportingAndErrorsGreenTests
{
    private const string OraclePath = "docs/planning/evidence/m16-metrology-reference-oracles-rs676.json";

    [TestMethod]
    public void PreservesExplicitTrailingZerosAndSeparatesPrecisionPolicies()
    {
        using var fixture = ReadFixture();
        var row = Find(fixture, "trailing-zeros");
        var value = ExactRational.ParseInvariantDecimal(ReadString(row, "input"));
        var fixedReport = MeasurementReporting.ReportDecimalPlaces(value,
            row.GetProperty("decimalPlaces").GetInt32(), DecimalRoundingMode.HalfEven);
        var significantReport = MeasurementReporting.ReportSignificantFigures(value,
            row.GetProperty("declaredSignificantFigures").GetInt32(), DecimalRoundingMode.HalfEven);
        Assert.AreEqual(ReadString(row, "expectedLexeme"), fixedReport.Lexeme);
        Assert.AreEqual(ReadString(row, "expectedLexeme"), significantReport.Lexeme);
        Assert.AreEqual(ExactRational.ParseInvariant(ReadString(row, "expectedMagnitude")), fixedReport.OriginalValue);
        Assert.AreEqual(value, significantReport.OriginalValue);
        Assert.AreEqual(value, significantReport.RoundedValue);
        Assert.AreEqual(-4, fixedReport.DecimalResolutionPower10);
        Assert.AreEqual(-4, significantReport.DecimalResolutionPower10);
        Assert.IsNull(fixedReport.SignificantFigures);
        Assert.AreEqual<int?>(5, significantReport.SignificantFigures);
        Console.WriteLine("MATH-RS680-PRECISION|trailingZeros=true|separatePolicies=true|PASS");
    }

    [TestMethod]
    public void CarriesHalfEvenRoundingWithoutSecondRoundingOrInputLoss()
    {
        using var fixture = ReadFixture();
        var row = Find(fixture, "half-even-carry");
        var value = ExactRational.ParseInvariantDecimal(ReadString(row, "input"));
        var result = MeasurementReporting.ReportSignificantFigures(value,
            row.GetProperty("declaredSignificantFigures").GetInt32(), DecimalRoundingMode.HalfEven);
        Assert.AreEqual(ReadString(row, "expectedLexeme"), result.Lexeme);
        Assert.AreEqual(ExactRational.ParseInvariant(ReadString(row, "expectedMagnitude")), result.RoundedValue);
        Assert.AreEqual(new ExactRational(1999, 200), result.OriginalValue);
        Assert.AreEqual(-1, result.DecimalResolutionPower10);
        Assert.AreEqual<int?>(3, result.SignificantFigures);
        Assert.AreEqual("-10.0", MeasurementReporting.ReportSignificantFigures(
            ExactRational.ParseInvariantDecimal("-9.995"), 3, DecimalRoundingMode.HalfEven).Lexeme);
        Assert.AreEqual("0.0100", MeasurementReporting.ReportSignificantFigures(
            ExactRational.ParseInvariantDecimal("0.009995"), 3, DecimalRoundingMode.HalfEven).Lexeme);
        Console.WriteLine("MATH-RS680-CARRY|threeFigures=10.0|inputRetained=true|PASS");
    }

    [TestMethod]
    public void ZeroRequiresExplicitDecimalResolutionAndHasNoInferredFigures()
    {
        using var fixture = ReadFixture();
        var row = Find(fixture, "zero-resolution");
        var value = ExactRational.ParseInvariantDecimal(ReadString(row, "input"));
        var result = MeasurementReporting.ReportDecimalPlaces(value, row.GetProperty("decimalPlaces").GetInt32(),
            DecimalRoundingMode.HalfEven);
        Assert.AreEqual(ReadString(row, "expectedLexeme"), result.Lexeme);
        Assert.AreEqual(-3, result.DecimalResolutionPower10);
        Assert.IsNull(result.SignificantFigures);
        Assert.AreEqual(ExactRational.Zero, result.RoundedValue);
        Assert.ThrowsExactly<ArgumentException>(() =>
            MeasurementReporting.ReportSignificantFigures(value, 3, DecimalRoundingMode.HalfEven));
    }

    [TestMethod]
    public void UsesExistingRoundingModesForSignedExactValues()
    {
        var value = new ExactRational(-5, 4);
        (DecimalRoundingMode Mode, string Expected)[] rows =
        [
            (DecimalRoundingMode.HalfEven, "-1.2"),
            (DecimalRoundingMode.HalfAwayFromZero, "-1.3"),
            (DecimalRoundingMode.Floor, "-1.3"),
            (DecimalRoundingMode.Ceiling, "-1.2"),
            (DecimalRoundingMode.TowardZero, "-1.2")
        ];
        foreach (var (mode, expected) in rows)
        {
            var fixedReport = MeasurementReporting.ReportDecimalPlaces(value, 1, mode);
            var figuresReport = MeasurementReporting.ReportSignificantFigures(value, 2, mode);
            Assert.AreEqual(expected, fixedReport.Lexeme);
            Assert.AreEqual(expected, figuresReport.Lexeme);
            Assert.AreEqual(value, figuresReport.OriginalValue);
            Assert.AreEqual(ExactRational.ParseInvariantDecimal(expected), figuresReport.RoundedValue);
            Assert.AreEqual(mode, figuresReport.Rounding);
        }
        var zero = MeasurementReporting.ReportDecimalPlaces(new ExactRational(-1, 1000), 2, DecimalRoundingMode.TowardZero);
        Assert.AreEqual("0.00", zero.Lexeme);
        Assert.AreEqual(ExactRational.Zero, zero.RoundedValue);
    }

    [TestMethod]
    public void RepresentsCoarseIntegerAndTinyResolutionsWithoutAmbiguousInferredFigures()
    {
        var integer = MeasurementReporting.ReportSignificantFigures(new ExactRational(1000, 1), 2, DecimalRoundingMode.HalfEven);
        Assert.AreEqual("1.0E+3", integer.Lexeme);
        Assert.AreEqual(2, integer.DecimalResolutionPower10);
        Assert.AreEqual<int?>(2, integer.SignificantFigures);
        Assert.AreEqual(new ExactRational(1000, 1), integer.RoundedValue);
        var exactInteger = MeasurementReporting.ReportSignificantFigures(new ExactRational(120, 1), 3, DecimalRoundingMode.HalfEven);
        Assert.AreEqual("120", exactInteger.Lexeme);
        Assert.AreEqual<int?>(3, exactInteger.SignificantFigures);
        Assert.AreEqual(0, exactInteger.DecimalResolutionPower10);
        var small = MeasurementReporting.ReportSignificantFigures(new ExactRational(1, BigInteger.Pow(10, 100)),
            2, DecimalRoundingMode.HalfEven);
        Assert.AreEqual("1.0E-100", small.Lexeme);
        Assert.AreEqual(-101, small.DecimalResolutionPower10);
        Assert.AreEqual(small.OriginalValue, small.RoundedValue);
    }

    [TestMethod]
    public void BoundsRequestedPrecisionOrderAndOperandMagnitude()
    {
        var value = new ExactRational(1, 3);
        var maximum = MeasurementReporting.ReportSignificantFigures(value, 100, DecimalRoundingMode.HalfEven);
        Assert.AreEqual("0." + new string('3', 100), maximum.Lexeme);
        Assert.AreEqual(-100, maximum.DecimalResolutionPower10);
        var fixedMaximum = MeasurementReporting.ReportDecimalPlaces(value, 100, DecimalRoundingMode.HalfEven);
        Assert.AreEqual(maximum.Lexeme, fixedMaximum.Lexeme);
        var upper = MeasurementReporting.ReportSignificantFigures(new ExactRational(BigInteger.Pow(10, 100), 1),
            1, DecimalRoundingMode.HalfEven);
        Assert.AreEqual("1E+100", upper.Lexeme);
        var carry = MeasurementReporting.ReportSignificantFigures(new ExactRational(999 * BigInteger.Pow(10, 98), 1),
            1, DecimalRoundingMode.HalfEven);
        Assert.AreEqual("1E+101", carry.Lexeme);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => MeasurementReporting.ReportSignificantFigures(value, 0, DecimalRoundingMode.HalfEven));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => MeasurementReporting.ReportSignificantFigures(value, 101, DecimalRoundingMode.HalfEven));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => MeasurementReporting.ReportDecimalPlaces(value, -1, DecimalRoundingMode.HalfEven));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => MeasurementReporting.ReportDecimalPlaces(value, 101, DecimalRoundingMode.HalfEven));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => MeasurementReporting.ReportSignificantFigures(value, 2, (DecimalRoundingMode)99));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => MeasurementReporting.ReportDecimalPlaces(value, 2, (DecimalRoundingMode)99));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => MeasurementReporting.ReportSignificantFigures(
            new ExactRational(BigInteger.Pow(10, 101), 1), 2, DecimalRoundingMode.HalfEven));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => MeasurementReporting.ReportSignificantFigures(
            new ExactRational(1, BigInteger.Pow(10, 101)), 2, DecimalRoundingMode.HalfEven));
        Assert.ThrowsExactly<ArithmeticException>(() => MeasurementReporting.ReportDecimalPlaces(
            new ExactRational(BigInteger.One << 4096, 1), 2, DecimalRoundingMode.HalfEven));
        Assert.ThrowsExactly<ArithmeticException>(() => MeasurementReporting.ReportSignificantFigures(
            new ExactRational(1, BigInteger.One << 4096), 2, DecimalRoundingMode.HalfEven));
        Console.WriteLine("MATH-RS680-BUDGET|figures=100|orderBounded=true|operandRefused=true|PASS");
    }

    [TestMethod]
    public void MatchesAllThreeFrozenReferenceErrorFixtures()
    {
        using var fixture = ReadFixture();
        foreach (var id in new[] { "reference-relative-error", "negative-reference", "zero-reference" })
        {
            var row = Find(fixture, id);
            var estimate = Measure(ExactRational.ParseInvariant(ReadString(row, "estimate")), provenance: "estimate source");
            var reference = Measure(ExactRational.ParseInvariant(ReadString(row, "reference")), provenance: "reference source");
            var result = ReferenceErrors.Calculate(estimate, reference);
            Assert.AreEqual(new Quantity(ExactRational.ParseInvariant(ReadString(row, "expectedAbsoluteError")),
                DimensionVector.LengthDimension), result.AbsoluteError);
            var expected = row.GetProperty("expectedRelativeError");
            if (expected.ValueKind == JsonValueKind.Null)
            {
                Assert.IsFalse(result.RelativeErrorDefined);
                Assert.IsNull(result.RelativeError);
            }
            else
            {
                Assert.IsTrue(result.RelativeErrorDefined);
                Assert.AreEqual<ExactRational?>(ExactRational.ParseInvariant(expected.GetString()!), result.RelativeError);
            }
            Assert.AreSame(estimate, result.Estimate);
            Assert.AreSame(reference, result.Reference);
        }
        Console.WriteLine("MATH-RS680-ERROR|referenceFixtures=3|zeroReferenceUndefined=true|PASS");
    }

    [TestMethod]
    public void ErrorDenominatorIsTheDesignatedReferenceNotSymmetricToleranceOrUncertainty()
    {
        var a = Measure(new ExactRational(103, 1));
        var b = Measure(new ExactRational(100, 1));
        var forward = ReferenceErrors.Calculate(a, b);
        var reverse = ReferenceErrors.Calculate(b, a);
        Assert.AreEqual(forward.AbsoluteError, reverse.AbsoluteError);
        Assert.AreEqual<ExactRational?>(new ExactRational(3, 100), forward.RelativeError);
        Assert.AreEqual<ExactRational?>(new ExactRational(3, 103), reverse.RelativeError);
        var equal = ReferenceErrors.Calculate(b, b);
        Assert.AreEqual(ExactRational.Zero, equal.AbsoluteError.Value);
        Assert.AreEqual<ExactRational?>(ExactRational.Zero, equal.RelativeError);
        var zero = Measure(ExactRational.Zero);
        var bothZero = ReferenceErrors.Calculate(zero, zero);
        Assert.AreEqual(ExactRational.Zero, bothZero.AbsoluteError.Value);
        Assert.IsFalse(bothZero.RelativeErrorDefined);
    }

    [TestMethod]
    public void RejectsWrongReferenceDimensionsOrdinalKindsNullAndIntermediateBudget()
    {
        var value = Measure(ExactRational.One);
        Assert.ThrowsExactly<ArgumentException>(() => ReferenceErrors.Calculate(value,
            Measure(ExactRational.One, dimension: DimensionVector.TimeDimension)));
        Assert.ThrowsExactly<ArgumentException>(() => ReferenceErrors.Calculate(value,
            Measure(ExactRational.One, kind: "Length")));
        Assert.ThrowsExactly<ArgumentNullException>(() => ReferenceErrors.Calculate(null!, value));
        Assert.ThrowsExactly<ArgumentNullException>(() => ReferenceErrors.Calculate(value, null!));
        var large = Measure(new ExactRational(BigInteger.One << 4095, 1));
        Assert.ThrowsExactly<ArithmeticException>(() => ReferenceErrors.Calculate(large, Measure(ExactRational.Zero)));
    }

    private static QuantityWithStandardUncertainty Measure(ExactRational value, string kind = "length",
        string provenance = "fixture", DimensionVector? dimension = null)
    {
        var d = dimension ?? DimensionVector.LengthDimension;
        return new(new Quantity(value, d), new Quantity(new ExactRational(1, 2), d), kind, provenance);
    }

    private static string ReadString(JsonElement row, string property) => row.GetProperty(property).GetString()!;
    private static JsonElement Find(JsonDocument fixture, string id) => fixture.RootElement
        .GetProperty("reportingAndError").GetProperty("cases").EnumerateArray().Single(x => ReadString(x, "id") == id);

    private static JsonDocument ReadFixture()
    {
        DirectoryInfo? directory = new(AppContext.BaseDirectory);
        while (directory is not null)
        {
            var path = Path.Combine(directory.FullName, OraclePath);
            if (File.Exists(Path.Combine(directory.FullName, "global.json")) && File.Exists(path))
                return JsonDocument.Parse(File.ReadAllText(path));
            directory = directory.Parent;
        }
        throw new InvalidOperationException("The pinned metrology reference fixture is required.");
    }
}
