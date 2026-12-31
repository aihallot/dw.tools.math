using System.Numerics;
using System.Reflection;
using Dw.Tools.Math.Numerics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Numerics.Tests;

[TestClass]
public sealed class M18FrobeniusNormRedTests
{
    private const ulong MaxBits = 0x7fefffffffffffffUL;
    private static double Value(ulong bits) => BitConverter.Int64BitsToDouble(unchecked((long)bits));
    private static ulong Bits(double value) => unchecked((ulong)BitConverter.DoubleToInt64Bits(value));

    // Exact integer units of 2^-1074; no scaled floating-point accumulation.
    private static BigInteger Units(ulong bits)
    {
        bits &= 0x7fffffffffffffffUL;
        var exponent = (int)(bits >> 52);
        var fraction = bits & 0x000fffffffffffffUL;
        return exponent == 0 ? new BigInteger(fraction) : new BigInteger(fraction | (1UL << 52)) << (exponent - 1);
    }

    private static double Reference(IEnumerable<double> values)
    {
        BigInteger sum = BigInteger.Zero;
        foreach (var value in values)
        {
            var n = Units(Bits(value));
            sum += n * n;
        }
        var max = Units(MaxBits);
        if (sum > max * max)
        {
            var midpointTwice = max + (BigInteger.One << 2098);
            if (4 * sum >= midpointTwice * midpointTwice)
                throw new ArithmeticException("Reference norm rounds outside finite binary64.");
            return Value(MaxBits);
        }
        ulong lo = 0, hi = MaxBits;
        while (lo < hi)
        {
            var mid = lo + (hi - lo + 1) / 2;
            var u = Units(mid);
            if (u * u <= sum) lo = mid;
            else hi = mid - 1;
        }
        if (lo == MaxBits) return Value(lo);
        var midpoint = Units(lo) + Units(lo + 1);
        var comparison = (4 * sum).CompareTo(midpoint * midpoint);
        return Value(comparison > 0 || (comparison == 0 && (lo & 1) != 0) ? lo + 1 : lo);
    }

    private static IEnumerable<double> DenseValues(FiniteMatrix64 matrix)
    {
        for (var row = 0; row < matrix.Rows; row++)
            for (var column = 0; column < matrix.Columns; column++)
                yield return matrix.At(row, column);
    }

    private static double DenseReference(FiniteMatrix64 matrix) => Reference(DenseValues(matrix));
    private static double SparseReference(SparseMatrix64 matrix) => Reference(matrix.Entries.Select(x => x.Value));

    private static void Exact(ulong expected, double observed) => Assert.AreEqual(expected, Bits(observed));

    private static SparseMatrix64 Sparse(int rows, int columns, double[] values) =>
        SparseMatrix64.Create(rows, columns, values.Select((value, i) => new SparseEntry64(i / columns, i % columns, value)).Where(x => x.Value != 0));

    private static void Pair(int rows, int columns, double[] values, ulong expected)
    {
        var dense = FiniteMatrix64.Create(rows, columns, values);
        var sparse = Sparse(rows, columns, values);
        Exact(expected, DenseReference(dense));
        Exact(expected, SparseReference(sparse));
        Exact(expected, DenseReference(dense));
        Exact(expected, SparseReference(sparse));
    }

    [TestMethod]
    public void CompiledMatricesLackBothCandidateNormOperations()
    {
        foreach (var type in new[] { typeof(FiniteMatrix64), typeof(SparseMatrix64) })
        {
            var members = type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly)
                .Where(x => x.Name == "FrobeniusNorm").ToArray();
            Assert.AreEqual(0, members.Length, type.FullName);
        }
        Console.WriteLine("M18-FROBENIUS-RED-ABSENCE|types=2|absent=2|PASS");
    }

    [TestMethod]
    public void LiteralCrossFormatAndInvariance()
    {
        Pair(2, 3, [3, 0, -4, 0, 0, 12], Bits(13));
        Pair(3, 2, [3, 0, 0, 0, -4, 12], Bits(13));
        Pair(2, 3, [-3, 0, 4, 0, 0, -12], Bits(13));
        Pair(2, 3, [6, 0, -8, 0, 0, 24], Bits(26));
        var coordinates = SparseMatrix64.Create(2, 3, [new(0, 0, 3), new(0, 2, -4), new(1, 2, 12)]);
        var csr = SparseMatrix64.FromCsr(2, 3, [0, 2, 3], [0, 2, 2], [3, -4, 12]);
        var csc = SparseMatrix64.FromCsc(2, 3, [0, 1, 1, 3], [0, 0, 1], [3, -4, 12]);
        foreach (var matrix in new[] { coordinates, csr, csc })
        {
            Exact(Bits(13), SparseReference(matrix));
            CollectionAssert.AreEqual(coordinates.Entries.ToArray(), matrix.Entries.ToArray());
        }
    }

    [TestMethod]
    public void IndependentExtremeMagnitudeReferences()
    {
        Pair(1, 2, [0, Value(0x8000000000000000)], 0);
        foreach (var magnitude in new[] { MaxBits, 1UL })
        {
            Pair(1, 1, [Value(magnitude)], magnitude);
            Pair(1, 1, [Value(magnitude | 0x8000000000000000)], magnitude);
        }
        Pair(1, 2, [Value(0x7e37e43c8800759c), Value(0x7e37e43c8800759c)], 0x7e40e4d50f99b211);
        Pair(1, 2, [Value(0x01a56e1fc2f8f359), Value(0x01a56e1fc2f8f359)], 0x01ae4e8d12762225);
        Pair(1, 2, [Value(MaxBits), Value(1)], MaxBits);
        Pair(1, 2, [Value(1), Value(1)], 1);
    }

    [TestMethod]
    public void IndependentBoundedShapes()
    {
        foreach (var (rows, columns) in new[] { (1, 4096), (4096, 1), (64, 64) })
        {
            var values = new double[4096];
            Pair(rows, columns, values, 0);
            values[^1] = -7;
            Pair(rows, columns, values, Bits(7));
            Array.Fill(values, 1d);
            Pair(rows, columns, values, Bits(64));
        }
    }

    [TestMethod]
    public void IndependentAllSmallMasksAndTransposes()
    {
        for (var mask = 0; mask < 64; mask++)
        {
            var values = new double[6];
            var transpose = new double[6];
            var sum = 0;
            for (var i = 0; i < 6; i++)
            {
                if ((mask & (1 << i)) == 0) continue;
                var signed = (i % 2 == 0 ? 1 : -1) * (i + 1);
                values[i] = signed;
                transpose[(i % 3) * 2 + i / 3] = signed;
                sum += signed * signed;
            }
            var expected = Bits(global::System.Math.Sqrt(sum));
            Pair(2, 3, values, expected);
            Pair(3, 2, transpose, expected);
        }
        Console.WriteLine("M18-FROBENIUS-RED-REFERENCE|masks=64|shapes=128|PASS");
    }

    [TestMethod]
    public void RetainedRefusalClassesAndReferenceOverflow()
    {
        foreach (var (r, c) in new[] { (0, 1), (1, 0), (-1, 1), (1, -1), (1, 4097), (4097, 1), (int.MaxValue, int.MaxValue) })
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => FiniteMatrix64.Create(r, c, []));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => SparseMatrix64.Create(r, c, []));
        }
        foreach (var value in new[] { double.NaN, double.PositiveInfinity, double.NegativeInfinity })
        {
            Assert.ThrowsExactly<ArithmeticException>(() => FiniteMatrix64.Create(1, 1, [value]));
            Assert.ThrowsExactly<ArithmeticException>(() => SparseMatrix64.Create(1, 1, [new(0, 0, value)]));
        }
        Assert.ThrowsExactly<ArgumentException>(() => SparseMatrix64.Create(1, 1, [new(0, 0, 1), new(0, 0, 2)]));
        Assert.ThrowsExactly<ArgumentException>(() => SparseMatrix64.Create(1, 1, [new(0, 0, 0)]));
        Assert.ThrowsExactly<ArgumentException>(() => SparseMatrix64.Create(1, 1, [new(0, 0, Value(0x8000000000000000))]));
        double[] overflow = [Value(MaxBits), Value(MaxBits)];
        var dense = FiniteMatrix64.Create(1, 2, overflow);
        var sparse = Sparse(1, 2, overflow);
        Assert.ThrowsExactly<ArithmeticException>(() => DenseReference(dense));
        Assert.ThrowsExactly<ArithmeticException>(() => SparseReference(sparse));
    }

    [TestMethod]
    public void OwnershipAndReplayKeepFrozenReferencesIndependent()
    {
        double[] denseInput = [3, -4];
        SparseEntry64[] sparseInput = [new(0, 0, 3), new(0, 1, -4)];
        var dense = FiniteMatrix64.Create(1, 2, denseInput);
        var sparse = SparseMatrix64.Create(1, 2, sparseInput);
        denseInput[0] = 99;
        sparseInput[0] = new(0, 0, 99);
        for (var i = 0; i < 2; i++)
        {
            Exact(Bits(5), DenseReference(dense));
            Exact(Bits(5), SparseReference(sparse));
            CollectionAssert.AreEqual(new double[] { 3, -4 }, DenseValues(dense).ToArray());
            CollectionAssert.AreEqual(new[] { new SparseEntry64(0, 0, 3), new SparseEntry64(0, 1, -4) }, sparse.Entries.ToArray());
        }
        Assert.AreEqual(99d, denseInput[0]);
        Assert.AreEqual(99d, sparseInput[0].Value);
    }
}
