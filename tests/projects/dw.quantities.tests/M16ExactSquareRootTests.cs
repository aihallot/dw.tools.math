using System.Numerics;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Quantities.Tests;

[TestClass]
public sealed class M16ExactSquareRootTests
{
    [TestMethod]
    public void IntegerFloorMatchesIndependentSmallSquaresAndNeighbors()
    {
        (int Value, int Expected)[] rows = [(0, 0), (1, 1), (2, 1), (8, 2), (9, 3), (10, 3), (15, 3), (16, 4), (17, 4)];
        foreach (var (value, expected) in rows)
            Assert.AreEqual(new BigInteger(expected), ExactSquareRoot.FloorInteger(value));
    }

    [TestMethod]
    public void RationalRootIsExactOnlyForReducedSquareNumeratorAndDenominator()
    {
        Assert.IsTrue(ExactSquareRoot.TryGetRational(new ExactRational(49, 81), out var root));
        Assert.AreEqual(new ExactRational(7, 9), root);
        Assert.IsTrue(ExactSquareRoot.TryGetRational(new ExactRational(2, 8), out root));
        Assert.AreEqual(new ExactRational(1, 2), root);
        Assert.IsTrue(ExactSquareRoot.TryGetRational(ExactRational.Zero, out root));
        Assert.AreEqual(ExactRational.Zero, root);
        foreach (var value in new[] { new ExactRational(2, 1), new ExactRational(1, 2), new ExactRational(9, 5) })
        {
            Assert.IsFalse(ExactSquareRoot.TryGetRational(value, out root));
            Assert.AreEqual(ExactRational.Zero, root);
        }
    }

    [TestMethod]
    public void HandlesBoundedLargeSquareAndAdjacentNonSquares()
    {
        var integer = (BigInteger.One << 4095) + 1;
        var square = integer * integer;
        Assert.AreEqual(integer - 1, ExactSquareRoot.FloorInteger(square - 1));
        Assert.AreEqual(integer, ExactSquareRoot.FloorInteger(square));
        Assert.AreEqual(integer, ExactSquareRoot.FloorInteger(square + 1));
        var rationalRoot = (BigInteger.One << 2047) + 1;
        var rationalSquare = rationalRoot * rationalRoot;
        Assert.IsTrue(ExactSquareRoot.TryGetRational(new ExactRational(rationalSquare, 1), out var root));
        Assert.AreEqual(new ExactRational(rationalRoot, 1), root);
        Assert.IsFalse(ExactSquareRoot.TryGetRational(new ExactRational(rationalSquare - 1, 1), out _));
    }

    [TestMethod]
    public void RefusesNegativeAndOversizedInputsWithoutApproximation()
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactSquareRoot.FloorInteger(-1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactSquareRoot.TryGetRational(new ExactRational(-1, 2), out _));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactSquareRoot.FloorInteger(BigInteger.One << 8192));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactSquareRoot.TryGetRational(new ExactRational(BigInteger.One << 4096, 1), out _));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactSquareRoot.TryGetRational(new ExactRational(1, BigInteger.One << 4096), out _));
        Console.WriteLine("MATH-RS682-CORE|integerFloor=true|rationalClassification=true|bounded=true|PASS");
    }
}
