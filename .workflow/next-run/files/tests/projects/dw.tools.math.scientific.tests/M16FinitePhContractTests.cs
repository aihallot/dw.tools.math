using System.Numerics;
using System.Text.Json;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

/// <summary>Expected-only pH contract and measured existing managed substrate, not a production pH implementation.</summary>
[TestClass]
public sealed class M16FinitePhContractTests
{
    private const string OraclePath = "docs/planning/evidence/m16-finite-ph-contract-oracles-rs746.json";

    [TestMethod]
    public void ObserveSevenAdditionalActivityRowsAgainstExistingLogSubstrate()
    {
        using var doc = ReadFixture();
        var policy = doc.RootElement.GetProperty("policy");
        var rows = doc.RootElement.GetProperty("activityRows").EnumerateArray().ToArray();
        Assert.AreEqual(7, rows.Length);
        foreach (var row in rows)
        {
            var input = R(row, "activity");
            Assert.IsTrue(input >= R(policy, "minimumActivity") && input <= R(policy, "maximumActivity"), Text(row, "id"));
            Assert.IsTrue(WithinBits(input, policy.GetProperty("conversionBits").GetInt32()), Text(row, "id"));
            ComparePh(row, input, policy);
        }
        Console.WriteLine("MATH-RS746-PH-ACTIVITY|rows=7|endpoints=true|nearUnity=true|substrateOnly=true|PASS");
    }

    [TestMethod]
    public void ObserveFiveAdditionalIdealProxyRowsWithExplicitExactReference()
    {
        using var doc = ReadFixture();
        var policy = doc.RootElement.GetProperty("policy");
        var rows = doc.RootElement.GetProperty("idealRows").EnumerateArray().ToArray();
        Assert.AreEqual(5, rows.Length);
        foreach (var row in rows)
        {
            var concentration = R(row, "concentration");
            var reference = R(row, "reference");
            var bits = policy.GetProperty("conversionBits").GetInt32();
            Assert.AreEqual(R(policy, "referenceConcentration"), reference, Text(row, "id"));
            Assert.IsTrue(WithinBits(concentration, bits) && WithinBits(reference, bits), Text(row, "id"));
            var ratio = ExactRationalBudget.Multiply(concentration,
                new ExactRational(reference.Denominator, reference.Numerator), policy.GetProperty("exactBits").GetInt32());
            Assert.AreEqual(R(row, "ratio"), ratio, Text(row, "id"));
            Assert.IsTrue(ratio >= R(policy, "minimumIdealRatio") && ratio <= R(policy, "maximumIdealRatio"), Text(row, "id"));
            Assert.IsTrue(WithinBits(ratio, bits), Text(row, "id"));
            ComparePh(row, ratio, policy);
        }
        Console.WriteLine("MATH-RS746-PH-IDEAL-PROXY|rows=5|explicitReference=true|ratioExact=true|substrateOnly=true|PASS");
    }

    [TestMethod]
    public void ObserveAdjacentExactRangeWitnessesAndMetadataInventory()
    {
        using var doc = ReadFixture();
        var root = doc.RootElement;
        var policy = root.GetProperty("policy");
        Assert.AreEqual(new ExactRational(1, 100000000000000L), R(policy, "minimumActivity"));
        Assert.AreEqual(new ExactRational(10, 1), R(policy, "maximumActivity"));
        Assert.AreEqual(new ExactRational(1, 100000000000000L), R(policy, "minimumIdealRatio"));
        Assert.AreEqual(new ExactRational(1, 100), R(policy, "maximumIdealRatio"));
        var witnesses = root.GetProperty("rangeRefusals").EnumerateArray().ToArray();
        Assert.AreEqual(4, witnesses.Length);
        foreach (var row in witnesses)
        {
            var ideal = Text(row, "model") == "ideal";
            var input = R(row, "input");
            var ratio = ideal ? ExactRationalBudget.Multiply(input, new ExactRational(1, 1000), 4096) : input;
            var min = R(policy, ideal ? "minimumIdealRatio" : "minimumActivity");
            var max = R(policy, ideal ? "maximumIdealRatio" : "maximumActivity");
            Assert.IsTrue(WithinBits(input, 53) && WithinBits(ratio, 53), Text(row, "id"));
            Assert.IsTrue(Text(row, "side") == "below" ? ratio < min : ratio > max, Text(row, "id"));
        }
        var pins = root.GetProperty("sourcePins").EnumerateArray().ToArray();
        Assert.AreEqual(7, pins.Length);
        Assert.AreEqual(pins.Length, pins.Select(x => Text(x, "path")).Distinct(StringComparer.Ordinal).Count());
        Assert.IsTrue(pins.All(x => Text(x, "blobSha").Length == 40));
        Assert.AreEqual("expected-only", Text(root, "status"));
        Assert.IsFalse(policy.GetProperty("errorBoundGuaranteed").GetBoolean());
        Console.WriteLine("MATH-RS746-PH-RANGES|adjacentRefusals=4|sourcePins=7|expectedOnly=true|PASS");
    }

    [TestMethod]
    public void ObserveExactResourceAndDistinctPrimitiveAndDerivedConversionWitnesses()
    {
        using var doc = ReadFixture();
        var policy = doc.RootElement.GetProperty("policy");
        var w = doc.RootElement.GetProperty("conversionWitnesses");
        int exactBits = policy.GetProperty("exactBits").GetInt32();
        int conversionBits = policy.GetProperty("conversionBits").GetInt32();
        Assert.AreEqual(4096, exactBits);
        Assert.AreEqual(53, conversionBits);
        var atBudget = new ExactRational(BigInteger.One << 4095, BigInteger.One);
        var aboveBudget = new ExactRational(BigInteger.One << 4096, BigInteger.One);
        var aboveDenominator = new ExactRational(BigInteger.One, BigInteger.One << 4096);
        Assert.AreEqual(atBudget, ExactRationalBudget.Multiply(atBudget, ExactRational.One, exactBits));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactRationalBudget.Multiply(aboveBudget, ExactRational.One, exactBits));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactRationalBudget.Multiply(aboveDenominator, ExactRational.One, exactBits));
        var at53 = R(w, "primitiveAt53");
        var above53 = R(w, "primitiveAbove53");
        Assert.IsTrue(WithinBits(at53, conversionBits));
        Assert.IsFalse(WithinBits(above53, conversionBits));
        Assert.IsTrue(above53 >= R(policy, "minimumActivity") && above53 <= R(policy, "maximumActivity"));
        var finite = Binary(at53);
        Assert.IsTrue(double.IsFinite(finite) && finite > 0d);
        var concentration = R(w, "idealConcentration");
        var reference = R(policy, "referenceConcentration");
        Assert.IsTrue(WithinBits(concentration, conversionBits) && WithinBits(reference, conversionBits));
        var ratio = ExactRationalBudget.Multiply(concentration, new ExactRational(reference.Denominator, reference.Numerator), exactBits);
        Assert.AreEqual(R(w, "derivedRatio"), ratio);
        Assert.IsTrue(ratio >= R(policy, "minimumIdealRatio") && ratio <= R(policy, "maximumIdealRatio"));
        Assert.AreEqual(w.GetProperty("derivedDenominatorBits").GetInt64(), ratio.Denominator.GetBitLength());
        Assert.IsFalse(WithinBits(ratio, conversionBits));
        Console.WriteLine("MATH-RS746-PH-CONVERSION|exactBits=4096|primitiveBits=53|derivedDenominatorBits=63|expectedOnly=true|PASS");
    }

    [TestMethod]
    public void ExistingLogProviderIdentityDomainAndCancellationRemainUnchanged()
    {
        using var doc = ReadFixture();
        var policy = doc.RootElement.GetProperty("policy");
        Assert.AreEqual(2.302585092994046d, Observe(10d, policy), 1e-14d);
        Assert.AreEqual(2.995732273553991d, Observe(20d, policy), 1e-12d);
        Refuse(SpecialFunctionStatus64.UnsupportedDomain, BoundedSpecialFunctions64.EvaluateReal(SpecialFunctionKind64.NaturalLogarithm, 0d));
        Refuse(SpecialFunctionStatus64.UnsupportedDomain, BoundedSpecialFunctions64.EvaluateReal(SpecialFunctionKind64.NaturalLogarithm, -1d));
        Refuse(SpecialFunctionStatus64.OutsideQualifiedRange, BoundedSpecialFunctions64.EvaluateReal(SpecialFunctionKind64.NaturalLogarithm, global::System.Math.BitIncrement(20d)));
        using var cts = new CancellationTokenSource();
        cts.Cancel();
        Refuse(SpecialFunctionStatus64.Cancelled, BoundedSpecialFunctions64.EvaluateReal(SpecialFunctionKind64.NaturalLogarithm, 0d, cancellationToken: cts.Token));
        Refuse(SpecialFunctionStatus64.Cancelled, BoundedSpecialFunctions64.EvaluateReal(SpecialFunctionKind64.NaturalLogarithm, 10d, cancellationToken: cts.Token));
        Console.WriteLine("MATH-RS746-PH-PROVIDER|existingManaged=true|cancellationPrecedence=true|nonpartial=true|PASS");
    }

    private static void ComparePh(JsonElement row, ExactRational ratio, JsonElement policy)
    {
        var input = Binary(ratio);
        Assert.IsTrue(double.IsFinite(input) && input > 0d, Text(row, "id"));
        var actual = -Observe(input, policy) / Observe(10d, policy);
        var expected = row.GetProperty("ph").GetDouble();
        Assert.IsTrue(double.IsFinite(actual), Text(row, "id"));
        Assert.AreEqual(expected, actual, policy.GetProperty("absoluteTolerancePh").GetDouble(), Text(row, "id"));
        if (Text(row, "id") is "activity-unity-below" or "activity-unity-above")
            Assert.AreEqual(global::System.Math.Sign(expected), global::System.Math.Sign(actual), Text(row, "id"));
    }

    private static double Observe(double input, JsonElement policy)
    {
        var result = BoundedSpecialFunctions64.EvaluateReal(SpecialFunctionKind64.NaturalLogarithm, input);
        Assert.AreEqual(Text(policy, "providerId"), result.ProviderId);
        Assert.AreEqual(Text(policy, "providerRuleId"), result.RuleId);
        Assert.IsTrue(result.Succeeded);
        Assert.IsFalse(result.ErrorBoundGuaranteed);
        Assert.IsNotNull(result.Value);
        return result.Value!.Value;
    }

    private static void Refuse(SpecialFunctionStatus64 expected, SpecialRealResult64 result)
    {
        Assert.AreEqual(expected, result.Status);
        Assert.IsFalse(result.Succeeded);
        Assert.IsNull(result.Value);
        Assert.IsFalse(result.ErrorBoundGuaranteed);
    }

    private static bool WithinBits(ExactRational value, int bits) =>
        BigInteger.Abs(value.Numerator).GetBitLength() <= bits && value.Denominator.GetBitLength() <= bits;
    private static double Binary(ExactRational value) => (double)value.Numerator / (double)value.Denominator;
    private static string Text(JsonElement row, string key) => row.GetProperty(key).GetString()!;
    private static ExactRational R(JsonElement row, string key) => ExactRational.ParseInvariant(Text(row, key));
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
        throw new InvalidOperationException("The pinned finite pH reference fixture is required.");
    }
}
