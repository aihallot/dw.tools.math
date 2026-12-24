using System.Collections.Immutable;
using System.Numerics;
using System.Text.Json;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

[TestClass]
public sealed class M16StoichiometricConservationGreenTests
{
    private const string FixturePath = "docs/planning/evidence/m16-stoichiometry-reference-oracles-rs757.json";

    [TestMethod]
    public void AdmitAllSixFrozenDeclarationsInCallerOrder()
    {
        using var doc = ReadFixture();
        var rows = doc.RootElement.GetProperty("equations").EnumerateArray().ToArray();
        Assert.AreEqual(6, rows.Length);
        foreach (var row in rows)
        {
            var (components, species) = Declaration(row);
            var equation = Admit(components, species);
            CollectionAssert.AreEqual(components.ToArray(), equation.ComponentIds.ToArray(), Text(row, "id"));
            CollectionAssert.AreEqual(species.ToArray(), equation.Species.ToArray(), Text(row, "id"));
            foreach (var item in equation.Species)
            {
                Assert.IsNotNull(item.Provenance);
                Assert.IsTrue(item.Charge.HasValue);
            }
        }
        Console.WriteLine("MATH-RS759-ADMISSION|equations=6|callerOrder=true|explicitCharge=true|PASS");
    }

    [TestMethod]
    public void AllEightFrozenResidualRowsExerciseActualExactFacade()
    {
        using var doc = ReadFixture();
        var equations = doc.RootElement.GetProperty("equations").EnumerateArray().ToDictionary(row => Text(row, "id"), StringComparer.Ordinal);
        var rows = doc.RootElement.GetProperty("conservation").EnumerateArray().ToArray();
        Assert.AreEqual(8, rows.Length);
        foreach (var row in rows)
        {
            var (components, species) = Declaration(equations[Text(row, "equation")]);
            var equation = Admit(components, species);
            var expected = Integers(row.GetProperty("residuals"));
            var actual = ExactStoichiometry.CheckConservation(equation, Integers(row.GetProperty("coefficients")));
            Assert.AreEqual(StoichiometryStatus.Success, actual.Status, Text(row, "id"));
            CollectionAssert.AreEqual(expected.ToArray(), actual.Residuals.ToArray(), Text(row, "id"));
            Assert.AreEqual((bool?)expected.All(value => value.IsZero), actual.IsBalanced, Text(row, "id"));
        }
        var mismatch = rows.Single(row => Text(row, "id") == "charge-only-mismatch");
        var (ids, inputs) = Declaration(equations[Text(mismatch, "equation")]);
        var chargeOnly = ExactStoichiometry.CheckConservation(Admit(ids, inputs), Integers(mismatch.GetProperty("coefficients")));
        Assert.AreEqual((bool?)false, chargeOnly.IsBalanced);
        CollectionAssert.AreEqual(new BigInteger[] { 0, 0, 1 }, chargeOnly.Residuals.ToArray());
        Console.WriteLine("MATH-RS759-RESIDUALS|rows=8|chargeOnlyMismatch=true|scaledAllowed=true|PASS");
    }

    [TestMethod]
    public void InvalidDeclarationsRefuseWithoutEquation()
    {
        var ids = ImmutableArray.Create("x");
        var left = Species("a", StoichiometricSide.Left, 1, BigInteger.Zero);
        var right = Species("b", StoichiometricSide.Right, 1, BigInteger.Zero);
        var pair = ImmutableArray.Create(left, right);
        RefuseAdmission(StoichiometryStatus.InvalidDeclaration, default, pair);
        RefuseAdmission(StoichiometryStatus.InvalidDeclaration, ids, default);
        RefuseAdmission(StoichiometryStatus.InvalidDeclaration, ImmutableArray<string>.Empty, pair);
        RefuseAdmission(StoichiometryStatus.InvalidDeclaration, ids, ImmutableArray.Create(left));
        RefuseAdmission(StoichiometryStatus.InvalidDeclaration, ImmutableArray.Create("bad token"), pair);
        RefuseAdmission(StoichiometryStatus.InvalidDeclaration, ImmutableArray.Create("x", "x"), pair);
        RefuseAdmission(StoichiometryStatus.InvalidDeclaration, ids, pair.SetItem(1, Species("a", StoichiometricSide.Right, 1, BigInteger.Zero)));
        RefuseAdmission(StoichiometryStatus.InvalidDeclaration, ids, pair.SetItem(1, Species("b", StoichiometricSide.Left, 1, BigInteger.Zero)));
        RefuseAdmission(StoichiometryStatus.InvalidDeclaration, ids, pair.SetItem(1, Species("b", default, 1, BigInteger.Zero)));
        RefuseAdmission(StoichiometryStatus.InvalidDeclaration, ids, pair.SetItem(1, new ChemicalSpecies(null, StoichiometricSide.Right, ImmutableArray.Create(BigInteger.One), BigInteger.Zero)));
        RefuseAdmission(StoichiometryStatus.InvalidDeclaration, ids, pair.SetItem(1, Species("b", StoichiometricSide.Right, 1, null)));
        RefuseAdmission(StoichiometryStatus.InvalidDeclaration, ids, pair.SetItem(1, new ChemicalSpecies(right.Provenance, right.Side, default, BigInteger.Zero)));
        RefuseAdmission(StoichiometryStatus.InvalidDeclaration, ids, pair.SetItem(1, new ChemicalSpecies(right.Provenance, right.Side, ImmutableArray.Create<BigInteger>(1, 2), BigInteger.Zero)));
        RefuseAdmission(StoichiometryStatus.InvalidDeclaration, ids, pair.SetItem(1, null!));
        Console.WriteLine("MATH-RS759-DECLARATION-REFUSALS|explicitCharge=true|duplicateIdentity=true|nonpartial=true|PASS");
    }

    [TestMethod]
    public void BoundedShapeDomainAndMagnitudeAdmissionHaveExplicitPrecedence()
    {
        var ids = ImmutableArray.Create("x");
        var left = Species("a", StoichiometricSide.Left, 1, BigInteger.Zero);
        var right = Species("b", StoichiometricSide.Right, 1, BigInteger.Zero);
        var pair = ImmutableArray.Create(left, right);
        var oversized = BigInteger.One << 4096;
        RefuseAdmission(StoichiometryStatus.ResourceLimit, Enumerable.Range(0, 17).Select(i => "x" + i).ToImmutableArray(), pair);
        RefuseAdmission(StoichiometryStatus.ResourceLimit, ids, Enumerable.Repeat(left, 17).ToImmutableArray());
        RefuseAdmission(StoichiometryStatus.InvalidDeclaration, ids, pair.SetItem(1, Species("b", StoichiometricSide.Right, -1, BigInteger.Zero)));
        RefuseAdmission(StoichiometryStatus.UnsupportedModel, ids, pair.SetItem(1, Species("b", StoichiometricSide.Right, 0, BigInteger.One)));
        RefuseAdmission(StoichiometryStatus.ResourceLimit, ids, pair.SetItem(1, Species("b", StoichiometricSide.Right, -oversized, BigInteger.Zero)));
        RefuseAdmission(StoichiometryStatus.ResourceLimit, ids, pair.SetItem(1, Species("b", StoichiometricSide.Right, 0, oversized)));
        var maxIds = Enumerable.Range(0, 16).Select(i => "x" + i).ToImmutableArray();
        var maxSpecies = Enumerable.Range(0, 16).Select(i => new ChemicalSpecies(
            Provenance("s" + i), i < 8 ? StoichiometricSide.Left : StoichiometricSide.Right,
            Enumerable.Repeat(BigInteger.One, 16).ToImmutableArray(), BigInteger.Zero)).ToImmutableArray();
        var max = Admit(maxIds, maxSpecies);
        var observation = ExactStoichiometry.CheckConservation(max, Enumerable.Repeat(BigInteger.One, 16).ToImmutableArray());
        Assert.AreEqual(StoichiometryStatus.Success, observation.Status);
        Assert.AreEqual(17, observation.Residuals.Length);
        Assert.AreEqual((bool?)true, observation.IsBalanced);
        Console.WriteLine("MATH-RS759-BOUNDED-ADMISSION|maxSpecies=16|maxComponentRows=16|chargeRow=1|numericPrecedence=true|PASS");
    }

    [TestMethod]
    public void SuppliedCoefficientShapeDomainAndBudgetRefusalsAreNonpartial()
    {
        var equation = PairEquation();
        var oversized = BigInteger.One << 4096;
        RefuseResult(StoichiometryStatus.InvalidDeclaration, ExactStoichiometry.CheckConservation(null, Coefficients(1, 1)));
        RefuseResult(StoichiometryStatus.InvalidDeclaration, ExactStoichiometry.CheckConservation(equation, default));
        RefuseResult(StoichiometryStatus.InvalidDeclaration, ExactStoichiometry.CheckConservation(equation, Coefficients(1)));
        RefuseResult(StoichiometryStatus.InvalidDeclaration, ExactStoichiometry.CheckConservation(equation, Coefficients(1, 1), 0));
        RefuseResult(StoichiometryStatus.InvalidDeclaration, ExactStoichiometry.CheckConservation(equation, Coefficients(1, 1), 65537));
        RefuseResult(StoichiometryStatus.ResourceLimit, ExactStoichiometry.CheckConservation(equation, Enumerable.Repeat(BigInteger.One, 17).ToImmutableArray()));
        RefuseResult(StoichiometryStatus.InvalidBalance, ExactStoichiometry.CheckConservation(equation, Coefficients(0, 1)));
        RefuseResult(StoichiometryStatus.InvalidBalance, ExactStoichiometry.CheckConservation(equation, Coefficients(1, -1)));
        RefuseResult(StoichiometryStatus.ResourceLimit, ExactStoichiometry.CheckConservation(equation, Coefficients(0, oversized)));
        Console.WriteLine("MATH-RS759-COEFFICIENT-REFUSALS|operandBeforeDomain=true|invalidBudget=true|nonpartial=true|PASS");
    }

    [TestMethod]
    public void CheckedOperationsAndMagnitudeRefuseWithoutPartialRows()
    {
        var equation = PairEquation();
        // Two rows; each row counts one left sign negation, two products and two sums.
        var success = ExactStoichiometry.CheckConservation(equation, Coefficients(1, 1), 10);
        Assert.AreEqual(StoichiometryStatus.Success, success.Status);
        CollectionAssert.AreEqual(new BigInteger[] { 0, 0 }, success.Residuals.ToArray());
        RefuseResult(StoichiometryStatus.ResourceLimit, ExactStoichiometry.CheckConservation(equation, Coefficients(1, 1), 9));
        RefuseResult(StoichiometryStatus.ResourceLimit, ExactStoichiometry.CheckConservation(equation, Coefficients(1, 1), 1));
        var edge = BigInteger.One << 4095;
        var ids = ImmutableArray.Create("x");
        var intermediate = Admit(ids, ImmutableArray.Create(
            Species("a", StoichiometricSide.Left, 2, BigInteger.Zero),
            Species("b", StoichiometricSide.Right, 1, BigInteger.Zero)));
        RefuseResult(StoichiometryStatus.ResourceLimit, ExactStoichiometry.CheckConservation(intermediate, Coefficients(edge, 1)));
        var conservativeSum = Admit(ids, ImmutableArray.Create(
            Species("a", StoichiometricSide.Left, edge, BigInteger.Zero),
            Species("b", StoichiometricSide.Right, edge, BigInteger.Zero)));
        RefuseResult(StoichiometryStatus.ResourceLimit, ExactStoichiometry.CheckConservation(conservativeSum, Coefficients(1, 1)));
        Console.WriteLine("MATH-RS759-CHECKED-BUDGET|exactOperationEdge=10|firstRefusal=9|intermediateRefused=true|nonpartial=true|PASS");
    }

    [TestMethod]
    public void PreCancellationAndImmutableResultsKeepAdmissionAndObservationDistinct()
    {
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        var equation = PairEquation();
        RefuseAdmission(StoichiometryStatus.Cancelled, default, default, cancellation.Token);
        RefuseAdmission(StoichiometryStatus.Cancelled, equation.ComponentIds, equation.Species, cancellation.Token);
        RefuseResult(StoichiometryStatus.Cancelled, ExactStoichiometry.CheckConservation(null, default, 0, cancellation.Token));
        RefuseResult(StoichiometryStatus.Cancelled, ExactStoichiometry.CheckConservation(equation, Coefficients(1, 1), cancellationToken: cancellation.Token));
        var result = ExactStoichiometry.CheckConservation(equation, Coefficients(1, 2));
        Assert.AreEqual(StoichiometryStatus.Success, result.Status);
        Assert.AreEqual((bool?)false, result.IsBalanced);
        var copy = result.Residuals.SetItem(0, new BigInteger(99));
        Assert.AreEqual(new BigInteger(99), copy[0]);
        Assert.AreEqual(BigInteger.One, result.Residuals[0]);
        var changed = equation.Species.SetItem(0, Species("replacement", StoichiometricSide.Left, 2, BigInteger.Zero));
        Assert.AreNotSame(changed[0], equation.Species[0]);
        Assert.AreEqual("a", equation.Species[0].Provenance!.EntityId);
        Assert.AreEqual(BigInteger.One, equation.Species[0].ComponentCounts[0]);
        Console.WriteLine("MATH-RS759-NONPARTIAL|precancel=true|immutable=true|unbalancedObservation=true|PASS");
    }

    private static ChemicalEquation PairEquation() => Admit(ImmutableArray.Create("x"), ImmutableArray.Create(
        Species("a", StoichiometricSide.Left, 1, BigInteger.Zero),
        Species("b", StoichiometricSide.Right, 1, BigInteger.Zero)));

    private static ChemicalDataProvenance Provenance(string id) => new(id, "rs759.synthetic", "1");
    private static ChemicalSpecies Species(string id, StoichiometricSide side, BigInteger count, BigInteger? charge) =>
        new(Provenance(id), side, ImmutableArray.Create(count), charge);
    private static ImmutableArray<BigInteger> Coefficients(params BigInteger[] values) => values.ToImmutableArray();

    private static ChemicalEquation Admit(ImmutableArray<string> components, ImmutableArray<ChemicalSpecies> species)
    {
        Assert.AreEqual(StoichiometryStatus.Success, ChemicalEquation.TryCreate(components, species, out var equation));
        Assert.IsNotNull(equation);
        return equation!;
    }

    private static void RefuseAdmission(StoichiometryStatus expected, ImmutableArray<string> components,
        ImmutableArray<ChemicalSpecies> species, CancellationToken token = default)
    {
        Assert.AreEqual(expected, ChemicalEquation.TryCreate(components, species, out var equation, token));
        Assert.IsNull(equation);
    }

    private static void RefuseResult(StoichiometryStatus expected, StoichiometricConservationResult result)
    {
        Assert.AreEqual(expected, result.Status);
        Assert.IsNull(result.IsBalanced);
        Assert.IsFalse(result.Residuals.IsDefault);
        Assert.IsTrue(result.Residuals.IsEmpty);
    }

    private static (ImmutableArray<string>, ImmutableArray<ChemicalSpecies>) Declaration(JsonElement row)
    {
        var components = row.GetProperty("componentRows").EnumerateArray().ToArray();
        var counts = components.Select(c => Integers(c.GetProperty("counts"))).ToArray();
        var charge = Integers(row.GetProperty("charge"));
        var species = row.GetProperty("species").EnumerateArray().Select((item, index) => new ChemicalSpecies(
            new ChemicalDataProvenance(Text(item, "id"), Text(item, "sourceId"), Text(item, "sourceVersion")),
            Text(item, "side") == "left" ? StoichiometricSide.Left : StoichiometricSide.Right,
            counts.Select(c => c[index]).ToImmutableArray(), charge[index])).ToImmutableArray();
        return (components.Select(c => Text(c, "id")).ToImmutableArray(), species);
    }

    private static ImmutableArray<BigInteger> Integers(JsonElement array) =>
        array.EnumerateArray().Select(v => new BigInteger(v.GetInt32())).ToImmutableArray();
    private static string Text(JsonElement row, string key) => row.GetProperty(key).GetString()!;
    private static JsonDocument ReadFixture()
    {
        DirectoryInfo? directory = new(AppContext.BaseDirectory);
        while (directory is not null)
        {
            var path = Path.Combine(directory.FullName, FixturePath);
            if (File.Exists(Path.Combine(directory.FullName, "global.json")) && File.Exists(path))
                return JsonDocument.Parse(File.ReadAllText(path));
            directory = directory.Parent;
        }
        throw new InvalidOperationException("The frozen stoichiometry fixture is required.");
    }
}
