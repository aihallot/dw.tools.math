using System.Runtime.InteropServices;
using Dw.Tools.Math.Numerics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Numerics.Tests;

[TestClass]
public sealed class M18FrobeniusNormCandidateObservationTests
{
    // Test-only adapters over prebuilt immutable matrices. Dense At is not a production span claim.
    private interface IStoredValues
    {
        int Count { get; }
        double At(int index);
    }

    private readonly struct DenseValues(FiniteMatrix64 matrix) : IStoredValues
    {
        public int Count => matrix.Rows * matrix.Columns;
        public double At(int index) => matrix.At(index / matrix.Columns, index % matrix.Columns);
    }

    private readonly struct SparseValues(SparseMatrix64 matrix) : IStoredValues
    {
        public int Count => matrix.NonZeroCount;
        public double At(int index) => matrix.Entries[index].Value;
    }

    private struct Work
    {
        public int Scale, Sum, Ratios, Sqrt, Product, Auxiliary;
    }

    // One scaled two-pass loop for both adapters; no boxing, delegate or temporary collection.
    private static double Candidate<T>(T values, out Work work) where T : struct, IStoredValues
    {
        work = new Work { Auxiliary = 0 };
        double scale = 0;
        var count = values.Count;
        for (var i = 0; i < count; i++)
        {
            var magnitude = global::System.Math.Abs(values.At(i));
            work.Scale++;
            if (magnitude > scale) scale = magnitude;
        }
        if (scale == 0) return 0d;
        double sum = 0;
        for (var i = 0; i < count; i++)
        {
            var ratio = values.At(i) / scale;
            work.Sum++;
            sum += ratio * ratio;
            work.Ratios++;
        }
        var root = global::System.Math.Sqrt(sum);
        work.Sqrt++;
        var result = scale * root;
        work.Product++;
        if (!double.IsFinite(result)) throw new ArithmeticException("Nonfinite Frobenius candidate result.");
        return result;
    }

    private static double Value(ulong bits) => BitConverter.Int64BitsToDouble(unchecked((long)bits));
    private static ulong Bits(double value) => unchecked((ulong)BitConverter.DoubleToInt64Bits(value));
    private static SparseMatrix64 Sparse(int rows, int columns, double[] data) =>
        SparseMatrix64.Create(rows, columns, data.Select((v, i) => new SparseEntry64(i / columns, i % columns, v)).Where(e => e.Value != 0));

    private static void Check(double expected, double observed, bool exact)
    {
        if (exact || expected == 0)
        {
            Assert.AreEqual(Bits(expected), Bits(observed));
            return;
        }
        Assert.IsTrue(double.IsFinite(observed) && observed > 0);
        if (Bits(expected) < 0x0010000000000000UL)
        {
            var a = Bits(expected);
            var b = Bits(observed);
            Assert.IsTrue((a >= b ? a - b : b - a) <= 2);
        }
        else Assert.IsTrue(global::System.Math.Abs(observed - expected) / expected <= 2e-12);
    }

    private static void CheckWork(Work work, int count, bool nonzero)
    {
        Assert.AreEqual(count, work.Scale);
        Assert.AreEqual(nonzero ? count : 0, work.Sum);
        Assert.AreEqual(nonzero ? count : 0, work.Ratios);
        Assert.AreEqual(nonzero ? 1 : 0, work.Sqrt);
        Assert.AreEqual(nonzero ? 1 : 0, work.Product);
        Assert.AreEqual(0, work.Auxiliary);
    }

    private static void Observe<T>(string name, string kind, T values, double expected, bool exact) where T : struct, IStoredValues
    {
        double warm = 0;
        for (var i = 0; i < 3; i++)
        {
            warm = Candidate(values, out var work);
            Check(expected, warm, exact);
            CheckWork(work, values.Count, expected != 0);
        }
        var samples = new long[5];
        Work last = default;
        for (var i = 0; i < samples.Length; i++)
        {
            var start = GC.GetAllocatedBytesForCurrentThread();
            var result = Candidate(values, out var work);
            var end = GC.GetAllocatedBytesForCurrentThread();
            samples[i] = end - start;
            Assert.IsTrue(samples[i] >= 0);
            Check(expected, result, exact);
            Assert.AreEqual(Bits(warm), Bits(result));
            CheckWork(work, values.Count, expected != 0);
            last = work;
        }
        Console.WriteLine($"M18-FROBENIUS-CANDIDATE-ALLOC|{name}|{kind}|samples={string.Join(",", samples)}|min={samples.Min()}|max={samples.Max()}");
        Console.WriteLine($"M18-FROBENIUS-CANDIDATE-WORK|{name}|{kind}|stored={values.Count}|scale={last.Scale}|sum={last.Sum}|ratios={last.Ratios}|sqrt={last.Sqrt}|product={last.Product}|auxiliary={last.Auxiliary}");
    }

    private static void ObservePair(string name, int rows, int columns, double[] data, double expected, bool exact = false)
    {
        var dense = FiniteMatrix64.Create(rows, columns, data);
        var sparse = Sparse(rows, columns, data);
        Observe(name, "dense", new DenseValues(dense), expected, exact);
        Observe(name, "sparse", new SparseValues(sparse), expected, exact);
    }

    [TestMethod]
    public void ObserveBothRepresentationsAtBoundedShapes()
    {
        Console.WriteLine($"M18-FROBENIUS-CANDIDATE-RUNTIME|{RuntimeInformation.FrameworkDescription}|version={Environment.Version}|tfm={AppContext.TargetFrameworkName}|arch={RuntimeInformation.ProcessArchitecture}|samples=5|warmups=3");
        var max = double.MaxValue;
        var min = double.Epsilon;
        var large = Value(0x7e37e43c8800759c);
        var small = Value(0x01a56e1fc2f8f359);
        ObservePair("literal", 2, 3, [3, 0, -4, 0, 0, 12], 13);
        ObservePair("large-pair", 1, 2, [large, large], Value(0x7e40e4d50f99b211));
        ObservePair("small-pair", 1, 2, [small, small], Value(0x01ae4e8d12762225));
        ObservePair("mixed", 1, 2, [max, min], max);
        ObservePair("subnormal-pair", 1, 2, [min, min], min);
        ObservePair("signed-zero", 1, 2, [0, Value(0x8000000000000000)], 0, true);
        ObservePair("positive-max", 1, 1, [max], max, true);
        ObservePair("negative-max", 1, 1, [-max], max, true);
        ObservePair("positive-min", 1, 1, [min], min, true);
        ObservePair("negative-min", 1, 1, [-min], min, true);
        foreach (var (rows, columns) in new[] { (1, 4096), (4096, 1), (64, 64) })
        {
            var data = new double[4096];
            var name = $"{rows}x{columns}";
            ObservePair(name + "-empty", rows, columns, data, 0, true);
            data[^1] = -7;
            ObservePair(name + "-last", rows, columns, data, 7, true);
            Array.Fill(data, 1d);
            ObservePair(name + "-full", rows, columns, data, 64);
        }
        Console.WriteLine("M18-FROBENIUS-CANDIDATE-OBSERVATION|cases=19|directions=38|samples=190|workRows=38|PASS");
    }

    private static void ComparePair(int rows, int columns, double[] values, double expected)
    {
        var dense = new DenseValues(FiniteMatrix64.Create(rows, columns, values));
        var sparse = new SparseValues(Sparse(rows, columns, values));
        Check(expected, Candidate(dense, out var dw), false);
        Check(expected, Candidate(sparse, out var sw), false);
        CheckWork(dw, dense.Count, expected != 0);
        CheckWork(sw, sparse.Count, expected != 0);
    }

    [TestMethod]
    public void CandidateMatchesFrozenSmallMasksAndFormats()
    {
        for (var mask = 0; mask < 64; mask++)
        {
            var data = new double[6];
            var transpose = new double[6];
            var sum = 0;
            for (var i = 0; i < 6; i++)
            {
                if ((mask & (1 << i)) == 0) continue;
                var signed = (i % 2 == 0 ? 1 : -1) * (i + 1);
                data[i] = signed;
                transpose[(i % 3) * 2 + i / 3] = signed;
                sum += signed * signed;
            }
            var expected = global::System.Math.Sqrt(sum);
            ComparePair(2, 3, data, expected);
            ComparePair(3, 2, transpose, expected);
        }
        ComparePair(2, 3, [-3, 0, 4, 0, 0, -12], 13);
        ComparePair(2, 3, [6, 0, -8, 0, 0, 24], 26);
        ComparePair(3, 2, [3, 0, 0, 0, -4, 12], 13);
        var csr = SparseMatrix64.FromCsr(2, 3, [0, 2, 3], [0, 2, 2], [3, -4, 12]);
        var csc = SparseMatrix64.FromCsc(2, 3, [0, 1, 1, 3], [0, 0, 1], [3, -4, 12]);
        foreach (var matrix in new[] { csr, csc })
        {
            var result = Candidate(new SparseValues(matrix), out var work);
            Check(13, result, false);
            CheckWork(work, 3, true);
        }
        Console.WriteLine("M18-FROBENIUS-CANDIDATE-REFERENCE|masks=64|shapes=128|PASS");
    }

    [TestMethod]
    public void CandidateOverflowAndOwnershipReplay()
    {
        double[] overflow = [double.MaxValue, double.MaxValue];
        var denseOverflow = new DenseValues(FiniteMatrix64.Create(1, 2, overflow));
        var sparseOverflow = new SparseValues(Sparse(1, 2, overflow));
        Assert.ThrowsExactly<ArithmeticException>(() => Candidate(denseOverflow, out _));
        Assert.ThrowsExactly<ArithmeticException>(() => Candidate(sparseOverflow, out _));
        double[] input = [3, -4];
        SparseEntry64[] entries = [new(0, 0, 3), new(0, 1, -4)];
        var dense = FiniteMatrix64.Create(1, 2, input);
        var sparse = SparseMatrix64.Create(1, 2, entries);
        input[0] = 99;
        entries[0] = new(0, 0, 99);
        var d = Candidate(new DenseValues(dense), out _);
        var s = Candidate(new SparseValues(sparse), out _);
        Check(5, d, false);
        Check(5, s, false);
        Assert.AreEqual(Bits(d), Bits(Candidate(new DenseValues(dense), out _)));
        Assert.AreEqual(Bits(s), Bits(Candidate(new SparseValues(sparse), out _)));
        Assert.AreEqual(3d, dense.At(0, 0));
        Assert.AreEqual(-4d, dense.At(0, 1));
        CollectionAssert.AreEqual(new[] { new SparseEntry64(0, 0, 3), new SparseEntry64(0, 1, -4) }, sparse.Entries.ToArray());
        Assert.AreEqual(99d, input[0]);
        Assert.AreEqual(99d, entries[0].Value);
        Console.WriteLine("M18-FROBENIUS-CANDIDATE-REFUSAL|overflow=2|ownership=2|PASS");
    }
}
