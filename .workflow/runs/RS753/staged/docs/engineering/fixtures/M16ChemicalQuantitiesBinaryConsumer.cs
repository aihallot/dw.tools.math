using System.Numerics;
using System.Security.Cryptography;
using System.Text.Json;
using dw.quantities;
using Dw.Tools.Math.Scientific;

if (args.Length != 4) throw new ArgumentException("Expected two frozen corpus paths and two exact package DLL SHA-256 values.");
const string convention = "rs753.activity-convention";
var initial = new ChemicalDataProvenance("synthetic.hydrogen-ion", "rs753.synthetic", "1");
var final = new ChemicalDataProvenance(initial.EntityId, "rs753.synthetic-final", "2");
var reference = new AmountConcentration(Q(1000));
static void Need(bool condition, string detail)
{
    if (!condition) throw new InvalidDataException("M16-C01-BINARY: " + detail);
}
static void Refuse<T>(Action action, string id) where T : Exception
{
    try { action(); }
    catch (T error) when (error.GetType() == typeof(T)) { return; }
    throw new InvalidDataException("Missing exact refusal: " + id + " " + typeof(T).Name);
}
static string Text(JsonElement row, string key) => row.GetProperty(key).GetString() ?? throw new InvalidDataException("Missing " + key);
static ExactRational Rv(JsonElement row, string key) => ExactRational.ParseInvariant(Text(row, key));
static ExactRational Q(long n, long d = 1) => new(n, d);
static ExactRational[] Operands(JsonElement row) => row.GetProperty("operands").EnumerateArray().Select(x => ExactRational.ParseInvariant(x.GetString()!)).ToArray();
static void Declaration(ExactRational[] operands, string id) => Need(operands.Length == 1 && operands[0] == Q(0), id + " declaration placeholder");
static bool Near(double? actual, double expected, double tolerance) =>
    actual is double value && double.IsFinite(value) && global::System.Math.Abs(value - expected) <= tolerance;
FinitePhResult64 Direct(ExactRational activity, CancellationToken token = default) =>
    FinitePh64.FromActivity(new HydrogenIonActivity(activity), initial, convention, token);
FinitePhResult64 Ideal(ExactRational concentration, ChemicalDataProvenance p, CancellationToken token = default) =>
    FinitePh64.FromIdealDiluteConcentration(new AmountConcentration(concentration), reference, p, convention, true, token);
static void PhIdentity(FinitePhResult64 result, bool proxy, ChemicalDataProvenance? p, string? declaredConvention, AmountConcentration? declaredReference, string id)
{
    Need(result.RuleId == (proxy ? "dw-math-finite-ph-ideal-concentration-1" : "dw-math-finite-ph-activity-1") &&
        result.ModelId == (proxy ? "ideal-dilute-aqueous-concentration-proxy" : "supplied-hydrogen-ion-activity") &&
        result.Provenance == p && result.ActivityConventionId == declaredConvention &&
        result.ReferenceConcentration == declaredReference && !result.ErrorBoundGuaranteed, id + " metadata");
}
void PhSuccess(FinitePhResult64 result, bool proxy, ChemicalDataProvenance p, double expected, double tolerance, string id)
{
    PhIdentity(result, proxy, p, convention, proxy ? reference : null, id);
    Need(result.Status == FinitePhStatus64.Success && result.Succeeded && Near(result.Ph, expected, tolerance), id);
    if (id is "activity-unity-below" or "activity-unity-above")
        Need(global::System.Math.Sign(result.Ph!.Value) == global::System.Math.Sign(expected), id + " sign");
}
static void PhRefusal(FinitePhResult64 result, FinitePhStatus64 status, bool proxy, ChemicalDataProvenance? p, string? declaredConvention, AmountConcentration? declaredReference, string id)
{
    PhIdentity(result, proxy, p, declaredConvention, declaredReference, id);
    Need(result.Status == status && !result.Succeeded && result.Ph is null, id);
}

string[] ids = ["dw.quantities", "dw.tools.math.scientific"];
var assemblies = new[] { typeof(AmountOfSubstance).Assembly, typeof(ExactMolarRelations).Assembly };
Need(assemblies.Distinct().Count() == ids.Length, "assembly ownership");
for (int i = 0; i < assemblies.Length; i++)
{
    var assembly = assemblies[i];
    Need(assembly.GetName().Name == ids[i], "assembly identity " + ids[i]);
    using var dll = File.OpenRead(assembly.Location);
    var hash = Convert.ToHexStringLower(SHA256.HashData(dll));
    Need(hash == args[i + 2], "loaded DLL SHA-256 " + ids[i]);
    Console.WriteLine("M16-C01-BINARY-LOADED|id=" + ids[i] + "|sha256=" + hash + "|PASS");
}
Need(assemblies[0].GetExportedTypes().Length == 81 && assemblies[1].GetExportedTypes().Length == 105, "bounded exported rosters");
using var document = JsonDocument.Parse(File.ReadAllBytes(args[0]));
using var contractDocument = JsonDocument.Parse(File.ReadAllBytes(args[1]));
var corpus = document.RootElement;
var contract = contractDocument.RootElement;
var rowIds = new HashSet<string>(StringComparer.Ordinal);
void Mark(JsonElement row, string section, string corpusId = "RS742") =>
    Need(rowIds.Add(corpusId + "|" + section + "|" + Text(row, "id")), "duplicate row " + Text(row, "id"));
var sources = corpus.GetProperty("syntheticProvenance").EnumerateArray().ToDictionary(x => Text(x, "id"), StringComparer.Ordinal);
Need(sources.Count == 2, "frozen synthetic sources");
ChemicalDataProvenance Provenance(JsonElement row)
{
    var source = sources[Text(row, "provenance")];
    Need(Text(source, "classification") == "synthetic-only", "source classification");
    return new ChemicalDataProvenance(Text(source, "entityId"), Text(source, "sourceId"), Text(source, "sourceVersion"));
}

int exact = 0;
foreach (var family in corpus.GetProperty("relations").EnumerateArray())
{
    var model = Text(family, "id");
    foreach (var row in family.GetProperty("rows").EnumerateArray())
    {
        Mark(row, model);
        var id = Text(row, "id");
        var p = Provenance(row);
        var left = Rv(row, "left"); var right = Rv(row, "right"); var product = Rv(row, "product");
        switch (model)
        {
            case "mass-amount":
            {
                var n = new AmountOfSubstance(left);
                var m = new Mass(product);
                var mr = new MolarMassReference(new MolarMass(right), p);
                Need(ExactMolarRelations.MassFromAmount(n, mr, p.EntityId) == m &&
                    ExactMolarRelations.AmountFromMass(m, mr, p.EntityId) == n && mr.Provenance == p, id);
                if (left == Q(0)) Refuse<DivideByZeroException>(() => _ = ExactMolarRelations.MolarMassFromMass(m, n, p), id);
                else
                {
                    var derived = ExactMolarRelations.MolarMassFromMass(m, n, p);
                    Need(derived.Value == mr.Value && derived.Provenance == p, id + " inverse");
                }
                break;
            }
            case "amount-volume":
            {
                var c = new AmountConcentration(left);
                var v = new Volume(right);
                var n = new AmountOfSubstance(product);
                Need(ExactSolutionRelations.AmountFromConcentration(c, v, p) == n &&
                    ExactSolutionRelations.ConcentrationFromAmount(n, v, p) == c, id);
                if (left == Q(0)) Refuse<DivideByZeroException>(() => _ = ExactSolutionRelations.VolumeFromAmount(n, c, p), id);
                else Need(ExactSolutionRelations.VolumeFromAmount(n, c, p) == v, id + " inverse");
                break;
            }
            default: throw new InvalidDataException("Unknown relation " + model);
        }
        exact++;
    }
}
foreach (var row in corpus.GetProperty("dilution").GetProperty("rows").EnumerateArray())
{
    Mark(row, "dilution");
    var id = Text(row, "id");
    var p = Provenance(row);
    var p2 = new ChemicalDataProvenance(p.EntityId, "rs753.final", "2");
    var c1 = new AmountConcentration(Rv(row, "initialConcentration"));
    var v1 = new Volume(Rv(row, "initialVolume"));
    var c2 = new AmountConcentration(Rv(row, "finalConcentration"));
    var v2 = new Volume(Rv(row, "finalVolume"));
    var n = new AmountOfSubstance(Rv(row, "amount"));
    Need(ExactSolutionRelations.Dilute(c1, v1, v2, p, p2, true) == c2 &&
        ExactSolutionRelations.AmountFromConcentration(c1, v1, p) == n &&
        ExactSolutionRelations.AmountFromConcentration(c2, v2, p2) == n, id);
    exact++;
}
Need(exact == 12, "exact row count");

int finite = 0;
var ph = corpus.GetProperty("ph");
var originalTolerance = ph.GetProperty("absoluteTolerance").GetDouble();
var extraTolerance = contract.GetProperty("policy").GetProperty("absoluteTolerancePh").GetDouble();
Need(originalTolerance == 1e-12d && extraTolerance == originalTolerance, "frozen tolerances");
void ActivityRows(JsonElement group, string corpusId, double tolerance)
{
    foreach (var row in group.EnumerateArray())
    {
        Mark(row, "ph-activity", corpusId);
        PhSuccess(Direct(Rv(row, "activity")), false, initial, row.GetProperty("ph").GetDouble(), tolerance, Text(row, "id"));
        finite++;
    }
}
void IdealRows(JsonElement group, string corpusId, double tolerance)
{
    foreach (var row in group.EnumerateArray())
    {
        Mark(row, "ph-ideal-proxy", corpusId);
        var id = Text(row, "id");
        Need(new AmountConcentration(Rv(row, "reference")) == reference, id + " explicit reference");
        PhSuccess(Ideal(Rv(row, "concentration"), final), true, final, row.GetProperty("ph").GetDouble(), tolerance, id);
        finite++;
    }
}
ActivityRows(ph.GetProperty("activityRows"), "RS742", originalTolerance);
IdealRows(ph.GetProperty("idealConcentrationRows"), "RS742", originalTolerance);
ActivityRows(contract.GetProperty("activityRows"), "RS746", extraTolerance);
IdealRows(contract.GetProperty("idealRows"), "RS746", extraTolerance);
Need(finite == 21, "finite row count");

int refusals = 0;
var concentration = new AmountConcentration(Q(2));
var volume = new Volume(Q(1, 1000));
var amount = new AmountOfSubstance(Q(1));
var mass = new Mass(Q(1, 20));
foreach (var row in corpus.GetProperty("expectedRefusals").EnumerateArray())
{
    Mark(row, "refusal");
    var id = Text(row, "id");
    var operands = Operands(row);
    switch (id)
    {
        case "negative-amount":
            Refuse<ArgumentOutOfRangeException>(() => _ = new AmountOfSubstance(operands.Single()), id); break;
        case "negative-molar-mass":
            Refuse<ArgumentOutOfRangeException>(() => _ = new MolarMass(operands.Single()), id); break;
        case "zero-molar-mass":
            Refuse<ArgumentOutOfRangeException>(() => _ = new MolarMassReference(new MolarMass(operands.Single()), initial), id); break;
        case "zero-amount-molar-mass-inverse":
            Refuse<DivideByZeroException>(() => _ = ExactMolarRelations.MolarMassFromMass(mass, new AmountOfSubstance(operands.Single()), initial), id); break;
        case "negative-concentration":
            Refuse<ArgumentOutOfRangeException>(() => _ = new AmountConcentration(operands.Single()), id); break;
        case "zero-solution-volume":
            Refuse<ArgumentOutOfRangeException>(() => _ = ExactSolutionRelations.ConcentrationFromAmount(amount, new Volume(operands.Single()), initial), id); break;
        case "zero-concentration-volume-inverse":
            Refuse<DivideByZeroException>(() => _ = ExactSolutionRelations.VolumeFromAmount(amount, new AmountConcentration(operands.Single()), initial), id); break;
        case "dilution-zero-final-volume":
            Refuse<ArgumentOutOfRangeException>(() => _ = ExactSolutionRelations.Dilute(concentration, volume, new Volume(operands.Single()), initial, final, true), id); break;
        case "dilution-zero-initial-volume":
            Refuse<ArgumentOutOfRangeException>(() => _ = ExactSolutionRelations.Dilute(concentration, new Volume(operands.Single()), volume, initial, final, true), id); break;
        case "dilution-shrinking-volume":
            Need(operands.Length == 2 && operands[0] == Q(1, 1000) && operands[1] == Q(1, 2000), id);
            Refuse<ArgumentException>(() => _ = ExactSolutionRelations.Dilute(concentration, new Volume(operands[0]), new Volume(operands[1]), initial, final, true), id); break;
        case "dilution-no-conservation":
            Declaration(operands, id);
            Refuse<ArgumentException>(() => _ = ExactSolutionRelations.Dilute(concentration, volume, volume, initial, final, false), id); break;
        case "dilution-mixed-entity":
            Declaration(operands, id);
            Refuse<ArgumentException>(() => _ = ExactSolutionRelations.Dilute(concentration, volume, volume, initial,
                new ChemicalDataProvenance("synthetic.other", final.SourceId, final.SourceVersion), true), id); break;
        case "ph-zero-activity":
            PhRefusal(Direct(operands.Single()), FinitePhStatus64.InvalidInput, false, initial, convention, null, id); break;
        case "ph-negative-activity":
            Refuse<ArgumentOutOfRangeException>(() => _ = new HydrogenIonActivity(operands.Single()), id); break;
        case "ph-zero-reference":
        {
            var zero = new AmountConcentration(operands.Single());
            PhRefusal(FinitePh64.FromIdealDiluteConcentration(concentration, zero, initial, convention, true),
                FinitePhStatus64.InvalidInput, true, initial, convention, zero, id); break;
        }
        case "ph-nonideal-proxy":
            Declaration(operands, id);
            PhRefusal(FinitePh64.FromIdealDiluteConcentration(concentration, reference, initial, convention, false),
                FinitePhStatus64.InvalidInput, true, initial, convention, reference, id); break;
        case "ph-missing-reference-convention":
            Declaration(operands, id);
            PhRefusal(FinitePh64.FromActivity(new HydrogenIonActivity(Q(1)), initial, ""),
                FinitePhStatus64.InvalidInput, false, initial, null, null, id);
            PhRefusal(FinitePh64.FromIdealDiluteConcentration(concentration, reference, initial, "", true),
                FinitePhStatus64.InvalidInput, true, initial, null, reference, id); break;
        case "missing-chemical-provenance":
            Declaration(operands, id);
            Refuse<ArgumentNullException>(() => _ = new ChemicalDataProvenance(null!, "source", "1"), id);
            Refuse<ArgumentException>(() => _ = new ChemicalDataProvenance("entity", "source", ""), id);
            Refuse<ArgumentNullException>(() => _ = new MolarMassReference(new MolarMass(Q(1, 20)), null!), id); break;
        default: throw new InvalidDataException("Unknown refusal " + id);
    }
    refusals++;
}
Need(refusals == 18, "original refusal count");
foreach (var row in contract.GetProperty("rangeRefusals").EnumerateArray())
{
    Mark(row, "refusal", "RS746");
    var id = Text(row, "id");
    var input = Rv(row, "input");
    var model = Text(row, "model");
    if (model == "activity")
        PhRefusal(Direct(input), FinitePhStatus64.OutsideQualifiedRange, false, initial, convention, null, id);
    else if (model == "ideal")
        PhRefusal(Ideal(input, initial), FinitePhStatus64.OutsideQualifiedRange, true, initial, convention, reference, id);
    else throw new InvalidDataException("Unknown range model " + model);
    refusals++;
}
Need(refusals == 22 && rowIds.Count == 55, "in-scope reference inventory");

var a = new AmountOfSubstance(Q(7, 3));
var m0 = new MolarMass(Q(7, 3));
var c0 = new AmountConcentration(Q(7, 3));
var h = new HydrogenIonActivity(Q(7, 3));
var ordinaryMass = new Mass(Q(7, 3));
var v0 = new Volume(Q(7, 3));
var scalar = new DimensionlessScalar(Q(7, 3));
Need(AmountOfSubstance.FromQuantity(a.ToQuantity(), "amount-of-substance", "fixture") == a &&
    MolarMass.FromQuantity(m0.ToQuantity(), "molar-mass", "fixture") == m0 &&
    AmountConcentration.FromQuantity(c0.ToQuantity(), "amount-concentration", "fixture") == c0 &&
    HydrogenIonActivity.FromQuantity(h.ToQuantity(), "hydrogen-ion-activity", "fixture") == h &&
    Mass.FromQuantity(ordinaryMass.ToQuantity(), "mass", "fixture") == ordinaryMass &&
    Volume.FromQuantity(v0.ToQuantity(), "volume", "fixture") == v0 &&
    DimensionlessScalar.FromQuantity(scalar.ToQuantity(), "scalar", "fixture") == scalar &&
    h.ToQuantity() == scalar.ToQuantity(), "seven explicit nominal bridges");
Refuse<ArgumentException>(() => _ = HydrogenIonActivity.FromQuantity(scalar.ToQuantity(), "scalar", "fixture"), "scalar versus activity");
Refuse<ArgumentException>(() => _ = DimensionlessScalar.FromQuantity(h.ToQuantity(), "hydrogen-ion-activity", "fixture"), "activity versus scalar");
Refuse<ArgumentException>(() => _ = ExactMolarRelations.MassFromAmount(a, new MolarMassReference(m0, initial), "other.entity"), "source entity mismatch");
Need(initial == new ChemicalDataProvenance(initial.EntityId, initial.SourceId, initial.SourceVersion) && initial != final, "versioned source identity");
Need(typeof(FinitePhResult64).GetProperty("BaseValue") is null && typeof(FinitePhResult64).GetMethod("ToQuantity") is null, "no exact pH bridge");

var large = new ExactRational(BigInteger.One << 4095, BigInteger.One);
var oversized = new ExactRational(BigInteger.One << 4096, BigInteger.One);
Need(ExactMolarRelations.MassFromAmount(new AmountOfSubstance(large), new MolarMassReference(new MolarMass(Q(1)), initial), initial.EntityId) == new Mass(large), "admitted budget edge");
Refuse<ArithmeticException>(() => _ = ExactSolutionRelations.AmountFromConcentration(new AmountConcentration(large), new Volume(Q(2)), initial), "product budget");
Refuse<ArithmeticException>(() => _ = ExactSolutionRelations.AmountFromConcentration(default, new Volume(oversized), initial), "zero must not bypass admission");
var w = contract.GetProperty("conversionWitnesses");
PhRefusal(Direct(Rv(w, "primitiveAbove53")), FinitePhStatus64.ConversionRefused, false, initial, convention, null, "primitive conversion");
PhRefusal(Ideal(Rv(w, "idealConcentration"), initial), FinitePhStatus64.ConversionRefused, true, initial, convention, reference, "derived conversion");
Need(Direct(Rv(w, "primitiveAt53")).Succeeded, "admitted primitive boundary");
PhRefusal(Direct(new ExactRational(BigInteger.One, BigInteger.One << 4096)), FinitePhStatus64.ResourceLimit, false, initial, convention, null, "resource");
using var cts = new CancellationTokenSource();
cts.Cancel();
PhRefusal(Direct(Q(0), cts.Token), FinitePhStatus64.Cancelled, false, initial, convention, null, "cancellation precedence");
PhRefusal(Ideal(Q(1), final, cts.Token), FinitePhStatus64.Cancelled, true, final, convention, reference, "ideal cancellation");
Need(ExactKinematics.PathDistance(new Speed(Q(7, 2)), new Duration(Q(5, 2))) == new Distance(Q(35, 4)), "historical kinematics");
Need(ExactParticleMechanics.NetForce(new Mass(Q(9, 2)), new Acceleration(Q(-4, 3))) == new Force(Q(-6)), "historical mechanics");
Need(ExactDcElectrical.SignedPower(new Voltage(Q(-7, 3)), new ElectricCurrent(Q(9, 2))) == new ElectricalPower(Q(-21, 2)), "historical electrical");
Console.WriteLine("M16-C01-BINARY|assemblies=2|exact=12|finite=21|refusals=22|rows=55|nominalBridges=7|historical=3|budget=true|PASS");
