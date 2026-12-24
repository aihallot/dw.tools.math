using System.Diagnostics;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using Dw.Tools.Math.Statistics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Statistics.Tests;

[TestClass]
public sealed class M17DistributionApiDispositionTests
{
    private const string Ledger = "docs/discovery/qualification/m17-distribution-api-disposition-rs948.json";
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
        throw new InvalidOperationException("The M17 disposition ledger is required.");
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
    public void SixSourcePinnedDocumentedTypesAndUnchangedDiscovery()
    {
        var root = Root(); using var ledger = Read(root, Ledger); var doc = ledger.RootElement;
        var entries = doc.GetProperty("entries").EnumerateArray().ToArray();
        string[] names = ["Dw.Tools.Math.Statistics.ExponentialDistribution64", "Dw.Tools.Math.Statistics.BinomialDistribution64", "Dw.Tools.Math.Statistics.PoissonDistribution64", "Dw.Tools.Math.Statistics.NormalDistribution64", "Dw.Tools.Math.Statistics.GammaDistribution64", "Dw.Tools.Math.Statistics.BetaDistribution64"];
        CollectionAssert.AreEqual(names, entries.Select(e => Text(e, "type")).ToArray());
        Assert.AreEqual(29, doc.GetProperty("compiledRosters").GetProperty("dw.tools.math.statistics").GetInt32());
        string sourceCommit = Text(doc, "sourceResultCommit");
        foreach (var e in entries)
        {
            string path = Text(e, "source"), sha = Text(e, "sourceGitBlob"), name = Text(e, "type");
            Assert.AreEqual("dw.tools.math.statistics", Text(e, "assembly"));
            Assert.AreEqual("src/projects/dw.tools.math.statistics/" + name.Split('.')[^1] + ".cs", path);
            Assert.AreEqual("Documented", Text(e, "exposure"));
            Assert.IsFalse(e.GetProperty("agentCallable").GetBoolean());
            Assert.IsFalse(e.GetProperty("brokerReady").GetBoolean());
            Assert.AreEqual(sha, Git(root, "rev-parse", sourceCommit + ":" + path), name);
            Assert.AreEqual(sha, Git(root, "rev-parse", "HEAD:" + path), name);
            Assert.AreEqual("", Git(root, "diff", "--exit-code", "HEAD", "--", path));
            Console.WriteLine($"MATH-RS948-SOURCE|type={name}|exposure=Documented|PASS");
        }
        var retained = doc.GetProperty("retainedAuthority").EnumerateArray().ToArray();
        Assert.AreEqual(8, retained.Length);
        Assert.AreEqual(8, retained.Select(e => Text(e, "path")).Distinct(StringComparer.Ordinal).Count());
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
        Console.WriteLine("MATH-RS948-DISCOVERY|documented=6|agentCallable=4|brokerReady=0|retainedPins=8|PASS");
    }

    private static string Signature(string name, bool isStatic, Type result, params Type[] parameters) =>
        (isStatic ? "static " : "instance ") + result.FullName + " " + name + "(" + string.Join(",", parameters.Select(t => t.FullName)) + ")";
    private static void Shape(Type t, Type[][] constructors, (string Name, Type Type)[] properties, string[] methods, (string Name, Type Type, object Value)[] fields)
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
        var actualFields = t.GetFields(Declared);
        CollectionAssert.AreEquivalent(fields.Select(f => f.Name + ":" + f.Type.FullName).ToArray(),
            actualFields.Select(f => f.Name + ":" + f.FieldType.FullName).ToArray());
        foreach (var field in actualFields)
        {
            Assert.IsTrue(field.IsStatic && field.IsLiteral);
            Assert.AreEqual(fields.Single(f => f.Name == field.Name).Value, field.GetRawConstantValue());
        } Assert.AreEqual(0, t.GetEvents(Declared).Length);
        Assert.AreEqual(0, t.GetNestedTypes(BindingFlags.Public).Length);
        Console.WriteLine($"MATH-RS948-DISTRIBUTION-API|type={t.FullName}|constructors={ctors.Length}|properties={props.Length}|methods={nonAccessors.Length}|PASS");
    }

    [TestMethod]
    public void CompiledRosterAndExactDeclaredDistributionMembers()
    {
        var assembly = typeof(ExponentialDistribution64).Assembly;
        string[] names = ["BernoulliDistribution64", "BetaDistribution64", "BinomialDistribution64", "ContinuousUniformDistribution64", "CorrelationDefinitionStatus64", "CorrelationOutcome64", "CorrelationStatistics64", "DescriptivePrecisionKind", "DescriptiveStatistics64", "ExactDescriptiveStatistics", "ExponentialDistribution64", "FiniteBivariateStatistics64", "FiniteDescriptiveStatistics64", "FrequencyWeightedDescriptiveResult64", "FrequencyWeightedObservation64", "FrequencyWeightedStatistics64", "GammaDistribution64", "MissingObservationPolicy64", "MissingPairPolicy64", "NormalDistribution64", "PoissonDistribution64", "QuantileConvention64", "QuantileStatistics64", "SplitMix64Position", "SplitMix64PositionCodec", "SplitMix64Random", "StreamingMoments64", "StreamingMomentsResult64", "StreamingMomentsSnapshot64", "RobustStatistics64", "RobustDescriptiveResult64", "LikelihoodStatistics64", "LikelihoodResult64", "ConfidenceIntervalStatistics64", "NormalMeanConfidenceInterval64", "ComparisonStatistics64", "NormalMeanComparisonResult64", "PearsonStatistics64", "PearsonTestResult64", "RegressionStatistics64", "RegressionFitResult64", "LogisticRegressionFitResult64", "ResamplingStatistics64", "ResamplingIndexBatch64", "StreamingHistogram64", "StreamingHistogramResult64", "StreamingRankCertificate64", "StreamingCountWindow64", "StreamingMomentCombination64", "FiniteMarkovChain64", "FiniteMarkovPath64"];
        CollectionAssert.AreEquivalent(names, assembly.GetExportedTypes().Select(t => t.Name).ToArray());
        var helper = assembly.GetType("Dw.Tools.Math.Statistics.BoundedDistributionLogGamma64", throwOnError: true)!;
        Assert.IsFalse(helper.IsVisible);
        Assert.IsTrue(typeof(ExponentialDistribution64).IsSealed);
        Shape(typeof(ExponentialDistribution64), [[typeof(double)]], [("Rate", typeof(double))],
            [Signature("ProbabilityDensity", false, typeof(double), typeof(double)), Signature("CumulativeProbability", false, typeof(double), typeof(double)), Signature("SurvivalProbability", false, typeof(double), typeof(double)), Signature("Quantile", false, typeof(double), typeof(double)), Signature("Sample", false, typeof(double), typeof(SplitMix64Random), typeof(string), typeof(int), typeof(int))],
            [("SamplingTransformId", typeof(string), "splitmix64-exponential-inverse-cdf/v1")]);
        Assert.IsTrue(typeof(BinomialDistribution64).IsSealed);
        Shape(typeof(BinomialDistribution64), [[typeof(int), typeof(double), typeof(int)]], [("Trials", typeof(int)), ("ProbabilityOfSuccess", typeof(double))],
            [Signature("ProbabilityMass", false, typeof(double), typeof(int)), Signature("CumulativeProbability", false, typeof(double), typeof(int)), Signature("SurvivalProbability", false, typeof(double), typeof(int)), Signature("Quantile", false, typeof(int), typeof(double), typeof(int), typeof(int)), Signature("Sample", false, typeof(int), typeof(SplitMix64Random), typeof(string), typeof(int), typeof(int))],
            [("MaximumTrials", typeof(int), 4096), ("MaximumNumericalSteps", typeof(int), 65536), ("MaximumQuantileExactBits", typeof(int), 65536), ("SamplingTransformId", typeof(string), "splitmix64-binomial-bernoulli/v1")]);
        Assert.IsTrue(typeof(PoissonDistribution64).IsSealed);
        Shape(typeof(PoissonDistribution64), [[typeof(double), typeof(int)]], [("Lambda", typeof(double))],
            [Signature("ProbabilityMass", false, typeof(double), typeof(int)), Signature("CumulativeProbability", false, typeof(double), typeof(int)), Signature("SurvivalProbability", false, typeof(double), typeof(int)), Signature("Quantile", false, typeof(int), typeof(double)), Signature("Sample", false, typeof(int), typeof(SplitMix64Random), typeof(string), typeof(int))],
            [("MaximumIndex", typeof(int), 512), ("MaximumNumericalSteps", typeof(int), 65536), ("SamplingTransformId", typeof(string), "splitmix64-poisson-inverse-cdf/v1")]);
        Assert.IsTrue(typeof(NormalDistribution64).IsSealed);
        Shape(typeof(NormalDistribution64), [[typeof(double), typeof(double), typeof(int)]], [("Mean", typeof(double)), ("StandardDeviation", typeof(double))],
            [Signature("ProbabilityDensity", false, typeof(double), typeof(double)), Signature("CumulativeProbability", false, typeof(double), typeof(double)), Signature("SurvivalProbability", false, typeof(double), typeof(double)), Signature("Quantile", false, typeof(double), typeof(double), typeof(int)), Signature("Sample", false, typeof(double), typeof(SplitMix64Random), typeof(string), typeof(int), typeof(int))],
            [("RequiredTailPanels", typeof(int), 4096), ("SamplingTransformId", typeof(string), "splitmix64-normal-box-muller/v1")]);
        Assert.IsTrue(typeof(GammaDistribution64).IsSealed);
        Shape(typeof(GammaDistribution64), [[typeof(double), typeof(double), typeof(int)]], [("Shape", typeof(double)), ("Rate", typeof(double))],
            [Signature("ProbabilityDensity", false, typeof(double), typeof(double)), Signature("CumulativeProbability", false, typeof(double), typeof(double)), Signature("SurvivalProbability", false, typeof(double), typeof(double)), Signature("Quantile", false, typeof(double), typeof(double), typeof(int)), Signature("Sample", false, typeof(double), typeof(SplitMix64Random), typeof(string), typeof(int), typeof(int))],
            [("MaximumNumericalSteps", typeof(int), 65536), ("SamplingTransformId", typeof(string), "splitmix64-gamma-inverse-cdf/v1")]);
        Assert.IsTrue(typeof(BetaDistribution64).IsSealed);
        Shape(typeof(BetaDistribution64), [[typeof(double), typeof(double), typeof(int)]], [("Alpha", typeof(double)), ("Beta", typeof(double))],
            [Signature("ProbabilityDensity", false, typeof(double), typeof(double)), Signature("CumulativeProbability", false, typeof(double), typeof(double)), Signature("SurvivalProbability", false, typeof(double), typeof(double)), Signature("Quantile", false, typeof(double), typeof(double), typeof(int)), Signature("Sample", false, typeof(double), typeof(SplitMix64Random), typeof(string), typeof(int), typeof(int))],
            [("MaximumNumericalSteps", typeof(int), 65536), ("SamplingTransformId", typeof(string), "splitmix64-beta-inverse-cdf/v1")]);
        Console.WriteLine("MATH-RS948-ROSTER|publicTypes=51|historicalDocumented=6|internalHelper=1|PASS");
    }
}
