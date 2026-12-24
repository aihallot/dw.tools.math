using System.Numerics;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Quantities.Tests;

[TestClass]
public sealed class M14TemporalRationalSubstrateRedTests
{
    [TestMethod]
    public void ExistingRationalArithmeticPreservesSignedAndFractionalWitnesses()
    {
        Assert.AreEqual(new ExactRational(1, 2), ExactRationalBudget.Add(new ExactRational(1, 3), new ExactRational(1, 6), 4096));
        Assert.AreEqual(new ExactRational(-1, 3), ExactRationalBudget.Multiply(new ExactRational(1, 3), new ExactRational(-1, 1), 4096));
        Assert.IsTrue(new ExactRational(1, 3).CompareTo(new ExactRational(1, 2)) < 0);
        Console.WriteLine("MATH-RS797-SUBSTRATE|rows=B01,B02,B06|PASS");
    }

    [TestMethod]
    public void ExistingBudgetRefusesOversizedOperandAndIntermediateBeforeTemporalAdmission()
    {
        var oversized = new ExactRational(BigInteger.One << 4096, BigInteger.One);
        Assert.ThrowsExactly<ArithmeticException>(() => ExactRationalBudget.Add(oversized, ExactRational.Zero, 4096));
        var n = (BigInteger.One << 2048) - BigInteger.One;
        var left = new ExactRational(n, n - 2);
        var right = new ExactRational(n, n - 4);
        Assert.AreEqual(n, left.Numerator);
        Assert.AreEqual(n, right.Numerator);
        Assert.ThrowsExactly<ArithmeticException>(() => ExactRationalBudget.Add(left, right, 4096));
        Console.WriteLine("MATH-RS797-SUBSTRATE|rows=B03,B04|PASS");
    }

    [TestMethod]
    public void ExistingBudgetDoesNotEnforceTheProposedTemporalValueLimit()
    {
        var n = (BigInteger.One << 2048) - BigInteger.One;
        var actual = ExactRationalBudget.Add(new ExactRational(n, BigInteger.One), ExactRational.One, 4096);
        Assert.AreEqual(new ExactRational(BigInteger.One << 2048, BigInteger.One), actual);
        Assert.AreEqual(2049L, actual.Numerator.GetBitLength());
        Console.WriteLine("MATH-RS797-SUBSTRATE|row=B05|existingAccepts=true|temporalAdmissionNotImplemented=true|PASS");
    }
}
