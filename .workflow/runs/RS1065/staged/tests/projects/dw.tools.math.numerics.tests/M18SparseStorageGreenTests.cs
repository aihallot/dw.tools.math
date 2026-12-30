using System.Collections.Immutable;
using System.Runtime.InteropServices;
using System.Reflection;
using Dw.Tools.Math.Numerics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Numerics.Tests;

// Direct production calls plus separate private-core traversal observation.
[TestClass]
public sealed class M18SparseStorageGreenTests
{
    private sealed record Compressed(int[] Offsets, int[] Indices, double[] Values);
    private sealed record Refusal(string Name, int Major, int Minor, int[]? Offsets, int[]? Indices, double[]? Values, Type Expected);
    private struct Visits
    {
        public int Offsets, Segments, CheckedEntries, Counts, Prefix, Cursors, Writes;
        public readonly string Describe() =>
            $"offsets={Offsets}|segments={Segments}|checked={CheckedEntries}|counts={Counts}|prefix={Prefix}|cursors={Cursors}|writes={Writes}";
    }
    private sealed record Coordinates(ImmutableArray<SparseEntry64> Entries, Visits Work);
    private sealed record Snapshot(ImmutableArray<int> Offsets, ImmutableArray<int> Indices, ImmutableArray<double> Values, Visits Work);

    private static readonly Type TraversalType = typeof(SparseMatrix64).GetNestedType("CompressedTraversal", BindingFlags.NonPublic)!;
    private static readonly MethodInfo ImportCore = typeof(SparseMatrix64).GetMethod("ImportCompressed", BindingFlags.NonPublic | BindingFlags.Static)!;
    private static readonly MethodInfo ExportCore = typeof(SparseMatrix64).GetMethod("ExportCompressed", BindingFlags.NonPublic | BindingFlags.Instance)!;

    private static SparseMatrix64 ImportPublic(int rows, int columns, bool csc, int[]? offsets, int[]? indices, double[]? values) =>
        csc ? SparseMatrix64.FromCsc(rows, columns, columnOffsets: offsets!, rowIndices: indices!, values: values!)
            : SparseMatrix64.FromCsr(rows, columns, rowOffsets: offsets!, columnIndices: indices!, values: values!);

    private static (ImmutableArray<int> Offsets, ImmutableArray<int> Indices, ImmutableArray<double> Values) ExportPublic(SparseMatrix64 input, bool csc)
    {
        if (csc)
        {
            var result = input.ToCsc();
            return (result.ColumnOffsets, result.RowIndices, result.Values);
        }
        var csr = input.ToCsr();
        return (csr.RowOffsets, csr.ColumnIndices, csr.Values);
    }

    private static object Observe() => Activator.CreateInstance(TraversalType, nonPublic: true)!;

    private static Visits ReadVisits(object observer)
    {
        int Read(string name) => (int)TraversalType.GetField(name)!.GetValue(observer)!;
        return new Visits
        {
            Offsets = Read("Offsets"), Segments = Read("Segments"), CheckedEntries = Read("CheckedEntries"),
            Counts = Read("Counts"), Prefix = Read("Prefix"), Cursors = Read("Cursors"), Writes = Read("Writes")
        };
    }

    private static Coordinates Import(int rows, int columns, bool csc, int[]? offsets, int[]? indices, double[]? values, ref Visits work)
    {
        var observer = Observe();
        try
        {
            var result = (SparseMatrix64)ImportCore.Invoke(null, [rows, columns, csc, offsets, indices, values, observer])!;
            return new(result.Entries, ReadVisits(observer));
        }
        finally { work = ReadVisits(observer); }
    }

    private static Snapshot Export(SparseMatrix64 input, bool csc)
    {
        var observer = Observe();
        var result = ((ImmutableArray<int> Offsets, ImmutableArray<int> Indices, ImmutableArray<double> Values))ExportCore.Invoke(input, [csc, observer])!;
        return new(result.Offsets, result.Indices, result.Values, ReadVisits(observer));
    }

    [TestMethod]
    public void CompiledFourPublicSignaturesAreExact()
    {
        var matrixType = typeof(SparseMatrix64);
        var parameters = new[] { typeof(int), typeof(int), typeof(int[]), typeof(int[]), typeof(double[]) };
        foreach (var name in new[] { "FromCsr", "FromCsc" })
        {
            var method = matrixType.GetMethod(name, parameters);
            Assert.IsNotNull(method);
            Assert.IsTrue(method!.IsStatic);
            Assert.AreEqual(matrixType, method.ReturnType);
        }
        var resultType = typeof((ImmutableArray<int>, ImmutableArray<int>, ImmutableArray<double>));
        foreach (var name in new[] { "ToCsr", "ToCsc" })
        {
            var method = matrixType.GetMethod(name, Type.EmptyTypes);
            Assert.IsNotNull(method);
            Assert.IsFalse(method!.IsStatic);
            Assert.AreEqual(resultType, method.ReturnType);
        }
    }

    // Independent dense-grid oracle, outside the measured region. The frozen RED
    // fixture remains unchanged and is executed alongside this observation.
    private static Compressed Reference(int rows, int columns, double[] dense, bool csc)
    {
        int major = csc ? columns : rows, minor = csc ? rows : columns;
        var offsets = new int[major + 1]; var indices = new List<int>(); var values = new List<double>();
        for (int a = 0; a < major; a++)
        {
            for (int b = 0; b < minor; b++)
            {
                double v = dense[csc ? b * columns + a : a * columns + b];
                if (v == 0d) continue;
                indices.Add(b); values.Add(v);
            }
            offsets[a + 1] = indices.Count;
        }
        return new(offsets, indices.ToArray(), values.ToArray());
    }
    private static void Equal(Compressed expected, Snapshot actual)
    {
        CollectionAssert.AreEqual(expected.Offsets, actual.Offsets.ToArray());
        CollectionAssert.AreEqual(expected.Indices, actual.Indices.ToArray());
        CollectionAssert.AreEqual(expected.Values.Select(BitConverter.DoubleToInt64Bits).ToArray(),
            actual.Values.Select(BitConverter.DoubleToInt64Bits).ToArray());
    }
    private static void Equal(SparseMatrix64 expected, Coordinates actual)
    {
        Assert.AreEqual(expected.NonZeroCount, actual.Entries.Length);
        for (int k = 0; k < expected.NonZeroCount; k++)
        {
            Assert.AreEqual(expected.Entries[k].Row, actual.Entries[k].Row);
            Assert.AreEqual(expected.Entries[k].Column, actual.Entries[k].Column);
            Assert.AreEqual(BitConverter.DoubleToInt64Bits(expected.Entries[k].Value),
                BitConverter.DoubleToInt64Bits(actual.Entries[k].Value));
        }
    }
    private static Coordinates ObservedImport(int rows, int columns, bool csc, Compressed data)
    {
        var work = new Visits();
        return Import(rows, columns, csc, data.Offsets, data.Indices, data.Values, ref work);
    }
    private static void CheckWork(int rows, int columns, int n, bool csc, Coordinates imported, Snapshot exported)
    {
        int major = csc ? columns : rows;
        var i = imported.Work; var e = exported.Work;
        Assert.AreEqual(major + 1, i.Offsets);
        Assert.AreEqual(2 * major, i.Segments);
        Assert.AreEqual(n, i.CheckedEntries);
        Assert.AreEqual(csc ? n : 0, i.Counts);
        Assert.AreEqual(csc ? rows : 0, i.Prefix);
        Assert.AreEqual(csc ? n : 0, i.Cursors);
        Assert.AreEqual(n, i.Writes);
        Assert.AreEqual(0, e.Offsets); Assert.AreEqual(0, e.Segments); Assert.AreEqual(0, e.CheckedEntries);
        Assert.AreEqual(n, e.Counts); Assert.AreEqual(major, e.Prefix);
        Assert.AreEqual(csc ? major + n : 0, e.Cursors); Assert.AreEqual(n, e.Writes);
    }
    private static SparseEntry64[] Entries(int columns, double[] dense) =>
        Enumerable.Range(0, dense.Length).Where(k => dense[k] != 0d)
            .Select(k => new SparseEntry64(k / columns, k % columns, dense[k])).ToArray();

    // Record five synchronous samples after warmup. Input and delegate construction,
    // validation, output formatting and oracle work are outside the measured region.
    private static T Measure<T>(string id, Func<T> operation, long ceiling = long.MaxValue)
    {
        for (int k = 0; k < 3; k++) GC.KeepAlive(operation());
        var samples = new long[5];
        T result = default!;
        for (int k = 0; k < samples.Length; k++)
        {
            long start = GC.GetAllocatedBytesForCurrentThread();
            result = operation();
            samples[k] = GC.GetAllocatedBytesForCurrentThread() - start;
            GC.KeepAlive(result);
        }
        Assert.IsTrue(samples.All(x => x >= 0 && x <= ceiling), id + " allocation ceiling " + ceiling);
        Console.WriteLine($"M18-SPARSE-PRODUCTION-ALLOC|{id}|samples={string.Join(",", samples)}|min={samples.Min()}|max={samples.Max()}");
        return result;
    }

    [TestMethod]
    public void ObserveFourDirectionsAtBoundedShapes()
    {
        Console.WriteLine($"M18-SPARSE-PRODUCTION-RUNTIME|{RuntimeInformation.FrameworkDescription}|version={Environment.Version}|tfm={AppContext.TargetFrameworkName}|arch={RuntimeInformation.ProcessArchitecture}|samples=5|warmups=3");
        Assert.AreEqual("X64", RuntimeInformation.ProcessArchitecture.ToString());
        Assert.AreEqual("11.0.1", Environment.Version.ToString());
        Assert.AreEqual(".NETCoreApp,Version=v8.0", AppContext.TargetFrameworkName);
        var cases = new List<(string Name, int Rows, int Columns, double[] Dense)>
        {
            ("literal", 3, 4, [0, 2, 0, -3, 0, 0, 0, 0, 5, 0, 0, 7]),
            ("extreme", 2, 2, [double.Epsilon, -double.Epsilon, double.MaxValue, -double.MaxValue])
        };
        foreach (var (rows, columns) in new[] { (1, 4096), (4096, 1), (64, 64) })
        {
            cases.Add(($"{rows}x{columns}-empty", rows, columns, new double[rows * columns]));
            cases.Add(($"{rows}x{columns}-full", rows, columns,
                Enumerable.Range(1, rows * columns).Select(k => -(double)k).ToArray()));
        }
        foreach (var (name, rows, columns, dense) in cases)
        {
            var entries = Entries(columns, dense);
            var retained = Measure(name + "|retained-create", () => SparseMatrix64.Create(rows, columns, entries));
            var retainedDense = Measure(name + "|retained-to-dense", retained.ToDense);
            for (int k = 0; k < dense.Length; k++)
                Assert.AreEqual(BitConverter.DoubleToInt64Bits(dense[k]), BitConverter.DoubleToInt64Bits(retainedDense.At(k / columns, k % columns)));
            foreach (bool csc in new[] { false, true })
            {
                string id = name + (csc ? "|CSC" : "|CSR");
                var reference = Reference(rows, columns, dense, csc);
                int n = entries.Length, major = csc ? columns : rows;
                long Align(long bytes) => (bytes + 7) / 8 * 8;
                long importLimit = 1024 + 40L * n + (csc ? Align(24L + 4L * rows) : 0);
                long exportLimit = 1024 + Align(4L * (major + 1)) + Align(4L * n) + 8L * n + (csc ? Align(24L + 4L * major) : 0);
                var actualImport = Measure(id + "|import", () => ImportPublic(rows, columns, csc, reference.Offsets, reference.Indices, reference.Values), importLimit);
                var actualExport = Measure(id + "|export", () => ExportPublic(retained, csc), exportLimit);
                Equal(retained, new Coordinates(actualImport.Entries, default));
                Assert.AreEqual(rows, actualImport.Rows); Assert.AreEqual(columns, actualImport.Columns);
                Equal(reference, new Snapshot(actualExport.Offsets, actualExport.Indices, actualExport.Values, default));
                var imported = ObservedImport(rows, columns, csc, reference);
                var exported = Export(retained, csc);
                Equal(retained, imported); Equal(reference, exported);
                CheckWork(rows, columns, entries.Length, csc, imported, exported);
                Console.WriteLine($"M18-SPARSE-PRODUCTION-WORK|{id}|import|{imported.Work.Describe()}|copies=0");
                Console.WriteLine($"M18-SPARSE-PRODUCTION-WORK|{id}|export|{exported.Work.Describe()}|copies=0");
            }
        }
        Console.WriteLine("M18-SPARSE-PRODUCTION-OBSERVATION|cases=8|productionDirections=32|retainedContext=16|samplesPerDirection=5|PASS");
    }

    [TestMethod]
    public void ProductionMatchesAllFrozenSmallOccupancyShapes()
    {
        int cases = 0;
        for (int rows = 1; rows <= 3; rows++)
        for (int columns = 1; columns <= 3; columns++)
        for (int mask = 0; mask < (1 << (rows * columns)); mask++)
        {
            var dense = Enumerable.Range(0, rows * columns)
                .Select(k => (mask & (1 << k)) == 0 ? 0d : (k % 2 == 0 ? k + 1d : -k - 1d)).ToArray();
            var retained = SparseMatrix64.Create(rows, columns, Entries(columns, dense));
            foreach (bool csc in new[] { false, true })
            {
                var reference = Reference(rows, columns, dense, csc);
                var direct = ImportPublic(rows, columns, csc, reference.Offsets, reference.Indices, reference.Values);
                Assert.AreEqual(rows, direct.Rows); Assert.AreEqual(columns, direct.Columns);
                Equal(retained, new Coordinates(direct.Entries, default));
                var snapshot = ExportPublic(retained, csc);
                Equal(reference, new Snapshot(snapshot.Offsets, snapshot.Indices, snapshot.Values, default));
                var imported = ObservedImport(rows, columns, csc, reference);
                var exported = Export(retained, csc);
                Equal(retained, imported); Equal(reference, exported);
                CheckWork(rows, columns, retained.NonZeroCount, csc, imported, exported);
            }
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


    [TestMethod]
    public void ProductionRefusalsAndOwnershipMatchFrozenWitnesses()
    {
        int cases = 0;
        foreach (bool csc in new[] { false, true })
        {
            foreach (var witness in RefusalWitnesses())
            {
                int rows = csc ? witness.Minor : witness.Major, columns = csc ? witness.Major : witness.Minor;
                var work = new Visits();
                Exception? failure = null;
                try { _ = ImportPublic(rows, columns, csc, witness.Offsets, witness.Indices, witness.Values); }
                catch (Exception ex) { failure = ex; }
                Assert.IsNotNull(failure, witness.Name);
                Assert.AreEqual(witness.Expected, failure!.GetType(), witness.Name);
                Exception? observed = null;
                try { _ = Import(rows, columns, csc, witness.Offsets, witness.Indices, witness.Values, ref work); }
                catch (TargetInvocationException ex) { observed = ex.InnerException; }
                Assert.IsNotNull(observed, witness.Name);
                Assert.AreEqual(witness.Expected, observed!.GetType(), witness.Name);
                Assert.IsTrue(work.Offsets <= 4097 && work.CheckedEntries <= 4096 && work.Segments <= 4096, witness.Name);
                Assert.AreEqual(0, work.Writes, witness.Name);
                if (witness.Expected == typeof(ArgumentOutOfRangeException) || witness.Expected == typeof(ArgumentNullException))
                {
                    Assert.AreEqual(0, work.Offsets, witness.Name);
                    Assert.AreEqual(0, work.CheckedEntries, witness.Name);
                }
                cases++;
            }
            double[] dense = [0, 2, 0, -3, 0, 0, 0, 0, 5, 0, 0, 7];
            var source = Reference(3, 4, dense, csc);
            var retained = SparseMatrix64.Create(3, 4, Entries(4, dense));
            var imported = ImportPublic(3, 4, csc, source.Offsets, source.Indices, source.Values);
            source.Offsets[0] = 99; source.Indices[0] = 99; source.Values[0] = 99;
            Equal(retained, new Coordinates(imported.Entries, default));
            var first = ExportPublic(imported, csc); var second = ExportPublic(imported, csc);
            Equal(Reference(3, 4, dense, csc), new Snapshot(first.Offsets, first.Indices, first.Values, default));
            Equal(Reference(3, 4, dense, csc), new Snapshot(second.Offsets, second.Indices, second.Values, default));
            Assert.IsFalse(first.Offsets == second.Offsets);
            Assert.IsFalse(first.Indices == second.Indices);
            Assert.IsFalse(first.Values == second.Values);
        }
        Assert.AreEqual(58, cases);
    }
}
