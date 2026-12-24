using System.Numerics;
using System.Text.Json;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

/// <summary>Expected-only mathematical references and unchanged substrate observations; no electrochemical law facade is invoked.</summary>
[TestClass]
public sealed class M16ElectrochemistryReferenceRedTests
{
    private const string OraclePath = "docs/planning/evidence/m16-electrochemistry-reference-oracles-rs771.json";

    [TestMethod]
    public void ObserveFrozenPolicyConstantIdentitiesAndHistoricalSourceInventory()
    {
        using var fixture = ReadFixture();
        var root = fixture.RootElement;
        Assert.AreEqual("expected-only-not-admitted", Text(root, "status"));
        Assert.AreEqual("f0be53f5113bb5f592378b6b1d9c0ae085216893", Text(root, "sourceResultCommit"));
        var policy = root.GetProperty("policy");
        Assert.AreEqual(4096, policy.GetProperty("exactBits").GetInt32());
        Assert.AreEqual(53, policy.GetProperty("finiteConversionBits").GetInt32());
        Assert.AreEqual("exact-rational", Text(policy.GetProperty("faraday"), "numericModel"));
        Assert.AreEqual("finite-binary64-approximate", Text(policy.GetProperty("nernst"), "numericModel"));
        Assert.IsFalse(policy.GetProperty("nernst").GetProperty("errorBoundGuaranteed").GetBoolean());
        var constants = root.GetProperty("constants");
        var f = PhysicalConstantCatalog.GetById("si.faraday-constant");
        var r = PhysicalConstantCatalog.GetById("si.molar-gas-constant");
        Assert.AreEqual(Value(constants, "faraday"), f.Measurement.Value.Value);
        Assert.AreEqual(Value(constants, "molarGas"), r.Measurement.Value.Value);
        Assert.AreEqual(Text(constants, "sourceId"), f.SourceId);
        Assert.AreEqual(Text(constants, "sourceId"), r.SourceId);
        CollectionAssert.AreEqual(Strings(constants.GetProperty("faradayFactors")), f.FactorIds.ToArray());
        CollectionAssert.AreEqual(Strings(constants.GetProperty("gasFactors")), r.FactorIds.ToArray());
        Assert.AreEqual(PhysicalConstantClassification.ExactDerived, f.Classification);
        Assert.AreEqual(PhysicalConstantClassification.ExactDerived, r.Classification);
        var inventory = root.GetProperty("sourceInventory");
        Assert.AreEqual(81, inventory.GetProperty("coreExported").GetInt32());
        Assert.AreEqual(18, inventory.GetProperty("standardExported").GetInt32());
        Assert.AreEqual(114, inventory.GetProperty("scientificExported").GetInt32());
        var pins = inventory.GetProperty("entries").EnumerateArray().ToArray();
        Assert.AreEqual(24, pins.Length);
        Assert.AreEqual(pins.Length, pins.Select(x => Text(x, "path")).Distinct(StringComparer.Ordinal).Count());
        Assert.IsTrue(pins.All(x => Text(x, "gitBlobSha").Length == 40 && Text(x, "gitBlobSha").All(Uri.IsHexDigit)));
        // Pins are historical evidence, physically protected by the structural Git diff.
        Console.WriteLine("MATH-RS771-INVENTORY|constants=2|pins=24|expectedOnly=true|PASS");
    }

    [TestMethod]
    public void VerifySixLiteralFaradayMagnitudeAndInverseReferencesOnExactSubstrate()
    {
        using var fixture = ReadFixture();
        var root = fixture.RootElement;
        var f = Value(root.GetProperty("constants"), "faraday");
        var constant = PhysicalConstantCatalog.GetById("si.faraday-constant").Measurement.Value;
        var rows = root.GetProperty("faradayRows").EnumerateArray().ToArray();
        Assert.AreEqual(6, rows.Length);
        Assert.AreEqual(rows.Length, rows.Select(x => Text(x, "id")).Distinct(StringComparer.Ordinal).Count());
        foreach (var row in rows)
        {
            var id = Text(row, "id");
            var amount = new AmountOfSubstance(Value(row, "amountMoles"));
            var z = row.GetProperty("electronCount").GetInt32();
            Assert.IsTrue(z > 0, id);
            var expected = Value(row, "chargeCoulombs");
            var factor = f * new ExactRational(z, 1);
            Assert.AreEqual(expected, factor * amount.BaseValue, id);
            Assert.AreEqual(amount.BaseValue, expected / factor, id);
            var charge = constant.Multiply(new DimensionlessScalar(new ExactRational(z, 1)).ToQuantity()).Multiply(amount.ToQuantity());
            Assert.AreEqual(new ElectricCharge(expected).ToQuantity(), charge, id);
            var provenance = new ChemicalDataProvenance(Text(row, "entityId"), Text(row, "sourceId"), Text(row, "sourceVersion"));
            Assert.AreEqual(Text(row, "entityId"), provenance.EntityId, id);
        }
        Assert.AreEqual(ExactRational.Zero, Value(rows.Single(x => Text(x, "id") == "zero"), "chargeCoulombs"));
        Console.WriteLine("MATH-RS771-FARADAY|rows=6|forward=6|inverse=6|magnitudeOnly=true|substrateOnly=true|PASS");
    }

    [TestMethod]
    public void VerifyTenLiteralExactNernstPrefactorsAndDeclaredOrientationMetadata()
    {
        using var fixture = ReadFixture();
        var root = fixture.RootElement;
        var rows = root.GetProperty("nernstRows").EnumerateArray().ToArray();
        var constants = root.GetProperty("constants");
        var f = Value(constants, "faraday");
        var r = Value(constants, "molarGas");
        var actualF = PhysicalConstantCatalog.GetById("si.faraday-constant").Measurement.Value;
        var actualR = PhysicalConstantCatalog.GetById("si.molar-gas-constant").Measurement.Value;
        Assert.AreEqual(10, rows.Length);
        Assert.AreEqual(rows.Length, rows.Select(x => Text(x, "id")).Distinct(StringComparer.Ordinal).Count());
        foreach (var row in rows)
        {
            var id = Text(row, "id");
            var temperature = new AbsoluteTemperature(Value(row, "temperatureKelvin"));
            var z = row.GetProperty("electronCount").GetInt32();
            var quotient = Value(row, "quotient");
            var reference = Value(row, "referenceVolts");
            var expected = Value(row, "prefactorVolts");
            Assert.IsTrue(temperature.BaseValue > ExactRational.Zero && z > 0 && quotient > ExactRational.Zero, id);
            Assert.AreEqual(expected, r * temperature.BaseValue / (f * new ExactRational(z, 1)), id);
            var prefactor = actualR.Multiply(temperature.ToQuantity()).Divide(actualF.Multiply(new DimensionlessScalar(new ExactRational(z, 1)).ToQuantity()));
            Assert.AreEqual(new Voltage(expected).ToQuantity(), prefactor, id);
            Assert.IsTrue(new[] { temperature.BaseValue, quotient, reference, expected }.All(x => Within(x, 53)), id);
            var referenceIdentity = new ChemicalDataProvenance(Text(row, "orientationId"), Text(row, "referenceSourceId"), Text(row, "sourceVersion"));
            var quotientIdentity = new ChemicalDataProvenance(Text(row, "orientationId"), Text(row, "quotientSourceId"), Text(row, "sourceVersion"));
            Assert.AreEqual(referenceIdentity.EntityId, quotientIdentity.EntityId, id);
            Assert.AreNotEqual(referenceIdentity.SourceId, quotientIdentity.SourceId, id);
            Assert.AreEqual("supplied-dimensionless-quotient", Text(row, "conventionId"), id);
            Assert.IsTrue(row.GetProperty("equilibriumModel").GetBoolean(), id);
        }
        var forward = rows.Single(x => Text(x, "id") == "above-unity");
        var reversed = rows.Single(x => Text(x, "id") == "reverse-orientation");
        Assert.AreEqual(ExactRational.One, Value(forward, "quotient") * Value(reversed, "quotient"));
        Assert.AreEqual(ExactRational.Zero, Value(forward, "referenceVolts") + Value(reversed, "referenceVolts"));
        Assert.AreNotEqual(Text(forward, "orientationId"), Text(reversed, "orientationId"));
        Console.WriteLine("MATH-RS771-PREFACTORS|rows=10|exactVoltageDimensions=true|orientationExplicit=true|substrateOnly=true|PASS");
    }

    [TestMethod]
    public void VerifyIndependentDecimalLogAndPotentialLiteralsAndObserveFiniteBackend()
    {
        using var fixture = ReadFixture();
        var root = fixture.RootElement;
        var rows = root.GetProperty("nernstRows").EnumerateArray().ToArray();
        var policy = root.GetProperty("policy").GetProperty("nernst");
        double voltsTolerance = policy.GetProperty("absoluteToleranceVolts").GetDouble();
        double logTolerance = policy.GetProperty("absoluteToleranceLogarithm").GetDouble();
        Assert.AreEqual(1e-12, voltsTolerance);
        Assert.AreEqual(1e-12, logTolerance);
        Assert.IsTrue(policy.GetProperty("nearUnityRequireCorrectionSign").GetBoolean());
        foreach (var row in rows)
        {
            var id = Text(row, "id");
            var q = Value(row, "quotient");
            var prefactor = Value(row, "prefactorVolts");
            var reference = Value(row, "referenceVolts");
            var independentLog = DecimalLog(ToDecimal(q));
            var independentPotential = ToDecimal(reference) - ToDecimal(prefactor) * independentLog;
            double expectedLog = row.GetProperty("logarithm").GetDouble();
            double expectedPotential = row.GetProperty("potentialVolts").GetDouble();
            Assert.AreEqual(expectedLog, (double)independentLog, logTolerance, id);
            Assert.AreEqual(expectedPotential, (double)independentPotential, voltsTolerance, id);
            var actual = BoundedSpecialFunctions64.EvaluateReal(SpecialFunctionKind64.NaturalLogarithm, ToDouble(q));
            Assert.IsTrue(actual.Succeeded, id);
            Assert.AreEqual(Text(policy, "providerId"), actual.ProviderId, id);
            Assert.AreEqual(Text(policy, "providerRuleId"), actual.RuleId, id);
            Assert.IsFalse(actual.ErrorBoundGuaranteed, id);
            Assert.AreEqual(expectedLog, actual.Value!.Value, logTolerance, id);
            // Test-only composition of already existing operations; not a new qualified law facade.
            double observed = ToDouble(reference) - ToDouble(prefactor) * actual.Value.Value;
            Assert.AreEqual(expectedPotential, observed, voltsTolerance, id);
            if (id.StartsWith("near-unity-", StringComparison.Ordinal))
            {
                Assert.AreEqual(global::System.Math.Sign(expectedPotential), global::System.Math.Sign(observed), id);
                Assert.AreEqual(global::System.Math.Sign(expectedLog), global::System.Math.Sign(actual.Value.Value), id);
            }
            if (q == ExactRational.One)
            {
                Assert.AreEqual(0m, independentLog, id);
                Assert.AreEqual(ToDouble(reference), observed, id);
            }
        }
        var forward = rows.Single(x => Text(x, "id") == "above-unity").GetProperty("potentialVolts").GetDouble();
        var reverse = rows.Single(x => Text(x, "id") == "reverse-orientation").GetProperty("potentialVolts").GetDouble();
        Assert.AreEqual(-forward, reverse, voltsTolerance);
        Console.WriteLine("MATH-RS771-NERNST|rows=10|independentDecimalSeries=true|unity=true|orientationReversal=true|nearUnitySign=true|substrateOnly=true|PASS");
    }

    [TestMethod]
    public void ObserveExpectedOnlyRefusalsAndIndependentConversionWitnesses()
    {
        using var fixture = ReadFixture();
        var root = fixture.RootElement;
        var rows = root.GetProperty("expectedOnlyRefusals").EnumerateArray().ToArray();
        Assert.AreEqual(26, rows.Length);
        Assert.AreEqual(rows.Length, rows.Select(x => Text(x, "id")).Distinct(StringComparer.Ordinal).Count());
        var expected = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["faraday-negative-amount"] = "nominal-admission",
            ["faraday-negative-charge"] = "invalid-input",
            ["faraday-zero-count"] = "invalid-input",
            ["faraday-negative-count"] = "invalid-input",
            ["faraday-fractional-count"] = "typed-admission",
            ["faraday-unbound-entity"] = "invalid-declaration",
            ["faraday-oversized-operand"] = "resource-limit",
            ["faraday-oversized-product"] = "resource-limit",
            ["nernst-zero-temperature"] = "invalid-input",
            ["nernst-negative-temperature"] = "nominal-admission",
            ["nernst-interval-temperature"] = "typed-admission",
            ["nernst-zero-count"] = "invalid-input",
            ["nernst-negative-count"] = "invalid-input",
            ["nernst-fractional-count"] = "typed-admission",
            ["nernst-zero-quotient"] = "invalid-input",
            ["nernst-negative-quotient"] = "invalid-input",
            ["nernst-below-envelope"] = "outside-qualified-range",
            ["nernst-above-envelope"] = "outside-qualified-range",
            ["nernst-missing-provenance"] = "invalid-declaration",
            ["nernst-orientation-mismatch"] = "invalid-declaration",
            ["nernst-missing-convention"] = "invalid-declaration",
            ["nernst-model-not-declared"] = "unsupported-model",
            ["nernst-oversized-operand"] = "resource-limit",
            ["nernst-primitive-conversion"] = "conversion-refused",
            ["nernst-derived-conversion"] = "conversion-refused",
            ["nernst-cancelled"] = "cancelled"
        };
        foreach (var row in rows)
        {
            Assert.AreEqual(expected[Text(row, "id")], Text(row, "expected"));
            Assert.IsFalse(string.IsNullOrWhiteSpace(Text(row, "witness")));
            Assert.IsTrue(Text(row, "model") is "faraday" or "nernst");
        }
        Assert.AreEqual(8, rows.Count(x => Text(x, "model") == "faraday"));
        Assert.AreEqual(18, rows.Count(x => Text(x, "model") == "nernst"));
        var policy = root.GetProperty("policy").GetProperty("nernst");
        var w = root.GetProperty("conversionWitnesses");
        var min = Value(policy, "minimumQuotient");
        var max = Value(policy, "maximumQuotient");
        var below = Value(w, "belowEnvelope");
        var above = Value(w, "aboveEnvelope");
        Assert.IsTrue(below < min && above > max && Within(below, 53) && Within(above, 53));
        var at53 = Value(w, "primitiveAt53");
        var above53 = Value(w, "primitiveAbove53");
        Assert.IsTrue(at53 >= min && at53 <= max && Within(at53, 53));
        Assert.IsTrue(above53 >= min && above53 <= max && Within(above53, 4096) && !Within(above53, 53));
        var constants = root.GetProperty("constants");
        var t = Value(w, "derivedTemperature");
        var z = w.GetProperty("derivedElectronCount").GetInt32();
        var derived = Value(constants, "molarGas") * t / (new ExactRational(z, 1) * Value(constants, "faraday"));
        Assert.AreEqual(Value(w, "derivedPrefactor"), derived);
        Assert.AreEqual((long)w.GetProperty("derivedDenominatorBits").GetInt32(), derived.Denominator.GetBitLength());
        Assert.IsTrue(t > ExactRational.Zero && Within(t, 53) && Within(derived, 4096) && !Within(derived, 53));
        var oversized = new ExactRational(BigInteger.One << 4096, BigInteger.One);
        Assert.IsFalse(Within(oversized, 4096));
        Assert.ThrowsExactly<ArithmeticException>(() => _ = ExactRationalBudget.Multiply(ExactRational.Zero, oversized, 4096));
        Assert.ThrowsExactly<ArithmeticException>(() => _ = ExactRationalBudget.Multiply(new ExactRational(BigInteger.One << 4095, 1), Value(constants, "faraday"), 4096));
        Console.WriteLine("MATH-RS771-REFUSALS|expectedOnly=26|faraday=8|nernst=18|primitive53=true|derived87=true|actualLawRefusals=false|PASS");
    }

    // Independent small reference calculation, no managed special-function call.
    private static decimal DecimalLog(decimal x)
    {
        if (x <= 0m) throw new ArgumentOutOfRangeException(nameof(x));
        int scale = 0;
        while (x < 1m) { x *= 2m; scale--; }
        while (x >= 2m) { x /= 2m; scale++; }
        return Series(x) + scale * Series(2m);
    }
    private static decimal Series(decimal x)
    {
        decimal y = (x - 1m) / (x + 1m);
        decimal y2 = y * y, term = y, sum = y;
        for (int k = 3; k < 161; k += 2)
        {
            term *= y2;
            sum += term / k;
        }
        return 2m * sum;
    }

    private static decimal ToDecimal(ExactRational value) => (decimal)value.Numerator / (decimal)value.Denominator;
    private static double ToDouble(ExactRational value) => (double)value.Numerator / (double)value.Denominator;
    private static bool Within(ExactRational value, int bits) =>
        BigInteger.Abs(value.Numerator).GetBitLength() <= bits && value.Denominator.GetBitLength() <= bits;
    private static string Text(JsonElement node, string key) => node.GetProperty(key).GetString()!;
    private static ExactRational Value(JsonElement node, string key) => ExactRational.ParseInvariant(Text(node, key));
    private static string[] Strings(JsonElement array) => array.EnumerateArray().Select(x => x.GetString()!).ToArray();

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
        throw new InvalidOperationException("The frozen RS771 electrochemistry oracle is required.");
    }
}
