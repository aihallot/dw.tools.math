using System.Collections.Immutable;
using System.Numerics;
using System.Text.Json;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

[TestClass]
public sealed class M16IndependentStoichiometryNumericalTests
{
    private const string FixturePath = "docs/planning/evidence/m16-stoichiometry-reference-oracles-rs757.json";

    [TestMethod]
    public void LiteralDeclarationsAndRankCertificatesMatchActualBalance()
    {
        using var fixture = ReadFixture();
        var rows = Equations(fixture.RootElement);
        Assert.AreEqual(6, rows.Count);
        int successes = 0, refusals = 0;
        foreach (var (id, row) in rows)
        {
            var equation = Admit(row);
            var expected = Text(row, "expected");
            var actual = ExactStoichiometry.Balance(equation);
            var signed = Matrix(row);
            var minor = row.GetProperty("rankMinor");
            var r = Ints(minor.GetProperty("rows"));
            var c = Ints(minor.GetProperty("columns"));
            var rank = row.GetProperty("rank").GetInt32();
            var nullity = row.GetProperty("nullity").GetInt32();
            Assert.AreEqual(rank, r.Length, id);
            Assert.AreEqual(rank, c.Length, id);
            Assert.AreEqual(equation.Species.Length, rank + nullity, id);
            var determinant = Determinant(r.Select(i => c.Select(j => signed[i][j]).ToArray()).ToArray());
            Assert.AreEqual(new BigInteger(minor.GetProperty("determinant").GetInt32()), determinant, id);
            Assert.AreNotEqual(BigInteger.Zero, determinant, id);
            var basis = row.GetProperty("kernelBasis").EnumerateArray().Select(Vector).ToArray();
            Assert.AreEqual(nullity, basis.Length, id);
            foreach (var vector in basis)
                Assert.IsTrue(Residual(signed, vector).All(x => x.IsZero), id);
            if (basis.Length == 2)
                Assert.AreNotEqual(BigInteger.Zero, basis[0][0] * basis[1][1] - basis[0][1] * basis[1][0], id);
            if (expected == "unique-primitive-balance")
            {
                successes++;
                Assert.AreEqual(StoichiometryStatus.Success, actual.Status, id);
                Assert.AreEqual((int?)rank, actual.Rank, id);
                Assert.AreEqual((int?)nullity, actual.Nullity, id);
                CollectionAssert.AreEqual(basis.Single().ToArray(), actual.Coefficients.ToArray(), id);
                Assert.IsTrue(actual.Coefficients.All(x => x.Sign > 0), id);
                Assert.AreEqual(BigInteger.One, actual.Coefficients.Aggregate(BigInteger.Zero, BigInteger.GreatestCommonDivisor), id);
                Assert.IsTrue(Residual(signed, actual.Coefficients).All(x => x.IsZero), id);
            }
            else
            {
                refusals++;
                var status = expected switch
                {
                    "underdetermined" => StoichiometryStatus.Underdetermined,
                    "no-nonzero-balance" => StoichiometryStatus.NoNonzeroBalance,
                    "no-strictly-positive-balance" => StoichiometryStatus.NoStrictlyPositiveBalance,
                    _ => throw new InvalidOperationException(id)
                };
                RefuseBalance(status, actual, id);
            }
        }
        Assert.AreEqual(3, successes);
        Assert.AreEqual(3, refusals);
        Console.WriteLine("MATH-RS765-RANK|declarations=6|certificates=6|successes=3|refusals=3|PASS");
    }

    [TestMethod]
    public void LiteralResidualRowsMatchIndependentSignedIntegerDotProducts()
    {
        using var fixture = ReadFixture();
        var root = fixture.RootElement;
        var equations = Equations(root);
        var rows = root.GetProperty("conservation").EnumerateArray().ToArray();
        Assert.AreEqual(8, rows.Length);
        int unbalanced = 0;
        foreach (var row in rows)
        {
            var id = Text(row, "id");
            var declaration = equations[Text(row, "equation")];
            var coefficients = Vector(row.GetProperty("coefficients"));
            var expected = Vector(row.GetProperty("residuals"));
            CollectionAssert.AreEqual(expected.ToArray(), Residual(Matrix(declaration), coefficients), id);
            var actual = ExactStoichiometry.CheckConservation(Admit(declaration), coefficients);
            Assert.AreEqual(StoichiometryStatus.Success, actual.Status, id);
            CollectionAssert.AreEqual(expected.ToArray(), actual.Residuals.ToArray(), id);
            bool balanced = expected.All(x => x.IsZero);
            Assert.AreEqual((bool?)balanced, actual.IsBalanced, id);
            if (!balanced) unbalanced++;
        }
        Assert.AreEqual(2, unbalanced);
        Console.WriteLine("MATH-RS765-RESIDUALS|rows=8|balanced=6|unbalanced=2|PASS");
    }

    [TestMethod]
    public void LiteralExtentRowsMatchExactAmountsAndIdentityOrderWithReversedInputs()
    {
        using var fixture = ReadFixture();
        var root = fixture.RootElement;
        var equations = Equations(root);
        var rows = root.GetProperty("extent").EnumerateArray().ToArray();
        Assert.AreEqual(5, rows.Length);
        foreach (var row in rows)
        {
            var id = Text(row, "id");
            var declaration = equations[Text(row, "equation")];
            var equation = Admit(declaration);
            var coefficients = Vector(declaration.GetProperty("kernelBasis").EnumerateArray().Single());
            var left = equation.Species.Select((s,i) => (s,i)).Where(x => x.s.Side == StoichiometricSide.Left).ToArray();
            var right = equation.Species.Select((s,i) => (s,i)).Where(x => x.s.Side == StoichiometricSide.Right).ToArray();
            var inputs = Rationals(row.GetProperty("amounts"));
            var ratios = Rationals(row.GetProperty("ratios"));
            var expected = ExactRational.ParseInvariant(Text(row,"extent"));
            for (int i = 0; i < left.Length; i++)
                Assert.AreEqual(ratios[i], inputs[i] / new ExactRational(coefficients[left[i].i], 1), id);
            Assert.AreEqual(expected, ratios.Aggregate((a,b) => a.CompareTo(b) <= 0 ? a : b), id);
            var expectedIndices = Ints(row.GetProperty("limitingInputIndices"));
            CollectionAssert.AreEqual(expectedIndices, Enumerable.Range(0, ratios.Length).Where(i => ratios[i] == expected).ToArray(), id);
            var available = left.Select((x,i) => Amount(x.s.Provenance!.EntityId, inputs[i])).Reverse().ToImmutableArray();
            var actual = ExactStoichiometry.CalculateLimitingExtent(equation, coefficients, available, true);
            Assert.AreEqual(StoichiometryStatus.Success, actual.Status, id);
            Assert.AreEqual((ExactRational?)expected, actual.ExtentInMoles, id);
            CollectionAssert.AreEqual(expectedIndices.Select(i => left[i].s.Provenance!.EntityId).ToArray(), actual.LimitingInputIds.ToArray(), id);
            CollectionAssert.AreEqual(left.Select(x => x.s.Provenance!.EntityId).ToArray(), actual.RemainingInputs.Select(x => x.EntityId!).ToArray(), id);
            CollectionAssert.AreEqual(right.Select(x => x.s.Provenance!.EntityId).ToArray(), actual.ProducedOutputs.Select(x => x.EntityId!).ToArray(), id);
            CollectionAssert.AreEqual(Rationals(row.GetProperty("remaining")), actual.RemainingInputs.Select(x => x.Amount.BaseValue).ToArray(), id);
            CollectionAssert.AreEqual(Rationals(row.GetProperty("produced")), actual.ProducedOutputs.Select(x => x.Amount.BaseValue).ToArray(), id);
        }
        Console.WriteLine("MATH-RS765-EXTENT|rows=5|reversedInputs=true|ratioOracleOnly=true|PASS");
    }

    [TestMethod]
    public void LiteralDeclarationRefusalsIncludeMissingAndEmptyProvenanceFields()
    {
        var ids = ImmutableArray.Create("x");
        var pair = ImmutableArray.Create(Species("a", StoichiometricSide.Left, 1, 0), Species("b", StoichiometricSide.Right, 1, 0));
        RejectAdmission(StoichiometryStatus.InvalidDeclaration, ids, pair.SetItem(1, Species("a", StoichiometricSide.Right, 1, 0)));
        RejectAdmission(StoichiometryStatus.InvalidDeclaration, ids, pair.SetItem(1, Species("b", StoichiometricSide.Left, 1, 0)));
        RejectAdmission(StoichiometryStatus.InvalidDeclaration, ids, pair.SetItem(1, Species("b", StoichiometricSide.Right, -1, 0)));
        RejectAdmission(StoichiometryStatus.InvalidDeclaration, ids, pair.SetItem(1, Species("b", StoichiometricSide.Right, 1, null)));
        RejectAdmission(StoichiometryStatus.UnsupportedModel, ids, pair.SetItem(1, Species("b", StoichiometricSide.Right, 0, 0)));
        Assert.ThrowsExactly<ArgumentNullException>(() => new ChemicalDataProvenance("b", null!, "1"));
        Assert.ThrowsExactly<ArgumentNullException>(() => new ChemicalDataProvenance("b", "fixture", null!));
        Assert.ThrowsExactly<ArgumentException>(() => new ChemicalDataProvenance("b", "", "1"));
        Assert.ThrowsExactly<ArgumentException>(() => new ChemicalDataProvenance("b", "fixture", ""));
        RejectAdmission(StoichiometryStatus.InvalidDeclaration, ids, pair.SetItem(1, new ChemicalSpecies(null, StoichiometricSide.Right, [BigInteger.One], BigInteger.Zero)));
        var tooMany = Enumerable.Range(0,17).Select(i => Species("s"+i, i==0 ? StoichiometricSide.Left : StoichiometricSide.Right,1,0)).ToImmutableArray();
        RejectAdmission(StoichiometryStatus.ResourceLimit, ids, tooMany);
        var tooManyRows = Enumerable.Range(0,17).Select(i => "c"+i).ToImmutableArray();
        RejectAdmission(StoichiometryStatus.ResourceLimit, tooManyRows, pair);
        Console.WriteLine("MATH-RS765-DECLARATION-REFUSALS|identities=7|literalProvenanceFields=true|PASS");
    }

    [TestMethod]
    public void MagnitudeBudgetAndCancellationRefuseWithoutPartialResults()
    {
        var ids = ImmutableArray.Create("x");
        var pair = ImmutableArray.Create(Species("a", StoichiometricSide.Left, 1, 0), Species("b", StoichiometricSide.Right, 1, 0));
        var equation = Admit(ids, pair);
        var oversized = BigInteger.One << 4096;
        RejectAdmission(StoichiometryStatus.ResourceLimit, ids, pair.SetItem(1, Species("b", StoichiometricSide.Right, oversized, 0)));
        RefuseConservation(StoichiometryStatus.ResourceLimit, ExactStoichiometry.CheckConservation(equation, [BigInteger.Zero, oversized]), "oversized before zero");
        var hugeAvailable = ImmutableArray.Create(Amount("a", new ExactRational(oversized,1)));
        RefuseExtent(StoichiometryStatus.ResourceLimit, ExactStoichiometry.CalculateLimitingExtent(equation, [BigInteger.Zero, BigInteger.One], hugeAvailable, false), "oversized before model");
        // Literal zero-product substrate witness is distinct from public admission.
        var arithmetic = typeof(ExactStoichiometry).Assembly.GetType("Dw.Tools.Math.Scientific.ExactPhysicalLawArithmetic", true)!;
        var multiply = arithmetic.GetMethod("Multiply", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic, null,
            [typeof(ExactRational),typeof(ExactRational)], null)!.CreateDelegate<Func<ExactRational,ExactRational,ExactRational>>();
        Assert.ThrowsExactly<ArithmeticException>(() => multiply(ExactRational.Zero, new ExactRational(oversized,1)));
        var edgeEquation = Admit(ids, pair.SetItem(0, Species("a", StoichiometricSide.Left, BigInteger.One << 4095, 0)));
        RefuseConservation(StoichiometryStatus.ResourceLimit, ExactStoichiometry.CheckConservation(edgeEquation, [new BigInteger(2), BigInteger.One]), "oversized intermediate");
        RefuseConservation(StoichiometryStatus.ResourceLimit, ExactStoichiometry.CheckConservation(equation, [BigInteger.One,BigInteger.One], 1), "operation budget");
        RefuseBalance(StoichiometryStatus.ResourceLimit, ExactStoichiometry.Balance(equation, 1), "operation budget");
        using var cts = new CancellationTokenSource();
        cts.Cancel();
        Assert.AreEqual(StoichiometryStatus.Cancelled, ChemicalEquation.TryCreate(ids,pair,out var cancelled,cts.Token));
        Assert.IsNull(cancelled);
        RefuseConservation(StoichiometryStatus.Cancelled, ExactStoichiometry.CheckConservation(equation,[BigInteger.One,BigInteger.One], cancellationToken:cts.Token), "cancelled");
        RefuseBalance(StoichiometryStatus.Cancelled, ExactStoichiometry.Balance(equation,cancellationToken:cts.Token), "cancelled");
        RefuseExtent(StoichiometryStatus.Cancelled, ExactStoichiometry.CalculateLimitingExtent(equation,[BigInteger.One,BigInteger.One],[Amount("a",ExactRational.One)],true,cancellationToken:cts.Token), "cancelled");
        Console.WriteLine("MATH-RS765-RESOURCE-REFUSALS|identities=4|zeroProductSubstrate=true|publicAdmissionDistinct=true|PASS");
    }

    [TestMethod]
    public void LiteralSuppliedBalanceAndAmountRefusalsMatchAllSevenRemainingIdentities()
    {
        using var fixture = ReadFixture();
        var root = fixture.RootElement;
        var equation = Admit(Equations(root)["nonuniform"]);
        var left = equation.Species.Where(s => s.Side == StoichiometricSide.Left).Select(s => s.Provenance!.EntityId).ToArray();
        var right = equation.Species.Single(s => s.Side == StoichiometricSide.Right).Provenance!.EntityId;
        var available = ImmutableArray.Create(Amount(left[0],new ExactRational(2,1)),Amount(left[1],new ExactRational(3,2)));
        ImmutableArray<BigInteger> primitive = [4,3,6];
        ImmutableArray<BigInteger> changed = [4,3,5];
        ImmutableArray<BigInteger> scaled = [8,6,12];
        var changedResult = ExactStoichiometry.CheckConservation(equation,changed);
        Assert.AreEqual(StoichiometryStatus.Success,changedResult.Status);
        CollectionAssert.AreEqual(new BigInteger[]{-2,-1,0},changedResult.Residuals.ToArray());
        var scaledResult = ExactStoichiometry.CheckConservation(equation,scaled);
        Assert.AreEqual(StoichiometryStatus.Success,scaledResult.Status);
        Assert.AreEqual((bool?)true,scaledResult.IsBalanced);
        RefuseExtent(StoichiometryStatus.InvalidBalance,ExactStoichiometry.CalculateLimitingExtent(equation,changed,available,true),"unbalanced-supplied");
        RefuseExtent(StoichiometryStatus.InvalidBalance,ExactStoichiometry.CalculateLimitingExtent(equation,scaled,available,true),"nonprimitive-supplied");
        RefuseExtent(StoichiometryStatus.InvalidBalance,ExactStoichiometry.CalculateLimitingExtent(equation,[0,3,6],available,true),"zero-coefficient");
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Amount(left[0],new ExactRational(-1,1)));
        RefuseExtent(StoichiometryStatus.InvalidAmount,ExactStoichiometry.CalculateLimitingExtent(equation,primitive,[available[0]],true),"missing-input");
        RefuseExtent(StoichiometryStatus.InvalidAmount,ExactStoichiometry.CalculateLimitingExtent(equation,primitive,[available[0],available[0]],true),"duplicate-input");
        foreach(var unknown in new[]{right,"unknown"})
            RefuseExtent(StoichiometryStatus.InvalidAmount,ExactStoichiometry.CalculateLimitingExtent(equation,primitive,[available[0],Amount(unknown,ExactRational.One)],true),"unknown-input");
        string[] covered = ["duplicate-species","missing-side","negative-component","missing-charge","empty-component-column","unbound-provenance","shape-over-limit","oversized-operand","oversized-intermediate","operation-budget","cancelled","unbalanced-supplied","nonprimitive-supplied","zero-coefficient","negative-amount","missing-input","duplicate-input","unknown-input"];
        CollectionAssert.AreEquivalent(covered,root.GetProperty("expectedOnlyRefusals").EnumerateArray().Select(r => Text(r,"id")).ToArray());
        Console.WriteLine("MATH-RS765-SUPPLIED-REFUSALS|identities=7|allFrozenIdentities=18|negativeAmountNominal=true|PASS");
    }

    private static Dictionary<string,JsonElement> Equations(JsonElement root) =>
        root.GetProperty("equations").EnumerateArray().ToDictionary(row=>Text(row,"id"),StringComparer.Ordinal);
    private static string Text(JsonElement row,string key)=>row.GetProperty(key).GetString()!;
    private static int[] Ints(JsonElement array)=>array.EnumerateArray().Select(x=>x.GetInt32()).ToArray();
    private static ImmutableArray<BigInteger> Vector(JsonElement array)=>Ints(array).Select(x=>new BigInteger(x)).ToImmutableArray();
    private static ExactRational[] Rationals(JsonElement array)=>array.EnumerateArray().Select(x=>ExactRational.ParseInvariant(x.GetString()!)).ToArray();
    private static BigInteger[][] Matrix(JsonElement row)
    {
        var sides = row.GetProperty("species").EnumerateArray().Select(s=>Text(s,"side")=="left"?-1:1).ToArray();
        return row.GetProperty("componentRows").EnumerateArray().Select(r=>Vector(r.GetProperty("counts")))
            .Append(Vector(row.GetProperty("charge"))).Select(r=>r.Select((x,i)=>x*sides[i]).ToArray()).ToArray();
    }
    private static BigInteger[] Residual(BigInteger[][] matrix,ImmutableArray<BigInteger> coefficients)=>
        matrix.Select(row=>row.Select((x,i)=>x*coefficients[i]).Aggregate(BigInteger.Zero,(a,b)=>a+b)).ToArray();
    private static BigInteger Determinant(BigInteger[][] matrix)
    {
        if(matrix.Length==0)return BigInteger.One;
        BigInteger result=0;
        for(int i=0;i<matrix.Length;i++)
            result+=(i%2==0?1:-1)*matrix[0][i]*Determinant(matrix.Skip(1).Select(row=>row.Where((_,j)=>j!=i).ToArray()).ToArray());
        return result;
    }
    private static ChemicalEquation Admit(JsonElement row)
    {
        var components=row.GetProperty("componentRows").EnumerateArray().ToArray();
        var charge=Vector(row.GetProperty("charge"));
        var species=row.GetProperty("species").EnumerateArray().Select((s,i)=>new ChemicalSpecies(
            new ChemicalDataProvenance(Text(s,"id"),Text(s,"sourceId"),Text(s,"sourceVersion")),
            Text(s,"side")=="left"?StoichiometricSide.Left:StoichiometricSide.Right,
            components.Select(c=>Vector(c.GetProperty("counts"))[i]).ToImmutableArray(),charge[i])).ToImmutableArray();
        var ids=components.Select(c=>Text(c,"id")).ToImmutableArray();
        var equation=Admit(ids,species);
        CollectionAssert.AreEqual(ids.ToArray(),equation.ComponentIds.ToArray());
        CollectionAssert.AreEqual(species.ToArray(),equation.Species.ToArray());
        return equation;
    }
    private static ChemicalSpecies Species(string id,StoichiometricSide side,BigInteger count,BigInteger? charge)=>
        new(new ChemicalDataProvenance(id,"rs765.synthetic","1"),side,[count],charge);
    private static StoichiometricAmount Amount(string id,ExactRational value)=>new(id,new AmountOfSubstance(value));
    private static ChemicalEquation Admit(ImmutableArray<string> ids,ImmutableArray<ChemicalSpecies> species)
    {
        Assert.AreEqual(StoichiometryStatus.Success,ChemicalEquation.TryCreate(ids,species,out var result));
        Assert.IsNotNull(result);
        return result!;
    }
    private static void RejectAdmission(StoichiometryStatus status,ImmutableArray<string> ids,ImmutableArray<ChemicalSpecies> species)
    {
        Assert.AreEqual(status,ChemicalEquation.TryCreate(ids,species,out var result));
        Assert.IsNull(result);
    }
    private static void RefuseConservation(StoichiometryStatus status,StoichiometricConservationResult result,string id)
    {
        Assert.AreEqual(status,result.Status,id);
        Assert.IsNull(result.IsBalanced,id);
        Assert.IsFalse(result.Residuals.IsDefault,id);
        Assert.IsTrue(result.Residuals.IsEmpty,id);
    }
    private static void RefuseBalance(StoichiometryStatus status,StoichiometricBalance result,string id)
    {
        Assert.AreEqual(status,result.Status,id);
        Assert.IsNull(result.Rank,id);
        Assert.IsNull(result.Nullity,id);
        Assert.IsFalse(result.Coefficients.IsDefault,id);
        Assert.IsTrue(result.Coefficients.IsEmpty,id);
    }
    private static void RefuseExtent(StoichiometryStatus status,LimitingReagentResult result,string id)
    {
        Assert.AreEqual(status,result.Status,id);
        Assert.IsNull(result.ExtentInMoles,id);
        Assert.IsFalse(result.LimitingInputIds.IsDefault||result.RemainingInputs.IsDefault||result.ProducedOutputs.IsDefault,id);
        Assert.IsTrue(result.LimitingInputIds.IsEmpty&&result.RemainingInputs.IsEmpty&&result.ProducedOutputs.IsEmpty,id);
    }
    private static JsonDocument ReadFixture()
    {
        DirectoryInfo? directory=new(AppContext.BaseDirectory);
        while(directory is not null)
        {
            var path=Path.Combine(directory.FullName,FixturePath);
            if(File.Exists(Path.Combine(directory.FullName,"global.json"))&&File.Exists(path))
                return JsonDocument.Parse(File.ReadAllText(path));
            directory=directory.Parent;
        }
        throw new InvalidOperationException("The retained RS757 fixture is required.");
    }
}
