using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

[TestClass]
public sealed class M16IndependentStoichiometryReferenceTests
{
    private const string LedgerPath = "docs/discovery/qualification/m16-stoichiometry-api-disposition-rs763.json";
    private const string FixturePath = "docs/planning/evidence/m16-stoichiometry-reference-oracles-rs757.json";

    [TestMethod]
    public void FrozenReferenceAndRefusalIdentitiesReconcileWithoutPromotion()
    {
        var root = FindRepository();
        using var ledger = Read(root, LedgerPath);
        using var fixture = Read(root, FixturePath);
        var original = fixture.RootElement;
        var coverage = ledger.RootElement.GetProperty("referenceCoverage");
        Assert.AreEqual("expected-only-not-admitted", Text(original, "status"));
        var expected = new List<string>();
        Add("declaration", original.GetProperty("equations"));
        Add("rank-certificate", original.GetProperty("equations"));
        Add("signed-residual", original.GetProperty("conservation"));
        Add("limiting-extent", original.GetProperty("extent"));
        var records = coverage.GetProperty("rows").EnumerateArray().ToArray();
        Assert.AreEqual(25, expected.Count);
        Assert.AreEqual(25, expected.Distinct(StringComparer.Ordinal).Count());
        CollectionAssert.AreEquivalent(expected.ToArray(), records.Select(r => Key(Text(r, "category"), Text(r, "id"))).ToArray());
        Assert.IsTrue(records.All(r => Text(r, "corpus") == "RS757"));
        var counts = coverage.GetProperty("counts");
        foreach (var (name, count) in new (string, int)[]
        {
            ("declarations",6),("rankCertificates",6),("uniquePrimitive",3),("mathematicalRefusals",3),
            ("signedResidualRows",8),("balancedResidualRows",6),("unbalancedResidualRows",2),
            ("extentRows",5),("referenceRecords",25),("successfulObservations",22),("expectedOnlyRefusals",18)
        })
            Assert.AreEqual(count, counts.GetProperty(name).GetInt32(), name);
        var frozenRefusals = original.GetProperty("expectedOnlyRefusals").EnumerateArray().ToDictionary(r => Text(r, "id"), StringComparer.Ordinal);
        var refusals = coverage.GetProperty("refusalRows").EnumerateArray().ToArray();
        Assert.AreEqual(18, frozenRefusals.Count);
        CollectionAssert.AreEquivalent(frozenRefusals.Keys.ToArray(), refusals.Select(r => Text(r, "id")).ToArray());
        foreach (var row in refusals)
        {
            var id = Text(row, "id");
            Assert.AreEqual("RS757", Text(row, "corpus"), id);
            Assert.AreEqual(Text(frozenRefusals[id], "expected"), Text(row, "expected"), id);
            Assert.AreEqual(Text(frozenRefusals[id], "witness"), Text(row, "witness"), id);
        }
        var byId = refusals.ToDictionary(r => Text(r, "id"), StringComparer.Ordinal);
        Assert.AreEqual("equivalent-missing-provenance-object", Text(byId["unbound-provenance"], "disposition"));
        Assert.AreEqual("actual-operand-refusal-plus-retained-substrate", Text(byId["oversized-operand"], "disposition"));
        Assert.AreEqual("actual-nominal-admission", Text(byId["negative-amount"], "disposition"));
        Assert.AreEqual("ArgumentOutOfRangeException", Text(byId["negative-amount"], "observedOutcome"));
        Console.WriteLine("MATH-RS766-REFERENCE-INVENTORY|records=25|successfulObservations=22|mathematicalRefusals=3|refusalIdentities=18|PASS");

        void Add(string category, JsonElement group)
        {
            foreach (var row in group.EnumerateArray()) expected.Add(Key(category, Text(row, "id")));
        }
    }

    [TestMethod]
    public void EveryGreenReferenceAttributionHasRetainedMeasuredEvidence()
    {
        var root = FindRepository();
        using var ledger = Read(root, LedgerPath);
        var doc = ledger.RootElement;
        var expectedCounts = new Dictionary<string, int>(StringComparer.Ordinal)
        {
            ["RS759"] = 48, ["RS760"] = 54, ["RS761"] = 62
        };
        var measured = expectedCounts.ToDictionary(p => p.Key, p => ReadSuccessfulTests(root, p.Key, [p.Value]), StringComparer.Ordinal);
        var receipts = doc.GetProperty("greenFocusedReceipts").EnumerateArray().ToArray();
        CollectionAssert.AreEqual(new[] { "RS759", "RS760", "RS761" }, receipts.Select(r => Text(r, "runId")).ToArray());
        foreach (var receipt in receipts)
        {
            var run = Text(receipt, "runId");
            Assert.AreEqual(".aura/workflow/reports/" + run + "/attempt-001.json", Text(receipt, "report"), run);
            Assert.AreEqual(".workflow/runs/" + run + "/preparation-proof.json", Text(receipt, "preparationProof"), run);
            Assert.AreEqual(1, receipt.GetProperty("attempt").GetInt32(), run);
            Assert.IsTrue(receipt.GetProperty("firstPassSucceeded").GetBoolean(), run);
            Assert.AreEqual(0, receipt.GetProperty("priorInvocationFailureCount").GetInt32(), run);
            Assert.AreEqual(4, receipt.GetProperty("structuralChecks").GetInt32(), run);
            var expected = receipt.GetProperty("focused").EnumerateArray().Single();
            Assert.AreEqual(expectedCounts[run], expected.GetProperty("total").GetInt32(), run);
            Assert.AreEqual(expectedCounts[run], expected.GetProperty("passed").GetInt32(), run);
            Assert.AreEqual(0, expected.GetProperty("exitCode").GetInt32(), run);
            using var actual = Read(root, Text(receipt, "report"));
            Assert.AreEqual(Text(expected, "id"), Text(actual.RootElement.GetProperty("validations")[0], "Id"), run);
        }
        var coverage = doc.GetProperty("referenceCoverage");
        foreach (var row in coverage.GetProperty("rows").EnumerateArray())
        {
            var e = row.GetProperty("evidence");
            var expected = Text(row, "category") switch
            {
                "declaration" => ("RS759","M16StoichiometricConservationGreenTests","AdmitAllSixFrozenDeclarationsInCallerOrder"),
                "rank-certificate" => ("RS760","M16StoichiometricBalanceGreenTests","AllSixFrozenRankCertificatesExerciseActualBalanceFacade"),
                "signed-residual" => ("RS759","M16StoichiometricConservationGreenTests","AllEightFrozenResidualRowsExerciseActualExactFacade"),
                "limiting-extent" => ("RS761","M16StoichiometricExtentGreenTests","AllFiveFrozenExtentCasesExerciseActualNamedFacade"),
                _ => throw new InvalidDataException("Unknown reference category")
            };
            Assert.AreEqual(expected.Item1, Text(e, "runId"));
            Assert.AreEqual(expected.Item2, Text(e, "testClass"));
            Assert.AreEqual(expected.Item3, Text(e, "method"));
            RequirePassed(e, Text(row, "id"));
        }
        foreach (var row in coverage.GetProperty("refusalRows").EnumerateArray())
            RequirePassed(row.GetProperty("evidence"), Text(row, "id"));
        Console.WriteLine("MATH-RS766-GREEN-RECEIPTS|runs=3|profiles=48,54,62|references=25|refusals=18|overlappingProfiles=true|PASS");

        void RequirePassed(JsonElement e, string id)
        {
            var method = Text(e, "method");
            var run = Text(e, "runId");
            var retained = Text(e, "retainedInRun");
            Assert.AreEqual("RS761", retained, id);
            Assert.IsTrue(measured[run].Any(line => line.StartsWith("Passed " + method + " [", StringComparison.Ordinal)), id);
            Assert.IsTrue(measured[retained].Any(line => line.StartsWith("Passed " + method + " [", StringComparison.Ordinal)), id);
        }
    }

    [TestMethod]
    public void IndependentApiAndLiteralReplayAttestationsPreserveTheirBoundaries()
    {
        var root = FindRepository();
        var api = ReadSuccessfulTests(root, "RS764", [5]);
        var numerical = ReadSuccessfulTests(root, "RS765", [22]);
        string[] apiMarkers =
        [
            "MATH-RS764-DECLARATION-RESULT-SHAPES|classes=6|PASS",
            "MATH-RS764-ENUMS-FACADE|enums=2|facadeMethods=3|coreRoster=81|scientificRoster=114|PASS",
            "MATH-RS764-DISPOSITION|types=9|documentedOnly=true|PASS",
            "MATH-RS764-BINDINGS|exactLaws=3|admission=1|PASS",
            "MATH-RS764-RETAINED-COMPILER|positive=8|negative=33|cases=34|assemblies=2|attestationOnly=true|PASS"
        ];
        foreach (var marker in apiMarkers)
        {
            Assert.IsTrue(api.Contains(marker), marker);
            Assert.IsTrue(numerical.Contains(marker), marker);
        }
        string[] literalMarkers =
        [
            "MATH-RS765-RANK|declarations=6|certificates=6|successes=3|refusals=3|PASS",
            "MATH-RS765-RESIDUALS|rows=8|balanced=6|unbalanced=2|PASS",
            "MATH-RS765-EXTENT|rows=5|reversedInputs=true|ratioOracleOnly=true|PASS",
            "MATH-RS765-DECLARATION-REFUSALS|identities=7|literalProvenanceFields=true|PASS",
            "MATH-RS765-RESOURCE-REFUSALS|identities=4|zeroProductSubstrate=true|publicAdmissionDistinct=true|PASS",
            "MATH-RS765-SUPPLIED-REFUSALS|identities=7|allFrozenIdentities=18|negativeAmountNominal=true|PASS"
        ];
        foreach (var marker in literalMarkers) Assert.IsTrue(numerical.Contains(marker), marker);
        Assert.AreEqual(6, numerical.Count(line => line.StartsWith("MATH-RS765-", StringComparison.Ordinal)));
        Console.WriteLine("MATH-RS766-INDEPENDENT-RECEIPTS|api=5|numericalProfile=22|literalGroups=6|refusalIdentities=18|attestationOnly=true|PASS");
    }

    [TestMethod]
    public void HistoricalGitPinsAndReadOnlyDiscoveryArePreserved()
    {
        var root = FindRepository();
        using var ledger = Read(root, LedgerPath);
        using var fixture = Read(root, FixturePath);
        var doc = ledger.RootElement;
        var pins = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var entry in doc.GetProperty("entries").EnumerateArray()) Pin(Text(entry, "source"), Text(entry, "sourceGitBlob"));
        foreach (var field in new[] { "internalSource", "productionSourceDelta", "engineeringSourceDelta", "referenceOracles" })
            foreach (var entry in doc.GetProperty(field).EnumerateArray()) Pin(Text(entry, "path"), Text(entry, "sourceGitBlob"));
        var delta = doc.GetProperty("testSourceDelta");
        foreach (var entry in delta.GetProperty("added").EnumerateArray().Concat(delta.GetProperty("modified").EnumerateArray()))
            Pin(Text(entry, "path"), Text(entry, "sourceGitBlob"));
        foreach (var law in doc.GetProperty("laws").EnumerateArray()) Pin(Text(law, "source"), Text(law, "sourceGitBlob"));
        foreach (var receipt in doc.GetProperty("greenFocusedReceipts").EnumerateArray().Append(doc.GetProperty("compilerReceipt")))
        {
            Pin(Text(receipt, "report"), Text(receipt, "reportGitBlob"));
            Pin(Text(receipt, "preparationProof"), Text(receipt, "preparationProofGitBlob"));
        }
        foreach (var entry in doc.GetProperty("retainedDiscovery").EnumerateArray()) Pin(Text(entry, "path"), Text(entry, "gitBlobSha"));
        Assert.AreEqual(31, pins.Count);
        Assert.AreEqual("d26f335dacb0c2c48008c0eb1379d93e5179e010", Text(doc, "sourceResultCommit"));
        Assert.AreEqual("0adc343e72c5f493ce9e1f2e2dfc68fcb4451cb2", Text(doc, "preGreenResultCommit"));
        CheckTree(Text(doc, "sourceResultCommit"), pins);
        CheckTree("HEAD", pins);
        var original = fixture.RootElement;
        var historical = original.GetProperty("sourceInventory").GetProperty("entries").EnumerateArray().ToDictionary(
            e => Text(e, "path"), e => Text(e, "gitBlobSha"), StringComparer.Ordinal);
        Assert.AreEqual(10, historical.Count);
        Assert.AreEqual("33f743e04e1e473fa752f957786c3bac52c03f92", Text(original, "sourceResultCommit"));
        CheckTree(Text(original, "sourceResultCommit"), historical);

        var discovery = doc.GetProperty("retainedDiscovery").EnumerateArray().ToArray();
        Assert.AreEqual(3, discovery.Length);
        foreach (var entry in discovery)
        {
            var path = Text(entry, "path");
            Assert.AreEqual(Text(entry, "gitBlobSha"), Git(root, "rev-parse", "HEAD:" + path).Trim(), path);
            Assert.AreEqual(Text(entry, "gitBlobSha"), Git(root, "rev-parse", Text(entry, "baselineCommit") + ":" + path).Trim(), path);
        }
        using var manifest = Read(root, "docs/discovery/qualification/m8-discovery-manifest.json");
        using var bundled = Read(root, ".agents/skills/dw-tools-math/references/manifest.json");
        using var selected = Read(root, "docs/discovery/qualification/m8-selected-clr-bindings.json");
        Assert.IsTrue(JsonNode.DeepEquals(JsonNode.Parse(manifest.RootElement.GetRawText()), JsonNode.Parse(bundled.RootElement.GetRawText())));
        string[] expectedIds = ["math.quantity.exact-pipeline.evaluate", "math.replay.try-evaluate",
            "math.ir.canonical.encode", "math.ir.hash.semantic"];
        var capabilities = manifest.RootElement.GetProperty("capabilities").EnumerateArray().ToArray();
        var bindings = selected.RootElement.GetProperty("bindings").EnumerateArray().ToArray();
        CollectionAssert.AreEqual(expectedIds, capabilities.Select(c => Text(c, "capabilityId")).ToArray());
        CollectionAssert.AreEqual(expectedIds, bindings.Select(c => Text(c, "capabilityId")).ToArray());
        CollectionAssert.AreEqual(expectedIds, doc.GetProperty("admittedCapabilityIds").EnumerateArray().Select(c => c.GetString()!).ToArray());
        for (int i = 0; i < capabilities.Length; i++)
        {
            var binding = capabilities[i].GetProperty("binding");
            foreach (var field in new[] { "assembly", "assemblyVersion", "type", "member", "canonicalSignature", "fingerprint" })
                Assert.AreEqual(Text(binding, field), Text(bindings[i], field), field);
            Assert.AreEqual("AgentCallable", Text(capabilities[i], "exposure"));
            Assert.AreEqual("AgentCallable", Text(bindings[i], "exposure"));
            Assert.IsFalse(bindings[i].GetProperty("brokerReady").GetBoolean());
        }
        Assert.AreEqual(0, manifest.RootElement.GetProperty("brokerCandidateIds").GetArrayLength());
        Assert.AreEqual(0, selected.RootElement.GetProperty("brokerReadyCount").GetInt32());
        Assert.AreEqual(0, doc.GetProperty("addedAgentCallable").GetInt32());
        Assert.AreEqual(0, doc.GetProperty("addedBrokerReady").GetInt32());
        Assert.IsFalse(doc.GetProperty("completeApiAccounting").GetBoolean());
        Assert.IsFalse(doc.GetProperty("publication").GetBoolean());
        var laws = doc.GetProperty("laws").EnumerateArray().ToArray();
        Assert.AreEqual(3, laws.Length);
        Assert.IsTrue(laws.All(l => Text(l, "exposure") == "Documented" && !l.GetProperty("registryAdmission").GetBoolean()));
        Assert.IsTrue(laws.All(l => !expectedIds.Contains(Text(l, "lawId"))));
        Assert.IsFalse(doc.GetProperty("admissionBinding").GetProperty("registryAdmission").GetBoolean());
        Assert.IsFalse(doc.GetProperty("lawIdentityPolicy").GetProperty("qualifiedRegistryAdmission").GetBoolean());
        Console.WriteLine("MATH-RS766-GIT-DISCOVERY|ledgerPins=31|historicalPins=10|currentDiscoveryPins=3|agentCallable=4|brokerReady=0|documentedLaws=3|admission=1|PASS");

        void Pin(string path, string sha)
        {
            if (pins.TryGetValue(path, out var existing)) Assert.AreEqual(existing, sha, path);
            else pins.Add(path, sha);
        }
        void CheckTree(string commit, Dictionary<string, string> expected)
        {
            var tree = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var line in Git(root, "ls-tree", "-r", commit).Split('\n', StringSplitOptions.RemoveEmptyEntries))
            {
                var tab = line.IndexOf('\t');
                if (tab < 0) continue;
                var fields = line[..tab].Split(' ');
                if (fields.Length == 3 && fields[1] == "blob")
                    tree.Add(line[(tab + 1)..].TrimEnd('\r'), fields[2]);
            }
            foreach (var (path, sha) in expected)
            {
                Assert.IsTrue(tree.TryGetValue(path, out var actual), path);
                Assert.AreEqual(sha, actual, path);
            }
        }
    }

    private static string[] ReadSuccessfulTests(string root, string run, int[] expectedCounts)
    {
        using var receipt = Read(root, ".aura/workflow/reports/" + run + "/attempt-001.json");
        using var proof = Read(root, ".workflow/runs/" + run + "/preparation-proof.json");
        var report = receipt.RootElement;
        Assert.AreEqual(run, Text(report, "runId"));
        Assert.AreEqual(1, report.GetProperty("attempt").GetInt32(), run);
        Assert.AreEqual("succeeded", Text(report, "outcome"), run);
        Assert.AreEqual("0.1.82", Text(report.GetProperty("executor"), "toolVersion"), run);
        Assert.AreEqual(0, report.GetProperty("boundaryViolations").GetArrayLength(), run);
        Assert.AreEqual(4, proof.RootElement.GetProperty("rehearsedValidationCount").GetInt32(), run);
        Assert.AreEqual(0, report.GetProperty("priorInvocationFailures").GetProperty("count").GetInt32(), run);
        Assert.IsTrue(report.GetProperty("priorInvocationFailures").GetProperty("firstPassSucceeded").GetBoolean(), run);
        var validations = report.GetProperty("validations").EnumerateArray().ToArray();
        Assert.AreEqual(expectedCounts.Length, validations.Length, run);
        var result = new List<string>();
        for (int i = 0; i < validations.Length; i++)
        {
            Assert.AreEqual(0, validations[i].GetProperty("ExitCode").GetInt32(), run);
            var lines = Text(validations[i], "StandardOutput").Split('\n').Select(x => x.Trim()).ToArray();
            Assert.IsTrue(lines.Contains("Total tests: " + expectedCounts[i]), run);
            Assert.IsTrue(lines.Contains("Passed: " + expectedCounts[i]), run);
            Assert.IsTrue(lines.Contains("Test Run Successful."), run);
            result.AddRange(lines);
        }
        return result.ToArray();
    }


    private static string Key(string category, string id) => category + "|" + id;
    private static string Text(JsonElement node, string key) => node.GetProperty(key).GetString()!;
    private static JsonDocument Read(string root, string path) => JsonDocument.Parse(File.ReadAllText(Path.Combine(root, path)));

    private static string Git(string root, params string[] args)
    {
        using var process = new Process { StartInfo = new ProcessStartInfo
        {
            FileName = "git", WorkingDirectory = root, UseShellExecute = false,
            RedirectStandardOutput = true, RedirectStandardError = true
        }};
        foreach (var arg in args) process.StartInfo.ArgumentList.Add(arg);
        Assert.IsTrue(process.Start());
        var output = process.StandardOutput.ReadToEndAsync();
        var errors = process.StandardError.ReadToEndAsync();
        if (!process.WaitForExit(30000))
        {
            process.Kill(entireProcessTree: true);
            throw new TimeoutException("Read-only Git tree inspection timed out.");
        }
        Assert.AreEqual(0, process.ExitCode, errors.GetAwaiter().GetResult());
        return output.GetAwaiter().GetResult();
    }


    private static string FindRepository()
    {
        DirectoryInfo? directory = new(AppContext.BaseDirectory);
        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "global.json")) &&
                File.Exists(Path.Combine(directory.FullName, LedgerPath))) return directory.FullName;
            directory = directory.Parent;
        }
        throw new InvalidOperationException("The retained C02 stoichiometry disposition is required.");
    }
}
