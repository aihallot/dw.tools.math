using System.Numerics;
using System.Reflection;
using System.Text.Json;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

[TestClass]
public sealed class M16FinitePhGreenTests
{
    private const string Original = "docs/planning/evidence/m16-chemical-quantities-reference-oracles-rs742.json";
    private const string Contract = "docs/planning/evidence/m16-finite-ph-contract-oracles-rs746.json";
    private const string Convention = "fixture.activity-convention";
    private static readonly AmountConcentration Reference = new(new ExactRational(1000, 1));

    [TestMethod]
    public void AllThirteenFrozenDirectRowsExerciseTheActualActivityPath()
    {
        using var original = ReadFixture(Original);
        using var contract = ReadFixture(Contract);
        var retained = original.RootElement.GetProperty("ph").GetProperty("activityRows").EnumerateArray().ToArray();
        var additional = contract.RootElement.GetProperty("activityRows").EnumerateArray().ToArray();
        Assert.AreEqual(6, retained.Length);
        Assert.AreEqual(7, additional.Length);
        var p = Provenance();
        foreach (var row in retained.Concat(additional))
        {
            var result = FinitePh64.FromActivity(new HydrogenIonActivity(R(row, "activity")), p, Convention);
            CheckSuccess(result, row, false, p);
        }
        Console.WriteLine("MATH-RS747-PH-ACTIVITY|rows=13|actualFacade=true|negativePhAdmitted=true|nearUnitySign=true|PASS");
    }

    [TestMethod]
    public void AllEightFrozenProxyRowsExerciseTheActualIdealConcentrationPath()
    {
        using var original = ReadFixture(Original);
        using var contract = ReadFixture(Contract);
        var retained = original.RootElement.GetProperty("ph").GetProperty("idealConcentrationRows").EnumerateArray().ToArray();
        var additional = contract.RootElement.GetProperty("idealRows").EnumerateArray().ToArray();
        Assert.AreEqual(3, retained.Length);
        Assert.AreEqual(5, additional.Length);
        var p = Provenance();
        foreach (var row in retained.Concat(additional))
        {
            var reference = new AmountConcentration(R(row, "reference"));
            Assert.AreEqual(Reference, reference, Text(row, "id"));
            var result = FinitePh64.FromIdealDiluteConcentration(new AmountConcentration(R(row, "concentration")),
                reference, p, Convention, true);
            CheckSuccess(result, row, true, p);
        }
        Console.WriteLine("MATH-RS747-PH-PROXY|rows=8|actualFacade=true|explicitReference=true|approximate=true|PASS");
    }

    [TestMethod]
    public void DomainAndCallerMetadataRefuseWithoutPartialNumericalResult()
    {
        var p = Provenance();
        var a = new HydrogenIonActivity(R(1));
        var c = new AmountConcentration(R(1));
        Refuse(FinitePhStatus64.InvalidInput, FinitePh64.FromActivity(default, p, Convention), false, p, Convention);
        Refuse(FinitePhStatus64.InvalidInput, FinitePh64.FromActivity(a, null!, Convention), false, null, Convention);
        Refuse(FinitePhStatus64.InvalidInput, FinitePh64.FromActivity(a, p, null!), false, p, null);
        foreach (var invalid in new[] { "", " ", "convention/invalid", new string('x', 129) })
            Refuse(FinitePhStatus64.InvalidInput, FinitePh64.FromActivity(a, p, invalid), false, p, null);
        Refuse(FinitePhStatus64.InvalidInput, FinitePh64.FromIdealDiluteConcentration(default, Reference, p, Convention, true), true, p, Convention, Reference);
        Refuse(FinitePhStatus64.InvalidInput, FinitePh64.FromIdealDiluteConcentration(c, default, p, Convention, true), true, p, Convention, default(AmountConcentration));
        var other = new AmountConcentration(R(1));
        Refuse(FinitePhStatus64.InvalidInput, FinitePh64.FromIdealDiluteConcentration(c, other, p, Convention, true), true, p, Convention, other);
        Refuse(FinitePhStatus64.InvalidInput, FinitePh64.FromIdealDiluteConcentration(c, Reference, p, Convention, false), true, p, Convention, Reference);
        Refuse(FinitePhStatus64.InvalidInput, FinitePh64.FromIdealDiluteConcentration(c, Reference, null!, Convention, true), true, null, Convention, Reference);
        Refuse(FinitePhStatus64.InvalidInput, FinitePh64.FromIdealDiluteConcentration(c, Reference, p, "", true), true, p, null, Reference);
        var admitted = new string('x', 128);
        var valid = FinitePh64.FromActivity(a, p, admitted);
        Assert.IsTrue(valid.Succeeded);
        Assert.AreEqual(admitted, valid.ActivityConventionId);
        Console.WriteLine("MATH-RS747-PH-DOMAIN-METADATA|positiveOnly=true|explicitModel=true|noImplicitConvention=true|nonpartial=true|PASS");
    }

    [TestMethod]
    public void AllFourAdjacentExactRangeWitnessesAreActualRefusals()
    {
        using var doc = ReadFixture(Contract);
        var rows = doc.RootElement.GetProperty("rangeRefusals").EnumerateArray().ToArray();
        Assert.AreEqual(4, rows.Length);
        var p = Provenance();
        foreach (var row in rows)
        {
            var ideal = Text(row, "model") == "ideal";
            var input = R(row, "input");
            var result = ideal
                ? FinitePh64.FromIdealDiluteConcentration(new AmountConcentration(input), Reference, p, Convention, true)
                : FinitePh64.FromActivity(new HydrogenIonActivity(input), p, Convention);
            Refuse(FinitePhStatus64.OutsideQualifiedRange, result, ideal, p, Convention, ideal ? Reference : null);
        }
        Console.WriteLine("MATH-RS747-PH-RANGES|adjacentRefusals=4|actualFacade=true|PASS");
    }

    [TestMethod]
    public void ResourcePrimitiveAndDerivedConversionRefusalsRemainDistinct()
    {
        using var doc = ReadFixture(Contract);
        var w = doc.RootElement.GetProperty("conversionWitnesses");
        var p = Provenance();
        var atBudget = new ExactRational(BigInteger.One << 4095, BigInteger.One);
        var aboveBudget = new ExactRational(BigInteger.One << 4096, BigInteger.One);
        var aboveDenominator = new ExactRational(BigInteger.One, BigInteger.One << 4096);
        Refuse(FinitePhStatus64.ConversionRefused, FinitePh64.FromActivity(new HydrogenIonActivity(atBudget), p, Convention), false, p, Convention);
        Refuse(FinitePhStatus64.ResourceLimit, FinitePh64.FromActivity(new HydrogenIonActivity(aboveBudget), p, Convention), false, p, Convention);
        Refuse(FinitePhStatus64.ResourceLimit, FinitePh64.FromActivity(new HydrogenIonActivity(aboveDenominator), p, Convention), false, p, Convention);
        Refuse(FinitePhStatus64.ResourceLimit, FinitePh64.FromIdealDiluteConcentration(new AmountConcentration(aboveBudget), Reference, p, Convention, true), true, p, Convention, Reference);
        var boundary = FinitePh64.FromActivity(new HydrogenIonActivity(R(w, "primitiveAt53")), p, Convention);
        Assert.IsTrue(boundary.Succeeded);
        Assert.IsNotNull(boundary.Ph);
        Refuse(FinitePhStatus64.ConversionRefused, FinitePh64.FromActivity(new HydrogenIonActivity(R(w, "primitiveAbove53")), p, Convention), false, p, Convention);
        Refuse(FinitePhStatus64.ConversionRefused, FinitePh64.FromIdealDiluteConcentration(new AmountConcentration(R(w, "primitiveAbove53")), Reference, p, Convention, true), true, p, Convention, Reference);
        Refuse(FinitePhStatus64.ConversionRefused, FinitePh64.FromIdealDiluteConcentration(new AmountConcentration(R(w, "idealConcentration")), Reference, p, Convention, true), true, p, Convention, Reference);
        Console.WriteLine("MATH-RS747-PH-BUDGET-CONVERSION|resourceBits=4096|primitiveBits=53|derivedRefusal=true|PASS");
    }

    [TestMethod]
    public void CancellationPrecedesAdmissionAndRetainsOnlyValidCallerMetadata()
    {
        using var cts = new CancellationTokenSource();
        cts.Cancel();
        var p = Provenance();
        Refuse(FinitePhStatus64.Cancelled, FinitePh64.FromActivity(new HydrogenIonActivity(R(1)), p, Convention, cts.Token), false, p, Convention);
        Refuse(FinitePhStatus64.Cancelled, FinitePh64.FromActivity(default, null!, "", cts.Token), false, null, null);
        Refuse(FinitePhStatus64.Cancelled, FinitePh64.FromIdealDiluteConcentration(new AmountConcentration(R(1)), Reference, p, Convention, true, cts.Token), true, p, Convention, Reference);
        Refuse(FinitePhStatus64.Cancelled, FinitePh64.FromIdealDiluteConcentration(default, default, p, "bad/convention", false, cts.Token), true, p, null, default(AmountConcentration));
        Console.WriteLine("MATH-RS747-PH-CANCELLATION|precedesDomain=true|metadataRetained=true|nonpartial=true|PASS");
    }

    [TestMethod]
    public void CompiledPublicFacadeResultAndStatusPreserveTheSelectedShape()
    {
        const BindingFlags flags = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
        var facade = typeof(FinitePh64);
        Assert.IsTrue(facade.IsAbstract && facade.IsSealed);
        Assert.AreEqual(2, facade.GetMethods(flags).Length);
        var direct = facade.GetMethod("FromActivity", [typeof(HydrogenIonActivity), typeof(ChemicalDataProvenance), typeof(string), typeof(CancellationToken)]);
        var proxy = facade.GetMethod("FromIdealDiluteConcentration", [typeof(AmountConcentration), typeof(AmountConcentration), typeof(ChemicalDataProvenance), typeof(string), typeof(bool), typeof(CancellationToken)]);
        Assert.IsNotNull(direct);
        Assert.IsNotNull(proxy);
        foreach (var method in new[] { direct, proxy })
        {
            Assert.AreEqual(typeof(FinitePhResult64), method.ReturnType);
            Assert.IsTrue(method.GetParameters()[^1].IsOptional);
        }
        Assert.AreEqual(4, facade.GetFields(flags).Length);
        Assert.IsTrue(facade.GetFields(flags).All(f => f.IsLiteral && f.FieldType == typeof(string)));
        var result = typeof(FinitePhResult64);
        Assert.IsTrue(result.IsSealed);
        Assert.AreEqual(0, result.GetConstructors(flags).Length);
        var props = result.GetProperties(flags);
        CollectionAssert.AreEquivalent(new[] { "Status", "RuleId", "ModelId", "Provenance", "ActivityConventionId", "ReferenceConcentration", "Ph", "ErrorBoundGuaranteed", "Succeeded" }, props.Select(p => p.Name).ToArray());
        Assert.IsTrue(props.All(p => !p.CanWrite));
        Assert.AreEqual(typeof(double?), result.GetProperty("Ph")!.PropertyType);
        Assert.AreEqual(typeof(AmountConcentration?), result.GetProperty("ReferenceConcentration")!.PropertyType);
        CollectionAssert.AreEqual(new[] { "Success", "InvalidInput", "ResourceLimit", "OutsideQualifiedRange", "ConversionRefused", "NonFiniteResult", "BackendRefused", "Cancelled" }, Enum.GetNames<FinitePhStatus64>());
        CollectionAssert.AreEqual(Enumerable.Range(1, 8).ToArray(), Enum.GetValues<FinitePhStatus64>().Select(x => (int)x).ToArray());
        Console.WriteLine("MATH-RS747-PH-API|methods=2|resultProperties=9|statuses=8|PASS");
    }

    private static void CheckSuccess(FinitePhResult64 result, JsonElement row, bool ideal, ChemicalDataProvenance provenance)
    {
        var id = Text(row, "id");
        Assert.AreEqual(FinitePhStatus64.Success, result.Status, id);
        Assert.IsTrue(result.Succeeded, id);
        Assert.IsFalse(result.ErrorBoundGuaranteed, id);
        Assert.AreEqual(provenance, result.Provenance, id);
        Assert.AreEqual(Convention, result.ActivityConventionId, id);
        Assert.AreEqual(ideal ? Reference : (AmountConcentration?)null, result.ReferenceConcentration, id);
        CheckIdentity(result, ideal);
        Assert.IsNotNull(result.Ph, id);
        var actual = result.Ph!.Value;
        var expected = row.GetProperty("ph").GetDouble();
        Assert.IsTrue(double.IsFinite(actual), id);
        Assert.AreEqual(expected, actual, 1e-12d, id);
        if (id is "activity-unity-below" or "activity-unity-above")
            Assert.AreEqual(global::System.Math.Sign(expected), global::System.Math.Sign(actual), id);
    }

    private static void Refuse(FinitePhStatus64 status, FinitePhResult64 result, bool ideal,
        ChemicalDataProvenance? provenance, string? convention, AmountConcentration? reference = null)
    {
        Assert.AreEqual(status, result.Status);
        Assert.IsFalse(result.Succeeded);
        Assert.IsFalse(result.ErrorBoundGuaranteed);
        Assert.IsNull(result.Ph);
        Assert.AreEqual(provenance, result.Provenance);
        Assert.AreEqual(convention, result.ActivityConventionId);
        Assert.AreEqual(reference, result.ReferenceConcentration);
        CheckIdentity(result, ideal);
    }

    private static void CheckIdentity(FinitePhResult64 result, bool ideal)
    {
        Assert.AreEqual(ideal ? "dw-math-finite-ph-ideal-concentration-1" : "dw-math-finite-ph-activity-1", result.RuleId);
        Assert.AreEqual(ideal ? "ideal-dilute-aqueous-concentration-proxy" : "supplied-hydrogen-ion-activity", result.ModelId);
    }

    private static ChemicalDataProvenance Provenance() => new("synthetic.hydrogen-ion", "rs747.synthetic", "1");
    private static ExactRational R(int n, int d = 1) => new(n, d);
    private static string Text(JsonElement row, string key) => row.GetProperty(key).GetString()!;
    private static ExactRational R(JsonElement row, string key) => ExactRational.ParseInvariant(Text(row, key));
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
