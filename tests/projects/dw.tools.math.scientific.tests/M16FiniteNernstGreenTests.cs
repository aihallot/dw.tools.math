using System.Numerics;
using System.Text.Json;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

[TestClass]
public sealed class M16FiniteNernstGreenTests
{
    private const string OraclePath = "docs/planning/evidence/m16-electrochemistry-reference-oracles-rs771.json";
    private const string Convention = "supplied-dimensionless-quotient";
    private static readonly ChemicalDataProvenance Reference = new("synthetic.nernst", "rs774.reference", "1");
    private static readonly ChemicalDataProvenance Quotient = new("synthetic.nernst", "rs774.quotient", "2");

    [TestMethod]
    public void ReplayTenIndependentNernstReferencesWithSignedCorrections()
    {
        using var oracle = ReadFixture();
        var rows = oracle.RootElement.GetProperty("nernstRows").EnumerateArray().ToArray();
        Assert.AreEqual(10, rows.Length);
        foreach (var row in rows)
        {
            var id = Text(row, "id");
            var orientation = Text(row, "orientationId");
            var reference = new ChemicalDataProvenance(orientation, Text(row, "referenceSourceId"), Text(row, "sourceVersion"));
            var quotient = new ChemicalDataProvenance(orientation, Text(row, "quotientSourceId"), Text(row, "sourceVersion"));
            var result = FiniteNernst64.Evaluate(
                new AbsoluteTemperature(R(Text(row, "temperatureKelvin"))),
                new ElectronStoichiometry(row.GetProperty("electronCount").GetInt32()),
                new ReactionQuotient(R(Text(row, "quotient"))),
                new Voltage(R(Text(row, "referenceVolts"))),
                reference, quotient, Text(row, "conventionId"), row.GetProperty("equilibriumModel").GetBoolean());
            Assert.AreEqual(FiniteNernstStatus64.Success, result.Status, id);
            Assert.IsTrue(result.Succeeded, id);
            Assert.IsFalse(result.ErrorBoundGuaranteed, id);
            Assert.AreEqual("dw-math-finite-nernst-1", result.RuleId, id);
            Assert.AreEqual("supplied-dimensionless-equilibrium-quotient", result.ModelId, id);
            Assert.AreSame(reference, result.ReferenceProvenance, id);
            Assert.AreSame(quotient, result.QuotientProvenance, id);
            Assert.AreEqual(Text(row, "conventionId"), result.ConventionId, id);
            Assert.IsTrue(result.EquilibriumModelDeclared, id);
            var expected = row.GetProperty("potentialVolts").GetDouble();
            var actual = result.PotentialVolts!.Value;
            Assert.IsTrue(double.IsFinite(actual), id);
            Assert.AreEqual(expected, actual, 1e-12, id);
            if (id.StartsWith("near-unity-", StringComparison.Ordinal))
                Assert.AreEqual(global::System.Math.Sign(expected), global::System.Math.Sign(actual), id);
            if (id is "unity" or "zero-reference-unity")
                Assert.AreEqual(expected, actual, id);
        }
        Console.WriteLine("MATH-RS774-NERNST|literalRows=10|toleranceVolts=1e-12|nearUnitySign=true|guaranteedBound=false|PASS");
    }

    [TestMethod]
    public void DeclaredQuotientAndPositiveDomainAreExplicit()
    {
        var negative = new ReactionQuotient(R("-1"));
        Assert.AreEqual(R("-1"), negative.BaseValue);
        Assert.AreEqual(ExactRational.Zero, default(ReactionQuotient).BaseValue);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => _ = new AbsoluteTemperature(R("-1")));
        Refused(Evaluate(t: R("0")), FiniteNernstStatus64.InvalidInput);
        Refused(Evaluate(z: BigInteger.Zero), FiniteNernstStatus64.InvalidInput);
        Refused(Evaluate(z: BigInteger.MinusOne), FiniteNernstStatus64.InvalidInput);
        Refused(Evaluate(q: R("0")), FiniteNernstStatus64.InvalidInput);
        Refused(Evaluate(q: R("-1")), FiniteNernstStatus64.InvalidInput);
        Refused(Evaluate(q: R("0"), model: false), FiniteNernstStatus64.InvalidInput);
        var unsupported = Evaluate(model: false);
        Refused(unsupported, FiniteNernstStatus64.UnsupportedModel);
        Assert.IsFalse(unsupported.EquilibriumModelDeclared);
    }

    [TestMethod]
    public void RequireBothProvenancesAndOrdinalOrientationIdentity()
    {
        var mismatch = new ChemicalDataProvenance("Synthetic.nernst", "rs774.other", "3");
        var t = new AbsoluteTemperature(R("300"));
        var z = new ElectronStoichiometry(2);
        var q = new ReactionQuotient(R("2"));
        var e0 = new Voltage(R("1/4"));
        var noReference = FiniteNernst64.Evaluate(t, z, q, e0, null, Quotient, Convention, true);
        Refused(noReference, FiniteNernstStatus64.InvalidDeclaration);
        Assert.IsNull(noReference.ReferenceProvenance);
        Assert.AreSame(Quotient, noReference.QuotientProvenance);
        var noQuotient = FiniteNernst64.Evaluate(t, z, q, e0, Reference, null, Convention, true);
        Refused(noQuotient, FiniteNernstStatus64.InvalidDeclaration);
        Assert.AreSame(Reference, noQuotient.ReferenceProvenance);
        Assert.IsNull(noQuotient.QuotientProvenance);
        var different = FiniteNernst64.Evaluate(t, z, q, e0, Reference, mismatch, Convention, true);
        Refused(different, FiniteNernstStatus64.InvalidDeclaration);
        Assert.AreSame(Reference, different.ReferenceProvenance);
        Assert.AreSame(mismatch, different.QuotientProvenance);
        Assert.AreEqual(Convention, different.ConventionId);
        Assert.IsTrue(different.EquilibriumModelDeclared);
        var oversized = new ElectronStoichiometry(BigInteger.One << 4096);
        Refused(FiniteNernst64.Evaluate(default, oversized, default, e0, null, Quotient, Convention, false),
            FiniteNernstStatus64.InvalidDeclaration);
        Assert.IsTrue(FiniteNernst64.Evaluate(t, z, q, e0, Reference, Quotient, Convention, true).Succeeded);
    }

    [TestMethod]
    public void RejectInvalidConventionAndRetainOnlyAdmittedMetadata()
    {
        var t = new AbsoluteTemperature(R("300"));
        var z = new ElectronStoichiometry(2);
        var q = new ReactionQuotient(R("2"));
        foreach (var token in new string?[] { null, "", "invalid token", "é", new string('a', 129) })
        {
            var result = FiniteNernst64.Evaluate(t, z, q, default, Reference, Quotient, token, true);
            Refused(result, FiniteNernstStatus64.InvalidDeclaration);
            Assert.IsNull(result.ConventionId);
            Assert.AreSame(Reference, result.ReferenceProvenance);
            Assert.AreSame(Quotient, result.QuotientProvenance);
        }
        var maximumToken = new string('a', 128);
        var admitted = FiniteNernst64.Evaluate(t, z, q, default, Reference, Quotient, maximumToken, true);
        Assert.IsTrue(admitted.Succeeded);
        Assert.AreEqual(maximumToken, admitted.ConventionId);
    }

    [TestMethod]
    public void RejectOversizedOperandsBeforeDomainModelAndUnityShortcuts()
    {
        var huge = BigInteger.One << 4096;
        Refused(Evaluate(t: new ExactRational(BigInteger.One, huge), q: R("1")), FiniteNernstStatus64.ResourceLimit);
        Refused(Evaluate(z: huge, q: R("1")), FiniteNernstStatus64.ResourceLimit);
        Refused(Evaluate(z: -huge, q: R("0"), model: false), FiniteNernstStatus64.ResourceLimit);
        Refused(Evaluate(q: new ExactRational(huge, BigInteger.One)), FiniteNernstStatus64.ResourceLimit);
        Refused(Evaluate(e: new ExactRational(-huge, BigInteger.One), q: R("1")), FiniteNernstStatus64.ResourceLimit);
        Refused(Evaluate(q: new ExactRational(BigInteger.One, huge), model: false), FiniteNernstStatus64.ResourceLimit);
    }

    [TestMethod]
    public void EnforcePrimitiveAndDerivedConversionIncludingUnity()
    {
        using var oracle = ReadFixture();
        var w = oracle.RootElement.GetProperty("conversionWitnesses");
        Assert.IsTrue(Evaluate(q: R(Text(w, "primitiveAt53"))).Succeeded);
        Refused(Evaluate(q: R(Text(w, "primitiveAbove53"))), FiniteNernstStatus64.ConversionRefused);
        var over = BigInteger.One << 53;
        Refused(Evaluate(t: new ExactRational(over, BigInteger.One)), FiniteNernstStatus64.ConversionRefused);
        Refused(Evaluate(z: over), FiniteNernstStatus64.ConversionRefused);
        Refused(Evaluate(e: new ExactRational(-over, BigInteger.One)), FiniteNernstStatus64.ConversionRefused);
        Refused(Evaluate(q: new ExactRational(over, BigInteger.One)), FiniteNernstStatus64.ConversionRefused);
        Refused(Evaluate(q: R(Text(w, "primitiveAbove53")), model: false), FiniteNernstStatus64.UnsupportedModel);
        var derivedTemperature = R(Text(w, "derivedTemperature"));
        var derivedCount = w.GetProperty("derivedElectronCount").GetInt32();
        Refused(Evaluate(t: derivedTemperature, z: derivedCount, q: R("2"), e: R("0")),
            FiniteNernstStatus64.ConversionRefused);
        Refused(Evaluate(t: derivedTemperature, z: derivedCount, q: R("1"), e: R("0")),
            FiniteNernstStatus64.ConversionRefused);
        Console.WriteLine("MATH-RS774-CONVERSION|primitive53=true|derived87=true|unityChecksRetained=true|PASS");
    }

    [TestMethod]
    public void QuotientEnvelopeIsClosedAndNotSilentlyClamped()
    {
        using var oracle = ReadFixture();
        var w = oracle.RootElement.GetProperty("conversionWitnesses");
        Refused(Evaluate(q: R(Text(w, "belowEnvelope"))), FiniteNernstStatus64.OutsideQualifiedRange);
        Refused(Evaluate(q: R(Text(w, "aboveEnvelope"))), FiniteNernstStatus64.OutsideQualifiedRange);
        Assert.IsTrue(Evaluate(q: R("1/100000000000000")).Succeeded);
        Assert.IsTrue(Evaluate(q: R("10")).Succeeded);
    }

    [TestMethod]
    public void CancellationIsNonpartialAndTakesPrecedence()
    {
        using var source = new CancellationTokenSource();
        source.Cancel();
        var cancelled = Evaluate(token: source.Token);
        Refused(cancelled, FiniteNernstStatus64.Cancelled);
        Assert.AreSame(Reference, cancelled.ReferenceProvenance);
        Assert.AreSame(Quotient, cancelled.QuotientProvenance);
        Assert.AreEqual(Convention, cancelled.ConventionId);
        var invalid = FiniteNernst64.Evaluate(default, new ElectronStoichiometry(BigInteger.One << 4096),
            default, default, null, Quotient, "invalid convention", false, source.Token);
        Refused(invalid, FiniteNernstStatus64.Cancelled);
        Assert.IsNull(invalid.ReferenceProvenance);
        Assert.AreSame(Quotient, invalid.QuotientProvenance);
        Assert.IsNull(invalid.ConventionId);
        Assert.IsFalse(invalid.EquilibriumModelDeclared);
    }

    private static FiniteNernstResult64 Evaluate(ExactRational? t = null, BigInteger? z = null,
        ExactRational? q = null, ExactRational? e = null, bool model = true, CancellationToken token = default) =>
        FiniteNernst64.Evaluate(new AbsoluteTemperature(t ?? R("300")), new ElectronStoichiometry(z ?? new BigInteger(2)),
            new ReactionQuotient(q ?? R("2")), new Voltage(e ?? R("1/4")), Reference, Quotient, Convention, model, token);

    private static void Refused(FiniteNernstResult64 result, FiniteNernstStatus64 expected)
    {
        Assert.AreEqual(expected, result.Status);
        Assert.IsFalse(result.Succeeded);
        Assert.IsNull(result.PotentialVolts);
        Assert.IsFalse(result.ErrorBoundGuaranteed);
    }

    private static ExactRational R(string text) => ExactRational.ParseInvariant(text);
    private static string Text(JsonElement node, string key) => node.GetProperty(key).GetString()!;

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
        throw new InvalidOperationException("The retained RS771 oracle is required.");
    }
}
