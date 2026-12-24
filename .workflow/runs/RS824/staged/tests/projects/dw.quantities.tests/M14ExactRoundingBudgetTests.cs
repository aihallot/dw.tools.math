using System.Globalization;
using System.Numerics;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Quantities.Tests;

[TestClass]
public sealed class M14ExactRoundingBudgetTests
{
    [TestMethod]
    public void FiveModesMatchIndependentSignedTieAndNonTieLiterals()
    {
        DecimalRoundingMode[] modes =
        [
            DecimalRoundingMode.HalfEven, DecimalRoundingMode.HalfAwayFromZero,
            DecimalRoundingMode.TowardZero, DecimalRoundingMode.Floor, DecimalRoundingMode.Ceiling
        ];
        (int N, int D, int[] Expected)[] rows =
        [
            (1, 2, [0, 1, 0, 0, 1]),
            (-1, 2, [0, -1, 0, -1, 0]),
            (3, 2, [2, 2, 1, 1, 2]),
            (-3, 2, [-2, -2, -1, -2, -1]),
            (5, 2, [2, 3, 2, 2, 3]),
            (-5, 2, [-2, -3, -2, -3, -2]),
            (1, 3, [0, 0, 0, 0, 1]),
            (-1, 3, [0, 0, 0, -1, 0]),
            (2, 3, [1, 1, 0, 0, 1]),
            (-2, 3, [-1, -1, 0, -1, 0]),
            (7, 1, [7, 7, 7, 7, 7]),
            (-7, 1, [-7, -7, -7, -7, -7]),
            (0, 1, [0, 0, 0, 0, 0]),
        ];
        foreach (var row in rows)
        {
            var value = new ExactRational(row.N, row.D);
            for (var i = 0; i < modes.Length; i++)
            {
                var expected = new BigInteger(row.Expected[i]);
                Assert.AreEqual(expected, ExactRationalBudget.RoundToInteger(value, modes[i], 32));
                Assert.AreEqual(expected.ToString(CultureInfo.InvariantCulture), ExactDecimalFormatter.Format(value, 0, modes[i]));
            }
        }
        Console.WriteLine("MATH-RS824-NUMERIC-ROUNDING|literalRows=65|formatterParity=65|PASS");
    }

    [TestMethod]
    public void NearHalfAtMaximumWidthAvoidsAnExtraBitAndPreservesSign()
    {
        var denominator = (BigInteger.One << 4096) - BigInteger.One;
        var above = BigInteger.One << 4095;
        var below = above - BigInteger.One;
        Assert.AreEqual(BigInteger.One, ExactRationalBudget.RoundToInteger(new ExactRational(above, denominator), DecimalRoundingMode.HalfEven, 4096));
        Assert.AreEqual(BigInteger.Zero, ExactRationalBudget.RoundToInteger(new ExactRational(below, denominator), DecimalRoundingMode.HalfEven, 4096));
        Assert.AreEqual(-BigInteger.One, ExactRationalBudget.RoundToInteger(new ExactRational(-above, denominator), DecimalRoundingMode.HalfAwayFromZero, 4096));
        Assert.AreEqual(BigInteger.Zero, ExactRationalBudget.RoundToInteger(new ExactRational(-below, denominator), DecimalRoundingMode.HalfAwayFromZero, 4096));
        Assert.AreEqual(new BigInteger(15), ExactRationalBudget.RoundToInteger(new ExactRational(15, 1), DecimalRoundingMode.Ceiling, 4));
        Assert.AreEqual(-new BigInteger(15), ExactRationalBudget.RoundToInteger(new ExactRational(-15, 1), DecimalRoundingMode.Floor, 4));
        Assert.AreEqual(BigInteger.One, ExactRationalBudget.RoundToInteger(new ExactRational(14, 15), DecimalRoundingMode.Ceiling, 4));
        Console.WriteLine("MATH-RS824-NUMERIC-LIMIT|normalizedBits=4096|nearHalf=true|PASS");
    }

    [TestMethod]
    public void RejectsInvalidPolicyAndOversizedNormalizedInputBeforeRounding()
    {
        Assert.AreEqual("bits", Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactRationalBudget.RoundToInteger(ExactRational.Zero, DecimalRoundingMode.HalfEven, 1)).ParamName);
        Assert.AreEqual("rounding", Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactRationalBudget.RoundToInteger(ExactRational.Zero, (DecimalRoundingMode)99, 32)).ParamName);
        Assert.ThrowsExactly<ArithmeticException>(() => ExactRationalBudget.RoundToInteger(new ExactRational(16, 1), DecimalRoundingMode.TowardZero, 4));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactRationalBudget.RoundToInteger(new ExactRational(1, 16), DecimalRoundingMode.TowardZero, 4));
        Assert.AreEqual(BigInteger.One, ExactRationalBudget.RoundToInteger(new ExactRational(16, 16), DecimalRoundingMode.HalfEven, 2));
        Assert.AreEqual(BigInteger.Zero, ExactRationalBudget.RoundToInteger(default, default, 2));
        Assert.AreEqual(0, (int)DecimalRoundingMode.HalfEven);
        Console.WriteLine("MATH-RS824-NUMERIC-REFUSAL|invalidMode=true|invalidBudget=true|normalizedAdmission=true|PASS");
    }

    [TestMethod]
    public void FormatterRetainsDecimalPrecisionAndCanonicalZero()
    {
        Assert.AreEqual("1.2", ExactDecimalFormatter.Format(new ExactRational(5, 4), 1, DecimalRoundingMode.HalfEven));
        Assert.AreEqual("-1.3", ExactDecimalFormatter.Format(new ExactRational(-5, 4), 1, DecimalRoundingMode.HalfAwayFromZero));
        Assert.AreEqual("0", ExactDecimalFormatter.Format(new ExactRational(-1, 1000), 2, DecimalRoundingMode.TowardZero));
        Assert.AreEqual("0.001", ExactDecimalFormatter.Format(new ExactRational(1, 1000), 100, DecimalRoundingMode.HalfEven));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactDecimalFormatter.Format(ExactRational.Zero, 101, DecimalRoundingMode.HalfEven));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactDecimalFormatter.Format(ExactRational.Zero, 0, (DecimalRoundingMode)99));
    }
}
