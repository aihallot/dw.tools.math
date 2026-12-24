using System.Collections.Immutable;
using System.Numerics;
using System.Text.Json;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

[TestClass]
public sealed class M16StoichiometricExtentGreenTests
{
    private const string FixturePath = "docs/planning/evidence/m16-stoichiometry-reference-oracles-rs757.json";

    [TestMethod]
    public void AllFiveFrozenExtentCasesExerciseActualNamedFacade()
    {
        using var doc = ReadFixture();
        var equations = doc.RootElement.GetProperty("equations").EnumerateArray().ToDictionary(row => Text(row, "id"), StringComparer.Ordinal);
        var rows = doc.RootElement.GetProperty("extent").EnumerateArray().ToArray();
        Assert.AreEqual(5, rows.Length);
        foreach (var row in rows)
        {
            var id = Text(row, "id");
            var declaration = equations[Text(row, "equation")];
            var equation = Declaration(declaration);
            var coefficients = Integers(declaration.GetProperty("kernelBasis").EnumerateArray().Single());
            var left = LeftIds(equation);
            var right = RightIds(equation);
            var amounts = Rationals(row.GetProperty("amounts"));
            var available = left.Select((entity, index) => Available(entity, amounts[index])).ToImmutableArray();
            var result = ExactStoichiometry.CalculateLimitingExtent(equation, coefficients, available, completeConversion: true);
            var expectedLimiting = row.GetProperty("limitingInputIndices").EnumerateArray().Select(i => left[i.GetInt32()]).ToArray();
            Assert.AreEqual(StoichiometryStatus.Success, result.Status, id);
            Assert.AreEqual((ExactRational?)ExactRational.ParseInvariant(Text(row, "extent")), result.ExtentInMoles, id);
            CollectionAssert.AreEqual(expectedLimiting, result.LimitingInputIds.ToArray(), id);
            AssertAmounts(left, Rationals(row.GetProperty("remaining")), result.RemainingInputs, id);
            AssertAmounts(right, Rationals(row.GetProperty("produced")), result.ProducedOutputs, id);
            // Independently verify the small rational input/output identities, not the production ordering kernel.
            var extent = result.ExtentInMoles!.Value;
            var leftCoefficients = equation.Species.Select((item, index) => (item, index))
                .Where(x => x.item.Side == StoichiometricSide.Left).Select(x => coefficients[x.index]).ToArray();
            var rightCoefficients = equation.Species.Select((item, index) => (item, index))
                .Where(x => x.item.Side == StoichiometricSide.Right).Select(x => coefficients[x.index]).ToArray();
            for (int i = 0; i < left.Length; i++)
                Assert.AreEqual(amounts[i], result.RemainingInputs[i].Amount.BaseValue + extent * new ExactRational(leftCoefficients[i], 1), id);
            for (int i = 0; i < right.Length; i++)
                Assert.AreEqual(extent * new ExactRational(rightCoefficients[i], 1), result.ProducedOutputs[i].Amount.BaseValue, id);
        }
        Console.WriteLine("MATH-RS761-FROZEN-EXTENT|rows=5|actualFacade=true|ties=true|multipleOutputs=true|PASS");
    }

    [TestMethod]
    public void ExactTiesAndZeroExtentPreserveEquationOrderNotAmountArrayOrder()
    {
        var equation = NonuniformEquation();
        var coefficients = Coefficients(4, 3, 6);
        var reversed = Amounts(Available("b", R(3, 2)), Available("a", R(2)));
        var tied = ExactStoichiometry.CalculateLimitingExtent(equation, coefficients, reversed, true);
        Assert.AreEqual(StoichiometryStatus.Success, tied.Status);
        Assert.AreEqual((ExactRational?)R(1, 2), tied.ExtentInMoles);
        CollectionAssert.AreEqual(new[] { "a", "b" }, tied.LimitingInputIds.ToArray());
        AssertAmounts(["a", "b"], [R(0), R(0)], tied.RemainingInputs, "tie order");
        AssertAmounts(["c"], [R(3)], tied.ProducedOutputs, "tie product");

        var zero = ExactStoichiometry.CalculateLimitingExtent(equation, coefficients,
            Amounts(Available("b", R(0)), Available("a", R(0))), true);
        Assert.AreEqual(StoichiometryStatus.Success, zero.Status);
        Assert.AreEqual((ExactRational?)R(0), zero.ExtentInMoles);
        CollectionAssert.AreEqual(new[] { "a", "b" }, zero.LimitingInputIds.ToArray());
        AssertAmounts(["a", "b"], [R(0), R(0)], zero.RemainingInputs, "zero inputs");
        AssertAmounts(["c"], [R(0)], zero.ProducedOutputs, "zero product");
        Console.WriteLine("MATH-RS761-TIES|exactTie=true|zeroTie=true|identityMatched=true|equationOrder=true|PASS");
    }

    [TestMethod]
    public void SuppliedBalanceMustBePositivePrimitiveAndConservedForThisEquation()
    {
        var equation = NonuniformEquation();
        var available = Amounts(Available("a", R(2)), Available("b", R(3, 2)));
        Refuse(StoichiometryStatus.InvalidBalance, ExactStoichiometry.CalculateLimitingExtent(equation, Coefficients(4, 3, 5), available, true), "unbalanced-supplied");
        Refuse(StoichiometryStatus.InvalidBalance, ExactStoichiometry.CalculateLimitingExtent(equation, Coefficients(8, 6, 12), available, true), "nonprimitive-supplied");
        Refuse(StoichiometryStatus.InvalidBalance, ExactStoichiometry.CalculateLimitingExtent(equation, Coefficients(0, 3, 6), available, true), "zero-coefficient");
        Refuse(StoichiometryStatus.InvalidBalance, ExactStoichiometry.CalculateLimitingExtent(equation, Coefficients(-4, 3, 6), available, true), "negative coefficient");
        Refuse(StoichiometryStatus.InvalidDeclaration, ExactStoichiometry.CalculateLimitingExtent(equation, Coefficients(1, 1), available, true), "wrong coefficient count");
        var other = Admit(["x", "y"], [Species("a", StoichiometricSide.Left, 2, 0), Species("b", StoichiometricSide.Left, 0, 2), Species("c", StoichiometricSide.Right, 1, 1)]);
        Refuse(StoichiometryStatus.InvalidBalance, ExactStoichiometry.CalculateLimitingExtent(other, Coefficients(4, 3, 6), available, true), "same identities different declaration");
        Console.WriteLine("MATH-RS761-BALANCE-REFUSALS|unbalanced=true|nonprimitive=true|nonpositive=true|equationVerified=true|PASS");
    }

    [TestMethod]
    public void AvailableAmountsRequireExactlyOneLeftIdentityAndNominalNonnegativeAdmission()
    {
        var equation = NonuniformEquation();
        var coefficients = Coefficients(4, 3, 6);
        Refuse(StoichiometryStatus.InvalidAmount, ExactStoichiometry.CalculateLimitingExtent(equation, coefficients, Amounts(Available("a", R(1))), true), "missing-input");
        Refuse(StoichiometryStatus.InvalidAmount, ExactStoichiometry.CalculateLimitingExtent(equation, coefficients, Amounts(Available("a", R(1)), Available("a", R(2))), true), "duplicate-input");
        Refuse(StoichiometryStatus.InvalidAmount, ExactStoichiometry.CalculateLimitingExtent(equation, coefficients, Amounts(Available("a", R(1)), Available("unknown", R(2))), true), "unknown-input");
        Refuse(StoichiometryStatus.InvalidAmount, ExactStoichiometry.CalculateLimitingExtent(equation, coefficients, Amounts(Available("a", R(1)), Available("c", R(2))), true), "right-input");
        Refuse(StoichiometryStatus.InvalidAmount, ExactStoichiometry.CalculateLimitingExtent(equation, coefficients, Amounts(Available("a", R(1)), Available("B", R(2))), true), "ordinal identity");
        Refuse(StoichiometryStatus.InvalidAmount, ExactStoichiometry.CalculateLimitingExtent(equation, coefficients, Amounts(Available("a", R(1)), Available(null, R(2))), true), "missing identity");
        Refuse(StoichiometryStatus.InvalidAmount, ExactStoichiometry.CalculateLimitingExtent(equation, coefficients, Amounts(Available("a", R(1)), null!), true), "null declaration");
        Refuse(StoichiometryStatus.InvalidDeclaration, ExactStoichiometry.CalculateLimitingExtent(equation, coefficients, default, true), "default array");
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Available("a", R(-1)), "negative-amount nominal boundary");
        Console.WriteLine("MATH-RS761-AMOUNT-REFUSALS|missing=true|duplicate=true|unknownOrRight=true|negativeNominalRefused=true|PASS");
    }

    [TestMethod]
    public void OperandAndShapeBudgetsPrecedeNumericAndModelShortcuts()
    {
        var equation = NonuniformEquation();
        var available = Amounts(Available("a", R(1)), Available("b", R(1)));
        var huge = BigInteger.One << 4096;
        Refuse(StoichiometryStatus.ResourceLimit, ExactStoichiometry.CalculateLimitingExtent(equation, Coefficients(0, huge, 6), available, true), "oversized coefficient before zero");
        Refuse(StoichiometryStatus.ResourceLimit, ExactStoichiometry.CalculateLimitingExtent(equation, Coefficients(0, 3, 6), Amounts(Available("a", R(0)), Available("b", new ExactRational(huge, 1))), false), "oversized amount before model or zero");
        Refuse(StoichiometryStatus.ResourceLimit, ExactStoichiometry.CalculateLimitingExtent(equation, Coefficients(4, 3, 6), Amounts(Available("a", R(0)), Available("b", new ExactRational(1, huge))), true), "oversized denominator despite zero extent");
        Refuse(StoichiometryStatus.ResourceLimit, ExactStoichiometry.CalculateLimitingExtent(equation, Enumerable.Repeat(BigInteger.One, 17).ToImmutableArray(), available, true), "coefficient shape");
        Refuse(StoichiometryStatus.ResourceLimit, ExactStoichiometry.CalculateLimitingExtent(equation, Coefficients(4, 3, 6), Enumerable.Repeat(Available("a", R(1)), 17).ToImmutableArray(), true), "amount shape");
        Console.WriteLine("MATH-RS761-OPERANDS|shapeBeforeAllocation=true|oversizedBeforeZero=true|denominatorChecked=true|PASS");
    }

    [TestMethod]
    public void SharedBudgetAndCheckedRationalOrderingRefuseWithoutPartialResults()
    {
        var pair = Admit(["x"], [Species("a", StoichiometricSide.Left, 1), Species("b", StoichiometricSide.Right, 1)]);
        var pairAmounts = Amounts(Available("a", R(3, 2)));
        // Two gcd calls, ten residual operations, one ratio division, three remaining
        // arithmetic calls and one produced amount multiplication share one budget.
        var exact = ExactStoichiometry.CalculateLimitingExtent(pair, Coefficients(1, 1), pairAmounts, true, 17);
        Assert.AreEqual(StoichiometryStatus.Success, exact.Status);
        Assert.AreEqual((ExactRational?)R(3, 2), exact.ExtentInMoles);
        Refuse(StoichiometryStatus.ResourceLimit, ExactStoichiometry.CalculateLimitingExtent(pair, Coefficients(1, 1), pairAmounts, true, 16), "final output budget");
        Refuse(StoichiometryStatus.ResourceLimit, ExactStoichiometry.CalculateLimitingExtent(pair, Coefficients(1, 1), pairAmounts, true, 1), "initial gcd budget");

        var comparison = Admit(["x"], [Species("a", StoichiometricSide.Left, 1), Species("b", StoichiometricSide.Left, 1), Species("c", StoichiometricSide.Right, 2)]);
        var scale = BigInteger.One << 2048;
        var first = new ExactRational(scale + 1, scale);
        var second = new ExactRational(scale + 3, scale + 2);
        // Both reduced ratios individually fit; their exact cross-products do not.
        Refuse(StoichiometryStatus.ResourceLimit, ExactStoichiometry.CalculateLimitingExtent(comparison, Coefficients(1, 1, 1),
            Amounts(Available("a", first), Available("b", second)), true), "checked comparison cross-product");
        Console.WriteLine("MATH-RS761-BUDGET|successOperations=17|refusalOperations=16|checkedComparison=true|nonpartial=true|PASS");
    }

    [TestMethod]
    public void ExplicitModelCancellationInvalidRequestAndImmutableResultAreDistinct()
    {
        var equation = NonuniformEquation();
        var coefficients = Coefficients(4, 3, 6);
        var available = Amounts(Available("a", R(2)), Available("b", R(3, 2)));
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        Refuse(StoichiometryStatus.Cancelled, ExactStoichiometry.CalculateLimitingExtent(null, default, default, false, 0, cancellation.Token), "pre-cancel precedence");
        Refuse(StoichiometryStatus.Cancelled, ExactStoichiometry.CalculateLimitingExtent(equation, coefficients, available, true, cancellationToken: cancellation.Token), "pre-cancel admitted");
        Refuse(StoichiometryStatus.InvalidDeclaration, ExactStoichiometry.CalculateLimitingExtent(null, coefficients, available, true), "null equation");
        Refuse(StoichiometryStatus.InvalidDeclaration, ExactStoichiometry.CalculateLimitingExtent(equation, default, available, true), "default coefficients");
        Refuse(StoichiometryStatus.InvalidDeclaration, ExactStoichiometry.CalculateLimitingExtent(equation, coefficients, available, true, 0), "invalid budget zero");
        Refuse(StoichiometryStatus.InvalidDeclaration, ExactStoichiometry.CalculateLimitingExtent(equation, coefficients, available, true, 65537), "invalid budget excess");
        Refuse(StoichiometryStatus.UnsupportedModel, ExactStoichiometry.CalculateLimitingExtent(equation, coefficients, available, false), "complete conversion not declared");
        var result = ExactStoichiometry.CalculateLimitingExtent(equation, coefficients, available, true);
        Assert.AreEqual(StoichiometryStatus.Success, result.Status);
        var changed = result.ProducedOutputs.SetItem(0, Available("c", R(99)));
        Assert.AreEqual(R(99), changed[0].Amount.BaseValue);
        Assert.AreEqual(R(3), result.ProducedOutputs[0].Amount.BaseValue);
        Assert.AreEqual("a", result.LimitingInputIds[0]);
        Assert.AreEqual(R(2), available[0].Amount.BaseValue);
        Console.WriteLine("MATH-RS761-NONPARTIAL|precancel=true|explicitModel=true|immutable=true|PASS");
    }

    [TestMethod]
    public void SuppliedPrimitiveVectorIsVerifiedWithoutChoosingAnUnderdeterminedBalance()
    {
        var equation = Admit(["x", "y"], [Species("a", StoichiometricSide.Left, 2, 0),
            Species("b", StoichiometricSide.Left, 0, 3), Species("c", StoichiometricSide.Right, 1, 0),
            Species("d", StoichiometricSide.Right, 0, 1)]);
        Assert.AreEqual(StoichiometryStatus.Underdetermined, ExactStoichiometry.Balance(equation).Status);
        var supplied = ExactStoichiometry.CalculateLimitingExtent(equation, Coefficients(1, 1, 2, 3),
            Amounts(Available("a", R(2)), Available("b", R(3))), true);
        Assert.AreEqual(StoichiometryStatus.Success, supplied.Status);
        Assert.AreEqual((ExactRational?)R(2), supplied.ExtentInMoles);
        CollectionAssert.AreEqual(new[] { "a" }, supplied.LimitingInputIds.ToArray());
        AssertAmounts(["a", "b"], [R(0), R(1)], supplied.RemainingInputs, "explicit supplied balance");
        AssertAmounts(["c", "d"], [R(4), R(6)], supplied.ProducedOutputs, "explicit supplied outputs");
        Console.WriteLine("MATH-RS761-SUPPLIED-ONLY|solverUnderdetermined=true|explicitPrimitiveVerified=true|noSelection=true|PASS");
    }

    private static void AssertAmounts(string[] ids, ExactRational[] expected,
        ImmutableArray<StoichiometricAmount> actual, string id)
    {
        Assert.AreEqual(ids.Length, actual.Length, id);
        CollectionAssert.AreEqual(ids, actual.Select(item => item.EntityId!).ToArray(), id);
        CollectionAssert.AreEqual(expected, actual.Select(item => item.Amount.BaseValue).ToArray(), id);
    }

    private static void Refuse(StoichiometryStatus status, LimitingReagentResult actual, string id)
    {
        Assert.AreEqual(status, actual.Status, id);
        Assert.IsNull(actual.ExtentInMoles, id);
        Assert.IsFalse(actual.LimitingInputIds.IsDefault, id);
        Assert.IsFalse(actual.RemainingInputs.IsDefault, id);
        Assert.IsFalse(actual.ProducedOutputs.IsDefault, id);
        Assert.IsTrue(actual.LimitingInputIds.IsEmpty, id);
        Assert.IsTrue(actual.RemainingInputs.IsEmpty, id);
        Assert.IsTrue(actual.ProducedOutputs.IsEmpty, id);
    }

    private static ChemicalEquation NonuniformEquation() =>
        Admit(["x", "y"], [Species("a", StoichiometricSide.Left, 3, 0),
            Species("b", StoichiometricSide.Left, 0, 2), Species("c", StoichiometricSide.Right, 2, 1)]);
    private static ChemicalSpecies Species(string id, StoichiometricSide side, params BigInteger[] counts) =>
        new(new ChemicalDataProvenance(id, "rs761.synthetic", "1"), side, counts.ToImmutableArray(), BigInteger.Zero);
    private static StoichiometricAmount Available(string? id, ExactRational amount) => new(id, new AmountOfSubstance(amount));
    private static ImmutableArray<StoichiometricAmount> Amounts(params StoichiometricAmount[] amounts) => amounts.ToImmutableArray();
    private static ImmutableArray<BigInteger> Coefficients(params BigInteger[] values) => values.ToImmutableArray();
    private static ExactRational R(int numerator, int denominator = 1) => new(numerator, denominator);
    private static string[] LeftIds(ChemicalEquation equation) => equation.Species.Where(item => item.Side == StoichiometricSide.Left).Select(item => item.Provenance!.EntityId).ToArray();
    private static string[] RightIds(ChemicalEquation equation) => equation.Species.Where(item => item.Side == StoichiometricSide.Right).Select(item => item.Provenance!.EntityId).ToArray();

    private static ChemicalEquation Admit(ImmutableArray<string> components, ImmutableArray<ChemicalSpecies> species)
    {
        Assert.AreEqual(StoichiometryStatus.Success, ChemicalEquation.TryCreate(components, species, out var equation));
        Assert.IsNotNull(equation);
        return equation!;
    }

    private static ChemicalEquation Declaration(JsonElement row)
    {
        var components = row.GetProperty("componentRows").EnumerateArray().ToArray();
        var counts = components.Select(c => Integers(c.GetProperty("counts"))).ToArray();
        var charge = Integers(row.GetProperty("charge"));
        var species = row.GetProperty("species").EnumerateArray().Select((item, index) => new ChemicalSpecies(
            new ChemicalDataProvenance(Text(item, "id"), Text(item, "sourceId"), Text(item, "sourceVersion")),
            Text(item, "side") == "left" ? StoichiometricSide.Left : StoichiometricSide.Right,
            counts.Select(c => c[index]).ToImmutableArray(), charge[index])).ToImmutableArray();
        return Admit(components.Select(c => Text(c, "id")).ToImmutableArray(), species);
    }

    private static ImmutableArray<BigInteger> Integers(JsonElement array) =>
        array.EnumerateArray().Select(v => new BigInteger(v.GetInt32())).ToImmutableArray();
    private static ExactRational[] Rationals(JsonElement array) =>
        array.EnumerateArray().Select(v => ExactRational.ParseInvariant(v.GetString()!)).ToArray();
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
