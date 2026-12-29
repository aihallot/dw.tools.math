using System.Collections.Immutable;
using System.Reflection;
using Dw.Tools.Math.Numerics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Numerics.Tests;

/// <summary>RED observations and independent contract witnesses; no production CSR/CSC calls yet.</summary>
[TestClass]
public sealed class M18SparseStorageRedTests
{
    private sealed record Signature(string Name, bool IsStatic, Type Result, Type[] Parameters);
    private sealed record Compressed(int[] Offsets, int[] Indices, double[] Values);
    private sealed record Refusal(string Name, int Major, int Minor, int[]? Offsets, int[]? Indices, double[]? Values, Type Expected);

    private static Signature[] CandidateSignatures() =>
    [
        new("FromCsr", true, typeof(SparseMatrix64), [typeof(int), typeof(int), typeof(int[]), typeof(int[]), typeof(double[])]),
        new("FromCsc", true, typeof(SparseMatrix64), [typeof(int), typeof(int), typeof(int[]), typeof(int[]), typeof(double[])]),
        new("ToCsr", false, typeof(ValueTuple<ImmutableArray<int>, ImmutableArray<int>, ImmutableArray<double>>), []),
        new("ToCsc", false, typeof(ValueTuple<ImmutableArray<int>, ImmutableArray<int>, ImmutableArray<double>>), [])
    ];

    [TestMethod]
    public void CompiledSparseMatrixLacksAllFourCandidateOperations()
    {
        var methods = typeof(SparseMatrix64).GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.Instance | BindingFlags.DeclaredOnly);
        foreach (var signature in CandidateSignatures())
        {
            var exact = methods.Where(m => m.Name == signature.Name && m.IsStatic == signature.IsStatic &&
                m.ReturnType == signature.Result && m.GetParameters().Select(x => x.ParameterType).SequenceEqual(signature.Parameters)).ToArray();
            Assert.AreEqual(0, exact.Length, signature.Name);
            Assert.AreEqual(0, methods.Count(m => m.Name == signature.Name), "Unexpected candidate overload: " + signature.Name);
        }
        Assert.IsTrue(methods.Any(m => m.Name == nameof(SparseMatrix64.Create)));
        Assert.IsTrue(methods.Any(m => m.Name == nameof(SparseMatrix64.ToDense)));
    }

    // Independent dense-grid oracle. No use of SparseMatrix64 ordering or conversion in this builder.
    private static Compressed ReferenceCompress(int rows, int columns, double[] dense, bool csc)
    {
        var major = csc ? columns : rows;
        var minor = csc ? rows : columns;
        var offsets = new int[major + 1];
        var indices = new List<int>();
        var values = new List<double>();
        for (var a = 0; a < major; a++)
        {
            for (var b = 0; b < minor; b++)
            {
                var value = dense[csc ? b * columns + a : a * columns + b];
                if (value == 0d) continue;
                indices.Add(b);
                values.Add(value);
            }
            offsets[a + 1] = indices.Count;
        }
        return new(offsets, indices.ToArray(), values.ToArray());
    }

    private static double[] ReferenceDecode(int rows, int columns, Compressed data, bool csc)
    {
        var dense = new double[rows * columns];
        for (var segment = 0; segment + 1 < data.Offsets.Length; segment++)
            for (var k = data.Offsets[segment]; k < data.Offsets[segment + 1]; k++)
            {
                var minor = data.Indices[k];
                dense[csc ? minor * columns + segment : segment * columns + minor] = data.Values[k];
            }
        return dense;
    }

    private static long[] Bits(IEnumerable<double> values) => values.Select(BitConverter.DoubleToInt64Bits).ToArray();

    private static void EqualCompressed(Compressed expected, Compressed actual)
    {
        CollectionAssert.AreEqual(expected.Offsets, actual.Offsets);
        CollectionAssert.AreEqual(expected.Indices, actual.Indices);
        CollectionAssert.AreEqual(Bits(expected.Values), Bits(actual.Values));
    }

    private static void CheckRetainedCoordinates(int rows, int columns, double[] dense)
    {
        var input = Enumerable.Range(0, dense.Length).Where(i => dense[i] != 0d)
            .Select(i => new SparseEntry64(i / columns, i % columns, dense[i])).Reverse().ToArray();
        var result = SparseMatrix64.Create(rows, columns, input);
        Assert.AreEqual(rows, result.Rows);
        Assert.AreEqual(columns, result.Columns);
        var expectedIndices = Enumerable.Range(0, dense.Length).Where(i => dense[i] != 0d).ToArray();
        Assert.AreEqual(expectedIndices.Length, result.NonZeroCount);
        for (var k = 0; k < expectedIndices.Length; k++)
        {
            var index = expectedIndices[k];
            Assert.AreEqual(index / columns, result.Entries[k].Row);
            Assert.AreEqual(index % columns, result.Entries[k].Column);
            Assert.AreEqual(BitConverter.DoubleToInt64Bits(dense[index]), BitConverter.DoubleToInt64Bits(result.Entries[k].Value));
        }
        var actualDense = result.ToDense();
        for (var i = 0; i < dense.Length; i++)
            Assert.AreEqual(BitConverter.DoubleToInt64Bits(dense[i]), BitConverter.DoubleToInt64Bits(actualDense.At(i / columns, i % columns)));
    }

    [TestMethod]
    public void LiteralRectangularCsrAndCscWitnessesMatchIndependentDenseAndRetainedCoordinates()
    {
        double[] dense = [0, 2, 0, -3, 0, 0, 0, 0, 5, 0, 0, 7];
        var csr = new Compressed([0, 2, 2, 4], [1, 3, 0, 3], [2, -3, 5, 7]);
        var csc = new Compressed([0, 1, 2, 2, 4], [2, 0, 0, 2], [5, 2, -3, 7]);
        EqualCompressed(csr, ReferenceCompress(3, 4, dense, false));
        EqualCompressed(csc, ReferenceCompress(3, 4, dense, true));
        CollectionAssert.AreEqual(Bits(dense), Bits(ReferenceDecode(3, 4, csr, false)));
        CollectionAssert.AreEqual(Bits(dense), Bits(ReferenceDecode(3, 4, csc, true)));
        CheckRetainedCoordinates(3, 4, dense);
    }

    [TestMethod]
    public void EmptyAndLeadingTrailingSegmentsHaveFrozenOffsets()
    {
        var empty = new double[6];
        EqualCompressed(new([0, 0, 0], [], []), ReferenceCompress(2, 3, empty, false));
        EqualCompressed(new([0, 0, 0, 0], [], []), ReferenceCompress(2, 3, empty, true));
        double[] middle = [0, 0, 0, 0, -2, 0, 0, 0, 0];
        foreach (var csc in new[] { false, true })
            EqualCompressed(new([0, 0, 1, 1], [1], [-2]), ReferenceCompress(3, 3, middle, csc));
        CheckRetainedCoordinates(2, 3, empty);
        CheckRetainedCoordinates(3, 3, middle);
    }

    [TestMethod]
    public void SingletonAndMaximumSkinnyShapesHaveIndependentIndexFormula()
    {
        foreach (var shape in new[] { (1, 1), (1, 4096), (4096, 1) })
        foreach (var full in new[] { false, true })
        {
            var (rows, columns) = shape;
            var count = rows * columns;
            var dense = full ? Enumerable.Range(1, count).Select(i => -(double)i).ToArray() : new double[count];
            foreach (var csc in new[] { false, true })
            {
                var major = csc ? columns : rows;
                var minor = csc ? rows : columns;
                var offsets = Enumerable.Range(0, major + 1).Select(a => full ? a * minor : 0).ToArray();
                var indices = full ? Enumerable.Range(0, count).Select(k => k % minor).ToArray() : Array.Empty<int>();
                var values = full ? dense.ToArray() : Array.Empty<double>();
                EqualCompressed(new(offsets, indices, values), ReferenceCompress(rows, columns, dense, csc));
            }
            CheckRetainedCoordinates(rows, columns, dense);
        }
    }

    [TestMethod]
    public void FiniteExtremeBitsAndNegativeSubnormalAreExact()
    {
        long[] bits = [1L, unchecked((long)0x8000000000000001UL), 0x7fefffffffffffffL, unchecked((long)0xffefffffffffffffUL)];
        var dense = bits.Select(BitConverter.Int64BitsToDouble).ToArray();
        var csr = ReferenceCompress(2, 2, dense, false);
        var csc = ReferenceCompress(2, 2, dense, true);
        CollectionAssert.AreEqual(bits, Bits(csr.Values));
        CollectionAssert.AreEqual(new[] { bits[0], bits[2], bits[1], bits[3] }, Bits(csc.Values));
        CollectionAssert.AreEqual(bits, Bits(ReferenceDecode(2, 2, csr, false)));
        CollectionAssert.AreEqual(bits, Bits(ReferenceDecode(2, 2, csc, true)));
        CheckRetainedCoordinates(2, 2, dense);
    }

    [TestMethod]
    public void ExhaustiveSmallOccupanciesMatchIndependentOffsetsAndRetainedCoordinateOracle()
    {
        var cases = 0;
        for (var rows = 1; rows <= 3; rows++)
        for (var columns = 1; columns <= 3; columns++)
        for (var mask = 0; mask < (1 << (rows * columns)); mask++)
        {
            var dense = Enumerable.Range(0, rows * columns)
                .Select(i => (mask & (1 << i)) == 0 ? 0d : (i % 2 == 0 ? i + 1d : -i - 1d)).ToArray();
            foreach (var csc in new[] { false, true })
            {
                var reference = ReferenceCompress(rows, columns, dense, csc);
                var nonzero = Enumerable.Range(0, dense.Length).Where(i => dense[i] != 0d).ToArray();
                var major = csc ? columns : rows;
                int Segment(int i) => csc ? i % columns : i / columns;
                int Minor(int i) => csc ? i / columns : i % columns;
                var ordered = nonzero.OrderBy(Segment).ThenBy(Minor).ToArray();
                var expected = new Compressed(Enumerable.Range(0, major + 1).Select(a => nonzero.Count(i => Segment(i) < a)).ToArray(),
                    ordered.Select(Minor).ToArray(), ordered.Select(i => dense[i]).ToArray());
                EqualCompressed(expected, reference);
                CollectionAssert.AreEqual(Bits(dense), Bits(ReferenceDecode(rows, columns, reference, csc)));
            }
            CheckRetainedCoordinates(rows, columns, dense);
            cases++;
        }
        Assert.AreEqual(682, cases);
    }

    private static Refusal[] RefusalWitnesses()
    {
        var argument = typeof(ArgumentException);
        var range = typeof(ArgumentOutOfRangeException);
        var missing = typeof(ArgumentNullException);
        var arithmetic = typeof(ArithmeticException);
        return
        [
            new("null offsets", 2, 2, null, [0], [1], missing),
            new("null indices", 2, 2, [0, 1, 1], null, [1], missing),
            new("null values", 2, 2, [0, 1, 1], [0], null, missing),
            new("zero major", 0, 2, [0], [], [], range),
            new("negative minor", 2, -1, [0, 0, 0], [], [], range),
            new("over major", 4097, 1, [0], [], [], range),
            new("over minor", 1, 4097, [0, 0], [], [], range),
            new("overflow shape", int.MaxValue, int.MaxValue, [0], [], [], range),
            new("over offsets", 2, 2, new int[4098], [], [], range),
            new("over indices", 2, 2, [0, 0, 0], new int[4097], [], range),
            new("over values", 2, 2, [0, 0, 0], [], new double[4097], range),
            new("short offsets", 2, 2, [0, 1], [0], [1], argument),
            new("extra offsets", 2, 2, [0, 1, 1, 1], [0], [1], argument),
            new("short indices", 2, 2, [0, 1, 1], [], [1], argument),
            new("short values", 2, 2, [0, 1, 1], [0], [], argument),
            new("first nonzero", 2, 2, [1, 1, 1], [0], [1], argument),
            new("last mismatch", 2, 2, [0, 0, 0], [0], [1], argument),
            new("negative offset", 2, 2, [0, -1, 1], [0], [1], argument),
            new("out of range offset", 2, 2, [0, 2, 1], [0], [1], argument),
            new("decreasing offsets", 3, 2, [0, 1, 0, 1], [0], [1], argument),
            new("negative minor index", 2, 2, [0, 1, 1], [-1], [1], argument),
            new("minor index at limit", 2, 2, [0, 1, 1], [2], [1], argument),
            new("duplicate minor index", 2, 2, [0, 2, 2], [0, 0], [1, 2], argument),
            new("descending minor index", 2, 2, [0, 2, 2], [1, 0], [1, 2], argument),
            new("positive zero", 2, 2, [0, 1, 1], [0], [0d], argument),
            new("negative zero", 2, 2, [0, 1, 1], [0], [BitConverter.Int64BitsToDouble(long.MinValue)], argument),
            new("nan", 2, 2, [0, 1, 1], [0], [double.NaN], arithmetic),
            new("positive infinity", 2, 2, [0, 1, 1], [0], [double.PositiveInfinity], arithmetic),
            new("negative infinity", 2, 2, [0, 1, 1], [0], [double.NegativeInfinity], arithmetic)
        ];
    }

    // Independent declarative classification of the frozen witnesses, not production admission.
    private static Type? ReferenceRefusal(int rows, int columns, bool csc, int[]? offsets, int[]? indices, double[]? values)
    {
        if (offsets is null || indices is null || values is null) return typeof(ArgumentNullException);
        if (rows <= 0 || columns <= 0 || (long)rows * columns > 4096 || offsets.Length > 4097 || indices.Length > 4096 || values.Length > 4096)
            return typeof(ArgumentOutOfRangeException);
        var major = csc ? columns : rows;
        var minor = csc ? rows : columns;
        if (offsets.Length != major + 1 || indices.Length != values.Length ||
            offsets[0] != 0 || offsets[^1] != values.Length ||
            offsets.Any(x => x < 0 || x > values.Length) ||
            offsets.Zip(offsets.Skip(1), (a, b) => a > b).Any(x => x))
            return typeof(ArgumentException);
        for (var a = 0; a < major; a++)
        {
            var segment = indices.Skip(offsets[a]).Take(offsets[a + 1] - offsets[a]).ToArray();
            if (segment.Any(i => i < 0 || i >= minor) || !segment.SequenceEqual(segment.Distinct().OrderBy(i => i)))
                return typeof(ArgumentException);
        }
        if (values.Any(v => v == 0d)) return typeof(ArgumentException);
        return values.Any(v => !double.IsFinite(v)) ? typeof(ArithmeticException) : null;
    }

    [TestMethod]
    public void BothDirectionsHaveFrozenRefusalClassesForMalformedAndOverBudgetInputs()
    {
        foreach (var csc in new[] { false, true })
        {
            foreach (var witness in RefusalWitnesses())
            {
                var rows = csc ? witness.Minor : witness.Major;
                var columns = csc ? witness.Major : witness.Minor;
                Assert.AreEqual(witness.Expected, ReferenceRefusal(rows, columns, csc, witness.Offsets, witness.Indices, witness.Values), witness.Name);
            }
            Assert.IsNull(ReferenceRefusal(2, 2, csc, [0, 1, 1], [0], [1]));
        }
        // Retained coordinate authority independently refuses over-cap and nonfinite cases.
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => SparseMatrix64.Create(1, 4097, []));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => SparseMatrix64.Create(int.MaxValue, int.MaxValue, []));
        Assert.ThrowsExactly<ArithmeticException>(() => SparseMatrix64.Create(1, 1, [new SparseEntry64(0, 0, double.NaN)]));
    }

    [TestMethod]
    public void OwnershipAndReplayWitnessesKeepReferenceAndRetainedCoordinatesSeparate()
    {
        double[] dense = [0, 2, 0, -3, 0, 0, 0, 0, 5, 0, 0, 7];
        foreach (var csc in new[] { false, true })
        {
            var input = ReferenceCompress(3, 4, dense, csc);
            var expected = ReferenceCompress(3, 4, dense, csc);
            var decoded = ReferenceDecode(3, 4, input, csc);
            input.Offsets[0] = 99;
            input.Indices[0] = 99;
            input.Values[0] = 99;
            CollectionAssert.AreEqual(Bits(dense), Bits(decoded));
            EqualCompressed(expected, ReferenceCompress(3, 4, decoded, csc));
            EqualCompressed(expected, ReferenceCompress(3, 4, decoded, csc));
        }
        var source = new[] { new SparseEntry64(0, 1, 2), new SparseEntry64(1, 0, -3) };
        var retained = SparseMatrix64.Create(2, 2, source);
        source[0] = new SparseEntry64(0, 0, 99);
        Assert.AreEqual(1, retained.Entries[0].Column);
        Assert.AreEqual(2d, retained.Entries[0].Value);
    }
}
