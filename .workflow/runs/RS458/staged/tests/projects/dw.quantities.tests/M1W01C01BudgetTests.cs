using System.Numerics;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Quantities.Tests;

[TestClass]
public sealed class M1W01C01BudgetTests
{
    [TestMethod]
    public void ExplicitBudgetPreservesExactFractionResults()
    {
        var a = new ExactRational(1,3);
        var b = new ExactRational(1,6);
        Assert.AreEqual(new ExactRational(1,2), ExactRationalBudget.Add(a,b,64));
        Assert.AreEqual(new ExactRational(1,18), ExactRationalBudget.Multiply(a,b,64));
    }

    [TestMethod]
    public void ExplicitBudgetRejectsOversizedInputAndIntermediate()
    {
        var huge = new ExactRational(BigInteger.Pow(2,128),3);
        Assert.ThrowsExactly<ArithmeticException>(() => ExactRationalBudget.Add(huge, ExactRational.One,64));
        var a = new ExactRational(BigInteger.Pow(2,40),1);
        Assert.ThrowsExactly<ArithmeticException>(() => ExactRationalBudget.Multiply(a,a,64));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactRationalBudget.Add(ExactRational.One,ExactRational.One,0));
    }

    [TestMethod]
    public void CanonicalDefaultAndUnbudgetedHugeValuesRemainExact()
    {
        Assert.AreEqual(ExactRational.Zero, default(ExactRational));
        var large = BigInteger.Pow(2,256);
        Assert.AreEqual(new ExactRational(1,large),
            new ExactRational(large+1,large) - ExactRational.One);
    }

    [TestMethod]
    public void MultiplyChecksBothProductsAtTheAmbiguousBitBoundary()
    {
        var seven = new ExactRational(7, 1);
        var fifth = new ExactRational(1, 5);
        var seventh = new ExactRational(1, 7);
        var five = new ExactRational(5, 1);
        Assert.AreEqual(new ExactRational(25, 1), ExactRationalBudget.Multiply(five, five, 5));
        Assert.AreEqual(new ExactRational(1, 25), ExactRationalBudget.Multiply(fifth, fifth, 5));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactRationalBudget.Multiply(seven, seven, 5));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactRationalBudget.Multiply(new ExactRational(-7, 1), seven, 5));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactRationalBudget.Multiply(seventh, seventh, 5));
        Assert.AreEqual(new ExactRational(49, 1), ExactRationalBudget.Multiply(seven, seven, 6));
        Assert.AreEqual(new ExactRational(1, 49), ExactRationalBudget.Multiply(seventh, seventh, 6));
        var maximum = new ExactRational(31, 1);
        var reciprocal = new ExactRational(1, 31);
        Assert.AreEqual(maximum, ExactRationalBudget.Multiply(maximum, ExactRational.One, 5));
        Assert.AreEqual(reciprocal, ExactRationalBudget.Multiply(reciprocal, ExactRational.One, 5));
        Assert.AreEqual(ExactRational.Zero, ExactRationalBudget.Multiply(ExactRational.Zero, maximum, 5));
    }

    [TestMethod]
    public void MultiplyMatchesIndependentRawIntegerBudgetAndReduction()
    {
        int[] budgets = [2, 3, 4, 5, 7, 8];
        int[] numerators = [-17, -7, -5, -1, 0, 1, 5, 7, 17];
        int[] denominators = [1, 3, 5, 7];
        var count = 0;
        foreach (var bits in budgets)
        foreach (var leftN in numerators)
        foreach (var leftD in denominators)
        foreach (var rightN in numerators)
        foreach (var rightD in denominators)
        {
            var left = new ExactRational(leftN, leftD);
            var right = new ExactRational(rightN, rightD);
            var bound = (BigInteger.One << bits) - BigInteger.One;
            var rawNumerator = left.Numerator * right.Numerator;
            var rawDenominator = left.Denominator * right.Denominator;
            if (BigInteger.Abs(left.Numerator) > bound || left.Denominator > bound ||
                BigInteger.Abs(right.Numerator) > bound || right.Denominator > bound ||
                BigInteger.Abs(rawNumerator) > bound || rawDenominator > bound)
            {
                Assert.ThrowsExactly<ArithmeticException>(() => ExactRationalBudget.Multiply(left, right, bits));
            }
            else
            {
                var divisor = BigInteger.GreatestCommonDivisor(BigInteger.Abs(rawNumerator), rawDenominator);
                var actual = ExactRationalBudget.Multiply(left, right, bits);
                Assert.AreEqual(rawNumerator / divisor, actual.Numerator);
                Assert.AreEqual(rawDenominator / divisor, actual.Denominator);
            }
            count++;
        }
        Assert.AreEqual(7776, count);
    }

    [TestMethod]
    public void MultiplyPreservesRawIntermediatePolicyAndUnbudgetedExactness()
    {
        var left = new ExactRational(7, 5);
        var right = new ExactRational(5, 7);
        // Both uncancelled products are 35, even though the reduced result is one.
        Assert.ThrowsExactly<ArithmeticException>(() => ExactRationalBudget.Multiply(left, right, 5));
        Assert.AreEqual(ExactRational.One, ExactRationalBudget.Multiply(left, right, 6));
        Assert.AreEqual(ExactRational.One, left * right);
        var seven = new ExactRational(7, 1);
        Assert.AreEqual(new ExactRational(49, 1), seven * seven);
        Assert.ThrowsExactly<ArithmeticException>(() => ExactRationalBudget.Multiply(seven, seven, 4));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactRationalBudget.Multiply(ExactRational.Zero, new ExactRational(32, 1), 5));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactRationalBudget.Multiply(ExactRational.One, ExactRational.One, 1));
    }

    [TestMethod]
    public void AddChecksRawDenominatorBeforeReduction()
    {
        var seventh = new ExactRational(1, 7);
        var fifth = new ExactRational(1, 5);
        Assert.ThrowsExactly<ArithmeticException>(() => ExactRationalBudget.Add(seventh, fifth, 5));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactRationalBudget.Add(seventh, seventh, 5));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactRationalBudget.Add(seventh, new ExactRational(-1, 7), 5));
        Assert.AreEqual(new ExactRational(12, 35), ExactRationalBudget.Add(seventh, fifth, 6));
        Assert.AreEqual(new ExactRational(2, 7), ExactRationalBudget.Add(seventh, seventh, 6));
        Assert.AreEqual(ExactRational.Zero, ExactRationalBudget.Add(seventh, new ExactRational(-1, 7), 6));
        Assert.AreEqual(new ExactRational(2, 5), ExactRationalBudget.Add(fifth, fifth, 5));
        Assert.AreEqual(new ExactRational(1, 31), ExactRationalBudget.Add(new ExactRational(1, 31), ExactRational.Zero, 5));
    }

    [TestMethod]
    public void AddMatchesIndependentRawIntegerBudgetAndConservativeSumPolicy()
    {
        int[] budgets = [2, 3, 4, 5, 7, 8];
        int[] numerators = [-17, -7, -5, -1, 0, 1, 5, 7, 17];
        int[] denominators = [1, 3, 5, 7];
        var count = 0;
        foreach (var bits in budgets)
        foreach (var leftN in numerators)
        foreach (var leftD in denominators)
        foreach (var rightN in numerators)
        foreach (var rightD in denominators)
        {
            var left = new ExactRational(leftN, leftD);
            var right = new ExactRational(rightN, rightD);
            var bound = (BigInteger.One << bits) - BigInteger.One;
            var termLimit = BigInteger.One << (bits - 1);
            var first = left.Numerator * right.Denominator;
            var second = right.Numerator * left.Denominator;
            var rawNumerator = first + second;
            var rawDenominator = left.Denominator * right.Denominator;
            if (BigInteger.Abs(left.Numerator) > bound || left.Denominator > bound ||
                BigInteger.Abs(right.Numerator) > bound || right.Denominator > bound ||
                BigInteger.Abs(first) >= termLimit || BigInteger.Abs(second) >= termLimit ||
                BigInteger.Abs(rawNumerator) > bound || rawDenominator > bound)
            {
                Assert.ThrowsExactly<ArithmeticException>(() => ExactRationalBudget.Add(left, right, bits));
            }
            else
            {
                var divisor = BigInteger.GreatestCommonDivisor(BigInteger.Abs(rawNumerator), rawDenominator);
                var actual = ExactRationalBudget.Add(left, right, bits);
                Assert.AreEqual(rawNumerator / divisor, actual.Numerator);
                Assert.AreEqual(rawDenominator / divisor, actual.Denominator);
            }
            count++;
        }
        Assert.AreEqual(7776, count);
    }

    [TestMethod]
    public void AddPreservesConservativeRefusalAndUnbudgetedExactness()
    {
        var positive = new ExactRational(17, 1);
        var negative = new ExactRational(-17, 1);
        Assert.ThrowsExactly<ArithmeticException>(() => ExactRationalBudget.Add(positive, negative, 5));
        Assert.AreEqual(ExactRational.Zero, ExactRationalBudget.Add(positive, negative, 6));
        Assert.AreEqual(ExactRational.Zero, positive + negative);
        var seventh = new ExactRational(1, 7);
        Assert.AreEqual(new ExactRational(2, 7), seventh + seventh);
        Assert.ThrowsExactly<ArithmeticException>(() => ExactRationalBudget.Add(seventh, seventh, 4));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactRationalBudget.Add(new ExactRational(1, 32), ExactRational.Zero, 5));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactRationalBudget.Add(ExactRational.One, ExactRational.One, 1));
    }
}
