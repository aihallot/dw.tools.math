using System.Numerics;
using System.Text.Json;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

[TestClass]
public sealed class M16IndependentElectrochemistryNumericalTests
{
    private const string OraclePath = "docs/planning/evidence/m16-electrochemistry-reference-oracles-rs771.json";
    private const string LedgerPath = "docs/discovery/qualification/m16-electrochemistry-api-disposition-rs776.json";
    private const string Convention = "supplied-dimensionless-quotient";
    private static readonly ChemicalDataProvenance Reference = new("rs778.orientation", "rs778.reference", "1");
    private static readonly ChemicalDataProvenance Quotient = new("rs778.orientation", "rs778.quotient", "2");

    [TestMethod]
    public void LiteralFaradayRowsMatchIndependentIntegerProductsAndBothPublicDirections()
    {
        using var oracle = Read(OraclePath);
        using var ledger = Read(LedgerPath);
        var root = oracle.RootElement;
        var faraday = Value(root.GetProperty("constants"), "faraday");
        Assert.AreEqual(faraday, PhysicalConstantCatalog.GetById("si.faraday-constant").Measurement.Value.Value);
        var rows = root.GetProperty("faradayRows").EnumerateArray().ToArray();
        Assert.AreEqual(6, rows.Length);
        AssertReferenceIds(rows, ledger.RootElement, "faraday-magnitude-inverse");
        foreach (var row in rows)
        {
            var id = Text(row, "id");
            var amount = Value(row, "amountMoles");
            var z = row.GetProperty("electronCount").GetInt32();
            var charge = Value(row, "chargeCoulombs");
            // Cross-multiplied integer identity, without the checked physical-law kernel.
            Assert.AreEqual(charge.Numerator * faraday.Denominator * amount.Denominator,
                faraday.Numerator * z * amount.Numerator * charge.Denominator, id);
            var count = new ElectronStoichiometry(z);
            var provenance = new ChemicalDataProvenance(Text(row, "entityId"), Text(row, "sourceId"), Text(row, "sourceVersion"));
            ElectricCharge actual = ExactFaradayRelations.ChargeMagnitudeFromAmount(new AmountOfSubstance(amount), count, provenance);
            AmountOfSubstance inverse = ExactFaradayRelations.AmountFromChargeMagnitude(new ElectricCharge(charge), count, provenance);
            Assert.AreEqual(charge, actual.BaseValue, id);
            Assert.AreEqual(amount, inverse.BaseValue, id);
            Assert.AreEqual(new DimensionVector(0, 0, 1, 1, 0, 0, 0, 0), actual.ToQuantity().Dimension, id);
            Assert.AreEqual(new DimensionVector(0, 0, 0, 0, 0, 1, 0, 0), inverse.ToQuantity().Dimension, id);
            Assert.AreEqual(new AmountOfSubstance(amount), ExactFaradayRelations.AmountFromChargeMagnitude(actual, count, provenance), id);
        }
        Console.WriteLine("MATH-RS778-FARADAY|rows=6|forward=6|inverse=6|independentIntegerIdentity=true|PASS");
    }

    [TestMethod]
    public void LiteralNernstRowsMatchIndependentReducedPrefactorAndDecimalLogOracle()
    {
        using var oracle = Read(OraclePath);
        using var ledger = Read(LedgerPath);
        var root = oracle.RootElement;
        var constants = root.GetProperty("constants");
        var f = Value(constants, "faraday");
        var r = Value(constants, "molarGas");
        Assert.AreEqual(r, PhysicalConstantCatalog.GetById("si.molar-gas-constant").Measurement.Value.Value);
        Assert.AreEqual(f, PhysicalConstantCatalog.GetById("si.faraday-constant").Measurement.Value.Value);
        var policy = root.GetProperty("policy").GetProperty("nernst");
        Assert.AreEqual(1e-12, policy.GetProperty("absoluteToleranceVolts").GetDouble());
        var rows = root.GetProperty("nernstRows").EnumerateArray().ToArray();
        Assert.AreEqual(10, rows.Length);
        AssertReferenceIds(rows, ledger.RootElement, "nernst-potential");
        var potentials = new Dictionary<string, double>(StringComparer.Ordinal);
        foreach (var row in rows)
        {
            var id = Text(row, "id");
            var t = Value(row, "temperatureKelvin");
            int z = row.GetProperty("electronCount").GetInt32();
            var q = Value(row, "quotient");
            var e0 = Value(row, "referenceVolts");
            var prefactor = Prefactor(r, f, t, z);
            Assert.AreEqual(Value(row, "prefactorVolts"), prefactor, id);
            Assert.IsTrue(Within53(t) && Within53(q) && Within53(e0) && Within53(prefactor), id);
            var log = IndependentLog(ToDecimal(q));
            var independentVolts = (double)(ToDecimal(e0) - ToDecimal(prefactor) * log);
            var literal = row.GetProperty("potentialVolts").GetDouble();
            Assert.AreEqual(row.GetProperty("logarithm").GetDouble(), (double)log, 1e-12, id);
            Assert.AreEqual(literal, independentVolts, 1e-12, id);
            var reference = new ChemicalDataProvenance(Text(row, "orientationId"), Text(row, "referenceSourceId"), Text(row, "sourceVersion"));
            var quotient = new ChemicalDataProvenance(Text(row, "orientationId"), Text(row, "quotientSourceId"), Text(row, "sourceVersion"));
            var actual = FiniteNernst64.Evaluate(new AbsoluteTemperature(t), new ElectronStoichiometry(z), new ReactionQuotient(q),
                new Voltage(e0), reference, quotient, Text(row, "conventionId"), row.GetProperty("equilibriumModel").GetBoolean());
            Assert.AreEqual(FiniteNernstStatus64.Success, actual.Status, id);
            Assert.IsTrue(actual.Succeeded, id);
            Assert.IsFalse(actual.ErrorBoundGuaranteed, id);
            Assert.AreSame(reference, actual.ReferenceProvenance, id);
            Assert.AreSame(quotient, actual.QuotientProvenance, id);
            Assert.AreEqual(Text(row, "conventionId"), actual.ConventionId, id);
            Assert.IsTrue(actual.EquilibriumModelDeclared, id);
            Assert.AreEqual("dw-math-finite-nernst-1", actual.RuleId, id);
            Assert.AreEqual("supplied-dimensionless-equilibrium-quotient", actual.ModelId, id);
            var volts = actual.PotentialVolts!.Value;
            Assert.IsTrue(double.IsFinite(volts), id);
            Assert.AreEqual(independentVolts, volts, 1e-12, id);
            Assert.AreEqual(literal, volts, 1e-12, id);
            if (id.StartsWith("near-unity-", StringComparison.Ordinal))
                Assert.AreEqual(global::System.Math.Sign(independentVolts), global::System.Math.Sign(volts), id);
            if (q == ExactRational.One)
                Assert.AreEqual((double)ToDecimal(e0), volts, id);
            potentials.Add(id, volts);
        }
        Assert.AreEqual(-potentials["above-unity"], potentials["reverse-orientation"], 1e-12);
        Assert.IsTrue(potentials["below-unity"] > potentials["unity"]);
        Assert.IsTrue(potentials["above-unity"] < potentials["unity"]);
        Console.WriteLine("MATH-RS778-NERNST|rows=10|independentDecimalLog=true|prefactorReferenceOnly=true|toleranceVolts=1e-12|nearUnitySign=true|PASS");
    }

    [TestMethod]
    public void FaradayLiteralRuntimeAndNominalRefusalsMatchFrozenIdentities()
    {
        var count = new ElectronStoichiometry(BigInteger.One);
        var zero = default(AmountOfSubstance);
        var negative = new ElectricCharge(R("-1"));
        var oversized = new ElectronStoichiometry(BigInteger.One << 4096);
        var edge = new AmountOfSubstance(new ExactRational(BigInteger.One << 4095, BigInteger.One));
        var observed = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["faraday-negative-amount"] = ExceptionName<ArgumentOutOfRangeException>(() => _ = new AmountOfSubstance(R("-1"))),
            ["faraday-negative-charge"] = ExceptionName<ArgumentOutOfRangeException>(() => _ = ExactFaradayRelations.AmountFromChargeMagnitude(negative, count, Reference)),
            ["faraday-zero-count"] = ExceptionName<ArgumentOutOfRangeException>(() => _ = ExactFaradayRelations.ChargeMagnitudeFromAmount(zero, default, Reference)),
            ["faraday-negative-count"] = ExceptionName<ArgumentOutOfRangeException>(() => _ = ExactFaradayRelations.ChargeMagnitudeFromAmount(zero, new ElectronStoichiometry(BigInteger.MinusOne), Reference)),
            ["faraday-unbound-entity"] = ExceptionName<ArgumentNullException>(() => _ = ExactFaradayRelations.ChargeMagnitudeFromAmount(zero, count, null!)),
            ["faraday-oversized-operand"] = ExceptionName<ArithmeticException>(() => _ = ExactFaradayRelations.ChargeMagnitudeFromAmount(zero, oversized, Reference)),
            ["faraday-oversized-product"] = ExceptionName<ArithmeticException>(() => _ = ExactFaradayRelations.ChargeMagnitudeFromAmount(edge, count, Reference))
        };
        Assert.ThrowsExactly<ArgumentNullException>(() => ExactFaradayRelations.AmountFromChargeMagnitude(default, oversized, null!));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactFaradayRelations.AmountFromChargeMagnitude(default, oversized, Reference));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactFaradayRelations.AmountFromChargeMagnitude(default, default, Reference));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactFaradayRelations.AmountFromChargeMagnitude(default, new ElectronStoichiometry(BigInteger.MinusOne), Reference));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactFaradayRelations.ChargeMagnitudeFromAmount(zero, new ElectronStoichiometry(BigInteger.One << 4095), Reference));
        AssertObservations(observed, row => Text(row, "model") == "faraday" && Text(row, "expected") != "typed-admission", 7);
        Console.WriteLine("MATH-RS778-FARADAY-REFUSALS|identities=7|nominalAndLawDistinct=true|zeroAdmission=true|PASS");
    }

    [TestMethod]
    public void NernstLiteralDomainDeclarationAndModelRefusalsRemainNonpartial()
    {
        var t = new AbsoluteTemperature(R("300"));
        var z = new ElectronStoichiometry(2);
        var q = new ReactionQuotient(R("2"));
        var e0 = new Voltage(R("1/4"));
        var mismatch = new ChemicalDataProvenance("RS778.orientation", "rs778.other", "3");
        var missing = FiniteNernst64.Evaluate(t, z, q, e0, null, Quotient, Convention, true);
        var different = FiniteNernst64.Evaluate(t, z, q, e0, Reference, mismatch, Convention, true);
        var noConvention = FiniteNernst64.Evaluate(t, z, q, e0, Reference, Quotient, "", true);
        var noModel = Eval(model: false);
        var observed = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["nernst-zero-temperature"] = Refused(FiniteNernstStatus64.InvalidInput, Eval(t: R("0"))),
            ["nernst-negative-temperature"] = ExceptionName<ArgumentOutOfRangeException>(() => _ = new AbsoluteTemperature(R("-1"))),
            ["nernst-zero-count"] = Refused(FiniteNernstStatus64.InvalidInput, Eval(z: BigInteger.Zero)),
            ["nernst-negative-count"] = Refused(FiniteNernstStatus64.InvalidInput, Eval(z: BigInteger.MinusOne)),
            ["nernst-zero-quotient"] = Refused(FiniteNernstStatus64.InvalidInput, Eval(q: R("0"))),
            ["nernst-negative-quotient"] = Refused(FiniteNernstStatus64.InvalidInput, Eval(q: R("-1"))),
            ["nernst-missing-provenance"] = Refused(FiniteNernstStatus64.InvalidDeclaration, missing),
            ["nernst-orientation-mismatch"] = Refused(FiniteNernstStatus64.InvalidDeclaration, different),
            ["nernst-missing-convention"] = Refused(FiniteNernstStatus64.InvalidDeclaration, noConvention),
            ["nernst-model-not-declared"] = Refused(FiniteNernstStatus64.UnsupportedModel, noModel)
        };
        Assert.IsNull(missing.ReferenceProvenance);
        Assert.AreSame(Quotient, missing.QuotientProvenance);
        var noQuotient = FiniteNernst64.Evaluate(t, z, q, e0, Reference, null, Convention, true);
        Refused(FiniteNernstStatus64.InvalidDeclaration, noQuotient);
        Assert.AreSame(Reference, noQuotient.ReferenceProvenance);
        Assert.IsNull(noQuotient.QuotientProvenance);
        Assert.AreSame(mismatch, different.QuotientProvenance);
        Assert.AreSame(Reference, different.ReferenceProvenance);
        Assert.IsNull(noConvention.ConventionId);
        Assert.IsFalse(noModel.EquilibriumModelDeclared);
        foreach (var convention in new string?[] { null, " ", "invalid token", "é", new string('a', 129) })
        {
            var refused = FiniteNernst64.Evaluate(t, z, q, e0, Reference, Quotient, convention, true);
            Refused(FiniteNernstStatus64.InvalidDeclaration, refused);
            Assert.IsNull(refused.ConventionId);
        }
        Refused(FiniteNernstStatus64.InvalidInput, Eval(q: R("0"), model: false));
        AssertObservations(observed, row => Text(row, "model") == "nernst" &&
            Text(row, "expected") is "invalid-input" or "nominal-admission" or "invalid-declaration" or "unsupported-model", 10);
        Console.WriteLine("MATH-RS778-NERNST-DOMAIN|identities=10|metadataPreserved=true|nonpartial=true|PASS");
    }

    [TestMethod]
    public void NernstLiteralRangeBudgetConversionAndCancellationWitnessesAreIndependent()
    {
        using var oracle = Read(OraclePath);
        var root = oracle.RootElement;
        var w = root.GetProperty("conversionWitnesses");
        var below = Value(w, "belowEnvelope");
        var above = Value(w, "aboveEnvelope");
        var at53 = Value(w, "primitiveAt53");
        var above53 = Value(w, "primitiveAbove53");
        var derivedT = Value(w, "derivedTemperature");
        int derivedZ = w.GetProperty("derivedElectronCount").GetInt32();
        var c = root.GetProperty("constants");
        var derived = Prefactor(Value(c, "molarGas"), Value(c, "faraday"), derivedT, derivedZ);
        Assert.AreEqual(Value(w, "derivedPrefactor"), derived);
        Assert.AreEqual((long)w.GetProperty("derivedDenominatorBits").GetInt32(), derived.Denominator.GetBitLength());
        Assert.IsTrue(Within53(derivedT));
        Assert.IsFalse(Within53(derived));
        Assert.IsTrue(Within53(at53));
        Assert.IsFalse(Within53(above53));
        Assert.IsTrue(below < R("1/100000000000000") && above > R("10"));
        Assert.IsTrue(Within53(below) && Within53(above));
        var huge = BigInteger.One << 4096;
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        var cancelled = Eval(token: cancellation.Token);
        var observed = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["nernst-below-envelope"] = Refused(FiniteNernstStatus64.OutsideQualifiedRange, Eval(q: below)),
            ["nernst-above-envelope"] = Refused(FiniteNernstStatus64.OutsideQualifiedRange, Eval(q: above)),
            ["nernst-oversized-operand"] = Refused(FiniteNernstStatus64.ResourceLimit, Eval(t: R("0"), q: new ExactRational(huge, BigInteger.One))),
            ["nernst-primitive-conversion"] = Refused(FiniteNernstStatus64.ConversionRefused, Eval(q: above53)),
            ["nernst-derived-conversion"] = Refused(FiniteNernstStatus64.ConversionRefused, Eval(t: derivedT, z: derivedZ, q: R("2"), e: R("0"))),
            ["nernst-cancelled"] = Refused(FiniteNernstStatus64.Cancelled, cancelled)
        };
        Refused(FiniteNernstStatus64.ConversionRefused, Eval(t: derivedT, z: derivedZ, q: R("1"), e: R("0")));
        Refused(FiniteNernstStatus64.ResourceLimit, Eval(z: huge, q: R("1"), model: false));
        Refused(FiniteNernstStatus64.ResourceLimit, Eval(e: new ExactRational(-huge, BigInteger.One), q: R("1")));
        Refused(FiniteNernstStatus64.UnsupportedModel, Eval(q: above53, model: false));
        Refused(FiniteNernstStatus64.Cancelled, FiniteNernst64.Evaluate(default, new ElectronStoichiometry(huge), default,
            default, null, Quotient, "invalid convention", false, cancellation.Token));
        Assert.AreSame(Reference, cancelled.ReferenceProvenance);
        Assert.AreSame(Quotient, cancelled.QuotientProvenance);
        Assert.IsTrue(Eval(q: at53).Succeeded);
        Assert.IsTrue(Eval(q: R("1/100000000000000")).Succeeded);
        Assert.IsTrue(Eval(q: R("10")).Succeeded);
        AssertObservations(observed, row => Text(row, "model") == "nernst" &&
            Text(row, "expected") is "outside-qualified-range" or "resource-limit" or "conversion-refused" or "cancelled", 6);
        Console.WriteLine("MATH-RS778-NERNST-NUMERICAL-REFUSALS|identities=6|primitive53=true|derived87=true|unityChecks=true|nonpartial=true|PASS");
    }

    [TestMethod]
    public void LiteralProvenanceConstructionAndRetainedTypedCompilerIdentitiesAreDistinct()
    {
        // Close the equivalent-null-object limitation recorded by RS776 using literal field admission.
        Assert.ThrowsExactly<ArgumentNullException>(() => _ = new ChemicalDataProvenance(null!, "source", "1"));
        Assert.ThrowsExactly<ArgumentNullException>(() => _ = new ChemicalDataProvenance("entity", null!, "1"));
        Assert.ThrowsExactly<ArgumentNullException>(() => _ = new ChemicalDataProvenance("entity", "source", null!));
        Assert.ThrowsExactly<ArgumentException>(() => _ = new ChemicalDataProvenance("", "source", "1"));
        Assert.ThrowsExactly<ArgumentException>(() => _ = new ChemicalDataProvenance("entity", "", "1"));
        Assert.ThrowsExactly<ArgumentException>(() => _ = new ChemicalDataProvenance("entity", "source", ""));
        Assert.ThrowsExactly<ArgumentException>(() => _ = new ChemicalDataProvenance("entity", "invalid source", "1"));
        Assert.ThrowsExactly<ArgumentException>(() => _ = new ChemicalDataProvenance("entity", "source", "é"));
        using var ledger = Read(LedgerPath);
        using var receipt = Read(".aura/workflow/reports/RS775/attempt-001.json");
        var root = ledger.RootElement;
        var validation = receipt.RootElement.GetProperty("validations")[0];
        Assert.AreEqual("succeeded", Text(receipt.RootElement, "outcome"));
        Assert.AreEqual("math-rs775-actual-electrochemistry-compiler-contracts", Text(validation, "Id"));
        Assert.AreEqual(0, validation.GetProperty("ExitCode").GetInt32());
        var lines = Text(validation, "StandardOutput").Split('\n').Select(x => x.Trim()).ToArray();
        var typed = root.GetProperty("referenceCoverage").GetProperty("refusalRows").EnumerateArray()
            .Where(x => Text(x, "expected") == "typed-admission").ToArray();
        Assert.AreEqual(3, typed.Length);
        var expectedCases = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["faraday-fractional-count"] = "fractional-electron-count",
            ["nernst-fractional-count"] = "fractional-electron-count",
            ["nernst-interval-temperature"] = "nernst-temperature-interval"
        };
        var observed = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var row in typed)
        {
            var id = Text(row, "id");
            var evidence = row.GetProperty("evidence");
            var caseId = expectedCases[id];
            Assert.AreEqual(caseId, Text(evidence, "caseId"), id);
            Assert.AreEqual("RS775", Text(evidence, "runId"), id);
            Assert.AreEqual("CS1503", Text(evidence, "diagnostic"), id);
            Assert.IsTrue(lines.Contains("MATH-RS775-CASE|id=" + caseId + "|diagnostics=CS1503|PASS"), id);
            observed.Add(id, "CS1503");
        }
        AssertObservations(observed, row => Text(row, "expected") == "typed-admission", 3);
        Assert.AreEqual(2, expectedCases.Values.Distinct(StringComparer.Ordinal).Count());
        Console.WriteLine("MATH-RS778-PROVENANCE-COMPILER|literalMissingFields=6|typedIdentities=3|distinctCompilerCases=2|allFrozenIdentities=26|PASS");
    }

    private static void AssertReferenceIds(JsonElement[] rows, JsonElement ledger, string category)
    {
        var recorded = ledger.GetProperty("referenceCoverage").GetProperty("rows").EnumerateArray()
            .Where(x => Text(x, "category") == category).Select(x => Text(x, "id")).ToArray();
        CollectionAssert.AreEquivalent(rows.Select(x => Text(x, "id")).ToArray(), recorded);
    }

    private static void AssertObservations(Dictionary<string, string> observed, Func<JsonElement, bool> predicate, int count)
    {
        using var oracle = Read(OraclePath);
        using var ledger = Read(LedgerPath);
        var rows = oracle.RootElement.GetProperty("expectedOnlyRefusals").EnumerateArray().ToArray();
        var disposition = ledger.RootElement.GetProperty("referenceCoverage").GetProperty("refusalRows").EnumerateArray()
            .ToDictionary(x => Text(x, "id"), StringComparer.Ordinal);
        Assert.AreEqual(26, rows.Length);
        Assert.AreEqual(rows.Length, disposition.Count);
        var selected = rows.Where(predicate).ToArray();
        Assert.AreEqual(count, selected.Length);
        CollectionAssert.AreEquivalent(selected.Select(x => Text(x, "id")).ToArray(), observed.Keys.ToArray());
        foreach (var row in selected)
        {
            var id = Text(row, "id");
            var entry = disposition[id];
            Assert.AreEqual(Text(row, "expected"), Text(entry, "expected"), id);
            Assert.AreEqual(Text(row, "witness"), Text(entry, "witness"), id);
            Assert.AreEqual(observed[id], Text(entry, "observedOutcome"), id);
        }
    }

    private static string ExceptionName<T>(Action action) where T : Exception
    {
        Assert.ThrowsExactly<T>(action);
        return typeof(T).Name;
    }

    private static string Refused(FiniteNernstStatus64 expected, FiniteNernstResult64 result)
    {
        Assert.AreEqual(expected, result.Status);
        Assert.IsFalse(result.Succeeded);
        Assert.IsNull(result.PotentialVolts);
        Assert.IsFalse(result.ErrorBoundGuaranteed);
        return result.Status.ToString();
    }

    private static FiniteNernstResult64 Eval(ExactRational? t = null, BigInteger? z = null,
        ExactRational? q = null, ExactRational? e = null, bool model = true, CancellationToken token = default) =>
        FiniteNernst64.Evaluate(new AbsoluteTemperature(t ?? R("300")), new ElectronStoichiometry(z ?? new BigInteger(2)),
            new ReactionQuotient(q ?? R("2")), new Voltage(e ?? R("1/4")), Reference, Quotient, Convention, model, token);

    // Independent exact numerator/denominator construction; no production checked-law helper.
    private static ExactRational Prefactor(ExactRational r, ExactRational f, ExactRational t, int z) =>
        new(r.Numerator * t.Numerator * f.Denominator, r.Denominator * t.Denominator * z * f.Numerator);

    // Decimal atanh series after power-of-two range reduction to [3/4, 3/2).
    // Only the small frozen positive domain is used. No BCL or production logarithm is an oracle.
    private static decimal IndependentLog(decimal value)
    {
        if (value <= 0m) throw new ArgumentOutOfRangeException(nameof(value));
        int scale = 0;
        while (value < 0.75m) { value *= 2m; scale--; }
        while (value >= 1.5m) { value /= 2m; scale++; }
        return Series(value) + scale * Series(2m);
    }

    private static decimal Series(decimal value)
    {
        decimal u = (value - 1m) / (value + 1m);
        decimal square = u * u, term = u, sum = u;
        for (int odd = 3; odd <= 127; odd += 2)
        {
            term *= square;
            sum += term / odd;
        }
        return 2m * sum;
    }

    private static bool Within53(ExactRational value) =>
        BigInteger.Abs(value.Numerator).GetBitLength() <= 53 && value.Denominator.GetBitLength() <= 53;

    private static decimal ToDecimal(ExactRational value) => (decimal)value.Numerator / (decimal)value.Denominator;
    private static ExactRational R(string text) => ExactRational.ParseInvariant(text);
    private static string Text(JsonElement node, string key) => node.GetProperty(key).GetString()!;
    private static ExactRational Value(JsonElement node, string key) => R(Text(node, key));

    private static JsonDocument Read(string relativePath)
    {
        DirectoryInfo? directory = new(AppContext.BaseDirectory);
        while (directory is not null)
        {
            var path = Path.Combine(directory.FullName, relativePath);
            if (File.Exists(Path.Combine(directory.FullName, "global.json")) && File.Exists(path))
                return JsonDocument.Parse(File.ReadAllText(path));
            directory = directory.Parent;
        }
        throw new InvalidOperationException("The retained electrochemistry authority is required: " + relativePath);
    }
}
