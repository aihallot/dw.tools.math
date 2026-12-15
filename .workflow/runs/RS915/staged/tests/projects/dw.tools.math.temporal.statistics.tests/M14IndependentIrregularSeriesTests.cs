using dw.quantities;
using Dw.Tools.Math.Temporal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Temporal.Statistics.Tests;

/// <summary>Independent frozen irregular-series references and integer-coordinate oracle.</summary>
[TestClass]
public sealed class M14IndependentIrregularSeriesTests
{
    private static TemporalInstant Point(long n, long d = 1) =>
        new(TemporalInstant.UniformUnixSecondsScaleId, new ExactRational(n, d));
    private static InstantInterval W(long a, long b, long d = 1) => new(Point(a, d), Point(b, d));
    private static WindowedSeriesSample64 S(long t, double v, long d = 1) => new(Point(t, d), v);
    private static WindowedSeriesResult64 Run(IReadOnlyList<InstantInterval> windows,
        IReadOnlyList<WindowedSeriesSample64> samples, int maxWindows = 4096, int maxSamples = 4096) =>
        WindowedSeriesOperations64.AggregateUnweighted(windows, samples, maxWindows, maxSamples);
    private static void Pass(string id) => Console.WriteLine($"MATH-RS915-REFERENCE|id={id}|PASS");
    private static void Counts(WindowedSeriesResult64 result, int provided, int excluded, params int[] counts)
    {
        Assert.AreEqual(provided, result.ProvidedCount);
        Assert.AreEqual(excluded, result.ExcludedCount);
        CollectionAssert.AreEqual(counts, result.Buckets.Select(b => b.Count).ToArray());
        Assert.AreEqual(provided, result.Buckets.Sum(b => b.Count) + excluded);
    }

    // Independent integer oracle: no production statistics engine and no interval membership call.
    private static void Check(WindowedSeriesBucket64 bucket, InstantInterval expectedWindow, params int[] expected)
    {
        Assert.AreEqual(expectedWindow, bucket.Window);
        Assert.AreEqual(expected.Length, bucket.Count);
        if (expected.Length == 0) { Assert.IsNull(bucket.Statistics); return; }
        Assert.IsNotNull(bucket.Statistics);
        var actual = bucket.Statistics!;
        long n = expected.Length, sum = expected.Sum(x => (long)x), squares = expected.Sum(x => (long)x * x);
        long centeredNumerator = n * squares - sum * sum;
        Assert.AreEqual(expected.Length, actual.Count);
        Assert.AreEqual((double)sum, actual.Sum, 1e-10);
        Assert.AreEqual((double)sum / n, actual.Mean, 1e-10);
        Assert.AreEqual((double)centeredNumerator / (n * n), actual.PopulationVariance, 1e-10);
        Assert.AreEqual((double)expected.Min(), actual.Minimum);
        Assert.AreEqual((double)expected.Max(), actual.Maximum);
        if (n == 1) Assert.IsNull(actual.SampleVariance);
        else { Assert.IsNotNull(actual.SampleVariance); Assert.AreEqual((double)centeredNumerator / (n * (n - 1)), actual.SampleVariance!.Value, 1e-10); }
    }

    [TestMethod]
    public void S01_S02_S03_OriginalMeansSumsAndEmptyBucket()
    {
        InstantInterval[] windows = [W(0, 10), W(10, 20)];
        var r = Run(windows, [S(1, 2), S(9, 4), S(10, 8)]);
        Counts(r, 3, 0, 2, 1); Check(r.Buckets[0], windows[0], 2, 4); Check(r.Buckets[1], windows[1], 8);
        Pass("S01");
        r = Run([windows[0]], [S(1, 2), S(9, 4)]);
        Counts(r, 2, 0, 2); Check(r.Buckets[0], windows[0], 2, 4); Pass("S02");
        r = Run(windows, [S(1, 2)]);
        Counts(r, 1, 0, 1, 0); Check(r.Buckets[0], windows[0], 2); Check(r.Buckets[1], windows[1]); Pass("S03");
    }

    [TestMethod]
    public void S04_S05_S06_OriginalRefusals()
    {
        Assert.ThrowsExactly<ArgumentException>(() => Run([W(0, 10)], [S(1, 2), S(1, 4)])); Pass("S04");
        Assert.ThrowsExactly<ArgumentException>(() => Run([W(0, 10)], [S(2, 2), S(1, 4)])); Pass("S05");
        Assert.ThrowsExactly<ArithmeticException>(() => Run([W(0, 10)], [S(1, 2), S(9, double.NaN)])); Pass("S06");
    }

    [TestMethod]
    public void S07_S08_NoInferredCadenceAndReplay()
    {
        InstantInterval[] windows = [W(0, 10), W(10, 20)];
        WindowedSeriesSample64[] samples = [S(1, 1), S(2, 3), S(9, 8)];
        var first = Run(windows, samples); Counts(first, 3, 0, 3, 0);
        Check(first.Buckets[0], windows[0], 1, 3, 8); Check(first.Buckets[1], windows[1]); Pass("S07");
        var second = Run(windows, samples); Counts(second, 3, 0, 3, 0);
        for (int i = 0; i < windows.Length; i++)
        {
            Assert.AreEqual(first.Buckets[i].Window, second.Buckets[i].Window);
            Assert.AreEqual(first.Buckets[i].Statistics, second.Buckets[i].Statistics);
        }
        Pass("S08");
    }

    [TestMethod]
    public void IS01_IS02_ExactAssignmentAndGapAccounting()
    {
        InstantInterval[] windows = [W(0, 10), W(10, 20)];
        var r = Run(windows, [S(0, 2), S(9, 4), S(10, 8), S(20, 16)]);
        Counts(r, 4, 1, 2, 1); Check(r.Buckets[0], windows[0], 2, 4); Check(r.Buckets[1], windows[1], 8); Pass("IS01");
        windows = [W(0, 10), W(20, 30)];
        r = Run(windows, [S(-1, 1), S(10, 2), S(19, 3), S(20, 4), S(30, 5)]);
        Counts(r, 5, 4, 0, 1); Check(r.Buckets[0], windows[0]); Check(r.Buckets[1], windows[1], 4); Pass("IS02");
    }

    [TestMethod]
    public void IS03_IS04_IS05_IS06_EmptyZeroUnweightedSingleton()
    {
        var r = Run([W(0, 1), W(1, 2)], []); Counts(r, 0, 0, 0, 0);
        Check(r.Buckets[0], W(0, 1)); Check(r.Buckets[1], W(1, 2)); Pass("IS03");
        r = Run([W(0, 10)], [S(1, 0), S(2, 0)]); Counts(r, 2, 0, 2); Check(r.Buckets[0], W(0, 10), 0, 0); Pass("IS04");
        r = Run([W(0, 10)], [S(1, 1), S(9, 3)]); Counts(r, 2, 0, 2); Check(r.Buckets[0], W(0, 10), 1, 3); Pass("IS05");
        r = Run([W(0, 10)], [S(5, 7)]); Counts(r, 1, 0, 1); Check(r.Buckets[0], W(0, 10), 7); Pass("IS06");
    }

    [TestMethod]
    public void IS07_IS08_RationalSeparators()
    {
        var r = Run([W(0, 10)], [S(1, 2, 3), S(2, 4, 3)]);
        Counts(r, 2, 0, 2); Check(r.Buckets[0], W(0, 10), 2, 4); Pass("IS07");
        r = Run([W(0, 1), W(1, 2)], [S(999999999, 2, 1000000000), S(1, 4)]);
        Counts(r, 2, 0, 1, 1); Check(r.Buckets[0], W(0, 1), 2); Check(r.Buckets[1], W(1, 2), 4); Pass("IS08");
    }

    [TestMethod]
    public void IS09_IS10_IS11_WholeSnapshotRefusal()
    {
        foreach (long t in new long[] { -3, 3, 30 })
            Assert.ThrowsExactly<ArgumentException>(() => Run([W(0, 10)], [S(t, 2), S(t, 4)]));
        Pass("IS09");
        foreach (long t in new long[] { -3, 3, 30 })
            Assert.ThrowsExactly<ArgumentException>(() => Run([W(0, 10)], [S(t, 2), S(t - 1, 4)]));
        Pass("IS10");
        foreach (double value in new[] { double.NaN, double.PositiveInfinity, double.NegativeInfinity })
        {
            Assert.ThrowsExactly<ArithmeticException>(() => Run([W(0, 10)], [S(-1, value), S(1, 2)]));
            Assert.ThrowsExactly<ArithmeticException>(() => Run([W(0, 10)], [S(1, 2), S(11, value)]));
        }
        Pass("IS11");
    }

    [TestMethod]
    public void IS12_IS13_IS14_WindowAndBudgetRefusal()
    {
        Assert.ThrowsExactly<ArgumentException>(() => Run([W(0, 10), W(9, 20)], []));
        Assert.ThrowsExactly<ArgumentException>(() => Run([W(10, 20), W(0, 10)], []));
        Assert.ThrowsExactly<ArgumentException>(() => Run([W(0, 0)], [])); Pass("IS12");
        Assert.ThrowsExactly<ArgumentException>(() => Run([], [])); Pass("IS13");
        foreach (int bad in new[] { 0, 4097 })
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Run([W(0, 10)], [], bad, 1));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Run([W(0, 10)], [], 1, bad));
        }
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Run([W(0, 10), W(10, 20)], [], 1, 1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Run([W(0, 10)], [S(-2, 1), S(-1, 2)], 1, 1));
        Pass("IS14");
    }

    [TestMethod]
    public void IS15_IS16_MaximumAndNonfiniteIntermediate()
    {
        var r = Run([W(0, 4096)], Enumerable.Range(0, 4096).Select(i => S(i, 1)).ToArray(), 1, 4096);
        Counts(r, 4096, 0, 4096); Check(r.Buckets[0], W(0, 4096), Enumerable.Repeat(1, 4096).ToArray()); Pass("IS15");
        Assert.ThrowsExactly<ArithmeticException>(() => Run([W(0, 10)], [S(1, double.MaxValue), S(2, double.MaxValue)])); Pass("IS16");
    }

    [TestMethod]
    public void IS17_IS18_NullAndImmutableResult()
    {
        Assert.ThrowsExactly<ArgumentNullException>(() => Run(null!, []));
        Assert.ThrowsExactly<ArgumentNullException>(() => Run([W(0, 10)], null!));
        Assert.ThrowsExactly<ArgumentNullException>(() => Run([null!], []));
        Assert.ThrowsExactly<ArgumentNullException>(() => Run([W(0, 10)], [null!])); Pass("IS17");
        InstantInterval[] windows = [W(0, 10), W(10, 20)];
        WindowedSeriesSample64[] samples = [S(1, 2), S(10, 4)];
        var r = Run(windows, samples); windows[0] = W(-10, 0); samples[0] = S(2, 8);
        Counts(r, 2, 0, 1, 1); Check(r.Buckets[0], W(0, 10), 2); Check(r.Buckets[1], W(10, 20), 4);
        Assert.ThrowsExactly<NotSupportedException>(() => ((IList<WindowedSeriesBucket64>)r.Buckets)[0] = r.Buckets[1]);
        var replay = Run([W(0, 10), W(10, 20)], [S(1, 2), S(10, 4)]);
        for (int i = 0; i < r.Buckets.Count; i++)
        {
            Assert.AreEqual(replay.Buckets[i].Window, r.Buckets[i].Window);
            Assert.AreEqual(replay.Buckets[i].Statistics, r.Buckets[i].Statistics);
        }
        Pass("IS18");
    }

    [TestMethod]
    public void IS19_IS20_DstDurationsAndMaximumEmptyBuckets()
    {
        // Literal UTC endpoints of Brussels March 30 and 31, 2024; no zones dependency.
        InstantInterval[] windows = [W(1711753200, 1711839600), W(1711839600, 1711922400)];
        var r = Run(windows, [S(1711753201, 5), S(1711839601, 5)]);
        Counts(r, 2, 0, 1, 1); Check(r.Buckets[0], windows[0], 5); Check(r.Buckets[1], windows[1], 5); Pass("IS19");
        windows = Enumerable.Range(0, 4096).Select(i => W(i, i + 1)).ToArray();
        r = Run(windows, [], 4096, 1); Counts(r, 0, 0, new int[4096]);
        for (int i = 0; i < windows.Length; i++) Check(r.Buckets[i], windows[i]);
        Pass("IS20");
    }

    [TestMethod]
    public void IndependentRationalCoordinateGrid()
    {
        // Exhaustive bounded combinations of widths, gaps, translated starts and sample phases.
        // Coordinates are integer thirds of a second; expected assignment uses only integer inequalities.
        int scenarios = 0, buckets = 0;
        foreach (int start in new[] { -5, 0, 7 })
        foreach (int width in new[] { 1, 2, 5, 9 })
        foreach (int gap in new[] { 0, 1, 4 })
        foreach (int phase in new[] { 0, 1, 2 })
        {
            var coordinates = Enumerable.Range(0, 4).Select(i => (A: start + i * (width + gap), B: start + i * (width + gap) + width)).ToArray();
            var windows = coordinates.Select(x => W(x.A, x.B, 3)).ToArray();
            var times = Enumerable.Range(start - 4, coordinates[^1].B - start + 9).Where(t => (t - start + 6) % 3 != phase).ToArray();
            int Value(int t) => (t - start + 4) % 11 - 5;
            var samples = times.Select(t => S(t, Value(t), 3)).ToArray();
            int[][] expected = coordinates.Select(x => times.Where(t => t >= x.A && t < x.B).Select(Value).ToArray()).ToArray();
            int excluded = times.Count(t => !coordinates.Any(x => t >= x.A && t < x.B));
            var r = Run(windows, samples);
            Counts(r, times.Length, excluded, expected.Select(x => x.Length).ToArray());
            for (int i = 0; i < windows.Length; i++) Check(r.Buckets[i], windows[i], expected[i]);
            scenarios++; buckets += windows.Length;
        }
        Assert.AreEqual(108, scenarios); Assert.AreEqual(432, buckets);
        Console.WriteLine("MATH-RS915-INDEPENDENT-GRID|scenarios=108|buckets=432|PASS");
    }
}
