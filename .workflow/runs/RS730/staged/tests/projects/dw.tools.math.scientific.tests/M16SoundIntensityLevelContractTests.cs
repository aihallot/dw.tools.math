using System.Numerics;
using System.Text.Json;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

[TestClass]
public sealed class M16SoundIntensityLevelContractTests
{
    private const string ContractPath = "docs/planning/evidence/m16-sound-intensity-level-contract-oracles-rs730.json";
    private const string ReferencePath = "docs/planning/evidence/m16-thermal-optical-acoustic-reference-oracles-rs721.json";

    [TestMethod]
    public void SixRetainedReferenceRowsMatchTheBoundedLogAndExpSubstrates()
    {
        using var original = ReadFixture(ReferencePath);
        using var contract = ReadFixture(ContractPath);
        var family = original.RootElement.GetProperty("soundLevel");
        var expectedRows = family.GetProperty("rows").EnumerateArray().ToArray();
        var rows = contract.RootElement.GetProperty("retainedRows").EnumerateArray()
            .ToDictionary(x => Text(x, "id"), StringComparer.Ordinal);
        Assert.AreEqual(6, expectedRows.Length);
        Assert.AreEqual(6, rows.Count);
        var logTen = Observe(SpecialFunctionKind64.NaturalLogarithm, 10d);
        foreach (var row in expectedRows)
        {
            var id = Text(row, "id");
            var reduced = rows[id];
            var expectedRatio = R(row, "ratio");
            var actualRatio = R(row, "intensity") / R(row, "referenceIntensity");
            Assert.AreEqual(expectedRatio, actualRatio, id);
            var decade = reduced.GetProperty("decade").GetInt32();
            var mantissa = R(reduced, "mantissa");
            Assert.IsTrue(mantissa >= ExactRational.One && mantissa < new ExactRational(10, 1), id);
            Assert.AreEqual(expectedRatio, PowerOfTen(decade) * mantissa, id);
            var expectedDb = row.GetProperty("levelDb").GetDouble();
            var actualDb = 10d * (decade + Observe(SpecialFunctionKind64.NaturalLogarithm, Binary(mantissa)) / logTen);
            Assert.AreEqual(expectedDb, actualDb, family.GetProperty("absoluteToleranceDb").GetDouble(), id);
            var inverseDecade = reduced.GetProperty("inverseDecade").GetInt32();
            var actualDecade = (int)(expectedDb / 10d);
            Assert.AreEqual(inverseDecade, actualDecade, id);
            var residual = expectedDb - 10d * inverseDecade;
            var actualInverse = Binary(PowerOfTen(inverseDecade)) *
                Observe(SpecialFunctionKind64.Exponential, residual / 10d * logTen);
            var expectedInverse = Binary(expectedRatio);
            Assert.AreEqual(expectedInverse, actualInverse, family.GetProperty("absoluteToleranceRatio").GetDouble(), id);
        }
        Console.WriteLine("MATH-RS730-RETAINED-LEVEL|rows=6|forward=6|inverse=6|substrateOnly=true|PASS");
    }

    [TestMethod]
    public void TenFrozenForwardRowsObserveExactDecadeMantissaAndManagedLog()
    {
        using var document = ReadFixture(ContractPath);
        var p = document.RootElement.GetProperty("policy");
        var tolerance = p.GetProperty("dbAbsoluteTolerance").GetDouble();
        var rows = document.RootElement.GetProperty("forwardRows").EnumerateArray().ToArray();
        Assert.AreEqual(10, rows.Length);
        var logTen = Observe(SpecialFunctionKind64.NaturalLogarithm, 10d);
        foreach (var row in rows)
        {
            var id = Text(row, "id");
            var expectedRatio = R(row, "ratio");
            var actualRatio = R(row, "intensity") / R(row, "referenceIntensity");
            Assert.AreEqual(expectedRatio, actualRatio, id);
            var decade = row.GetProperty("decade").GetInt32();
            var mantissa = R(row, "mantissa");
            Assert.IsTrue(decade is >= -12 and <= 12, id);
            Assert.IsTrue(mantissa >= ExactRational.One && mantissa < new ExactRational(10, 1), id);
            Assert.AreEqual(expectedRatio, PowerOfTen(decade) * mantissa, id);
            Assert.IsTrue(WithinBits(mantissa, 53), id);
            var expectedDb = row.GetProperty("levelDb").GetDouble();
            var actualDb = 10d * (decade + Observe(SpecialFunctionKind64.NaturalLogarithm, Binary(mantissa)) / logTen);
            Assert.AreEqual(expectedDb, actualDb, tolerance, id);
            Assert.IsTrue(actualRatio >= R(p, "minimumRatio") && actualRatio <= R(p, "maximumRatio"), id);
        }
        Console.WriteLine("MATH-RS730-FORWARD-ORACLES|rows=10|boundedMantissa=true|substrateOnly=true|PASS");
    }

    [TestMethod]
    public void NineFrozenInverseRowsObserveSignedDecadeRemainderAndPositiveIntensity()
    {
        using var document = ReadFixture(ContractPath);
        var p = document.RootElement.GetProperty("policy");
        var tolerance = p.GetProperty("inverseRelativeTolerance").GetDouble();
        var rows = document.RootElement.GetProperty("inverseRows").EnumerateArray().ToArray();
        Assert.AreEqual(9, rows.Length);
        var logTen = Observe(SpecialFunctionKind64.NaturalLogarithm, 10d);
        foreach (var row in rows)
        {
            var id = Text(row, "id");
            var db = row.GetProperty("levelDb").GetDouble();
            var expectedDecade = row.GetProperty("decade").GetInt32();
            var actualDecade = (int)(db / 10d);
            Assert.AreEqual(expectedDecade, actualDecade, id);
            var expectedRemainder = row.GetProperty("remainderDb").GetDouble();
            var actualRemainder = db - 10d * actualDecade;
            Assert.AreEqual(expectedRemainder, actualRemainder, 0d, id);
            Assert.IsTrue(global::System.Math.Abs(actualRemainder) <= 10d, id);
            var argument = actualRemainder / 10d * logTen;
            Assert.IsTrue(global::System.Math.Abs(argument) <= logTen, id);
            var actualRatio = Binary(PowerOfTen(actualDecade)) * Observe(SpecialFunctionKind64.Exponential, argument);
            var expectedRatio = row.GetProperty("ratio").GetDouble();
            CheckRelative(expectedRatio, actualRatio, tolerance, id);
            var expectedIntensity = row.GetProperty("intensity").GetDouble();
            var actualIntensity = Binary(R(row, "referenceIntensity")) * actualRatio;
            CheckRelative(expectedIntensity, actualIntensity, tolerance, id);
        }
        Console.WriteLine("MATH-RS730-INVERSE-ORACLES|rows=9|relativeComparison=true|substrateOnly=true|PASS");
    }

    [TestMethod]
    public void ExactRangeBudgetConversionAndDerivedMantissaWitnessesAreDistinct()
    {
        using var document = ReadFixture(ContractPath);
        var p = document.RootElement.GetProperty("policy");
        var expectedMin = new ExactRational(1, 1000000000000L);
        var expectedMax = new ExactRational(1000000000000L, 1);
        var minimum = R(p, "minimumRatio");
        var maximum = R(p, "maximumRatio");
        Assert.AreEqual(expectedMin, minimum);
        Assert.AreEqual(expectedMax, maximum);
        Assert.IsTrue(new ExactRational(1, 1000000000001L) < minimum);
        Assert.IsTrue(new ExactRational(1000000000001L, 1) > maximum);
        var minDb = p.GetProperty("minimumDb").GetDouble();
        var maxDb = p.GetProperty("maximumDb").GetDouble();
        Assert.AreEqual(-120d, minDb);
        Assert.AreEqual(120d, maxDb);
        Assert.IsTrue(global::System.Math.BitDecrement(minDb) < minDb);
        Assert.IsTrue(global::System.Math.BitIncrement(maxDb) > maxDb);
        var conversionBits = p.GetProperty("conversionBits").GetInt32();
        var exactBits = p.GetProperty("exactBudgetBits").GetInt32();
        Assert.AreEqual(53, conversionBits);
        Assert.AreEqual(4096, exactBits);
        var atConversion = new ExactRational(1, (BigInteger.One << 53) - BigInteger.One);
        var aboveConversion = new ExactRational(1, BigInteger.One << 53);
        Assert.IsTrue(WithinBits(atConversion, conversionBits));
        Assert.IsFalse(WithinBits(aboveConversion, conversionBits));
        Assert.IsTrue(Binary(atConversion) > 0d);
        var atBudget = new ExactRational(1, BigInteger.One << 4095);
        var aboveBudget = new ExactRational(1, BigInteger.One << 4096);
        Assert.AreEqual(atBudget, ExactRationalBudget.Multiply(atBudget, ExactRational.One, exactBits));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactRationalBudget.Multiply(aboveBudget, ExactRational.One, exactBits));
        var first = new ExactRational(134217729, 134217728);
        var second = new ExactRational(134217731, 134217727);
        Assert.IsTrue(WithinBits(first, conversionBits) && WithinBits(second, conversionBits));
        var ratio = first / second;
        Assert.IsTrue(ratio >= minimum && ratio <= maximum && ratio < ExactRational.One);
        var mantissa = ratio * new ExactRational(10, 1);
        Assert.IsTrue(mantissa >= ExactRational.One && mantissa < new ExactRational(10, 1));
        Assert.AreEqual(57L, mantissa.Numerator.GetBitLength());
        Assert.AreEqual(54L, mantissa.Denominator.GetBitLength());
        Assert.IsFalse(WithinBits(mantissa, conversionBits));
        var pins = document.RootElement.GetProperty("sourceInventory").EnumerateArray().ToArray();
        Assert.AreEqual(8, pins.Length);
        Assert.AreEqual(8, pins.Select(x => Text(x, "path")).Distinct(StringComparer.Ordinal).Count());
        Assert.IsTrue(pins.All(x => Text(x, "blobSha").Length == 40 &&
            Text(x, "blobSha").All(char.IsAsciiHexDigitLower)));
        Assert.IsFalse(p.GetProperty("errorBoundGuaranteed").GetBoolean());
    }

    [TestMethod]
    public void ExistingLogExpProviderIdentityAndRefusalsArePreserved()
    {
        using var document = ReadFixture(ContractPath);
        var expectedProviderId = Text(document.RootElement.GetProperty("policy"), "providerId");
        var result = BoundedSpecialFunctions64.EvaluateReal(SpecialFunctionKind64.NaturalLogarithm, 10d);
        var actualProviderId = result.ProviderId;
        Assert.AreEqual(expectedProviderId, actualProviderId);
        Assert.IsTrue(result.Succeeded);
        Assert.IsFalse(result.ErrorBoundGuaranteed);
        var logTen = result.Value!.Value;
        Assert.AreEqual(2.302585092994046d, logTen, 1e-14);
        var actualTen = Observe(SpecialFunctionKind64.Exponential, logTen);
        Assert.AreEqual(10d, actualTen, 1e-12);
        CheckRefusal(SpecialFunctionStatus64.OutsideQualifiedRange,
            BoundedSpecialFunctions64.EvaluateReal(SpecialFunctionKind64.NaturalLogarithm, 1000d));
        CheckRefusal(SpecialFunctionStatus64.UnsupportedDomain,
            BoundedSpecialFunctions64.EvaluateReal(SpecialFunctionKind64.NaturalLogarithm, 0d));
        CheckRefusal(SpecialFunctionStatus64.UnsupportedDomain,
            BoundedSpecialFunctions64.EvaluateReal(SpecialFunctionKind64.NaturalLogarithm, -1d));
        CheckRefusal(SpecialFunctionStatus64.OutsideQualifiedRange,
            BoundedSpecialFunctions64.EvaluateReal(SpecialFunctionKind64.Exponential, 21d));
        CheckRefusal(SpecialFunctionStatus64.InvalidInput,
            BoundedSpecialFunctions64.EvaluateReal(SpecialFunctionKind64.Exponential, double.NaN));
        using var cancelled = new CancellationTokenSource();
        cancelled.Cancel();
        CheckRefusal(SpecialFunctionStatus64.Cancelled,
            BoundedSpecialFunctions64.EvaluateReal(SpecialFunctionKind64.NaturalLogarithm, 0d, cancellationToken: cancelled.Token));
        CheckRefusal(SpecialFunctionStatus64.Cancelled,
            BoundedSpecialFunctions64.EvaluateReal(SpecialFunctionKind64.Exponential, double.NaN, cancellationToken: cancelled.Token));
        Console.WriteLine("MATH-RS730-LEVEL-SUBSTRATE|log=existing|exp=existing|noProviderWidening=true|PASS");
    }

    private static double Observe(SpecialFunctionKind64 kind, double argument)
    {
        var result = BoundedSpecialFunctions64.EvaluateReal(kind, argument);
        Assert.IsTrue(result.Succeeded);
        Assert.IsFalse(result.ErrorBoundGuaranteed);
        return result.Value!.Value;
    }

    private static void CheckRefusal(SpecialFunctionStatus64 expected, SpecialRealResult64 actual)
    {
        Assert.AreEqual(expected, actual.Status);
        Assert.IsFalse(actual.Succeeded);
        Assert.IsNull(actual.Value);
    }

    private static void CheckRelative(double expected, double actual, double tolerance, string id)
    {
        Assert.IsTrue(double.IsFinite(actual) && actual > 0d && expected > 0d, id);
        Assert.IsTrue(global::System.Math.Abs(actual / expected - 1d) <= tolerance, id);
    }

    // Reconstruct a frozen decade only; this is not the future production reduction algorithm.
    private static ExactRational PowerOfTen(int exponent)
    {
        Assert.IsTrue(exponent is >= -12 and <= 12);
        var power = BigInteger.Pow(10, global::System.Math.Abs(exponent));
        return exponent < 0 ? new ExactRational(BigInteger.One, power) : new ExactRational(power, BigInteger.One);
    }

    private static bool WithinBits(ExactRational value, int bits) =>
        BigInteger.Abs(value.Numerator).GetBitLength() <= bits && value.Denominator.GetBitLength() <= bits;
    private static double Binary(ExactRational value) => (double)value.Numerator / (double)value.Denominator;
    private static string Text(JsonElement row, string key) => row.GetProperty(key).GetString()!;
    private static ExactRational R(JsonElement row, string key) => ExactRational.ParseInvariant(Text(row, key));

    private static JsonDocument ReadFixture(string relativePath)
    {
        DirectoryInfo? directory = new(AppContext.BaseDirectory);
        while (directory is not null)
        {
            var path = Path.Combine(directory.FullName, relativePath);
            if (File.Exists(Path.Combine(directory.FullName, "global.json")) && File.Exists(path))
                return JsonDocument.Parse(File.ReadAllText(path));
            directory = directory.Parent;
        }
        throw new InvalidOperationException("The pinned sound intensity level reference fixture is required.");
    }
}
