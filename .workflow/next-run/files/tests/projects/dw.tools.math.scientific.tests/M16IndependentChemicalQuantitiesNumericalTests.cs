using System.Numerics;
using System.Text.Json;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

[TestClass]
public sealed class M16IndependentChemicalQuantitiesNumericalTests
{
    private const string Original = "docs/planning/evidence/m16-chemical-quantities-reference-oracles-rs742.json";
    private const string Contract = "docs/planning/evidence/m16-finite-ph-contract-oracles-rs746.json";
    private const string Convention = "verify.activity-convention";
    private static readonly AmountConcentration Reference = new(new ExactRational(1000, 1));
    private static readonly ChemicalDataProvenance Initial = new("verify.synthetic.alpha", "verify.source-a", "v1");
    private static readonly ChemicalDataProvenance Final = new("verify.synthetic.alpha", "verify.source-b", "v2");

    [TestMethod]
    public void FreshExactMolarLiteralsQualifyAllThreeDirections()
    {
        // Independent rational products: (11/7)*(9/400)=99/2800 kg.
        var amount = new AmountOfSubstance(R(11, 7));
        var mass = new Mass(R(99, 2800));
        var molarMass = new MolarMass(R(9, 400));
        var reference = new MolarMassReference(molarMass, Initial);
        Assert.AreEqual(mass, ExactMolarRelations.MassFromAmount(amount, reference, Initial.EntityId));
        Assert.AreEqual(amount, ExactMolarRelations.AmountFromMass(mass, reference, Initial.EntityId));
        var derived = ExactMolarRelations.MolarMassFromMass(mass, amount, Final);
        Assert.AreEqual(molarMass, derived.Value);
        Assert.AreEqual(Final, derived.Provenance);
        Assert.AreEqual(Initial, reference.Provenance);
        Assert.AreEqual(default(Mass), ExactMolarRelations.MassFromAmount(default, reference, Initial.EntityId));
        Assert.AreEqual(default(AmountOfSubstance), ExactMolarRelations.AmountFromMass(default, reference, Initial.EntityId));
        Assert.ThrowsExactly<ArgumentException>(() => ExactMolarRelations.AmountFromMass(mass, reference, "verify.synthetic.beta"));
        Console.WriteLine("MATH-RS751-MOLAR|named=3|freshExact=true|sourceBound=true|PASS");
    }

    [TestMethod]
    public void FreshExactConcentrationAndDilutionLiteralsQualifyFourDirections()
    {
        // Independent exact arithmetic: (275/3)*(7/2000)=77/240 mol;
        // dividing that amount by the supplied 7/800 m3 yields 110/3 mol/m3.
        var c1 = new AmountConcentration(R(275, 3));
        var v1 = new Volume(R(7, 2000));
        var v2 = new Volume(R(7, 800));
        var amount = new AmountOfSubstance(R(77, 240));
        var c2 = new AmountConcentration(R(110, 3));
        Assert.AreEqual(amount, ExactSolutionRelations.AmountFromConcentration(c1, v1, Initial));
        Assert.AreEqual(c1, ExactSolutionRelations.ConcentrationFromAmount(amount, v1, Initial));
        Assert.AreEqual(v1, ExactSolutionRelations.VolumeFromAmount(amount, c1, Initial));
        Assert.AreEqual(c2, ExactSolutionRelations.Dilute(c1, v1, v2, Initial, Final, true));
        Assert.AreEqual(amount, ExactSolutionRelations.AmountFromConcentration(c2, v2, Final));
        Assert.AreEqual(c1, ExactSolutionRelations.Dilute(c1, v1, v1, Initial, Final, true));
        Assert.AreEqual(default(AmountConcentration), ExactSolutionRelations.Dilute(default, v1, v2, Initial, Final, true));
        Assert.AreNotEqual(Initial, Final);
        Console.WriteLine("MATH-RS751-SOLUTION|named=4|freshExact=true|suppliedVolume=true|conservedAmount=true|PASS");
    }

    [TestMethod]
    public void FreshFinitePhLiteralsAndTenfoldDilutionRetainSeparateModels()
    {
        // Independent Decimal log10 (80 significant digits) of 3/8, 13/5,
        // 7/20000 and 7/200000, rounded to binary64 literals.
        Success(Direct(R(3, 8)), false, 0.425968732272281148346188780918d, Initial);
        Success(Direct(R(13, 5)), false, -0.414973347970817964420244052667d, Initial);
        var c1 = new AmountConcentration(R(7, 20));
        var v1 = new Volume(R(1, 2000));
        var v2 = new Volume(R(1, 200));
        var c2 = ExactSolutionRelations.Dilute(c1, v1, v2, Initial, Final, true);
        Assert.AreEqual(new AmountConcentration(R(7, 200)), c2);
        var direct = Direct(R(7, 20000));
        var proxy = Ideal(c1.BaseValue, Initial);
        var diluted = Ideal(c2.BaseValue, Final);
        Success(direct, false, 3.455931955649724364501522636132d, Initial);
        Success(proxy, true, 3.455931955649724364501522636132d, Initial);
        Success(diluted, true, 4.455931955649724364501522636132d, Final);
        Assert.AreNotEqual(direct.ModelId, proxy.ModelId);
        Assert.AreNotEqual(direct.RuleId, proxy.RuleId);
        Assert.AreEqual(1d, diluted.Ph!.Value - proxy.Ph!.Value, 1e-12d);
        Console.WriteLine("MATH-RS751-PH|named=2|freshAnalytic=4|crossModelDistinct=true|tenfoldShift=true|PASS");
    }

    [TestMethod]
    public void ReplayThirteenOriginalExactAndDeclarationRefusalContracts()
    {
        using var doc = ReadFixture(Original);
        var rows = doc.RootElement.GetProperty("expectedRefusals").EnumerateArray()
            .Where(x => Text(x, "model") != "hydrogen-activity-ph").ToArray();
        Assert.AreEqual(13, rows.Length);
        var seen = new HashSet<string>(StringComparer.Ordinal);
        var c = new AmountConcentration(R(2));
        var v = new Volume(R(1, 1000));
        var n = new AmountOfSubstance(R(1));
        var mass = new Mass(R(1, 20));
        foreach (var row in rows)
        {
            var id = Text(row, "id");
            Assert.IsTrue(seen.Add(id), id);
            var operands = Operands(row);
            switch (id)
            {
                case "negative-amount":
                    Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new AmountOfSubstance(operands.Single()), id);
                    break;
                case "negative-molar-mass":
                    Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new MolarMass(operands.Single()), id);
                    break;
                case "zero-molar-mass":
                    Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new MolarMassReference(new MolarMass(operands.Single()), Initial), id);
                    break;
                case "zero-amount-molar-mass-inverse":
                    Assert.ThrowsExactly<DivideByZeroException>(() => ExactMolarRelations.MolarMassFromMass(mass, new AmountOfSubstance(operands.Single()), Initial), id);
                    break;
                case "negative-concentration":
                    Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new AmountConcentration(operands.Single()), id);
                    break;
                case "zero-solution-volume":
                    Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactSolutionRelations.ConcentrationFromAmount(n, new Volume(operands.Single()), Initial), id);
                    break;
                case "zero-concentration-volume-inverse":
                    Assert.ThrowsExactly<DivideByZeroException>(() => ExactSolutionRelations.VolumeFromAmount(n, new AmountConcentration(operands.Single()), Initial), id);
                    break;
                case "dilution-zero-final-volume":
                    Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactSolutionRelations.Dilute(c, v, new Volume(operands.Single()), Initial, Final, true), id);
                    break;
                case "dilution-zero-initial-volume":
                    Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactSolutionRelations.Dilute(c, new Volume(operands.Single()), v, Initial, Final, true), id);
                    break;
                case "dilution-shrinking-volume":
                    Assert.AreEqual(2, operands.Length, id);
                    Assert.AreEqual(R(1, 1000), operands[0], id);
                    Assert.AreEqual(R(1, 2000), operands[1], id);
                    Assert.ThrowsExactly<ArgumentException>(() => ExactSolutionRelations.Dilute(c,
                        new Volume(operands[0]), new Volume(operands[1]), Initial, Final, true), id);
                    break;
                case "dilution-no-conservation":
                    DeclarationWitness(operands, id);
                    Assert.ThrowsExactly<ArgumentException>(() => ExactSolutionRelations.Dilute(c, v, v, Initial, Final, false), id);
                    break;
                case "dilution-mixed-entity":
                    DeclarationWitness(operands, id);
                    Assert.ThrowsExactly<ArgumentException>(() => ExactSolutionRelations.Dilute(c, v, v, Initial,
                        new ChemicalDataProvenance("verify.synthetic.beta", Final.SourceId, Final.SourceVersion), true), id);
                    break;
                case "missing-chemical-provenance":
                    DeclarationWitness(operands, id);
                    Assert.ThrowsExactly<ArgumentNullException>(() => new ChemicalDataProvenance(null!, "source", "1"), id);
                    Assert.ThrowsExactly<ArgumentException>(() => new ChemicalDataProvenance("entity", "source", ""), id);
                    Assert.ThrowsExactly<ArgumentNullException>(() => new MolarMassReference(new MolarMass(R(1, 20)), null!), id);
                    break;
                default:
                    throw new InvalidOperationException("Unclassified exact refusal " + id);
            }
            Console.WriteLine("MATH-RS751-ORIGINAL-REFUSAL|id=" + id + "|PASS");
        }
        Assert.AreEqual(13, seen.Count);
        Console.WriteLine("MATH-RS751-EXACT-REFUSALS|contracts=13|literalShrinkingPair=1/1000,1/2000|declarationsExplicit=true|PASS");
    }

    [TestMethod]
    public void ReplayFiveOriginalPhDomainAndModelRefusalContracts()
    {
        using var doc = ReadFixture(Original);
        var rows = doc.RootElement.GetProperty("expectedRefusals").EnumerateArray()
            .Where(x => Text(x, "model") == "hydrogen-activity-ph").ToArray();
        Assert.AreEqual(5, rows.Length);
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var row in rows)
        {
            var id = Text(row, "id");
            Assert.IsTrue(seen.Add(id), id);
            var operands = Operands(row);
            switch (id)
            {
                case "ph-zero-activity":
                    Refuse(FinitePhStatus64.InvalidInput, Direct(operands.Single()), false, Initial, Convention, null);
                    break;
                case "ph-negative-activity":
                    Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new HydrogenIonActivity(operands.Single()), id);
                    break;
                case "ph-zero-reference":
                    var zeroReference = new AmountConcentration(operands.Single());
                    Refuse(FinitePhStatus64.InvalidInput, FinitePh64.FromIdealDiluteConcentration(
                        new AmountConcentration(R(1)), zeroReference, Initial, Convention, true), true, Initial, Convention, zeroReference);
                    break;
                case "ph-nonideal-proxy":
                    DeclarationWitness(operands, id);
                    Refuse(FinitePhStatus64.InvalidInput, FinitePh64.FromIdealDiluteConcentration(
                        new AmountConcentration(R(1)), Reference, Initial, Convention, false), true, Initial, Convention, Reference);
                    break;
                case "ph-missing-reference-convention":
                    DeclarationWitness(operands, id);
                    Refuse(FinitePhStatus64.InvalidInput, FinitePh64.FromActivity(
                        new HydrogenIonActivity(R(1)), Initial, ""), false, Initial, null, null);
                    Refuse(FinitePhStatus64.InvalidInput, FinitePh64.FromIdealDiluteConcentration(
                        new AmountConcentration(R(1)), Reference, Initial, "", true), true, Initial, null, Reference);
                    break;
                default:
                    throw new InvalidOperationException("Unclassified pH refusal " + id);
            }
            Console.WriteLine("MATH-RS751-ORIGINAL-REFUSAL|id=" + id + "|PASS");
        }
        Assert.AreEqual(5, seen.Count);
        Console.WriteLine("MATH-RS751-PH-REFUSALS|contracts=5|nominalAndFiniteDistinct=true|PASS");
    }

    [TestMethod]
    public void ReplayFourAdjacentRangeWitnessesAndSeparateResourceConversionCancellation()
    {
        using var doc = ReadFixture(Contract);
        var root = doc.RootElement;
        var rows = root.GetProperty("rangeRefusals").EnumerateArray().ToArray();
        Assert.AreEqual(4, rows.Length);
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var row in rows)
        {
            var id = Text(row, "id");
            Assert.IsTrue(seen.Add(id), id);
            var input = R(Text(row, "input"));
            var model = Text(row, "model");
            if (model == "activity")
                Refuse(FinitePhStatus64.OutsideQualifiedRange, Direct(input), false, Initial, Convention, null);
            else if (model == "ideal")
                Refuse(FinitePhStatus64.OutsideQualifiedRange, Ideal(input, Initial), true, Initial, Convention, Reference);
            else
                throw new InvalidOperationException("Unknown range model " + model);
            Console.WriteLine("MATH-RS751-ADJACENT-REFUSAL|id=" + id + "|PASS");
        }
        var w = root.GetProperty("conversionWitnesses");
        Refuse(FinitePhStatus64.ConversionRefused, Direct(R(Text(w, "primitiveAbove53"))), false, Initial, Convention, null);
        Refuse(FinitePhStatus64.ConversionRefused, Ideal(R(Text(w, "idealConcentration")), Initial), true, Initial, Convention, Reference);
        var at53 = Direct(R(Text(w, "primitiveAt53")));
        Assert.IsTrue(at53.Succeeded);
        Assert.IsNotNull(at53.Ph);
        Refuse(FinitePhStatus64.ResourceLimit, Direct(new ExactRational(BigInteger.One, BigInteger.One << 4096)), false, Initial, Convention, null);
        var oversized = new ExactRational(BigInteger.One << 4096, BigInteger.One);
        Assert.ThrowsExactly<ArithmeticException>(() => ExactSolutionRelations.AmountFromConcentration(default, new Volume(oversized), Initial));
        using var cts = new CancellationTokenSource();
        cts.Cancel();
        Refuse(FinitePhStatus64.Cancelled, FinitePh64.FromActivity(default, Initial, "bad/convention", cts.Token),
            false, Initial, null, null);
        Refuse(FinitePhStatus64.Cancelled, FinitePh64.FromIdealDiluteConcentration(default, Reference, Final, Convention, false, cts.Token),
            true, Final, Convention, Reference);
        Console.WriteLine("MATH-RS751-BOUNDARIES|adjacent=4|resource=true|primitiveAndDerivedConversion=true|cancelledNonpartial=true|PASS");
    }

    private static ExactRational R(long n, long d = 1) => new(n, d);
    private static ExactRational R(string text) => ExactRational.ParseInvariant(text);
    private static string Text(JsonElement node, string key) => node.GetProperty(key).GetString()!;
    private static ExactRational[] Operands(JsonElement row) => row.GetProperty("operands").EnumerateArray().Select(x => R(x.GetString()!)).ToArray();
    // In the frozen corpus, the zero token for a missing declaration is a documentary
    // placeholder, not a physical operand; exercise the actual omitted/false/mismatched declaration.
    private static void DeclarationWitness(ExactRational[] operands, string id) => Assert.AreEqual(R(0), operands.Single(), id);
    private static FinitePhResult64 Direct(ExactRational value) => FinitePh64.FromActivity(new HydrogenIonActivity(value), Initial, Convention);
    private static FinitePhResult64 Ideal(ExactRational concentration, ChemicalDataProvenance provenance) =>
        FinitePh64.FromIdealDiluteConcentration(new AmountConcentration(concentration), Reference, provenance, Convention, true);

    private static void Identity(FinitePhResult64 result, bool ideal, ChemicalDataProvenance provenance, string? convention, AmountConcentration? reference)
    {
        Assert.AreEqual(ideal ? "dw-math-finite-ph-ideal-concentration-1" : "dw-math-finite-ph-activity-1", result.RuleId);
        Assert.AreEqual(ideal ? "ideal-dilute-aqueous-concentration-proxy" : "supplied-hydrogen-ion-activity", result.ModelId);
        Assert.AreEqual(provenance, result.Provenance);
        Assert.AreEqual(convention, result.ActivityConventionId);
        Assert.AreEqual(reference, result.ReferenceConcentration);
        Assert.IsFalse(result.ErrorBoundGuaranteed);
    }

    private static void Success(FinitePhResult64 result, bool ideal, double expected, ChemicalDataProvenance provenance)
    {
        Identity(result, ideal, provenance, Convention, ideal ? Reference : null);
        Assert.AreEqual(FinitePhStatus64.Success, result.Status);
        Assert.IsTrue(result.Succeeded);
        Assert.IsNotNull(result.Ph);
        Assert.IsTrue(double.IsFinite(result.Ph!.Value));
        Assert.AreEqual(expected, result.Ph.Value, 1e-12d);
    }

    private static void Refuse(FinitePhStatus64 status, FinitePhResult64 result, bool ideal,
        ChemicalDataProvenance provenance, string? convention, AmountConcentration? reference)
    {
        Identity(result, ideal, provenance, convention, reference);
        Assert.AreEqual(status, result.Status);
        Assert.IsFalse(result.Succeeded);
        Assert.IsNull(result.Ph);
    }

    private static JsonDocument ReadFixture(string relative)
    {
        DirectoryInfo? directory = new(AppContext.BaseDirectory);
        while (directory is not null)
        {
            var path = Path.Combine(directory.FullName, relative);
            if (File.Exists(Path.Combine(directory.FullName, "global.json")) && File.Exists(path))
                return JsonDocument.Parse(File.ReadAllText(path));
            directory = directory.Parent;
        }
        throw new InvalidOperationException("The pinned chemical reference fixture is required.");
    }
}
