using System.Collections.Immutable;
using System.Numerics;
using System.Security.Cryptography;
using System.Text.Json;
using dw.quantities;
using Dw.Tools.Math.Scientific;

if (args.Length != 4) throw new ArgumentException("Expected frozen oracle and disposition paths and two exact package DLL SHA-256 values.");
string[] ids = ["dw.quantities", "dw.tools.math.scientific"];
var assemblies = new[] { typeof(AmountOfSubstance).Assembly, typeof(ExactStoichiometry).Assembly };
Need(assemblies.Distinct().Count() == 2, "assembly ownership");
for (int i = 0; i < assemblies.Length; i++)
{
    Need(assemblies[i].GetName().Name == ids[i], "assembly identity");
    using var dll = File.OpenRead(assemblies[i].Location);
    var hash = Convert.ToHexStringLower(SHA256.HashData(dll));
    Need(hash == args[i + 2], "loaded DLL hash " + ids[i]);
    Console.WriteLine("M16-C02-BINARY-LOADED|id=" + ids[i] + "|sha256=" + hash + "|PASS");
}
Need(assemblies[0].GetExportedTypes().Length == 81 && assemblies[1].GetExportedTypes().Length == 114, "bounded exported rosters");
using var fixture = JsonDocument.Parse(File.ReadAllBytes(args[0]));
using var disposition = JsonDocument.Parse(File.ReadAllBytes(args[1]));
var corpus = fixture.RootElement;
var ledger = disposition.RootElement;
Need(Text(corpus, "status") == "expected-only-not-admitted", "immutable oracle status");
var equations = corpus.GetProperty("equations").EnumerateArray().ToDictionary(row => Text(row, "id"), StringComparer.Ordinal);
var records = new HashSet<string>(StringComparer.Ordinal);
void Mark(string category, string id) => Need(records.Add(category + "|" + id), "duplicate record " + category + "|" + id);
foreach (var (id, row) in equations)
{
    var equation = Admit(row);
    Mark("declaration", id);
    var result = ExactStoichiometry.Balance(equation);
    switch (Text(row, "expected"))
    {
        case "unique-primitive-balance":
            Need(result.Status == StoichiometryStatus.Success && result.Rank == row.GetProperty("rank").GetInt32() &&
                result.Nullity == 1 && result.Coefficients.SequenceEqual(Vector(row.GetProperty("kernelBasis").EnumerateArray().Single())), id);
            Need(result.Coefficients.All(c => c.Sign > 0) &&
                result.Coefficients.Aggregate(BigInteger.Zero, BigInteger.GreatestCommonDivisor).IsOne, id + " primitive");
            break;
        case "underdetermined": RefuseBalance(StoichiometryStatus.Underdetermined, result, id); break;
        case "no-strictly-positive-balance": RefuseBalance(StoichiometryStatus.NoStrictlyPositiveBalance, result, id); break;
        case "no-nonzero-balance": RefuseBalance(StoichiometryStatus.NoNonzeroBalance, result, id); break;
        default: throw new InvalidDataException(id);
    }
    Mark("rank-certificate", id);
}
Need(equations.Count == 6, "six equations");
foreach (var row in corpus.GetProperty("conservation").EnumerateArray())
{
    var id = Text(row, "id");
    var expected = Vector(row.GetProperty("residuals"));
    var result = ExactStoichiometry.CheckConservation(Admit(equations[Text(row, "equation")]), Vector(row.GetProperty("coefficients")));
    Need(result.Status == StoichiometryStatus.Success && result.Residuals.SequenceEqual(expected) &&
        result.IsBalanced == expected.All(x => x.IsZero), id);
    Mark("signed-residual", id);
}
foreach (var row in corpus.GetProperty("extent").EnumerateArray())
{
    var id = Text(row, "id");
    var declaration = equations[Text(row, "equation")];
    var equation = Admit(declaration);
    var left = Left(equation);
    var right = Right(equation);
    var amounts = Rationals(row.GetProperty("amounts"));
    var input = left.Select((entity, i) => Amount(entity, amounts[i])).Reverse().ToImmutableArray();
    var coefficients = Vector(declaration.GetProperty("kernelBasis").EnumerateArray().Single());
    var result = ExactStoichiometry.CalculateLimitingExtent(equation, coefficients, input, true);
    Need(result.Status == StoichiometryStatus.Success && result.ExtentInMoles == ExactRational.ParseInvariant(Text(row, "extent")), id);
    Need(result.LimitingInputIds.SequenceEqual(row.GetProperty("limitingInputIndices").EnumerateArray().Select(i => left[i.GetInt32()])), id + " ties");
    Need(result.RemainingInputs.Select(x => x.EntityId!).SequenceEqual(left) &&
        result.RemainingInputs.Select(x => x.Amount.BaseValue).SequenceEqual(Rationals(row.GetProperty("remaining"))), id + " remaining");
    Need(result.ProducedOutputs.Select(x => x.EntityId!).SequenceEqual(right) &&
        result.ProducedOutputs.Select(x => x.Amount.BaseValue).SequenceEqual(Rationals(row.GetProperty("produced"))), id + " produced");
    Mark("limiting-extent", id);
}
var coverage = ledger.GetProperty("referenceCoverage");
Need(records.Count == 25 && records.SetEquals(coverage.GetProperty("rows").EnumerateArray().Select(row => Text(row, "category") + "|" + Text(row, "id"))), "25 categorized references");

var refusalIds = new HashSet<string>(StringComparer.Ordinal);
void MarkRefusal(string id) { Need(refusalIds.Add(id), id); Mark("refusal", id); }
var components = ImmutableArray.Create("x");
var pair = ImmutableArray.Create(Species("a", StoichiometricSide.Left, 1, 0), Species("b", StoichiometricSide.Right, 1, 0));
var simple = AdmitPair(components, pair);
RejectAdmission(StoichiometryStatus.InvalidDeclaration, components, pair.SetItem(1, Species("a", StoichiometricSide.Right, 1, 0))); MarkRefusal("duplicate-species");
RejectAdmission(StoichiometryStatus.InvalidDeclaration, components, pair.SetItem(1, Species("b", StoichiometricSide.Left, 1, 0))); MarkRefusal("missing-side");
RejectAdmission(StoichiometryStatus.InvalidDeclaration, components, pair.SetItem(1, Species("b", StoichiometricSide.Right, -1, 0))); MarkRefusal("negative-component");
RejectAdmission(StoichiometryStatus.InvalidDeclaration, components, pair.SetItem(1, Species("b", StoichiometricSide.Right, 1, null))); MarkRefusal("missing-charge");
RejectAdmission(StoichiometryStatus.UnsupportedModel, components, pair.SetItem(1, Species("b", StoichiometricSide.Right, 0, 0))); MarkRefusal("empty-component-column");
Refuse<ArgumentNullException>(() => _ = new ChemicalDataProvenance("b", null!, "1"), "null source");
Refuse<ArgumentNullException>(() => _ = new ChemicalDataProvenance("b", "fixture", null!), "null version");
Refuse<ArgumentException>(() => _ = new ChemicalDataProvenance("b", "", "1"), "empty source");
Refuse<ArgumentException>(() => _ = new ChemicalDataProvenance("b", "fixture", ""), "empty version");
RejectAdmission(StoichiometryStatus.InvalidDeclaration, components, pair.SetItem(1, new ChemicalSpecies(null, StoichiometricSide.Right, [BigInteger.One], BigInteger.Zero))); MarkRefusal("unbound-provenance");
RejectAdmission(StoichiometryStatus.ResourceLimit, components, Enumerable.Range(0, 17).Select(i => Species("s" + i, i == 0 ? StoichiometricSide.Left : StoichiometricSide.Right, 1, 0)).ToImmutableArray());
RejectAdmission(StoichiometryStatus.ResourceLimit, Enumerable.Range(0, 17).Select(i => "c" + i).ToImmutableArray(), pair); MarkRefusal("shape-over-limit");
var oversized = BigInteger.One << 4096;
RejectAdmission(StoichiometryStatus.ResourceLimit, components, pair.SetItem(1, Species("b", StoichiometricSide.Right, oversized, 0)));
RefuseConservation(StoichiometryStatus.ResourceLimit, ExactStoichiometry.CheckConservation(simple, [BigInteger.Zero, oversized]), "oversized coefficient before zero");
RefuseExtent(StoichiometryStatus.ResourceLimit, ExactStoichiometry.CalculateLimitingExtent(simple, [0,1], [Amount("a", new ExactRational(oversized,1))], false), "oversized amount before model");
MarkRefusal("oversized-operand"); // Public admission only; the internal zero-product witness is retained at RS765.
var edgeEquation = AdmitPair(components, pair.SetItem(0, Species("a", StoichiometricSide.Left, BigInteger.One << 4095, 0)));
RefuseConservation(StoichiometryStatus.ResourceLimit, ExactStoichiometry.CheckConservation(edgeEquation, [2,1]), "oversized intermediate"); MarkRefusal("oversized-intermediate");
RefuseConservation(StoichiometryStatus.ResourceLimit, ExactStoichiometry.CheckConservation(simple,[1,1],1), "operation budget");
RefuseBalance(StoichiometryStatus.ResourceLimit, ExactStoichiometry.Balance(simple,1), "operation budget"); MarkRefusal("operation-budget");
using var cts = new CancellationTokenSource();
cts.Cancel();
Need(ChemicalEquation.TryCreate(components,pair,out var cancelled,cts.Token) == StoichiometryStatus.Cancelled && cancelled is null, "cancel admission");
RefuseConservation(StoichiometryStatus.Cancelled,ExactStoichiometry.CheckConservation(simple,[1,1],cancellationToken:cts.Token),"cancel conservation");
RefuseBalance(StoichiometryStatus.Cancelled,ExactStoichiometry.Balance(simple,cancellationToken:cts.Token),"cancel balance");
RefuseExtent(StoichiometryStatus.Cancelled,ExactStoichiometry.CalculateLimitingExtent(simple,[1,1],[Amount("a",ExactRational.One)],true,cancellationToken:cts.Token),"cancel extent"); MarkRefusal("cancelled");
var nonuniform = Admit(equations["nonuniform"]);
var inputIds = Left(nonuniform);
var outputIds = Right(nonuniform);
var available = ImmutableArray.Create(Amount(inputIds[0],Q(2)), Amount(inputIds[1],Q(3,2)));
ImmutableArray<BigInteger> primitive = [4,3,6];
ImmutableArray<BigInteger> changed = [4,3,5];
ImmutableArray<BigInteger> scaled = [8,6,12];
var changedObservation = ExactStoichiometry.CheckConservation(nonuniform,changed);
Need(changedObservation.Status == StoichiometryStatus.Success && changedObservation.IsBalanced == false &&
    changedObservation.Residuals.SequenceEqual(new BigInteger[]{-2,-1,0}),"literal changed residual");
var scaledObservation = ExactStoichiometry.CheckConservation(nonuniform,scaled);
Need(scaledObservation.Status == StoichiometryStatus.Success && scaledObservation.IsBalanced == true,"literal scaled conserved");
RefuseExtent(StoichiometryStatus.InvalidBalance,ExactStoichiometry.CalculateLimitingExtent(nonuniform,changed,available,true),"unbalanced-supplied"); MarkRefusal("unbalanced-supplied");
RefuseExtent(StoichiometryStatus.InvalidBalance,ExactStoichiometry.CalculateLimitingExtent(nonuniform,scaled,available,true),"nonprimitive-supplied"); MarkRefusal("nonprimitive-supplied");
RefuseExtent(StoichiometryStatus.InvalidBalance,ExactStoichiometry.CalculateLimitingExtent(nonuniform,[0,3,6],available,true),"zero-coefficient"); MarkRefusal("zero-coefficient");
Refuse<ArgumentOutOfRangeException>(() => _ = Amount(inputIds[0],Q(-1)), "nominal negative amount"); MarkRefusal("negative-amount");
RefuseExtent(StoichiometryStatus.InvalidAmount,ExactStoichiometry.CalculateLimitingExtent(nonuniform,primitive,[available[0]],true),"missing-input"); MarkRefusal("missing-input");
RefuseExtent(StoichiometryStatus.InvalidAmount,ExactStoichiometry.CalculateLimitingExtent(nonuniform,primitive,[available[0],available[0]],true),"duplicate-input"); MarkRefusal("duplicate-input");
foreach (var unknown in new[] {outputIds.Single(),"unknown"})
    RefuseExtent(StoichiometryStatus.InvalidAmount,ExactStoichiometry.CalculateLimitingExtent(nonuniform,primitive,[available[0],Amount(unknown,Q(1))],true),"unknown-input");
MarkRefusal("unknown-input");
Need(refusalIds.Count == 18 && refusalIds.SetEquals(corpus.GetProperty("expectedOnlyRefusals").EnumerateArray().Select(x=>Text(x,"id"))) &&
    refusalIds.SetEquals(coverage.GetProperty("refusalRows").EnumerateArray().Select(x=>Text(x,"id"))), "18 refusal identities");
Need(records.Count == 43, "43 total records");
RefuseExtent(StoichiometryStatus.UnsupportedModel,ExactStoichiometry.CalculateLimitingExtent(nonuniform,primitive,available,false),"explicit model refusal");
var ambiguous = Admit(equations["ambiguous"]);
var ambiguousLeft = Left(ambiguous);
var supplied = ExactStoichiometry.CalculateLimitingExtent(ambiguous,[1,1,2,3],[Amount(ambiguousLeft[0],Q(2)),Amount(ambiguousLeft[1],Q(3))],true);
Need(supplied.Status == StoichiometryStatus.Success && supplied.ExtentInMoles == Q(2), "supplied verified balance without solver selection");
Need(ExactKinematics.PathDistance(new Speed(Q(7,2)),new Duration(Q(5,2))) == new Distance(Q(35,4)), "historical kinematics");
Need(ExactParticleMechanics.NetForce(new Mass(Q(9,2)),new Acceleration(Q(-4,3))) == new Force(Q(-6)), "historical mechanics");
Need(ExactDcElectrical.SignedPower(new Voltage(Q(-7,3)),new ElectricCurrent(Q(9,2))) == new ElectricalPower(Q(-21,2)), "historical electrical");
Console.WriteLine("M16-C02-BINARY|assemblies=2|declarations=6|rankCertificates=6|residualRows=8|extentRows=5|refusals=18|records=43|historical=3|budget=true|PASS");

static void Need(bool condition,string detail)
{
    if (!condition) throw new InvalidDataException("M16-C02-BINARY: " + detail);
}
static void Refuse<T>(Action action,string id) where T:Exception
{
    try { action(); }
    catch (T error) when (error.GetType() == typeof(T)) { return; }
    throw new InvalidDataException("Missing exact refusal: " + id + " " + typeof(T).Name);
}
static string Text(JsonElement row,string key) => row.GetProperty(key).GetString() ?? throw new InvalidDataException(key);
static ImmutableArray<BigInteger> Vector(JsonElement array) => array.EnumerateArray().Select(x=>new BigInteger(x.GetInt32())).ToImmutableArray();
static ExactRational[] Rationals(JsonElement array) => array.EnumerateArray().Select(x=>ExactRational.ParseInvariant(x.GetString()!)).ToArray();
static ExactRational Q(long n,long d=1) => new(n,d);
static ChemicalSpecies Species(string id,StoichiometricSide side,BigInteger count,BigInteger? charge) =>
    new(new ChemicalDataProvenance(id,"rs767.synthetic","1"),side,[count],charge);
static StoichiometricAmount Amount(string id,ExactRational value) => new(id,new AmountOfSubstance(value));
static string[] Left(ChemicalEquation equation) => equation.Species.Where(s=>s.Side==StoichiometricSide.Left).Select(s=>s.Provenance!.EntityId).ToArray();
static string[] Right(ChemicalEquation equation) => equation.Species.Where(s=>s.Side==StoichiometricSide.Right).Select(s=>s.Provenance!.EntityId).ToArray();
static ChemicalEquation Admit(JsonElement row)
{
    var components = row.GetProperty("componentRows").EnumerateArray().ToArray();
    var charge = Vector(row.GetProperty("charge"));
    var species = row.GetProperty("species").EnumerateArray().Select((s,i)=>new ChemicalSpecies(
        new ChemicalDataProvenance(Text(s,"id"),Text(s,"sourceId"),Text(s,"sourceVersion")),
        Text(s,"side")=="left"?StoichiometricSide.Left:StoichiometricSide.Right,
        components.Select(c=>Vector(c.GetProperty("counts"))[i]).ToImmutableArray(),charge[i])).ToImmutableArray();
    var ids = components.Select(c=>Text(c,"id")).ToImmutableArray();
    var equation = AdmitPair(ids,species);
    Need(equation.ComponentIds.SequenceEqual(ids) && equation.Species.SequenceEqual(species),"caller declaration order");
    return equation;
}
static ChemicalEquation AdmitPair(ImmutableArray<string> components,ImmutableArray<ChemicalSpecies> species)
{
    Need(ChemicalEquation.TryCreate(components,species,out var equation)==StoichiometryStatus.Success && equation is not null,"admission");
    return equation!;
}
static void RejectAdmission(StoichiometryStatus status,ImmutableArray<string> components,ImmutableArray<ChemicalSpecies> species) =>
    Need(ChemicalEquation.TryCreate(components,species,out var result)==status && result is null,"nonpartial admission " + status);
static void RefuseConservation(StoichiometryStatus status,StoichiometricConservationResult result,string id) =>
    Need(result.Status==status && result.IsBalanced is null && !result.Residuals.IsDefault && result.Residuals.IsEmpty,id);
static void RefuseBalance(StoichiometryStatus status,StoichiometricBalance result,string id) =>
    Need(result.Status==status && result.Rank is null && result.Nullity is null && !result.Coefficients.IsDefault && result.Coefficients.IsEmpty,id);
static void RefuseExtent(StoichiometryStatus status,LimitingReagentResult result,string id) =>
    Need(result.Status==status && result.ExtentInMoles is null && !result.LimitingInputIds.IsDefault && result.LimitingInputIds.IsEmpty &&
        !result.RemainingInputs.IsDefault && result.RemainingInputs.IsEmpty && !result.ProducedOutputs.IsDefault && result.ProducedOutputs.IsEmpty,id);
