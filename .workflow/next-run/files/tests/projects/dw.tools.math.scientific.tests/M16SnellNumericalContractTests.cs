using System.Numerics;
using System.Text.Json;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

[TestClass]
public sealed class M16SnellNumericalContractTests
{
    private const string ContractPath = "docs/planning/evidence/m16-snell-numerical-contract-oracles-rs728.json";
    private const string ReferencePath = "docs/planning/evidence/m16-thermal-optical-acoustic-reference-oracles-rs721.json";

    [TestMethod]
    public void ExistingFourSnellRowsObserveManagedSineAndCandidatePrincipalInverse()
    {
        using var doc = ReadFixture(ReferencePath);
        var rows = doc.RootElement.GetProperty("refraction").GetProperty("rows").EnumerateArray().ToArray();
        Assert.AreEqual(4, rows.Length);
        foreach (var row in rows)
        {
            var id = row.GetProperty("id").GetString()!;
            var expectedSine = row.GetProperty("transmittedSine").GetDouble();
            var expectedAngle = row.GetProperty("transmittedRadians").GetDouble();
            var incident = Binary(R(row, "incidentRadians"));
            var ratio = Binary(R(row, "n1") / R(row, "n2"));
            var actual = ratio * ObserveSine(incident);
            Assert.AreEqual(expectedSine, actual, 1e-12, id);
            Assert.AreEqual(expectedAngle, global::System.Math.Asin(actual), 1e-12, id);
        }
    }

    [TestMethod]
    public void IndependentConditioningRowsObserveBothSidesOfTheCriticalGuard()
    {
        using var doc = ReadFixture(ContractPath);
        var policy = doc.RootElement.GetProperty("policy");
        var guard = policy.GetProperty("criticalGuard").GetDouble();
        var tolerance = policy.GetProperty("sineAbsoluteTolerance").GetDouble();
        Assert.AreEqual(1e-10d, guard);
        var rows = doc.RootElement.GetProperty("conditioningRows").EnumerateArray().ToArray();
        Assert.AreEqual(10, rows.Length);
        int success = 0, near = 0, reflection = 0;
        foreach (var row in rows)
        {
            var id = row.GetProperty("id").GetString()!;
            var expectedSine = row.GetProperty("transmittedSine").GetDouble();
            var ratio = Binary(R(row, "n1") / R(row, "n2"));
            var actual = ratio * ObserveSine(Binary(R(row, "incidentRadians")));
            Assert.AreEqual(expectedSine, actual, tolerance, id);
            switch (row.GetProperty("expectedStatus").GetString())
            {
                case "Success":
                    success++;
                    Assert.IsTrue(actual >= 0d && actual < 1d - guard, id);
                    var expectedAngle = row.GetProperty("transmittedRadians").GetDouble();
                    Assert.AreEqual(expectedAngle, global::System.Math.Asin(actual),
                        row.GetProperty("angleAbsoluteTolerance").GetDouble(), id);
                    if (R(row, "incidentRadians") > ExactRational.Zero)
                        Assert.IsTrue(actual > 0d, id);
                    break;
                case "NearCritical":
                    near++;
                    Assert.IsTrue(actual >= 1d - guard && actual <= 1d + guard, id);
                    Assert.AreEqual(JsonValueKind.Null, row.GetProperty("transmittedRadians").ValueKind, id);
                    break;
                case "TotalInternalReflection":
                    reflection++;
                    Assert.IsTrue(actual > 1d + guard, id);
                    Assert.AreEqual(JsonValueKind.Null, row.GetProperty("transmittedRadians").ValueKind, id);
                    break;
                default: Assert.Fail("Unexpected fixture status: " + id); break;
            }
        }
        Assert.AreEqual(6, success);
        Assert.AreEqual(2, near);
        Assert.AreEqual(2, reflection);
        Console.WriteLine("MATH-RS728-SNELL-CONDITIONING|rows=10|success=6|nearCritical=2|tir=2|substrateOnly=true|PASS");
    }

    [TestMethod]
    public void IndependentPrincipalInverseRowsObserveNarrowBclCandidate()
    {
        using var doc = ReadFixture(ContractPath);
        var rows = doc.RootElement.GetProperty("inverseRows").EnumerateArray().ToArray();
        Assert.AreEqual(5, rows.Length);
        foreach (var row in rows)
        {
            var id = row.GetProperty("id").GetString()!;
            var sine = Binary(R(row, "sine"));
            var expected = row.GetProperty("expectedRadians").GetDouble();
            var actual = global::System.Math.Asin(sine);
            Assert.IsTrue(double.IsFinite(actual) && actual >= 0d && actual <= global::System.Math.PI / 2d, id);
            Assert.AreEqual(expected, actual, row.GetProperty("absoluteTolerance").GetDouble(), id);
        }
    }

    [TestMethod]
    public void ExactRangeAndConversionWitnessesPreserveDistinctAdmissionBoundaries()
    {
        using var doc = ReadFixture(ContractPath);
        var p = doc.RootElement.GetProperty("policy");
        var min = R(p, "minimumIndex");
        var max = R(p, "maximumIndex");
        var incidentLimit = R(p, "maximumIncidentRadians");
        var forwardUpper = R(p, "definitelyBeyondForwardRadians");
        Assert.AreEqual(new ExactRational(1, 16), min);
        Assert.AreEqual(new ExactRational(16, 1), max);
        Assert.AreEqual(new ExactRational(3, 2), incidentLimit);
        Assert.IsTrue(incidentLimit < forwardUpper && forwardUpper < new ExactRational(2, 1));
        Assert.IsTrue(Binary(forwardUpper) > global::System.Math.PI / 2d);
        Assert.AreEqual(R(p, "minimumRatio"), min / max);
        Assert.AreEqual(R(p, "maximumRatio"), max / min);
        Assert.IsTrue(new ExactRational(3, 4) >= min && new ExactRational(3, 4) <= max);
        Assert.IsTrue(new ExactRational(1, 17) < min && new ExactRational(17, 1) > max);
        Assert.IsTrue(new ExactRational(1500001, 1000000) > incidentLimit);

        var atConversion = new ExactRational(1, (BigInteger.One << 53) - BigInteger.One);
        var aboveConversion = new ExactRational(1, BigInteger.One << 53);
        var atExactBudget = new ExactRational(1, BigInteger.One << 4095);
        var aboveExactBudget = new ExactRational(1, BigInteger.One << 4096);
        Assert.AreEqual(53, p.GetProperty("conversionBits").GetInt32());
        Assert.AreEqual(4096, p.GetProperty("exactBudgetBits").GetInt32());
        Assert.AreEqual(53L, atConversion.Denominator.GetBitLength());
        Assert.AreEqual(54L, aboveConversion.Denominator.GetBitLength());
        Assert.AreEqual(4096L, atExactBudget.Denominator.GetBitLength());
        Assert.AreEqual(4097L, aboveExactBudget.Denominator.GetBitLength());
        Assert.IsTrue(Binary(atConversion) > 0d);
        Assert.AreEqual(atExactBudget, ExactRationalBudget.Multiply(atExactBudget, ExactRational.One, 4096));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactRationalBudget.Multiply(aboveExactBudget, ExactRational.One, 4096));

        var first = new ExactRational(134217729, 134217728);
        var second = new ExactRational(134217731, 134217727);
        Assert.IsTrue(first >= min && first <= max && second >= min && second <= max);
        Assert.IsTrue(first.Numerator.GetBitLength() <= 53 && first.Denominator.GetBitLength() <= 53);
        Assert.IsTrue(second.Numerator.GetBitLength() <= 53 && second.Denominator.GetBitLength() <= 53);
        var ratio = first / second;
        Assert.AreEqual(54L, ratio.Numerator.GetBitLength());
        Assert.AreEqual(55L, ratio.Denominator.GetBitLength());

        var pins = doc.RootElement.GetProperty("sourceInventory").EnumerateArray().ToArray();
        Assert.AreEqual(9, pins.Length);
        Assert.AreEqual(9, pins.Select(x => x.GetProperty("path").GetString()).Distinct(StringComparer.Ordinal).Count());
        Assert.IsTrue(pins.All(x => x.GetProperty("blobSha").GetString() is { Length: 40 } sha &&
            sha.All(char.IsAsciiHexDigitLower)));
        Assert.IsFalse(p.GetProperty("errorBoundGuaranteed").GetBoolean());
    }

    [TestMethod]
    public void ExistingSineProviderRetainsIdentityDomainAndCancellationWithoutArcsineAdmission()
    {
        using var doc = ReadFixture(ContractPath);
        var p = doc.RootElement.GetProperty("policy");
        var provider = p.GetProperty("sineProviderId").GetString();
        var result = BoundedSpecialFunctions64.EvaluateReal(SpecialFunctionKind64.Sine, 0.5d);
        Assert.AreEqual(provider, result.ProviderId);
        Assert.AreEqual(BoundedSpecialFunctions64.RuleId, result.RuleId);
        Assert.AreEqual(SpecialAngleConvention64.Radians, result.AngleConvention);
        Assert.IsTrue(result.Succeeded);
        Assert.IsFalse(result.ErrorBoundGuaranteed);
        Assert.IsFalse(Enum.GetNames<SpecialFunctionKind64>().Any(n => n.Contains("asin", StringComparison.OrdinalIgnoreCase) ||
            n.Contains("arcsin", StringComparison.OrdinalIgnoreCase)));
        CheckRefusal(SpecialFunctionStatus64.InvalidPolicy,
            BoundedSpecialFunctions64.EvaluateReal((SpecialFunctionKind64)int.MaxValue, 0.5d));
        CheckRefusal(SpecialFunctionStatus64.InvalidInput,
            BoundedSpecialFunctions64.EvaluateReal(SpecialFunctionKind64.Sine, double.NaN));
        CheckRefusal(SpecialFunctionStatus64.OutsideQualifiedRange,
            BoundedSpecialFunctions64.EvaluateReal(SpecialFunctionKind64.Sine, 21d));
        using var cancelled = new CancellationTokenSource();
        cancelled.Cancel();
        CheckRefusal(SpecialFunctionStatus64.Cancelled,
            BoundedSpecialFunctions64.EvaluateReal(SpecialFunctionKind64.Sine, double.NaN,
                cancellationToken: cancelled.Token));
        Assert.AreNotEqual(provider, p.GetProperty("inverseProviderId").GetString());
        Console.WriteLine("MATH-RS728-SNELL-SUBSTRATE|sine=existing|asin=candidate-only|cancellation=observed|PASS");
    }

    private static void CheckRefusal(SpecialFunctionStatus64 expected, SpecialRealResult64 result)
    {
        Assert.AreEqual(expected, result.Status);
        Assert.IsFalse(result.Succeeded);
        Assert.IsNull(result.Value);
    }

    private static double ObserveSine(double radians)
    {
        var result = BoundedSpecialFunctions64.EvaluateReal(SpecialFunctionKind64.Sine, radians);
        Assert.IsTrue(result.Succeeded);
        Assert.IsFalse(result.ErrorBoundGuaranteed);
        return result.Value!.Value;
    }

    private static ExactRational R(JsonElement row, string key) =>
        ExactRational.ParseInvariant(row.GetProperty(key).GetString()!);

    private static double Binary(ExactRational value) =>
        (double)value.Numerator / (double)value.Denominator;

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
        throw new InvalidOperationException("The pinned Snell reference fixture is required.");
    }
}
