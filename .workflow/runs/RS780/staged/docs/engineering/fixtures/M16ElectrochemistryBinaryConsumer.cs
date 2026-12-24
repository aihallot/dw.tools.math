using System.Numerics;
using System.Security.Cryptography;
using System.Text.Json;
using dw.quantities;
using Dw.Tools.Math.Scientific;

if (args.Length != 4) throw new ArgumentException("Expected frozen oracle and disposition paths and two exact package DLL SHA-256 values.");
string[] ids = ["dw.quantities", "dw.tools.math.scientific"];
var assemblies = new[] { typeof(AmountOfSubstance).Assembly, typeof(ExactFaradayRelations).Assembly };
Need(assemblies.Distinct().Count() == 2, "assembly ownership");
for (int i = 0; i < assemblies.Length; i++)
{
    Need(assemblies[i].GetName().Name == ids[i], "assembly identity");
    using var dll = File.OpenRead(assemblies[i].Location);
    var hash = Convert.ToHexStringLower(SHA256.HashData(dll));
    Need(hash == args[i + 2], "loaded DLL hash " + ids[i]);
    Console.WriteLine("M16-C03-BINARY-LOADED|id=" + ids[i] + "|sha256=" + hash + "|PASS");
}
Need(assemblies[0].GetExportedTypes().Length == 81 && assemblies[1].GetExportedTypes().Length == 120, "bounded exported rosters");
Type[] added = [typeof(ElectronStoichiometry), typeof(ReactionQuotient), typeof(ExactFaradayRelations),
    typeof(FiniteNernst64), typeof(FiniteNernstResult64), typeof(FiniteNernstStatus64)];
Need(added.All(t => t.Assembly == assemblies[1] && t.IsPublic), "six Scientific types");
using var fixture = JsonDocument.Parse(File.ReadAllBytes(args[0]));
using var disposition = JsonDocument.Parse(File.ReadAllBytes(args[1]));
var corpus = fixture.RootElement;
var ledger = disposition.RootElement;
Need(Text(corpus, "status") == "expected-only-not-admitted", "immutable oracle status");
var coverage = ledger.GetProperty("referenceCoverage");
var records = new HashSet<string>(StringComparer.Ordinal);
void Mark(string category, string id) => Need(records.Add(category + "|" + id), "duplicate record " + category + "|" + id);
var constants = corpus.GetProperty("constants");
var faradayConstant = Value(constants, "faraday");
var gasConstant = Value(constants, "molarGas");
Need(PhysicalConstantCatalog.GetById("si.faraday-constant").Measurement.Value.Value == faradayConstant &&
    PhysicalConstantCatalog.GetById("si.molar-gas-constant").Measurement.Value.Value == gasConstant, "constant identities");
int exactRows = 0, finiteRows = 0;
foreach (var row in corpus.GetProperty("faradayRows").EnumerateArray())
{
    var id = Text(row, "id");
    var amount = Value(row, "amountMoles");
    var charge = Value(row, "chargeCoulombs");
    var count = new ElectronStoichiometry(row.GetProperty("electronCount").GetInt32());
    var provenance = new ChemicalDataProvenance(Text(row, "entityId"), Text(row, "sourceId"), Text(row, "sourceVersion"));
    var forward = ExactFaradayRelations.ChargeMagnitudeFromAmount(new AmountOfSubstance(amount), count, provenance);
    var inverse = ExactFaradayRelations.AmountFromChargeMagnitude(new ElectricCharge(charge), count, provenance);
    Need(forward.BaseValue == charge && inverse.BaseValue == amount, id + " exact directions");
    Need(forward.ToQuantity().Dimension == new DimensionVector(0,0,1,1,0,0,0,0) &&
        inverse.ToQuantity().Dimension == new DimensionVector(0,0,0,0,0,1,0,0), id + " dimensions");
    Mark("faraday-magnitude-inverse", id);
    exactRows++;
}
foreach (var row in corpus.GetProperty("nernstRows").EnumerateArray())
{
    var id = Text(row, "id");
    var temperature = new AbsoluteTemperature(Value(row, "temperatureKelvin"));
    var count = new ElectronStoichiometry(row.GetProperty("electronCount").GetInt32());
    var q = new ReactionQuotient(Value(row, "quotient"));
    var e0 = new Voltage(Value(row, "referenceVolts"));
    var orientation = Text(row, "orientationId");
    var reference = new ChemicalDataProvenance(orientation, Text(row, "referenceSourceId"), Text(row, "sourceVersion"));
    var quotientSource = new ChemicalDataProvenance(orientation, Text(row, "quotientSourceId"), Text(row, "sourceVersion"));
    var convention = Text(row, "conventionId");
    var actual = FiniteNernst64.Evaluate(temperature, count, q, e0, reference, quotientSource, convention, row.GetProperty("equilibriumModel").GetBoolean());
    var expected = row.GetProperty("potentialVolts").GetDouble();
    Need(actual.Status == FiniteNernstStatus64.Success && actual.Succeeded && !actual.ErrorBoundGuaranteed &&
        actual.PotentialVolts is double volts && double.IsFinite(volts) && global::System.Math.Abs(expected - volts) <= 1e-12, id + " finite potential");
    Need(ReferenceEquals(reference, actual.ReferenceProvenance) && ReferenceEquals(quotientSource, actual.QuotientProvenance) &&
        actual.ConventionId == convention && actual.EquilibriumModelDeclared &&
        actual.RuleId == "dw-math-finite-nernst-1" && actual.ModelId == "supplied-dimensionless-equilibrium-quotient", id + " metadata");
    if (id.StartsWith("near-unity-", StringComparison.Ordinal))
        Need(global::System.Math.Sign(expected) == global::System.Math.Sign(actual.PotentialVolts!.Value), id + " near-unity sign");
    if (q.BaseValue == ExactRational.One)
        Need(actual.PotentialVolts == expected, id + " unity");
    Mark("nernst-potential", id);
    finiteRows++;
}
Need(exactRows == 6 && finiteRows == 10 && records.Count == 16 &&
    records.SetEquals(coverage.GetProperty("rows").EnumerateArray().Select(row => Text(row, "category") + "|" + Text(row, "id"))), "16 reference records");

var provenanceRef = new ChemicalDataProvenance("rs780.orientation", "rs780.reference", "1");
var provenanceQ = new ChemicalDataProvenance("rs780.orientation", "rs780.quotient", "2");
const string declaredConvention = "supplied-dimensionless-quotient";
var one = new ElectronStoichiometry(BigInteger.One);
var two = new ElectronStoichiometry(2);
var huge = BigInteger.One << 4096;
var oversized = new ElectronStoichiometry(huge);
var refusalRows = coverage.GetProperty("refusalRows").EnumerateArray().ToDictionary(x => Text(x, "id"), StringComparer.Ordinal);
var frozenRefusals = corpus.GetProperty("expectedOnlyRefusals").EnumerateArray().ToDictionary(x => Text(x, "id"), StringComparer.Ordinal);
var runtimeIds = new HashSet<string>(StringComparer.Ordinal);
var typedIds = new HashSet<string>(StringComparer.Ordinal);
void Runtime(string id, string outcome)
{
    Need(runtimeIds.Add(id) && Text(refusalRows[id], "observedOutcome") == outcome &&
        Text(frozenRefusals[id], "expected") != "typed-admission", "runtime attribution " + id);
    Mark("refusal", id);
}
void ExactRefusal<T>(string id, Action action) where T : Exception
{
    Refuse<T>(action, id);
    Runtime(id, typeof(T).Name);
}
void FiniteRefusal(string id, FiniteNernstStatus64 status, FiniteNernstResult64 value)
{
    Nonpartial(status, value, id);
    Runtime(id, value.Status.ToString());
}
FiniteNernstResult64 Eval(ExactRational? t = null, BigInteger? z = null, ExactRational? q = null,
    ExactRational? e = null, bool model = true, CancellationToken token = default) =>
    FiniteNernst64.Evaluate(new AbsoluteTemperature(t ?? Q(300)), new ElectronStoichiometry(z ?? new BigInteger(2)),
        new ReactionQuotient(q ?? Q(2)), new Voltage(e ?? Q(1,4)), provenanceRef, provenanceQ, declaredConvention, model, token);

ExactRefusal<ArgumentOutOfRangeException>("faraday-negative-amount", () => _ = new AmountOfSubstance(Q(-1)));
ExactRefusal<ArgumentOutOfRangeException>("faraday-negative-charge", () => _ = ExactFaradayRelations.AmountFromChargeMagnitude(new ElectricCharge(Q(-1)), one, provenanceRef));
ExactRefusal<ArgumentOutOfRangeException>("faraday-zero-count", () => _ = ExactFaradayRelations.ChargeMagnitudeFromAmount(default, default, provenanceRef));
ExactRefusal<ArgumentOutOfRangeException>("faraday-negative-count", () => _ = ExactFaradayRelations.ChargeMagnitudeFromAmount(default, new ElectronStoichiometry(BigInteger.MinusOne), provenanceRef));
ExactRefusal<ArgumentNullException>("faraday-unbound-entity", () => _ = ExactFaradayRelations.ChargeMagnitudeFromAmount(default, one, null!));
ExactRefusal<ArithmeticException>("faraday-oversized-operand", () => _ = ExactFaradayRelations.ChargeMagnitudeFromAmount(default, oversized, provenanceRef));
ExactRefusal<ArithmeticException>("faraday-oversized-product", () => _ = ExactFaradayRelations.ChargeMagnitudeFromAmount(
    new AmountOfSubstance(new ExactRational(BigInteger.One << 4095, BigInteger.One)), one, provenanceRef));
Refuse<ArithmeticException>(() => _ = ExactFaradayRelations.AmountFromChargeMagnitude(default, oversized, provenanceRef), "inverse oversized before zero");
Refuse<ArgumentNullException>(() => _ = ExactFaradayRelations.AmountFromChargeMagnitude(default, oversized, null!), "provenance precedence");
Refuse<ArgumentNullException>(() => _ = new ChemicalDataProvenance(null!, "source", "1"), "null entity");
Refuse<ArgumentNullException>(() => _ = new ChemicalDataProvenance("entity", null!, "1"), "null source");
Refuse<ArgumentNullException>(() => _ = new ChemicalDataProvenance("entity", "source", null!), "null version");
Refuse<ArgumentException>(() => _ = new ChemicalDataProvenance("", "source", "1"), "empty entity");
Refuse<ArgumentException>(() => _ = new ChemicalDataProvenance("entity", "", "1"), "empty source");
Refuse<ArgumentException>(() => _ = new ChemicalDataProvenance("entity", "source", ""), "empty version");

FiniteRefusal("nernst-zero-temperature", FiniteNernstStatus64.InvalidInput, Eval(t: Q(0)));
ExactRefusal<ArgumentOutOfRangeException>("nernst-negative-temperature", () => _ = new AbsoluteTemperature(Q(-1)));
FiniteRefusal("nernst-zero-count", FiniteNernstStatus64.InvalidInput, Eval(z: BigInteger.Zero));
FiniteRefusal("nernst-negative-count", FiniteNernstStatus64.InvalidInput, Eval(z: BigInteger.MinusOne));
FiniteRefusal("nernst-zero-quotient", FiniteNernstStatus64.InvalidInput, Eval(q: Q(0)));
FiniteRefusal("nernst-negative-quotient", FiniteNernstStatus64.InvalidInput, Eval(q: Q(-1)));
var t300 = new AbsoluteTemperature(Q(300));
var q2 = new ReactionQuotient(Q(2));
var v0 = new Voltage(Q(1,4));
var noReference = FiniteNernst64.Evaluate(t300, two, q2, v0, null, provenanceQ, declaredConvention, true);
FiniteRefusal("nernst-missing-provenance", FiniteNernstStatus64.InvalidDeclaration, noReference);
Need(noReference.ReferenceProvenance is null && ReferenceEquals(provenanceQ, noReference.QuotientProvenance), "missing reference metadata");
var noQuotient = FiniteNernst64.Evaluate(t300, two, q2, v0, provenanceRef, null, declaredConvention, true);
Nonpartial(FiniteNernstStatus64.InvalidDeclaration, noQuotient, "missing quotient provenance");
Need(noQuotient.QuotientProvenance is null && ReferenceEquals(provenanceRef, noQuotient.ReferenceProvenance), "missing quotient metadata");
var mismatch = new ChemicalDataProvenance("RS780.orientation", "rs780.other", "3");
var different = FiniteNernst64.Evaluate(t300, two, q2, v0, provenanceRef, mismatch, declaredConvention, true);
FiniteRefusal("nernst-orientation-mismatch", FiniteNernstStatus64.InvalidDeclaration, different);
Need(ReferenceEquals(provenanceRef, different.ReferenceProvenance) && ReferenceEquals(mismatch, different.QuotientProvenance), "mismatch metadata");
var noConvention = FiniteNernst64.Evaluate(t300, two, q2, v0, provenanceRef, provenanceQ, "", true);
FiniteRefusal("nernst-missing-convention", FiniteNernstStatus64.InvalidDeclaration, noConvention);
Need(noConvention.ConventionId is null, "invalid convention not echoed");
var noModel = Eval(model: false);
FiniteRefusal("nernst-model-not-declared", FiniteNernstStatus64.UnsupportedModel, noModel);
Need(!noModel.EquilibriumModelDeclared, "model metadata");
var witnesses = corpus.GetProperty("conversionWitnesses");
FiniteRefusal("nernst-below-envelope", FiniteNernstStatus64.OutsideQualifiedRange, Eval(q: Value(witnesses, "belowEnvelope")));
FiniteRefusal("nernst-above-envelope", FiniteNernstStatus64.OutsideQualifiedRange, Eval(q: Value(witnesses, "aboveEnvelope")));
FiniteRefusal("nernst-oversized-operand", FiniteNernstStatus64.ResourceLimit, Eval(t: Q(0), q: new ExactRational(huge, BigInteger.One)));
FiniteRefusal("nernst-primitive-conversion", FiniteNernstStatus64.ConversionRefused, Eval(q: Value(witnesses, "primitiveAbove53")));
var derivedTemperature = Value(witnesses, "derivedTemperature");
int derivedCount = witnesses.GetProperty("derivedElectronCount").GetInt32();
FiniteRefusal("nernst-derived-conversion", FiniteNernstStatus64.ConversionRefused, Eval(t: derivedTemperature, z: derivedCount, q: Q(2), e: Q(0)));
Nonpartial(FiniteNernstStatus64.ConversionRefused, Eval(t: derivedTemperature, z: derivedCount, q: Q(1), e: Q(0)), "derived conversion at unity");
Nonpartial(FiniteNernstStatus64.ResourceLimit, Eval(z: huge, q: Q(1), model: false), "budget precedence");
Nonpartial(FiniteNernstStatus64.ResourceLimit, Eval(e: new ExactRational(-huge, BigInteger.One), q: Q(1)), "signed reference budget");
Need(Eval(q: Value(witnesses, "primitiveAt53")).Succeeded && Eval(q: Q(1,100000000000000L)).Succeeded && Eval(q: Q(10)).Succeeded, "closed domain and 53-bit admission");
using var cancellation = new CancellationTokenSource();
cancellation.Cancel();
FiniteRefusal("nernst-cancelled", FiniteNernstStatus64.Cancelled, Eval(token: cancellation.Token));
Nonpartial(FiniteNernstStatus64.Cancelled, FiniteNernst64.Evaluate(default, oversized, default, default, null, provenanceQ, "invalid token", false, cancellation.Token), "pre-cancel precedence");

// These are documentary checks of retained real compiler evidence, NOT new package compiler executions.
var compiler = ledger.GetProperty("compilerReceipt");
Need(Text(compiler, "runId") == "RS775" && compiler.GetProperty("compileNegatives").GetInt32() == 36, "retained compiler scope");
var compilerCases = compiler.GetProperty("cases").EnumerateArray().ToDictionary(x => Text(x, "id"), StringComparer.Ordinal);
var expectedTyped = new Dictionary<string, string>(StringComparer.Ordinal)
{
    ["faraday-fractional-count"] = "fractional-electron-count",
    ["nernst-fractional-count"] = "fractional-electron-count",
    ["nernst-interval-temperature"] = "nernst-temperature-interval"
};
foreach (var (id, caseId) in expectedTyped)
{
    var row = refusalRows[id];
    var evidence = row.GetProperty("evidence");
    Need(typedIds.Add(id) && Text(frozenRefusals[id], "expected") == "typed-admission" &&
        Text(row, "disposition") == "actual-compiler-admission" && Text(row, "observedOutcome") == "CS1503" &&
        Text(evidence, "runId") == "RS775" && Text(evidence, "caseId") == caseId &&
        Text(evidence, "diagnostic") == "CS1503" && Text(compilerCases[caseId], "diagnostic") == "CS1503", id + " retained compiler attribution");
    Mark("refusal", id);
}
Need(runtimeIds.Count == 23 && typedIds.Count == 3 && !runtimeIds.Overlaps(typedIds) &&
    runtimeIds.Concat(typedIds).ToHashSet(StringComparer.Ordinal).SetEquals(frozenRefusals.Keys) &&
    frozenRefusals.Keys.ToHashSet(StringComparer.Ordinal).SetEquals(refusalRows.Keys), "26 refusal identities");
Need(records.Count == 42, "42 categorized records");
Need(ledger.GetProperty("entries").EnumerateArray().Count() == 6 &&
    ledger.GetProperty("entries").EnumerateArray().All(x => Text(x, "exposure") == "Documented" && !x.GetProperty("agentCallable").GetBoolean() && !x.GetProperty("brokerReady").GetBoolean()) &&
    ledger.GetProperty("laws").EnumerateArray().Count() == 3 &&
    ledger.GetProperty("laws").EnumerateArray().All(x => !x.GetProperty("registryAdmission").GetBoolean()), "documentary boundary");
Need(ExactKinematics.PathDistance(new Speed(Q(7,2)),new Duration(Q(5,2))) == new Distance(Q(35,4)), "historical kinematics");
Need(ExactParticleMechanics.NetForce(new Mass(Q(9,2)),new Acceleration(Q(-4,3))) == new Force(Q(-6)), "historical mechanics");
Need(ExactDcElectrical.SignedPower(new Voltage(Q(-7,3)),new ElectricCurrent(Q(9,2))) == new ElectricalPower(Q(-21,2)), "historical electrical");
Console.WriteLine("M16-C03-BINARY|assemblies=2|faradayRows=6|forward=6|inverse=6|nernstRows=10|runtimeRefusals=23|typedAttestations=3|records=42|historical=3|budget=true|PASS");

static void Need(bool condition, string detail)
{
    if (!condition) throw new InvalidDataException("M16-C03-BINARY: " + detail);
}
static void Refuse<T>(Action action, string id) where T : Exception
{
    try { action(); }
    catch (T error) when (error.GetType() == typeof(T)) { return; }
    throw new InvalidDataException("Missing exact refusal: " + id + " " + typeof(T).Name);
}
static void Nonpartial(FiniteNernstStatus64 status, FiniteNernstResult64 value, string id) =>
    Need(value.Status == status && !value.Succeeded && value.PotentialVolts is null && !value.ErrorBoundGuaranteed, id);
static string Text(JsonElement row, string key) => row.GetProperty(key).GetString() ?? throw new InvalidDataException(key);
static ExactRational Value(JsonElement row, string key) => ExactRational.ParseInvariant(Text(row, key));
static ExactRational Q(long n, long d = 1) => new(n, d);
