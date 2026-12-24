using System.Collections.Immutable;
using System.Numerics;
using System.Text.Json;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

[TestClass]
public sealed class M16StoichiometricBalanceGreenTests
{
    private const string FixturePath = "docs/planning/evidence/m16-stoichiometry-reference-oracles-rs757.json";

    [TestMethod]
    public void AllSixFrozenRankCertificatesExerciseActualBalanceFacade()
    {
        using var doc = ReadFixture();
        var rows = doc.RootElement.GetProperty("equations").EnumerateArray().ToArray();
        Assert.AreEqual(6, rows.Length);
        int successes = 0, refusals = 0;
        foreach (var row in rows)
        {
            var id = Text(row, "id");
            var equation = Declaration(row);
            var expected = Text(row, "expected");
            var actual = ExactStoichiometry.Balance(equation);
            if (expected == "unique-primitive-balance")
            {
                var coefficients = Integers(row.GetProperty("kernelBasis").EnumerateArray().Single());
                VerifySuccess(equation, actual, coefficients, row.GetProperty("rank").GetInt32(), id);
                successes++;
            }
            else
            {
                var status = expected switch
                {
                    "underdetermined" => StoichiometryStatus.Underdetermined,
                    "no-nonzero-balance" => StoichiometryStatus.NoNonzeroBalance,
                    "no-strictly-positive-balance" => StoichiometryStatus.NoStrictlyPositiveBalance,
                    _ => throw new InvalidOperationException("Unknown frozen rank disposition.")
                };
                Refuse(status, actual, id);
                refusals++;
            }
        }
        Assert.AreEqual(3, successes);
        Assert.AreEqual(3, refusals);
        Console.WriteLine("MATH-RS760-FROZEN-BALANCE|certificates=6|unique=3|refusals=3|actualFacade=true|PASS");
    }

    [TestMethod]
    public void PivotRowExchangeAndCallerColumnOrderPreservePrimitiveCoefficients()
    {
        var ids = ImmutableArray.Create("x", "y");
        // First column has a zero in the first component row, requiring a pivot row exchange.
        var leftA = Species("a", StoichiometricSide.Left, 0, 3);
        var leftB = Species("b", StoichiometricSide.Left, 2, 0);
        var right = Species("c", StoichiometricSide.Right, 1, 2);
        var equation = Admit(ids, ImmutableArray.Create(leftA, leftB, right));
        VerifySuccess(equation, ExactStoichiometry.Balance(equation), Coefficients(4, 3, 6), 2, "row exchange");
        var reordered = Admit(ids, ImmutableArray.Create(right, leftA, leftB));
        VerifySuccess(reordered, ExactStoichiometry.Balance(reordered), Coefficients(6, 4, 3), 2, "reordered columns");
        Console.WriteLine("MATH-RS760-PRIMITIVE|rowExchange=true|callerOrder=true|normalization=4,3,6|PASS");
    }

    [TestMethod]
    public void NullityOneMixedSignsAndZeroCoordinateDoNotReturnPartialBalance()
    {
        // With the final coordinate fixed to one, the unique null direction is [-1,2,1].
        var mixed = Admit(ImmutableArray.Create("x", "y"), ImmutableArray.Create(
            Species("a", StoichiometricSide.Left, 1, 1),
            Species("b", StoichiometricSide.Left, 1, 2),
            Species("c", StoichiometricSide.Right, 1, 3)));
        Refuse(StoichiometryStatus.NoStrictlyPositiveBalance, ExactStoichiometry.Balance(mixed), "mixed signs");
        using var doc = ReadFixture();
        var zero = Declaration(doc.RootElement.GetProperty("equations").EnumerateArray().Single(row => Text(row, "id") == "zero-slot"));
        Refuse(StoichiometryStatus.NoStrictlyPositiveBalance, ExactStoichiometry.Balance(zero), "zero coordinate");
        Console.WriteLine("MATH-RS760-POSITIVITY|mixedSign=true|zeroCoordinate=true|nonpartial=true|PASS");
    }

    [TestMethod]
    public void MaximumShapeUniqueAndUnderdeterminedCasesStayBounded()
    {
        var ids = Enumerable.Range(0, 16).Select(i => "x" + i).ToImmutableArray();
        var species = Enumerable.Range(0, 16).Select(column => new ChemicalSpecies(
            Provenance("s" + column), column < 15 ? StoichiometricSide.Left : StoichiometricSide.Right,
            Enumerable.Range(0, 16).Select(row => column == 15
                ? new BigInteger(row == 15 ? 15 : 1)
                : new BigInteger(row == column || row == 15 ? 1 : 0)).ToImmutableArray(),
            BigInteger.Zero)).ToImmutableArray();
        var unique = Admit(ids, species);
        VerifySuccess(unique, ExactStoichiometry.Balance(unique),
            Enumerable.Repeat(BigInteger.One, 16).ToImmutableArray(), 15, "maximum shape");
        var same = Enumerable.Range(0, 16).Select(i => new ChemicalSpecies(
            Provenance("s" + i), i < 8 ? StoichiometricSide.Left : StoichiometricSide.Right,
            Enumerable.Repeat(BigInteger.One, 16).ToImmutableArray(), BigInteger.Zero)).ToImmutableArray();
        var ambiguous = Admit(ids, same);
        Refuse(StoichiometryStatus.Underdetermined, ExactStoichiometry.Balance(ambiguous), "rank one");
        Console.WriteLine("MATH-RS760-MAXIMUM-SHAPE|species=16|rows=17|uniqueRank=15|ambiguousNullity=15|PASS");
    }

    [TestMethod]
    public void ExactSharedOperationBudgetIncludesFinalConservationVerification()
    {
        var equation = PairEquation(BigInteger.One, BigInteger.One);
        // 2 signed matrix entries, 2 pivot divisions, 1 orientation product,
        // 6 LCM operations, 6 integer scaling/GCD operations, 2 primitive divisions,
        // and 10 final residual operations = 29 in the selected deterministic kernel.
        VerifySuccess(equation, ExactStoichiometry.Balance(equation, 29), Coefficients(1, 1), 1, "exact operation edge");
        Refuse(StoichiometryStatus.ResourceLimit, ExactStoichiometry.Balance(equation, 28), "final residual budget");
        Refuse(StoichiometryStatus.ResourceLimit, ExactStoichiometry.Balance(equation, 1), "matrix budget");

        var large = BigInteger.One << 2048;
        var elimination = Admit(ImmutableArray.Create("x", "y"), ImmutableArray.Create(
            Species("a", StoichiometricSide.Left, large, BigInteger.One),
            Species("b", StoichiometricSide.Right, BigInteger.One, large)));
        Refuse(StoichiometryStatus.ResourceLimit, ExactStoichiometry.Balance(elimination), "elimination intermediate");

        var edge = BigInteger.One << 4095;
        var finalVerification = PairEquation(edge, edge);
        Refuse(StoichiometryStatus.ResourceLimit, ExactStoichiometry.Balance(finalVerification), "conservative residual addition");
        Console.WriteLine("MATH-RS760-BUDGET|successOperations=29|refusalOperations=28|eliminationRefused=true|verificationRefused=true|nonpartial=true|PASS");
    }

    [TestMethod]
    public void CancellationInvalidRequestsAndImmutableResultAreNonpartial()
    {
        var equation = PairEquation(BigInteger.One, BigInteger.One);
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        Refuse(StoichiometryStatus.Cancelled, ExactStoichiometry.Balance(null, 0, cancellation.Token), "pre-cancel precedence");
        Refuse(StoichiometryStatus.Cancelled, ExactStoichiometry.Balance(equation, cancellationToken: cancellation.Token), "pre-cancel admitted");
        Refuse(StoichiometryStatus.InvalidDeclaration, ExactStoichiometry.Balance(null), "null equation");
        Refuse(StoichiometryStatus.InvalidDeclaration, ExactStoichiometry.Balance(equation, 0), "zero budget");
        Refuse(StoichiometryStatus.InvalidDeclaration, ExactStoichiometry.Balance(equation, 65537), "excess requested budget");
        var balance = ExactStoichiometry.Balance(equation);
        VerifySuccess(equation, balance, Coefficients(1, 1), 1, "immutable");
        var changed = balance.Coefficients.SetItem(0, new BigInteger(7));
        Assert.AreEqual(new BigInteger(7), changed[0]);
        Assert.AreEqual(BigInteger.One, balance.Coefficients[0]);
        Console.WriteLine("MATH-RS760-RESULT|precancel=true|invalidBudget=true|immutable=true|PASS");
    }

    private static void VerifySuccess(ChemicalEquation equation, StoichiometricBalance actual,
        ImmutableArray<BigInteger> expected, int rank, string id)
    {
        Assert.AreEqual(StoichiometryStatus.Success, actual.Status, id);
        Assert.AreEqual((int?)rank, actual.Rank, id);
        Assert.AreEqual((int?)1, actual.Nullity, id);
        CollectionAssert.AreEqual(expected.ToArray(), actual.Coefficients.ToArray(), id);
        Assert.AreEqual(BigInteger.One, actual.Coefficients.Aggregate(BigInteger.Zero, BigInteger.GreatestCommonDivisor), id);
        var residuals = ExactStoichiometry.CheckConservation(equation, actual.Coefficients);
        Assert.AreEqual(StoichiometryStatus.Success, residuals.Status, id);
        Assert.AreEqual((bool?)true, residuals.IsBalanced, id);
        // Independent direct integer row sums verify the small qualified witnesses.
        for (int row = 0; row <= equation.ComponentIds.Length; row++)
        {
            var total = BigInteger.Zero;
            for (int column = 0; column < equation.Species.Length; column++)
            {
                var item = equation.Species[column];
                var count = row == equation.ComponentIds.Length ? item.Charge.GetValueOrDefault() : item.ComponentCounts[row];
                total += (item.Side == StoichiometricSide.Left ? -count : count) * actual.Coefficients[column];
            }
            Assert.AreEqual(BigInteger.Zero, total, id);
        }
    }

    private static void Refuse(StoichiometryStatus status, StoichiometricBalance actual, string id)
    {
        Assert.AreEqual(status, actual.Status, id);
        Assert.IsNull(actual.Rank, id);
        Assert.IsNull(actual.Nullity, id);
        Assert.IsFalse(actual.Coefficients.IsDefault, id);
        Assert.IsTrue(actual.Coefficients.IsEmpty, id);
    }

    private static ChemicalEquation PairEquation(BigInteger left, BigInteger right) =>
        Admit(ImmutableArray.Create("x"), ImmutableArray.Create(
            Species("a", StoichiometricSide.Left, left), Species("b", StoichiometricSide.Right, right)));

    private static ChemicalSpecies Species(string id, StoichiometricSide side, params BigInteger[] counts) =>
        new(Provenance(id), side, counts.ToImmutableArray(), BigInteger.Zero);

    private static ChemicalDataProvenance Provenance(string id) => new(id, "rs760.synthetic", "1");
    private static ImmutableArray<BigInteger> Coefficients(params BigInteger[] values) => values.ToImmutableArray();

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
