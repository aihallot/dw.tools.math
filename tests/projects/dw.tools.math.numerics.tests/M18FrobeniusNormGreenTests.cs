using System.Reflection;
using System.Runtime.InteropServices;
using Dw.Tools.Math.Numerics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Numerics.Tests;

[TestClass]
public sealed class M18FrobeniusNormGreenTests
{
    private static readonly MethodInfo DenseCore = typeof(FiniteMatrix64).GetMethod("FrobeniusNormCore", BindingFlags.NonPublic | BindingFlags.Instance)!;
    private static readonly MethodInfo SparseCore = typeof(SparseMatrix64).GetMethod("FrobeniusNormCore", BindingFlags.NonPublic | BindingFlags.Instance)!;

    private static (double Norm, int Scale, int Sum, int Ratios, int Sqrt, int Product, int Auxiliary) Observed(object matrix) =>
        ((double, int, int, int, int, int, int))(matrix is FiniteMatrix64 ? DenseCore : SparseCore).Invoke(matrix, null)!;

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

    private static void CheckWork((double Norm, int Scale, int Sum, int Ratios, int Sqrt, int Product, int Auxiliary) work, int count, bool nonzero, double direct)
    {
        Assert.AreEqual(Bits(direct), Bits(work.Norm));
        Assert.AreEqual(count, work.Scale);
        Assert.AreEqual(nonzero ? count : 0, work.Sum);
        Assert.AreEqual(nonzero ? count : 0, work.Ratios);
        Assert.AreEqual(nonzero ? 1 : 0, work.Sqrt);
        Assert.AreEqual(nonzero ? 1 : 0, work.Product);
        Assert.AreEqual(0, work.Auxiliary);
    }

    // The delegate is created before the measurement interval; it invokes the
    // public method directly. Reflection is only used outside that interval.
    private static void Observe(string name, string kind, object matrix, int stored, Func<double> direct, double expected, bool exact)
    {
        double warm = 0d;
        for (var i = 0; i < 3; i++)
        {
            warm = direct();
            Check(expected, warm, exact);
        }
        var samples = new long[5];
        for (var i = 0; i < samples.Length; i++)
        {
            var start = GC.GetAllocatedBytesForCurrentThread();
            var result = direct();
            var end = GC.GetAllocatedBytesForCurrentThread();
            samples[i] = end - start;
            Assert.AreEqual(0L, samples[i]);
            Check(expected, result, exact);
            Assert.AreEqual(Bits(warm), Bits(result));
        }
        var work = Observed(matrix);
        CheckWork(work, stored, expected != 0, warm);
        Console.WriteLine($"M18-FROBENIUS-PRODUCTION-ALLOC|{name}|{kind}|samples={string.Join(",", samples)}|min={samples.Min()}|max={samples.Max()}");
        Console.WriteLine($"M18-FROBENIUS-PRODUCTION-WORK|{name}|{kind}|stored={stored}|scale={work.Scale}|sum={work.Sum}|ratios={work.Ratios}|sqrt={work.Sqrt}|product={work.Product}|auxiliary={work.Auxiliary}");
    }

    private static void ObservePair(string name, int rows, int columns, double[] data, double expected, bool exact = false)
    {
        var dense = FiniteMatrix64.Create(rows, columns, data);
        var sparse = Sparse(rows, columns, data);
        Observe(name, "dense", dense, rows * columns, dense.FrobeniusNorm, expected, exact);
        Observe(name, "sparse", sparse, sparse.NonZeroCount, sparse.FrobeniusNorm, expected, exact);
    }

    [TestMethod]
    public void ObserveProductionBothRepresentationsAtBoundedShapes()
    {
        Console.WriteLine($"M18-FROBENIUS-PRODUCTION-RUNTIME|{RuntimeInformation.FrameworkDescription}|version={Environment.Version}|tfm={AppContext.TargetFrameworkName}|arch={RuntimeInformation.ProcessArchitecture}|samples=5|warmups=3");
        Assert.AreEqual("11.0.1", Environment.Version.ToString());
        Assert.AreEqual(Architecture.X64, RuntimeInformation.ProcessArchitecture);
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
        Console.WriteLine("M18-FROBENIUS-PRODUCTION-OBSERVATION|cases=19|directions=38|samples=190|workRows=38|PASS");
    }

    private static void ComparePair(int rows, int columns, double[] values, double expected)
    {
        var dense = FiniteMatrix64.Create(rows, columns, values);
        var sparse = Sparse(rows, columns, values);
        var d = dense.FrobeniusNorm();
        var s = sparse.FrobeniusNorm();
        Check(expected, d, false);
        Check(expected, s, false);
        CheckWork(Observed(dense), rows * columns, expected != 0, d);
        CheckWork(Observed(sparse), sparse.NonZeroCount, expected != 0, s);
    }

    [TestMethod]
    public void ProductionMatchesFrozenSmallMasksAndFormats()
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
            var result = matrix.FrobeniusNorm();
            Check(13, result, false);
            CheckWork(Observed(matrix), 3, true, result);
        }
        Console.WriteLine("M18-FROBENIUS-PRODUCTION-REFERENCE|masks=64|shapes=128|PASS");
    }

    [TestMethod]
    public void ProductionOverflowAndOwnershipReplay()
    {
        double[] overflow = [double.MaxValue, double.MaxValue];
        var denseOverflow = FiniteMatrix64.Create(1, 2, overflow);
        var sparseOverflow = Sparse(1, 2, overflow);
        Assert.ThrowsExactly<ArithmeticException>(() => denseOverflow.FrobeniusNorm());
        Assert.ThrowsExactly<ArithmeticException>(() => sparseOverflow.FrobeniusNorm());
        double[] input = [3, -4];
        SparseEntry64[] entries = [new(0, 0, 3), new(0, 1, -4)];
        var dense = FiniteMatrix64.Create(1, 2, input);
        var sparse = SparseMatrix64.Create(1, 2, entries);
        input[0] = 99;
        entries[0] = new(0, 0, 99);
        var d = dense.FrobeniusNorm();
        var s = sparse.FrobeniusNorm();
        Check(5, d, false);
        Check(5, s, false);
        Assert.AreEqual(Bits(d), Bits(dense.FrobeniusNorm()));
        Assert.AreEqual(Bits(s), Bits(sparse.FrobeniusNorm()));
        Assert.AreEqual(3d, dense.At(0, 0));
        Assert.AreEqual(-4d, dense.At(0, 1));
        CollectionAssert.AreEqual(new[] { new SparseEntry64(0, 0, 3), new SparseEntry64(0, 1, -4) }, sparse.Entries.ToArray());
        Assert.AreEqual(99d, input[0]);
        Assert.AreEqual(99d, entries[0].Value);
        Console.WriteLine("M18-FROBENIUS-PRODUCTION-REFUSAL|overflow=2|ownership=2|PASS");
    }

    [TestMethod]
    public void CompiledTwoNormSignaturesAreExact()
    {
        foreach (var type in new[] { typeof(FiniteMatrix64), typeof(SparseMatrix64) })
        {
            var methods = type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly)
                .Where(x => x.Name == "FrobeniusNorm").ToArray();
            Assert.AreEqual(1, methods.Length);
            Assert.IsFalse(methods[0].IsStatic);
            Assert.IsFalse(methods[0].IsGenericMethod);
            Assert.AreEqual(typeof(double), methods[0].ReturnType);
            Assert.AreEqual(0, methods[0].GetParameters().Length);
        }
        Console.WriteLine("M18-FROBENIUS-PRODUCTION-SIGNATURES|types=2|members=2|PASS");
    }
}
