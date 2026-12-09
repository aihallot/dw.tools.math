using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

[TestClass]
public sealed class M16IndependentElectrochemistryReferenceTests
{
    private const string LedgerPath = "docs/discovery/qualification/m16-electrochemistry-api-disposition-rs776.json";
    private const string FixturePath = "docs/planning/evidence/m16-electrochemistry-reference-oracles-rs771.json";

    [TestMethod]
    public void FrozenReferenceAndRefusalIdentitiesReconcileWithoutPromotion()
    {
        var root = FindRepository();
        using var ledger = Read(root, LedgerPath);
        using var fixture = Read(root, FixturePath);
        var original = fixture.RootElement;
        var coverage = ledger.RootElement.GetProperty("referenceCoverage");
        Assert.AreEqual("expected-only-not-admitted", Text(original, "status"));
        var expected = original.GetProperty("faradayRows").EnumerateArray().Select(r => Key("faraday-magnitude-inverse", Text(r, "id")))
            .Concat(original.GetProperty("nernstRows").EnumerateArray().Select(r => Key("nernst-potential", Text(r, "id")))).ToArray();
        var records = coverage.GetProperty("rows").EnumerateArray().ToArray();
        Assert.AreEqual(16, expected.Length);
        Assert.AreEqual(16, expected.Distinct(StringComparer.Ordinal).Count());
        CollectionAssert.AreEquivalent(expected, records.Select(r => Key(Text(r, "category"), Text(r, "id"))).ToArray());
        Assert.IsTrue(records.All(r => Text(r, "corpus") == "RS771"));
        var counts = coverage.GetProperty("counts");
        foreach (var (name, count) in new (string, int)[]
        {
            ("faradayRows",6),("faradayDirections",12),("nernstRows",10),("referenceRecords",16),
            ("expectedOnlyRefusals",26),("actualLawRefusals",19),("nominalAdmission",2),
            ("typedCompilerAdmission",3),("equivalentProvenanceRefusals",2)
        })
            Assert.AreEqual(count, counts.GetProperty(name).GetInt32(), name);
        var frozenRefusals = original.GetProperty("expectedOnlyRefusals").EnumerateArray().ToDictionary(r => Text(r, "id"), StringComparer.Ordinal);
        var refusals = coverage.GetProperty("refusalRows").EnumerateArray().ToArray();
        Assert.AreEqual(26, frozenRefusals.Count);
        CollectionAssert.AreEquivalent(frozenRefusals.Keys.ToArray(), refusals.Select(r => Text(r, "id")).ToArray());
        foreach (var row in refusals)
        {
            var id = Text(row, "id");
            Assert.AreEqual("RS771", Text(row, "corpus"), id);
            foreach (var field in new[] { "model", "expected", "witness" })
                Assert.AreEqual(Text(frozenRefusals[id], field), Text(row, field), id);
        }
        foreach (var (kind, count) in new (string, int)[]
        {
            ("actual-law-refusal",19),("actual-nominal-admission",2),
            ("actual-compiler-admission",3),("equivalent-null-provenance-law-refusal",2)
        })
            Assert.AreEqual(count, refusals.Count(r => Text(r, "disposition") == kind), kind);
        var byId = refusals.ToDictionary(r => Text(r, "id"), StringComparer.Ordinal);
        foreach (var id in new[] { "faraday-negative-amount", "nernst-negative-temperature" })
        {
            Assert.AreEqual("actual-nominal-admission", Text(byId[id], "disposition"), id);
            Assert.AreEqual("ArgumentOutOfRangeException", Text(byId[id], "observedOutcome"), id);
        }
        foreach (var id in new[] { "faraday-unbound-entity", "nernst-missing-provenance" })
            Assert.AreEqual("equivalent-null-provenance-law-refusal", Text(byId[id], "disposition"), id);
        CollectionAssert.AreEquivalent(new[] { "NonFiniteResult", "BackendRefused" },
            coverage.GetProperty("defensiveStatusesNotClaimedReachable").EnumerateArray().Select(x => x.GetString()!).ToArray());
        Console.WriteLine("MATH-RS779-REFERENCE-INVENTORY|records=16|faradayDirections=12|nernstRows=10|refusalIdentities=26|PASS");
    }

    [TestMethod]
    public void EveryGreenReferenceAttributionHasRetainedMeasuredEvidence()
    {
        var root = FindRepository();
        using var ledger = Read(root, LedgerPath);
        var doc = ledger.RootElement;
        var expectedCounts = new Dictionary<string, int[]>(StringComparer.Ordinal)
        {
            ["RS773"] = [30, 13],
            ["RS774"] = [38, 13]
        };
        var measured = expectedCounts.ToDictionary(p => p.Key, p => ReadSuccessfulTests(root, p.Key, p.Value), StringComparer.Ordinal);
        var receipts = doc.GetProperty("greenFocusedReceipts").EnumerateArray().ToArray();
        CollectionAssert.AreEqual(new[] { "RS773", "RS774" }, receipts.Select(r => Text(r, "runId")).ToArray());
        foreach (var receipt in receipts)
        {
            var run = Text(receipt, "runId");
            Assert.AreEqual(".aura/workflow/reports/" + run + "/attempt-001.json", Text(receipt, "report"), run);
            Assert.AreEqual(".workflow/runs/" + run + "/preparation-proof.json", Text(receipt, "preparationProof"), run);
            Assert.AreEqual(1, receipt.GetProperty("attempt").GetInt32(), run);
            Assert.IsTrue(receipt.GetProperty("firstPassSucceeded").GetBoolean(), run);
            Assert.AreEqual(0, receipt.GetProperty("priorInvocationFailureCount").GetInt32(), run);
            Assert.AreEqual(4, receipt.GetProperty("structuralChecks").GetInt32(), run);
            var expected = receipt.GetProperty("focused").EnumerateArray().ToArray();
            Assert.AreEqual(2, expected.Length, run);
            using var actual = Read(root, Text(receipt, "report"));
            for (int i = 0; i < expected.Length; i++)
            {
                Assert.AreEqual(expectedCounts[run][i], expected[i].GetProperty("total").GetInt32(), run);
                Assert.AreEqual(expectedCounts[run][i], expected[i].GetProperty("passed").GetInt32(), run);
                Assert.AreEqual(0, expected[i].GetProperty("exitCode").GetInt32(), run);
                Assert.AreEqual(Text(expected[i], "id"), Text(actual.RootElement.GetProperty("validations")[i], "Id"), run);
            }
        }
        var compiler = doc.GetProperty("compilerReceipt");
        using var compilerReport = Read(root, Text(compiler, "report"));
        var compiled = compilerReport.RootElement;
        Assert.AreEqual("RS775", Text(compiled, "runId"));
        Assert.AreEqual("succeeded", Text(compiled, "outcome"));
        Assert.AreEqual(1, compiled.GetProperty("attempt").GetInt32());
        Assert.AreEqual(0, compiled.GetProperty("boundaryViolations").GetArrayLength());
        var validation = compiled.GetProperty("validations")[0];
        Assert.AreEqual(Text(compiler, "validationId"), Text(validation, "Id"));
        Assert.AreEqual(0, validation.GetProperty("ExitCode").GetInt32());
        var compilerLines = Text(validation, "StandardOutput").Split('\n').Select(x => x.Trim()).ToArray();
        var coverage = doc.GetProperty("referenceCoverage");
        foreach (var row in coverage.GetProperty("rows").EnumerateArray())
        {
            var e = row.GetProperty("evidence");
            var expected = Text(row, "category") switch
            {
                "faraday-magnitude-inverse" => ("RS773","M16ExactFaradayGreenTests","ReplaySixIndependentExactMagnitudeAndInverseRows"),
                "nernst-potential" => ("RS774","M16FiniteNernstGreenTests","ReplayTenIndependentNernstReferencesWithSignedCorrections"),
                _ => throw new InvalidDataException("Unknown reference category")
            };
            Assert.AreEqual(expected.Item1, Text(e, "runId"));
            Assert.AreEqual(expected.Item2, Text(e, "testClass"));
            Assert.AreEqual(expected.Item3, Text(e, "method"));
            RequirePassed(e, Text(row, "id"));
        }
        var compilerCases = new List<string>();
        foreach (var row in coverage.GetProperty("refusalRows").EnumerateArray())
        {
            var e = row.GetProperty("evidence");
            var id = Text(row, "id");
            if (Text(row, "disposition") == "actual-compiler-admission")
            {
                Assert.AreEqual("RS775", Text(e, "runId"), id);
                Assert.AreEqual(Text(compiler, "validationId"), Text(e, "validationId"), id);
                Assert.AreEqual("CS1503", Text(e, "diagnostic"), id);
                var caseId = Text(e, "caseId");
                Assert.IsTrue(compilerLines.Contains("MATH-RS775-CASE|id=" + caseId + "|diagnostics=CS1503|PASS"), id);
                compilerCases.Add(caseId);
            }
            else RequirePassed(e, id);
        }
        Assert.AreEqual(3, compilerCases.Count);
        CollectionAssert.AreEquivalent(new[] { "fractional-electron-count", "nernst-temperature-interval" },
            compilerCases.Distinct(StringComparer.Ordinal).ToArray());
        Console.WriteLine("MATH-RS779-GREEN-RECEIPTS|runs=2|scientific=30,38|coreStandard=13,13|references=16|runtimeIdentities=23|typedIdentities=3|distinctCompilerCases=2|PASS");

        void RequirePassed(JsonElement e, string id)
        {
            var method = Text(e, "method");
            var run = Text(e, "runId");
            var retained = Text(e, "retainedInRun");
            Assert.AreEqual("RS774", retained, id);
            Assert.IsTrue(measured[run].Any(line => line.StartsWith("Passed " + method + " [", StringComparison.Ordinal)), id);
            Assert.IsTrue(measured[retained].Any(line => line.StartsWith("Passed " + method + " [", StringComparison.Ordinal)), id);
        }
    }

    [TestMethod]
    public void IndependentApiAndLiteralReplayAttestationsPreserveCorrectionLineage()
    {
        var root = FindRepository();
        var api = ReadSuccessfulTests(root, "RS777", [5]);
        var numerical = ReadSuccessfulTests(root, "RS778", [36], 2);
        string[] apiMarkers =
        [
            "MATH-RS777-DECLARATIONS|records=2|methodsPerRecord=7|PASS",
            "MATH-RS777-SHAPES|facades=2|namedMethods=3|resultProperties=10|statuses=10|coreRoster=81|scientificRoster=120|PASS",
            "MATH-RS777-DISPOSITION|types=6|documentedOnly=true|PASS",
            "MATH-RS777-BINDINGS|exactLaws=2|finiteLaws=1|PASS",
            "MATH-RS777-RETAINED-COMPILER|positive=7|negative=36|cases=37|assemblies=2|attestationOnly=true|PASS"
        ];
        foreach (var marker in apiMarkers)
        {
            Assert.IsTrue(api.Contains(marker), marker);
            Assert.IsTrue(numerical.Contains(marker), marker);
        }
        string[] literalMarkers =
        [
            "MATH-RS778-FARADAY|rows=6|forward=6|inverse=6|independentIntegerIdentity=true|PASS",
            "MATH-RS778-NERNST|rows=10|independentDecimalLog=true|prefactorReferenceOnly=true|toleranceVolts=1e-12|nearUnitySign=true|PASS",
            "MATH-RS778-FARADAY-REFUSALS|identities=7|nominalAndLawDistinct=true|zeroAdmission=true|PASS",
            "MATH-RS778-NERNST-DOMAIN|identities=10|metadataPreserved=true|nonpartial=true|PASS",
            "MATH-RS778-NERNST-NUMERICAL-REFUSALS|identities=6|primitive53=true|derived87=true|unityChecks=true|nonpartial=true|PASS",
            "MATH-RS778-PROVENANCE-COMPILER|literalMissingFields=6|typedIdentities=3|distinctCompilerCases=2|allFrozenIdentities=26|PASS"
        ];
        foreach (var marker in literalMarkers) Assert.IsTrue(numerical.Contains(marker), marker);
        Assert.AreEqual(6, numerical.Count(line => line.StartsWith("MATH-RS778-", StringComparison.Ordinal)));
        Console.WriteLine("MATH-RS779-INDEPENDENT-RECEIPTS|api=5|numericalProfile=36|numericalAttempt=2|firstPass=false|literalGroups=6|refusalIdentities=26|attestationOnly=true|PASS");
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
        Assert.AreEqual(27, pins.Count);
        Assert.AreEqual("f43681a7586de35215a1921ee79ac68ea873d84e", Text(doc, "sourceResultCommit"));
        Assert.AreEqual("2173e2757553295cb4570259e469e47d334922e6", Text(doc, "preGreenResultCommit"));
        CheckTree(Text(doc, "sourceResultCommit"), pins);
        CheckTree("HEAD", pins);
        var original = fixture.RootElement;
        var historical = original.GetProperty("sourceInventory").GetProperty("entries").EnumerateArray().ToDictionary(
            e => Text(e, "path"), e => Text(e, "gitBlobSha"), StringComparer.Ordinal);
        Assert.AreEqual(24, historical.Count);
        Assert.AreEqual("f0be53f5113bb5f592378b6b1d9c0ae085216893", Text(original, "sourceResultCommit"));
        CheckTree(Text(original, "sourceResultCommit"), historical);
        var retainedHistorical = historical.Where(p => p.Key != "tests/projects/dw.tools.math.scientific.tests/M16ElectrochemistryRedTests.cs")
            .ToDictionary(p => p.Key, p => p.Value, StringComparer.Ordinal);
        Assert.AreEqual(23, retainedHistorical.Count);
        CheckTree("HEAD", retainedHistorical);
        var independentPins = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["docs/discovery/qualification/m16-electrochemistry-api-disposition-rs776.json"] = "b9fe16daeb51cb1e6c49bd368aaf11d1c749b660",
            [".aura/workflow/reports/RS777/attempt-001.json"] = "16e57dcd5cacc566cefe24452f79d2162a782b43",
            [".workflow/runs/RS777/preparation-proof.json"] = "ff93b6b22bf42effd2b75178958fcad1363787bd",
            [".aura/workflow/reports/RS778/attempt-002.json"] = "8f988d596d45095d751a9bca100688eb36481cde",
            [".workflow/runs/RS778/preparation-proof.json"] = "ae451f57640a7b0efdc6acb156afadaf4d6a4561"
        };
        CheckTree("HEAD", independentPins);
        Assert.AreEqual("", Git(root, ["diff", "--exit-code", "HEAD", "--", ..pins.Keys.Concat(retainedHistorical.Keys).Concat(independentPins.Keys).Distinct(StringComparer.Ordinal)]).Trim());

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
        Assert.IsTrue(doc.GetProperty("entries").EnumerateArray().All(e => Text(e, "exposure") == "Documented" && !e.GetProperty("agentCallable").GetBoolean() && !e.GetProperty("brokerReady").GetBoolean()));
        Assert.IsFalse(doc.GetProperty("lawIdentityPolicy").GetProperty("qualifiedRegistryAdmission").GetBoolean());
        Console.WriteLine("MATH-RS779-GIT-DISCOVERY|ledgerPins=27|historicalPins=24|retainedHistorical=23|independentPins=5|currentDiscoveryPins=3|agentCallable=4|brokerReady=0|documentedLaws=3|PASS");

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

    private static string[] ReadSuccessfulTests(string root, string run, int[] expectedCounts, int attempt = 1)
    {
        using var receipt = Read(root, ".aura/workflow/reports/" + run + "/attempt-" + attempt.ToString("D3", System.Globalization.CultureInfo.InvariantCulture) + ".json");
        using var proof = Read(root, ".workflow/runs/" + run + "/preparation-proof.json");
        var report = receipt.RootElement;
        Assert.AreEqual(run, Text(report, "runId"));
        Assert.AreEqual(attempt, report.GetProperty("attempt").GetInt32(), run);
        Assert.AreEqual("succeeded", Text(report, "outcome"), run);
        Assert.AreEqual("0.1.82", Text(report.GetProperty("executor"), "toolVersion"), run);
        Assert.AreEqual(0, report.GetProperty("boundaryViolations").GetArrayLength(), run);
        Assert.AreEqual(4, proof.RootElement.GetProperty("rehearsedValidationCount").GetInt32(), run);
        var prior = report.GetProperty("priorInvocationFailures");
        bool corrected = attempt == 2;
        Assert.AreEqual(corrected, report.GetProperty("correctionMode").GetBoolean(), run);
        Assert.AreEqual(corrected ? 1 : 0, prior.GetProperty("count").GetInt32(), run);
        Assert.AreEqual(corrected ? 1 : 0, prior.GetProperty("allocatedAttemptFailureCount").GetInt32(), run);
        Assert.AreEqual(0, prior.GetProperty("preparationFailureCount").GetInt32(), run);
        Assert.AreEqual(!corrected, prior.GetProperty("firstPassSucceeded").GetBoolean(), run);
        if (corrected)
        {
            Assert.AreEqual("RS778", run);
            Assert.AreEqual(1, report.GetProperty("correctionSourceAttempt").GetInt32());
            var failure = prior.GetProperty("failures").EnumerateArray().Single();
            Assert.AreEqual("run-next-20261209T230605Z-e6d2e86f303279c3", Text(failure, "invocationId"));
            Assert.AreEqual("attempt-failed", Text(failure, "failureClassification"));
            Assert.AreEqual("validation math-rs778-independent-electrochemistry-numerical", Text(failure, "failureStage"));
            Assert.AreEqual(1, failure.GetProperty("attempt").GetInt32());
            Assert.AreEqual(0, failure.GetProperty("boundaryViolations").GetArrayLength());
        }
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
        throw new InvalidOperationException("The retained C03 electrochemistry disposition is required.");
    }
}
