using System.Diagnostics;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Dw.Tools.Math.Statistics;
using Dw.Tools.Math.Temporal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Temporal.Statistics.Tests;

[TestClass]
public sealed class M14IndependentFinancialSeriesDispositionTests
{
    private const string Ledger = "docs/discovery/qualification/m14-financial-series-api-disposition-rs916.json";
    private const BindingFlags Declared = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
    private static string Text(JsonElement node, string key) => node.GetProperty(key).GetString()!;
    private static JsonDocument Read(string root, string path) => JsonDocument.Parse(File.ReadAllText(Path.Combine(root, path)));
    private static string Root()
    {
        DirectoryInfo? d = new(AppContext.BaseDirectory);
        while (d is not null)
        {
            if (File.Exists(Path.Combine(d.FullName, "global.json")) && File.Exists(Path.Combine(d.FullName, Ledger))) return d.FullName;
            d = d.Parent;
        }
        throw new InvalidOperationException("The C03 disposition ledger is required.");
    }
    private static string Git(string root, params string[] args)
    {
        using var p = new Process { StartInfo = new ProcessStartInfo
        {
            FileName = "git", WorkingDirectory = root, UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true
        }};
        foreach (var arg in args) p.StartInfo.ArgumentList.Add(arg);
        Assert.IsTrue(p.Start());
        var output = p.StandardOutput.ReadToEndAsync(); var errors = p.StandardError.ReadToEndAsync();
        if (!p.WaitForExit(30000)) { p.Kill(entireProcessTree: true); throw new TimeoutException("Read-only Git inspection timed out."); }
        Assert.AreEqual(0, p.ExitCode, errors.GetAwaiter().GetResult());
        return output.GetAwaiter().GetResult().Trim();
    }

    [TestMethod]
    public void EightSourcePinnedDocumentedTypesAndUnchangedDiscovery()
    {
        var root = Root(); using var ledger = Read(root, Ledger); var doc = ledger.RootElement;
        var entries = doc.GetProperty("entries").EnumerateArray().ToArray();
        string[] names = [
            "Dw.Tools.Math.Temporal.FinancialDayCountConvention", "Dw.Tools.Math.Temporal.FinancialDayCountOperations",
            "Dw.Tools.Math.Temporal.Zones.ZonedCalendarWindow", "Dw.Tools.Math.Temporal.Zones.ZonedCalendarWindowOperations",
            "Dw.Tools.Math.Temporal.Statistics.WindowedSeriesSample64", "Dw.Tools.Math.Temporal.Statistics.WindowedSeriesBucket64",
            "Dw.Tools.Math.Temporal.Statistics.WindowedSeriesResult64", "Dw.Tools.Math.Temporal.Statistics.WindowedSeriesOperations64"];
        CollectionAssert.AreEqual(names, entries.Select(e => Text(e, "type")).ToArray());
        var expectedAssemblies = new[] { "dw.tools.math.temporal", "dw.tools.math.temporal.zones", "dw.tools.math.temporal.statistics" };
        CollectionAssert.AreEqual(new[] { 2, 2, 4 }, expectedAssemblies.Select(a => entries.Count(e => Text(e, "assembly") == a)).ToArray());
        var rosters = doc.GetProperty("compiledRosters");
        CollectionAssert.AreEqual(new[] { 44, 10, 4 }, expectedAssemblies.Select(a => rosters.GetProperty(a).GetInt32()).ToArray());
        Assert.AreEqual(44, typeof(TemporalInstant).Assembly.GetExportedTypes().Length);
        Assert.AreEqual(10, typeof(WindowedSeriesOperations64).Assembly.GetExportedTypes().Length);
        string sourceCommit = Text(doc, "sourceResultCommit");
        foreach (var e in entries)
        {
            string path = Text(e, "source"), sha = Text(e, "sourceGitBlob"), name = Text(e, "type");
            Assert.AreEqual("src/projects/" + Text(e, "assembly") + "/" + name.Split('.')[^1] + ".cs", path);
            Assert.AreEqual("Documented", Text(e, "exposure")); Assert.IsFalse(e.GetProperty("agentCallable").GetBoolean());
            Assert.IsFalse(e.GetProperty("brokerReady").GetBoolean());
            Assert.AreEqual(sha, Git(root, "rev-parse", sourceCommit + ":" + path), name);
            Assert.AreEqual(sha, Git(root, "rev-parse", "HEAD:" + path), name);
            Assert.AreEqual("", Git(root, "diff", "--exit-code", "HEAD", "--", path));
            Console.WriteLine($"MATH-RS916-SOURCE|type={name}|exposure=Documented|PASS");
        }
        var retained = doc.GetProperty("retainedAuthority").EnumerateArray().ToArray();
        Assert.AreEqual(15, retained.Length);
        Assert.AreEqual(15, retained.Select(e => Text(e, "path")).Distinct(StringComparer.Ordinal).Count());
        foreach (var e in retained)
        {
            var path = Text(e, "path"); var sha = Text(e, "gitBlob");
            Assert.AreEqual(sha, Git(root, "rev-parse", sourceCommit + ":" + path), path);
            Assert.AreEqual(sha, Git(root, "rev-parse", "HEAD:" + path), path);
            Assert.AreEqual("", Git(root, "diff", "--exit-code", "HEAD", "--", path));
        }
        Assert.AreEqual(0, doc.GetProperty("addedAgentCallable").GetArrayLength());
        Assert.AreEqual(0, doc.GetProperty("addedBrokerReady").GetArrayLength());
        Assert.IsFalse(doc.GetProperty("completeApiAccounting").GetBoolean()); Assert.IsFalse(doc.GetProperty("publication").GetBoolean());
        const string manifest = "docs/discovery/qualification/m8-discovery-manifest.json";
        const string bundle = ".agents/skills/dw-tools-math/references/manifest.json";
        const string bindings = "docs/discovery/qualification/m8-selected-clr-bindings.json";
        Assert.IsTrue(JsonNode.DeepEquals(JsonNode.Parse(File.ReadAllText(Path.Combine(root, manifest))),
            JsonNode.Parse(File.ReadAllText(Path.Combine(root, bundle)))));
        using var m = Read(root, manifest); using var b = Read(root, bindings);
        var ids = new[] { "math.quantity.exact-pipeline.evaluate", "math.replay.try-evaluate", "math.ir.canonical.encode", "math.ir.hash.semantic" };
        var caps = m.RootElement.GetProperty("capabilities").EnumerateArray().ToArray();
        var selected = b.RootElement.GetProperty("bindings").EnumerateArray().ToArray();
        CollectionAssert.AreEqual(ids, caps.Select(e => Text(e, "capabilityId")).ToArray());
        CollectionAssert.AreEqual(ids, selected.Select(e => Text(e, "capabilityId")).ToArray());
        for (int i = 0; i < ids.Length; i++)
        {
            Assert.AreEqual("AgentCallable", Text(caps[i], "exposure"));
            Assert.AreEqual("AgentCallable", Text(selected[i], "exposure"));
            Assert.IsFalse(selected[i].GetProperty("brokerReady").GetBoolean());
            foreach (var field in new[] { "assembly", "assemblyVersion", "type", "member", "canonicalSignature", "fingerprint" })
                Assert.AreEqual(Text(caps[i].GetProperty("binding"), field), Text(selected[i], field), field);
        }
        Assert.AreEqual(0, m.RootElement.GetProperty("brokerCandidateIds").GetArrayLength());
        Assert.AreEqual(0, b.RootElement.GetProperty("brokerReadyCount").GetInt32());
        Console.WriteLine("MATH-RS916-DISCOVERY|documented=8|agentCallable=4|brokerReady=0|retainedPins=15|PASS");
    }

    private static string Signature(string name, bool isStatic, Type result, params Type[] parameters) =>
        (isStatic ? "static " : "instance ") + result.FullName + " " + name + "(" + string.Join(",", parameters.Select(t => t.FullName)) + ")";
    private static void Shape(Type t, Type[][] constructors, (string Name, Type Type)[] properties, string[] methods)
    {
        var ctors = t.GetConstructors(Declared);
        CollectionAssert.AreEquivalent(constructors.Select(c => string.Join(",", c.Select(x => x.FullName))).ToArray(),
            ctors.Select(c => string.Join(",", c.GetParameters().Select(x => x.ParameterType.FullName))).ToArray());
        var props = t.GetProperties(Declared);
        CollectionAssert.AreEquivalent(properties.Select(x => x.Name + ":" + x.Type.FullName).ToArray(),
            props.Select(x => x.Name + ":" + x.PropertyType.FullName).ToArray());
        Assert.IsTrue(props.All(x => x.GetMethod is { IsPublic: true, IsStatic: false } && x.SetMethod is null));
        var all = t.GetMethods(Declared);
        Assert.AreEqual(props.Length, all.Count(x => x.Name.StartsWith("get_", StringComparison.Ordinal)));
        var nonAccessors = all.Where(x => !x.Name.StartsWith("get_", StringComparison.Ordinal)).ToArray();
        CollectionAssert.AreEquivalent(methods, nonAccessors.Select(x => Signature(x.Name, x.IsStatic, x.ReturnType,
            x.GetParameters().Select(p => p.ParameterType).ToArray())).ToArray());
        Assert.IsTrue(nonAccessors.SelectMany(x => x.GetParameters()).All(p => !p.IsOptional && !p.HasDefaultValue));
        Assert.AreEqual(0, t.GetFields(Declared).Length); Assert.AreEqual(0, t.GetEvents(Declared).Length);
        Assert.AreEqual(0, t.GetNestedTypes(BindingFlags.Public).Length);
        Console.WriteLine($"MATH-RS916-BRIDGE-API|type={t.FullName}|constructors={ctors.Length}|properties={props.Length}|methods={nonAccessors.Length}|PASS");
    }

    [TestMethod]
    public void CompiledFourTypeBridgeExactDeclaredSignatureRoster()
    {
        var sample = typeof(WindowedSeriesSample64); var bucket = typeof(WindowedSeriesBucket64);
        var result = typeof(WindowedSeriesResult64); var ops = typeof(WindowedSeriesOperations64);
        CollectionAssert.AreEquivalent(new[] { sample, bucket, result, ops, typeof(PointResampling64), typeof(ResampledSeriesPoint64), typeof(SeriesPointProvenance), typeof(AlignedSeriesDistance64), typeof(SeasonalDecomposition64), typeof(SeasonalSeriesPoint64) }, ops.Assembly.GetExportedTypes());
        Shape(sample, [[typeof(TemporalInstant), typeof(double)]], [("Instant", typeof(TemporalInstant)), ("Value", typeof(double))],
            [Signature("ToString", false, typeof(string)), Signature("GetHashCode", false, typeof(int)),
             Signature("Equals", false, typeof(bool), typeof(object)), Signature("Equals", false, typeof(bool), sample),
             Signature("<Clone>$", false, sample), Signature("op_Equality", true, typeof(bool), sample, sample),
             Signature("op_Inequality", true, typeof(bool), sample, sample)]);
        Shape(bucket, [], [("Window", typeof(InstantInterval)), ("Count", typeof(int)), ("Statistics", typeof(FiniteDescriptiveStatistics64))], []);
        Shape(result, [], [("Buckets", typeof(IReadOnlyList<WindowedSeriesBucket64>)), ("ProvidedCount", typeof(int)), ("ExcludedCount", typeof(int))], []);
        Shape(ops, [], [], [Signature("AggregateUnweighted", true, result, typeof(IReadOnlyList<InstantInterval>),
            typeof(IReadOnlyList<WindowedSeriesSample64>), typeof(int), typeof(int))]);
        Assert.IsTrue(sample.IsSealed && bucket.IsSealed && result.IsSealed && ops.IsAbstract && ops.IsSealed);
    }

    [TestMethod]
    public void ReconcileAll84FrozenIdentitiesAndIndependentComparisonReceipts()
    {
        var root = Root();
        var frozen = new List<string>();
        foreach (var path in new[] { "docs/planning/evidence/m14-financial-series-oracles.json",
            "docs/planning/evidence/m14-financial-day-count-contract-limits-rs903.json",
            "docs/planning/evidence/m14-calendar-window-contract-limits-rs904.json",
            "docs/planning/evidence/m14-irregular-series-aggregation-contract-limits-rs905.json" })
        {
            using var corpus = Read(root, path);
            frozen.AddRange(corpus.RootElement.GetProperty("rows").EnumerateArray().Select(e => Text(e, "id")));
        }
        Assert.AreEqual(84, frozen.Count); Assert.AreEqual(84, frozen.Distinct(StringComparer.Ordinal).Count());
        string[] runs = ["RS913", "RS914", "RS915"];
        string[][] validationIds = [["math-rs913-independent-financial-day-count", "math-rs913-independent-legacy-financial-boundaries"],
            ["math-rs914-independent-calendar-windows"], ["math-rs915-independent-irregular-series", "math-rs915-retained-descriptive-statistics"]];
        int[][] counts = [[56, 96], [75], [40, 19]];
        string[] extra = ["MATH-RS913-INDEPENDENT-SCAN|comparisons=475|PASS", "MATH-RS914-INDEPENDENT-SCAN|windows=366|PASS",
            "MATH-RS915-INDEPENDENT-GRID|scenarios=108|buckets=432|PASS"];
        var all = new List<string>(); var selection = new List<string>(); int[] expectedCounts = [30, 26, 28];
        string[] prefixes = ["D", "W", "S"];
        for (int i = 0; i < runs.Length; i++)
        {
            using var rr = Read(root, ".aura/workflow/reports/" + runs[i] + "/attempt-001.json");
            var r = rr.RootElement; Assert.AreEqual(runs[i], Text(r, "runId")); Assert.AreEqual("succeeded", Text(r, "outcome"));
            Assert.AreEqual(1, r.GetProperty("attempt").GetInt32()); Assert.AreEqual("0.1.82", Text(r.GetProperty("executor"), "toolVersion"));
            Assert.AreEqual(0, r.GetProperty("boundaryViolations").GetArrayLength());
            Assert.IsTrue(r.GetProperty("priorInvocationFailures").GetProperty("firstPassSucceeded").GetBoolean());
            var validations = r.GetProperty("validations").EnumerateArray().ToArray();
            CollectionAssert.AreEqual(validationIds[i], validations.Select(v => Text(v, "Id")).ToArray());
            for (int k = 0; k < validations.Length; k++)
            {
                Assert.AreEqual(0, validations[k].GetProperty("ExitCode").GetInt32());
                var lines = Text(validations[k], "StandardOutput").Split('\n').Select(l => l.Trim()).ToArray();
                Assert.IsTrue(lines.Contains("Total tests: " + counts[i][k], StringComparer.Ordinal));
                Assert.IsTrue(lines.Contains("Passed: " + counts[i][k], StringComparer.Ordinal));
            }
            var output = string.Join("\n", validations.Select(v => Text(v, "StandardOutput")));
            Assert.IsTrue(output.Contains(extra[i], StringComparison.Ordinal));
            var matches = Regex.Matches(output, "MATH-" + runs[i] + "-(REFERENCE|SELECTION-BOUNDARY)\\|id=([^|]+)\\|PASS")
                .Cast<Match>().ToArray();
            Assert.AreEqual(expectedCounts[i], matches.Length);
            var ids = matches.Select(m => m.Groups[2].Value).ToArray();
            var expected = frozen.Where(id => id.StartsWith(prefixes[i], StringComparison.Ordinal) ||
                (i == 1 && id.StartsWith("CW", StringComparison.Ordinal)) || (i == 2 && id.StartsWith("IS", StringComparison.Ordinal))).ToArray();
            CollectionAssert.AreEquivalent(expected, ids);
            all.AddRange(ids); selection.AddRange(matches.Where(m => m.Groups[1].Value == "SELECTION-BOUNDARY").Select(m => m.Groups[2].Value));
        }
        CollectionAssert.AreEquivalent(frozen.ToArray(), all.ToArray());
        CollectionAssert.AreEquivalent(new[] { "D08", "D09", "DC18" }, selection.ToArray());
        Console.WriteLine("MATH-RS916-RECONCILIATION|frozen=84|direct=81|selection=3|financialPairs=475|calendarWindows=366|irregularBuckets=432|PASS");
    }
}
