using System.Numerics;
using System.Reflection;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

/// <summary>Observes the existing exact substrate on synthetic inputs, not a reaction or balancing API.</summary>
[TestClass]
public sealed class M16StoichiometryRedTests
{
    // Observe the existing internal checked law arithmetic without changing its visibility.
    private static readonly Type Arithmetic = typeof(ExactMolarRelations).Assembly.GetType(
        "Dw.Tools.Math.Scientific.ExactPhysicalLawArithmetic", throwOnError: true)!;
    private static readonly Func<ExactRational, ExactRational, ExactRational> Add = Operation("Add");
    private static readonly Func<ExactRational, ExactRational, ExactRational> Subtract = Operation("Subtract");
    private static readonly Func<ExactRational, ExactRational, ExactRational> Multiply = Operation("Multiply");
    private static readonly Func<ExactRational, ExactRational, ExactRational> Divide = Operation("Divide");

    [TestMethod]
    public void ObserveSignedComponentConservationAndChangedCoefficient()
    {
        int[,] counts = { { 2, 0, 2 }, { 0, 2, 1 } };
        int[] balanced = [-2, -1, 2];
        int[] changed = [-2, -1, 1];
        Assert.AreEqual(R(0), Residual(counts, balanced, 0));
        Assert.AreEqual(R(0), Residual(counts, balanced, 1));
        Assert.AreEqual(R(-2), Residual(counts, changed, 0));
        Assert.AreEqual(R(-1), Residual(counts, changed, 1));
        Console.WriteLine("MATH-RS756-COMPONENTS|balanced=2|changedResiduals=-2,-1|substrateOnly=true|PASS");
    }

    [TestMethod]
    public void ObserveIndependentChargeRowDespiteComponentConservation()
    {
        int[,] rows = { { 2, 0, 2 }, { 0, 2, 1 }, { 1, -2, 0 }, { 1, -1, 0 } };
        int[] signed = [-2, -1, 2];
        Assert.AreEqual(R(0), Residual(rows, signed, 0));
        Assert.AreEqual(R(0), Residual(rows, signed, 1));
        Assert.AreEqual(R(0), Residual(rows, signed, 2));
        Assert.AreEqual(R(-1), Residual(rows, signed, 3));
        Console.WriteLine("MATH-RS756-CHARGE|componentsConserved=true|chargeResidual=-1|callerDeclared=true|PASS");
    }

    [TestMethod]
    public void ObserveScalingAndIndependentPositiveBalanceWitnessesWithoutSolver()
    {
        int[,] counts = { { 2, 0, 2 }, { 0, 2, 1 } };
        int[] scaled = [-4, -2, 4];
        Assert.AreEqual(R(0), Residual(counts, scaled, 0));
        Assert.AreEqual(R(0), Residual(counts, scaled, 1));
        int[,] ambiguous = { { 1, 0, 1, 0 }, { 0, 1, 0, 1 } };
        int[] first = [-1, -1, 1, 1];
        int[] second = [-1, -2, 1, 2];
        foreach (var witness in new[] { first, second })
        {
            Assert.AreEqual(R(0), Residual(ambiguous, witness, 0));
            Assert.AreEqual(R(0), Residual(ambiguous, witness, 1));
        }
        // A nonzero 2x2 minor of the two supplied vectors proves they are not proportional.
        var minor = Subtract(Multiply(R(first[0]), R(second[1])), Multiply(R(first[1]), R(second[0])));
        Assert.AreEqual(R(1), minor);
        Console.WriteLine("MATH-RS756-AMBIGUITY|scaled=true|independentPositiveWitnesses=2|solver=false|PASS");
    }

    [TestMethod]
    public void ObserveExactExtentAndRemainingAmountUnderDeclaredCompleteConversion()
    {
        var first = new AmountOfSubstance(R(3, 2));
        var second = new AmountOfSubstance(R(1));
        var firstExtent = Divide(first.BaseValue, R(2));
        var secondExtent = Divide(second.BaseValue, R(1));
        Assert.AreEqual(R(3, 4), firstExtent);
        Assert.AreEqual(R(1), secondExtent);
        // Only these small supplied fractions are compared; no general bounded ordering API is claimed.
        var extent = firstExtent.CompareTo(secondExtent) < 0 ? firstExtent : secondExtent;
        Assert.AreEqual(R(3, 4), extent);
        Assert.AreEqual(new AmountOfSubstance(R(0)), new AmountOfSubstance(Subtract(first.BaseValue, Multiply(R(2), extent))));
        Assert.AreEqual(new AmountOfSubstance(R(1, 4)), new AmountOfSubstance(Subtract(second.BaseValue, extent)));
        Assert.AreEqual(new AmountOfSubstance(R(3, 2)), new AmountOfSubstance(Multiply(R(2), extent)));
        Console.WriteLine("MATH-RS756-EXTENT|extent=3/4|remaining=1/4|output=3/2|declaredModel=true|PASS");
    }

    [TestMethod]
    public void ObserveZeroDivisorAndCheckedOperandIntermediateRefusal()
    {
        var oversized = new ExactRational(BigInteger.One << 4096, BigInteger.One);
        var edge = new ExactRational(BigInteger.One << 4095, BigInteger.One);
        Assert.AreEqual(edge, Multiply(edge, R(1)));
        Assert.ThrowsExactly<DivideByZeroException>(() => Divide(R(1), R(0)));
        Assert.ThrowsExactly<ArithmeticException>(() => Multiply(R(0), oversized));
        Assert.ThrowsExactly<ArithmeticException>(() => Divide(R(0), oversized));
        Assert.ThrowsExactly<ArithmeticException>(() => Multiply(edge, R(2)));
        Assert.ThrowsExactly<ArithmeticException>(() => Add(edge, R(1)));
        Console.WriteLine("MATH-RS756-BUDGET|bits=4096|zeroDivisor=true|zeroOversizedRefused=true|intermediateRefused=true|PASS");
    }

    [TestMethod]
    public void ObserveCompiledRosterAndOnlySelectedCandidateNameAbsence()
    {
        var core = typeof(AmountOfSubstance).Assembly.GetExportedTypes();
        var scientific = typeof(ExactMolarRelations).Assembly.GetExportedTypes();
        Assert.AreEqual(81, core.Length);
        Assert.AreEqual(116, scientific.Length);
        foreach (var type in new[] { typeof(ExactRational), typeof(ExactRationalBudget), typeof(AmountOfSubstance) })
            Assert.IsTrue(core.Contains(type), type.FullName);
        foreach (var type in new[] { typeof(ChemicalDataProvenance), typeof(ExactMolarRelations), typeof(ExactSolutionRelations), typeof(FinitePh64) })
            Assert.IsTrue(scientific.Contains(type), type.FullName);
        // The original RS756 eight-name observation remains pinned at its result commit.
        // This live control now checks the five admitted identities and three still-scoped missing names.
        foreach (var type in new[] { typeof(ChemicalSpecies), typeof(ChemicalEquation), typeof(ExactStoichiometry), typeof(StoichiometricBalance), typeof(LimitingReagentResult) })
            Assert.IsTrue(scientific.Contains(type), type.FullName);
        string[] candidates = ["StoichiometricEquation", "StoichiometricTerm", "ReactionExtent"];
        foreach (var name in candidates)
            Assert.IsFalse(core.Concat(scientific).Any(t => string.Equals(t.Name, name, StringComparison.Ordinal)), name);
        Assert.IsFalse(Arithmetic.IsPublic);
        Console.WriteLine("MATH-RS756-ROSTER|core=81|scientific=116|historicalMissing=8|selectedMissing=3|admittedSelected=5|internalArithmetic=true|PASS");
    }

    private static Func<ExactRational, ExactRational, ExactRational> Operation(string name) =>
        Arithmetic.GetMethod(name, BindingFlags.Static | BindingFlags.NonPublic, null,
            [typeof(ExactRational), typeof(ExactRational)], null)!
            .CreateDelegate<Func<ExactRational, ExactRational, ExactRational>>();

    private static ExactRational R(int numerator, int denominator = 1) => new(numerator, denominator);

    private static ExactRational Residual(int[,] counts, int[] signedCoefficients, int row)
    {
        var result = ExactRational.Zero;
        for (var column = 0; column < signedCoefficients.Length; column++)
            result = Add(result, Multiply(R(counts[row, column]), R(signedCoefficients[column])));
        return result;
    }
}
