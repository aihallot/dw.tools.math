using System.Reflection;
using System.Text.Json.Nodes;
using dw.quantities;
using Dw.Tools.Math.Statistics;
using Dw.Tools.Math.Temporal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Temporal.Statistics.Tests;

[TestClass]
public sealed class M14WindowedSeriesTests
{
    private static TemporalInstant Point(long n, long d = 1) =>
        new(TemporalInstant.UniformUnixSecondsScaleId, new ExactRational(n, d));
    private static InstantInterval Window(long start, long end) => new(Point(start), Point(end));
    private static WindowedSeriesSample64 Sample(long n, double value, long d = 1) => new(Point(n, d), value);
    private static WindowedSeriesResult64 Aggregate(IReadOnlyList<InstantInterval> windows,
        IReadOnlyList<WindowedSeriesSample64> samples, int maxWindows = 4096, int maxSamples = 4096) =>
        WindowedSeriesOperations64.AggregateUnweighted(windows, samples, maxWindows, maxSamples);

    private static void Accounting(WindowedSeriesResult64 result, int provided, int excluded, params int[] counts)
    {
        Assert.AreEqual(provided, result.ProvidedCount);
        Assert.AreEqual(excluded, result.ExcludedCount);
        CollectionAssert.AreEqual(counts, result.Buckets.Select(b => b.Count).ToArray());
        Assert.AreEqual(provided, result.Buckets.Sum(b => b.Count) + result.ExcludedCount);
    }

    private static FiniteDescriptiveStatistics64 Statistics(WindowedSeriesBucket64 bucket,
        int count, double sum, double mean)
    {
        Assert.AreEqual(count, bucket.Count);
        Assert.IsNotNull(bucket.Statistics);
        var actual = bucket.Statistics!;
        Assert.AreEqual(count, actual.Count);
        Assert.AreEqual(sum, actual.Sum);
        Assert.AreEqual(mean, actual.Mean);
        Assert.AreEqual(DescriptivePrecisionKind.FiniteBinary64, actual.Precision);
        return actual;
    }

    [TestMethod]
    public void IS01_S01_S02_HalfOpenMembership()
    {
        var result = Aggregate([Window(0, 10), Window(10, 20)], [Sample(0, 2), Sample(9, 4), Sample(10, 8), Sample(20, 16)]);
        Accounting(result, 4, 1, 2, 1);
        Statistics(result.Buckets[0], 2, 6, 3);
        Statistics(result.Buckets[1], 1, 8, 8);
        var original = Aggregate([Window(0, 10), Window(10, 20)], [Sample(1, 2), Sample(9, 4), Sample(10, 8)]);
        Accounting(original, 3, 0, 2, 1);
        Statistics(original.Buckets[0], 2, 6, 3);
        Statistics(original.Buckets[1], 1, 8, 8);
    }

    [TestMethod]
    public void IS02_ExplicitGapsAndOuterExclusions()
    {
        var result = Aggregate([Window(0, 10), Window(20, 30)], [Sample(-1, 1), Sample(10, 2), Sample(19, 3), Sample(20, 4), Sample(30, 5)]);
        Accounting(result, 5, 4, 0, 1);
        Assert.IsNull(result.Buckets[0].Statistics);
        Statistics(result.Buckets[1], 1, 4, 4);
    }

    [TestMethod]
    public void IS03_S03_EmptyBucketsDoNotInventStatistics()
    {
        var result = Aggregate([Window(0, 1), Window(1, 2)], []);
        Accounting(result, 0, 0, 0, 0);
        Assert.IsTrue(result.Buckets.All(b => b.Statistics is null));
        var one = Aggregate([Window(0, 10), Window(10, 20)], [Sample(1, 2)]);
        Accounting(one, 1, 0, 1, 0);
        Assert.IsNull(one.Buckets[1].Statistics);
    }

    [TestMethod]
    public void IS04_ObservedZeroDiffersFromMissing()
    {
        var result = Aggregate([Window(0, 10)], [Sample(1, 0), Sample(2, 0)]);
        Accounting(result, 2, 0, 2);
        var actual = Statistics(result.Buckets[0], 2, 0, 0);
        Assert.AreEqual(0d, actual.PopulationVariance);
    }

    [TestMethod]
    public void IS05_S07_UnweightedIrregularSamples()
    {
        var result = Aggregate([Window(0, 10)], [Sample(1, 1), Sample(9, 3)]);
        var actual = Statistics(result.Buckets[0], 2, 4, 2);
        Assert.AreEqual(1d, actual.PopulationVariance);
        Assert.AreEqual(2d, actual.SampleVariance!.Value);
        Assert.AreEqual(1d, actual.Minimum);
        Assert.AreEqual(3d, actual.Maximum);
    }

    [TestMethod]
    public void IS06_SingletonHasNoSampleVariance()
    {
        var result = Aggregate([Window(0, 10)], [Sample(5, 7)]);
        var actual = Statistics(result.Buckets[0], 1, 7, 7);
        Assert.AreEqual(0d, actual.PopulationVariance);
        Assert.IsNull(actual.SampleVariance);
    }

    [TestMethod]
    public void IS07_ExactRationalTimestamps()
    {
        var result = Aggregate([Window(0, 10)], [Sample(1, 2, 3), Sample(2, 4, 3)]);
        Accounting(result, 2, 0, 2);
        Statistics(result.Buckets[0], 2, 6, 3);
    }

    [TestMethod]
    public void IS08_ExactBoundarySeparation()
    {
        var result = Aggregate([Window(0, 1), Window(1, 2)], [Sample(999999999, 2, 1000000000), Sample(1, 4)]);
        Accounting(result, 2, 0, 1, 1);
        Statistics(result.Buckets[0], 1, 2, 2);
        Statistics(result.Buckets[1], 1, 4, 4);
    }

    [TestMethod]
    [DataRow(-1, -1)]
    [DataRow(2, 2)]
    public void IS09_S04_DuplicateTimestampRefused(int a, int b)
    {
        Assert.ThrowsExactly<ArgumentException>(() => Aggregate([Window(0, 10)], [Sample(a, 2), Sample(b, 4)]));
    }

    [TestMethod]
    [DataRow(-1, -2)]
    [DataRow(2, 1)]
    public void IS10_S05_DescendingTimestampRefused(int a, int b)
    {
        Assert.ThrowsExactly<ArgumentException>(() => Aggregate([Window(0, 10)], [Sample(a, 2), Sample(b, 4)]));
    }

    [TestMethod]
    public void IS11_S06_NonfiniteOutsideWindowRefused()
    {
        foreach (var value in new[] { double.NaN, double.PositiveInfinity, double.NegativeInfinity })
        {
            Assert.ThrowsExactly<ArithmeticException>(() => Aggregate([Window(0, 10)], [Sample(-1, value), Sample(1, 2)]));
            Assert.ThrowsExactly<ArithmeticException>(() => Aggregate([Window(0, 10)], [Sample(1, 2), Sample(20, value)]));
        }
    }

    [TestMethod]
    public void IS12_InvalidWindowsRefused()
    {
        Assert.ThrowsExactly<ArgumentException>(() => Aggregate([Window(0, 10), Window(9, 20)], []));
        Assert.ThrowsExactly<ArgumentException>(() => Aggregate([Window(10, 20), Window(0, 10)], []));
        Assert.ThrowsExactly<ArgumentException>(() => Aggregate([Window(0, 0)], []));
    }

    [TestMethod]
    public void IS13_EmptyWindowListRefused()
    {
        Assert.ThrowsExactly<ArgumentException>(() => Aggregate([], []));
    }

    [TestMethod]
    [DataRow(0, 1)]
    [DataRow(4097, 1)]
    [DataRow(1, 0)]
    [DataRow(1, 4097)]
    public void IS14_InvalidBudgetsRefused(int maxWindows, int maxSamples)
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Aggregate([Window(0, 10)], [], maxWindows, maxSamples));
    }

    [TestMethod]
    public void IS14_RawCountsBeforeAssignment()
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Aggregate([Window(0, 10), Window(10, 20)], [], 1, 1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Aggregate([Window(0, 10)], [Sample(-2, 1), Sample(-1, 2)], 1, 1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Aggregate([Window(0, 10)], Enumerable.Range(0, 4097).Select(i => Sample(i, 1)).ToArray()));
    }

    [TestMethod]
    public void IS15_MaximumSamples()
    {
        var result = Aggregate([Window(0, 4096)], Enumerable.Range(0, 4096).Select(i => Sample(i, 1)).ToArray(), 1, 4096);
        Accounting(result, 4096, 0, 4096);
        Statistics(result.Buckets[0], 4096, 4096, 1);
    }

    [TestMethod]
    public void IS16_NonfiniteIntermediateRefused()
    {
        Assert.ThrowsExactly<ArithmeticException>(() => Aggregate([Window(0, 10)], [Sample(1, double.MaxValue), Sample(2, double.MaxValue)]));
    }

    [TestMethod]
    public void IS17_NullInputsAndEntries()
    {
        Assert.ThrowsExactly<ArgumentNullException>(() => Aggregate(null!, []));
        Assert.ThrowsExactly<ArgumentNullException>(() => Aggregate([Window(0, 10)], null!));
        Assert.ThrowsExactly<ArgumentNullException>(() => Aggregate([null!], []));
        Assert.ThrowsExactly<ArgumentNullException>(() => Aggregate([Window(0, 10)], [null!]));
        Assert.ThrowsExactly<ArgumentNullException>(() => new WindowedSeriesSample64(null!, 1));
    }

    [TestMethod]
    public void IS18_S08_SnapshotAndReplay()
    {
        InstantInterval[] windows = [Window(0, 10), Window(10, 20)];
        WindowedSeriesSample64[] samples = [Sample(1, 2), Sample(10, 4)];
        var actual = Aggregate(windows, samples);
        windows[0] = Window(-10, 0);
        samples[0] = Sample(2, 8);
        var replay = Aggregate([Window(0, 10), Window(10, 20)], [Sample(1, 2), Sample(10, 4)]);
        Accounting(actual, 2, 0, 1, 1);
        Assert.ThrowsExactly<NotSupportedException>(() => ((IList<WindowedSeriesBucket64>)actual.Buckets)[0] = actual.Buckets[1]);
        for (int i = 0; i < actual.Buckets.Count; i++)
        {
            Assert.AreEqual(replay.Buckets[i].Window, actual.Buckets[i].Window);
            Assert.AreEqual(replay.Buckets[i].Statistics, actual.Buckets[i].Statistics);
        }
    }

    [TestMethod]
    public void IS19_ZoneDerivedDurationsDoNotWeightSamples()
    {
        // Frozen Brussels UTC boundaries from RS904; the bridge does not reference zones.
        var result = Aggregate([Window(1711753200, 1711839600), Window(1711839600, 1711922400)],
            [Sample(1711753201, 5), Sample(1711839601, 5)]);
        Accounting(result, 2, 0, 1, 1);
        Statistics(result.Buckets[0], 1, 5, 5);
        Statistics(result.Buckets[1], 1, 5, 5);
    }

    [TestMethod]
    public void IS20_MaximumEmptyWindows()
    {
        var result = Aggregate(Enumerable.Range(0, 4096).Select(i => Window(i, i + 1)).ToArray(), [], 4096, 1);
        Assert.AreEqual(4096, result.Buckets.Count);
        Assert.AreEqual(0, result.ProvidedCount);
        Assert.AreEqual(0, result.ExcludedCount);
        Assert.IsTrue(result.Buckets.All(b => b.Count == 0 && b.Statistics is null));
        Assert.AreEqual(Window(4095, 4096), result.Buckets[^1].Window);
    }

    [TestMethod]
    public void CompiledApiAndDependencyBoundary()
    {
        var assembly = typeof(WindowedSeriesOperations64).Assembly;
        CollectionAssert.AreEquivalent(new[] { typeof(WindowedSeriesSample64), typeof(WindowedSeriesBucket64),
            typeof(WindowedSeriesResult64), typeof(WindowedSeriesOperations64), typeof(PointResampling64), typeof(ResampledSeriesPoint64), typeof(SeriesPointProvenance), typeof(AlignedSeriesDistance64), typeof(SeasonalDecomposition64), typeof(SeasonalSeriesPoint64) }, assembly.GetExportedTypes());
        Assert.AreEqual(0, typeof(WindowedSeriesBucket64).GetConstructors().Length);
        Assert.AreEqual(0, typeof(WindowedSeriesResult64).GetConstructors().Length);
        var methods = typeof(WindowedSeriesOperations64).GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly);
        Assert.AreEqual(1, methods.Length);
        Assert.AreEqual("AggregateUnweighted", methods[0].Name);
        Assert.AreEqual(typeof(WindowedSeriesResult64), methods[0].ReturnType);
        CollectionAssert.AreEqual(new[] { typeof(IReadOnlyList<InstantInterval>), typeof(IReadOnlyList<WindowedSeriesSample64>), typeof(int), typeof(int) },
            methods[0].GetParameters().Select(p => p.ParameterType).ToArray());
        Assert.IsTrue(methods[0].GetParameters().All(p => !p.IsOptional && !p.HasDefaultValue));
        var references = assembly.GetReferencedAssemblies().Select(a => a.Name!).ToArray();
        Assert.IsTrue(references.Contains("dw.tools.math.temporal", StringComparer.Ordinal));
        Assert.IsTrue(references.Contains("dw.tools.math.statistics", StringComparer.Ordinal));
        Assert.IsFalse(references.Any(n => n.Contains("NodaTime", StringComparison.OrdinalIgnoreCase) ||
            n.Contains("temporal.zones", StringComparison.OrdinalIgnoreCase) ||
            n.Contains("Aura", StringComparison.OrdinalIgnoreCase) || n.Contains("Decision", StringComparison.OrdinalIgnoreCase)));
    }

    [TestMethod]
    public void ExactProjectAndTestLockClosure()
    {
        DirectoryInfo? root = new(AppContext.BaseDirectory);
        while (root is not null && !File.Exists(Path.Combine(root.FullName, "dw.tools.math.slnx")))
            root = root.Parent;
        var repo = root?.FullName ?? throw new InvalidOperationException("Repository root not found.");
        JsonObject Entries(string relative)
        {
            var parsed = JsonNode.Parse(File.ReadAllText(Path.Combine(repo, relative)))!;
            return parsed["dependencies"]!["net11.0"]!.AsObject();
        }

        var production = Entries("src/projects/dw.tools.math.temporal.statistics/packages.lock.json");
        var consumer = Entries("tests/projects/dw.tools.math.temporal.statistics.tests/packages.lock.json");
        var retained = Entries("tests/projects/dw.tools.math.statistics.tests/packages.lock.json");
        // RS972 explicitly admits Numerics and its IR dependency transitively through Statistics.
        // Retain the exact (not merely minimum) package and project closure.
        string[] projectNames = ["dw.quantities", "dw.tools.math.ir", "dw.tools.math.numerics", "dw.tools.math.statistics", "dw.tools.math.temporal"];
        CollectionAssert.AreEquivalent(projectNames, production.Select(e => e.Key).ToArray());
        Assert.IsTrue(production.All(e => (string?)e.Value!["type"] == "Project"));
        foreach (var entry in production)
            Assert.IsTrue(JsonNode.DeepEquals(entry.Value, consumer[entry.Key]), entry.Key);
        var statisticsEdges = production["dw.tools.math.statistics"]!["dependencies"]!.AsObject();
        CollectionAssert.AreEquivalent(new[] { "dw.quantities", "dw.tools.math.numerics" }, statisticsEdges.Select(e => e.Key).ToArray());
        Assert.AreEqual("[0.2.0-preview.1, )", (string?)statisticsEdges["dw.quantities"]);
        Assert.AreEqual("[0.4.0-preview.4, )", (string?)statisticsEdges["dw.tools.math.numerics"]);
        var numericsEdges = production["dw.tools.math.numerics"]!["dependencies"]!.AsObject();
        CollectionAssert.AreEquivalent(new[] { "dw.tools.math.ir" }, numericsEdges.Select(e => e.Key).ToArray());
        Assert.AreEqual("[0.3.0-preview.1, )", (string?)numericsEdges["dw.tools.math.ir"]);
        var irEdges = production["dw.tools.math.ir"]!["dependencies"]!.AsObject();
        CollectionAssert.AreEquivalent(new[] { "dw.quantities" }, irEdges.Select(e => e.Key).ToArray());
        Assert.AreEqual("[0.2.0-preview.1, )", (string?)irEdges["dw.quantities"]);
        var bridge = consumer["dw.tools.math.temporal.statistics"]!;
        Assert.AreEqual("Project", (string?)bridge["type"]);
        var edges = bridge["dependencies"]!.AsObject();
        CollectionAssert.AreEquivalent(new[] { "dw.tools.math.statistics", "dw.tools.math.temporal" }, edges.Select(e => e.Key).ToArray());
        Assert.AreEqual("[0.4.0-preview.6, )", (string?)edges["dw.tools.math.statistics"]);
        Assert.AreEqual("[0.1.0-preview.1, )", (string?)edges["dw.tools.math.temporal"]);
        var packageNames = retained.Where(e => (string?)e.Value!["type"] != "Project").Select(e => e.Key).ToArray();
        CollectionAssert.AreEquivalent(projectNames.Concat(new[] { "dw.tools.math.temporal.statistics" }).Concat(packageNames).ToArray(), consumer.Select(e => e.Key).ToArray());
        foreach (var package in packageNames)
            Assert.IsTrue(JsonNode.DeepEquals(retained[package], consumer[package]), package);
    }
}
