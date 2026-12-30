using System.Collections.Immutable;
using System.Runtime.InteropServices;
using Dw.Tools.Math.Numerics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Numerics.Tests;

// Test-only observation. No production API or private constructor is invoked.
[TestClass]
public sealed class M18SparseStorageCandidateObservationTests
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

    private static Coordinates Import(int rows, int columns, bool csc, int[]? offsets, int[]? indices, double[]? values, ref Visits work)
    {
        ArgumentNullException.ThrowIfNull(offsets);
        ArgumentNullException.ThrowIfNull(indices);
        ArgumentNullException.ThrowIfNull(values);
        if (rows <= 0 || columns <= 0 || (long)rows * columns > FiniteMatrix64.MaximumElements ||
            offsets.Length > 4097 || indices.Length > 4096 || values.Length > 4096)
            throw new ArgumentOutOfRangeException(nameof(rows));
        int major = csc ? columns : rows, minor = csc ? rows : columns, n = values.Length;
        if (offsets.Length != major + 1 || indices.Length != n || n > rows * columns)
            throw new ArgumentException("Compressed length mismatch.");
        for (int a = 0; a <= major; a++)
        {
            work.Offsets++;
            int offset = offsets[a];
            if (offset < 0 || offset > n || (a == 0 && offset != 0) ||
                (a > 0 && offset < offsets[a - 1]) || (a == major && offset != n))
                throw new ArgumentException("Invalid offset.");
        }
        for (int a = 0; a < major; a++)
        {
            work.Segments++;
            int previous = -1;
            for (int k = offsets[a]; k < offsets[a + 1]; k++)
            {
                work.CheckedEntries++;
                int b = indices[k];
                if (b < 0 || b >= minor || b <= previous || values[k] == 0d)
                    throw new ArgumentException("Invalid index or zero.");
                if (!double.IsFinite(values[k])) throw new ArithmeticException("Nonfinite coefficient.");
                previous = b;
            }
        }
        // All input validation completed before constructing any result.
        var entries = ImmutableArray.CreateBuilder<SparseEntry64>(n);
        if (!csc)
        {
            for (int a = 0; a < major; a++)
            {
                work.Segments++;
                for (int k = offsets[a]; k < offsets[a + 1]; k++)
                {
                    entries.Add(new SparseEntry64(a, indices[k], values[k]));
                    work.Writes++;
                }
            }
        }
        else
        {
            // Count by row, turn counts into starting cursors, scatter by increasing column.
            var cursor = new int[rows];
            for (int k = 0; k < n; k++) { cursor[indices[k]]++; work.Counts++; }
            int sum = 0;
            for (int row = 0; row < rows; row++)
            {
                int count = cursor[row]; cursor[row] = sum; sum += count;
                work.Prefix++;
            }
            entries.Count = n;
            for (int a = 0; a < major; a++)
            {
                work.Segments++;
                for (int k = offsets[a]; k < offsets[a + 1]; k++)
                {
                    int row = indices[k];
                    entries[cursor[row]++] = new SparseEntry64(row, a, values[k]);
                    work.Cursors++; work.Writes++;
                }
            }
        }
        return new(entries.MoveToImmutable(), work);
    }

    private static Snapshot Export(SparseMatrix64 input, bool csc)
    {
        var work = new Visits();
        int major = csc ? input.Columns : input.Rows, n = input.NonZeroCount;
        var offsets = ImmutableArray.CreateBuilder<int>(major + 1);
        offsets.Count = major + 1;
        var indices = ImmutableArray.CreateBuilder<int>(n); indices.Count = n;
        var values = ImmutableArray.CreateBuilder<double>(n); values.Count = n;
        foreach (var e in input.Entries) { offsets[(csc ? e.Column : e.Row) + 1]++; work.Counts++; }
        for (int a = 1; a <= major; a++) { offsets[a] += offsets[a - 1]; work.Prefix++; }
        int[]? cursor = csc ? new int[major] : null;
        if (cursor is not null)
            for (int a = 0; a < major; a++) { cursor[a] = offsets[a]; work.Cursors++; }
        int k = 0;
        foreach (var e in input.Entries)
        {
            int destination = cursor is null ? k : cursor[e.Column]++;
            if (cursor is not null) work.Cursors++;
            indices[destination] = csc ? e.Row : e.Column;
            values[destination] = e.Value;
            k++; work.Writes++;
        }
        return new(offsets.MoveToImmutable(), indices.MoveToImmutable(), values.MoveToImmutable(), work);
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
    private static Coordinates CandidateImport(int rows, int columns, bool csc, Compressed data)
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
    private static T Measure<T>(string id, Func<T> operation) where T : class
    {
        for (int k = 0; k < 3; k++) GC.KeepAlive(operation());
        var samples = new long[5];
        T result = null!;
        for (int k = 0; k < samples.Length; k++)
        {
            long start = GC.GetAllocatedBytesForCurrentThread();
            result = operation();
            samples[k] = GC.GetAllocatedBytesForCurrentThread() - start;
            GC.KeepAlive(result);
        }
        Assert.IsTrue(samples.All(x => x >= 0));
        Console.WriteLine($"M18-SPARSE-ALLOC|{id}|samples={string.Join(",", samples)}|min={samples.Min()}|max={samples.Max()}");
        return result;
    }

    [TestMethod]
    public void ObserveFourDirectionsAtBoundedShapes()
    {
        Console.WriteLine($"M18-SPARSE-RUNTIME|{RuntimeInformation.FrameworkDescription}|version={Environment.Version}|tfm={AppContext.TargetFrameworkName}|arch={RuntimeInformation.ProcessArchitecture}|samples=5|warmups=3");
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
                var imported = Measure(id + "|import", () => CandidateImport(rows, columns, csc, reference));
                var exported = Measure(id + "|export", () => Export(retained, csc));
                Equal(retained, imported); Equal(reference, exported);
                CheckWork(rows, columns, entries.Length, csc, imported, exported);
                Console.WriteLine($"M18-SPARSE-WORK|{id}|import|{imported.Work.Describe()}|copies=0");
                Console.WriteLine($"M18-SPARSE-WORK|{id}|export|{exported.Work.Describe()}|copies=0");
            }
        }
        Console.WriteLine("M18-SPARSE-OBSERVATION|cases=8|candidateDirections=32|retainedContext=16|samplesPerDirection=5|PASS");
    }

    [TestMethod]
    public void CandidateMatchesAllFrozenSmallOccupancyShapes()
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
                var imported = CandidateImport(rows, columns, csc, reference);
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
    public void CandidateRefusalsAndOwnershipMatchFrozenWitnesses()
    {
        int cases = 0;
        foreach (bool csc in new[] { false, true })
        {
            foreach (var witness in RefusalWitnesses())
            {
                int rows = csc ? witness.Minor : witness.Major, columns = csc ? witness.Major : witness.Minor;
                var work = new Visits();
                Exception? failure = null;
                try { _ = Import(rows, columns, csc, witness.Offsets, witness.Indices, witness.Values, ref work); }
                catch (Exception ex) { failure = ex; }
                Assert.IsNotNull(failure, witness.Name);
                Assert.AreEqual(witness.Expected, failure!.GetType(), witness.Name);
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
            var imported = CandidateImport(3, 4, csc, source);
            source.Offsets[0] = 99; source.Indices[0] = 99; source.Values[0] = 99;
            Equal(retained, imported);
            var first = Export(retained, csc); var second = Export(retained, csc);
            Equal(Reference(3, 4, dense, csc), first); Equal(Reference(3, 4, dense, csc), second);
            Assert.IsFalse(first.Offsets == second.Offsets);
            Assert.IsFalse(first.Indices == second.Indices);
            Assert.IsFalse(first.Values == second.Values);
        }
        Assert.AreEqual(58, cases);
    }
}
