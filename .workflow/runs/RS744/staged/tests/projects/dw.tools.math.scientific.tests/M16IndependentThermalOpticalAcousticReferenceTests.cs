using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

[TestClass]
public sealed class M16IndependentThermalOpticalAcousticReferenceTests
{
    private const string LedgerPath = "docs/discovery/qualification/m16-thermal-optical-acoustic-api-disposition-rs734.json";
    private const string GreenPath = "docs/planning/evidence/m16-thermal-optical-acoustic-green-coverage-rs732.json";
    private const string OraclePath = "docs/planning/evidence/m16-thermal-optical-acoustic-reference-oracles-rs721.json";
    private const string SnellPath = "docs/planning/evidence/m16-snell-numerical-contract-oracles-rs728.json";
    private const string LevelPath = "docs/planning/evidence/m16-sound-intensity-level-contract-oracles-rs730.json";

    [TestMethod]
    public void FinalReferenceAndKindDispositionHasExactlyThePermittedMeasuredResolutions()
    {
        var root = FindRepository();
        using var ledger = Read(root, LedgerPath);
        using var originalLedger = Read(root, GreenPath);
        using var oracle = Read(root, OraclePath);
        using var snell = Read(root, SnellPath);
        using var level = Read(root, LevelPath);
        var coverage = ledger.RootElement.GetProperty("referenceCoverage");
        var original = oracle.RootElement;
        var expected = new List<string>();
        foreach (var group in original.GetProperty("relations").EnumerateArray().Concat(
            new[] { "temperature", "calorimetry", "firstLaw", "mediumIndex", "lens", "refraction", "soundLevel" }
                .Select(original.GetProperty)))
        {
            var model = Text(group, "id");
            var category = model is "snell" or "sound-level" ? "finite" : "exact";
            AddRows(group.GetProperty("rows"), "RS721", category, model, EvidenceRun(model));
        }
        foreach (var row in original.GetProperty("expectedRefusals").EnumerateArray())
            expected.Add(Key("RS721", "refusal", Text(row, "model"), Text(row, "id"), "RS732"));
        AddRows(snell.RootElement.GetProperty("conditioningRows"), "RS728", "conditioning", "snell", "RS729");
        AddRows(snell.RootElement.GetProperty("inverseRows"), "RS728", "isolated-inverse", "snell", "RS728");
        AddRows(level.RootElement.GetProperty("forwardRows"), "RS730", "forward", "sound-level", "RS731");
        AddRows(level.RootElement.GetProperty("inverseRows"), "RS730", "inverse", "sound-level", "RS731");

        var rows = coverage.GetProperty("rows").EnumerateArray().ToArray();
        var actual = rows.Select(row => Key(Text(row, "corpus"), Text(row, "category"),
            Text(row, "model"), Text(row, "id"), Text(row, "evidenceRun"))).ToArray();
        Assert.AreEqual(105, expected.Count);
        Assert.AreEqual(105, expected.Distinct(StringComparer.Ordinal).Count());
        Assert.AreEqual(105, actual.Length);
        Assert.AreEqual(105, actual.Distinct(StringComparer.Ordinal).Count());
        CollectionAssert.AreEquivalent(expected.ToArray(), actual);
        foreach (var (name, corpus, category, count) in new (string, string, string, int)[]
        {
            ("exact", "RS721", "exact", 34), ("finite", "RS721", "finite", 10), ("refusals", "RS721", "refusal", 27),
            ("snellConditioning", "RS728", "conditioning", 10), ("snellIsolatedInverse", "RS728", "isolated-inverse", 5),
            ("soundForward", "RS730", "forward", 10), ("soundInverse", "RS730", "inverse", 9)
        })
        {
            Assert.AreEqual(count, rows.Count(r => Text(r, "corpus") == corpus && Text(r, "category") == category), name);
            Assert.AreEqual(count, coverage.GetProperty("counts").GetProperty(name).GetInt32(), name);
        }
        Assert.IsTrue(JsonNode.DeepEquals(Node(originalLedger.RootElement.GetProperty("counts")), Node(coverage.GetProperty("counts"))));

        // Preserve the immutable source ledger except its explicitly documented resolution fields.
        var oldRows = originalLedger.RootElement.GetProperty("referenceRows").EnumerateArray()
            .ToDictionary(RowIdentity, StringComparer.Ordinal);
        Assert.AreEqual(105, oldRows.Count);
        string[] nominalRefusals = ["ordinary-below-zero", "negative-specific-capacity", "negative-endpoint",
            "negative-average-power", "negative-intensity-log"];
        int bridges = 0, refusals = 0;
        foreach (var row in rows)
        {
            var id = Text(row, "id");
            Assert.IsTrue(oldRows.TryGetValue(RowIdentity(row), out var old), id);
            var expectedRow = Node(old).AsObject();
            if (Text(row, "category") == "refusal")
            {
                refusals++;
                expectedRow["evidenceRun"] = "RS732";
                expectedRow["validationIndex"] = 1;
                expectedRow["disposition"] = nominalRefusals.Contains(id, StringComparer.Ordinal)
                    ? "measured-nominal-or-tagged-admission" : "measured-actual-law-refusal";
            }
            else if (Text(row, "model") == "temperature-conversion")
            {
                bridges++;
                expectedRow["disposition"] = "measured-catalogue-and-tagged-nominal-bridge";
                expectedRow["additionalEvidence"] = new JsonObject
                {
                    ["runId"] = "RS732", ["validationIndex"] = 0,
                    ["method"] = "AllSixFrozenTemperatureRowsTraverseTheExplicitTaggedNominalKelvinBridge"
                };
            }
            Assert.IsTrue(JsonNode.DeepEquals(expectedRow, Node(row)), id);
        }
        Assert.AreEqual(6, bridges);
        Assert.AreEqual(27, refusals);
        Assert.AreEqual(5, rows.Count(r => Text(r, "disposition") == "measured-nominal-or-tagged-admission"));
        Assert.AreEqual(22, rows.Count(r => Text(r, "disposition") == "measured-actual-law-refusal"));
        Assert.AreEqual(5, rows.Count(r => Text(r, "disposition") == "substrate-only" && Text(r, "category") == "isolated-inverse"));

        var frozenKinds = original.GetProperty("kinds").EnumerateArray().ToDictionary(x => Text(x, "id"), StringComparer.Ordinal);
        var oldKinds = originalLedger.RootElement.GetProperty("kindRows").EnumerateArray().ToDictionary(x => Text(x, "id"), StringComparer.Ordinal);
        var kinds = coverage.GetProperty("kindRows").EnumerateArray().ToArray();
        Assert.AreEqual(23, kinds.Length);
        Assert.AreEqual(23, frozenKinds.Count);
        Assert.AreEqual(23, oldKinds.Count);
        CollectionAssert.AreEquivalent(frozenKinds.Keys.ToArray(), kinds.Select(k => Text(k, "id")).ToArray());
        Assert.AreEqual(23, coverage.GetProperty("counts").GetProperty("kinds").GetInt32());
        foreach (var kind in kinds)
        {
            var id = Text(kind, "id");
            var expectedKind = Node(oldKinds[id]).AsObject();
            if (id != "sound-intensity-level")
                expectedKind["evidence"] = "RS732";
            Assert.IsTrue(JsonNode.DeepEquals(expectedKind, Node(kind)), id);
            Assert.IsTrue(JsonNode.DeepEquals(Node(frozenKinds[id].GetProperty("dimension")), Node(kind.GetProperty("dimension"))), id);
            Assert.AreEqual(id == "sound-intensity-level" ? "approximate-referenced-result-only" : "exact-nominal",
                Text(kind, "disposition"), id);
        }
        Console.WriteLine("MATH-RS737-FINAL-REFERENCE|rows=105|kinds=23|bridges=6|refusals=27|substrateOnly=5|PASS");

        void AddRows(JsonElement group, string corpus, string category, string model, string run)
        {
            foreach (var row in group.EnumerateArray())
                expected.Add(Key(corpus, category, model, Text(row, "id"), run));
        }
    }

    [TestMethod]
    public void TenGreenReceiptsAndEveryAttributedMethodRemainMeasured()
    {
        var root = FindRepository();
        using var ledger = Read(root, LedgerPath);
        var entries = ledger.RootElement.GetProperty("greenFocusedReceipts").EnumerateArray().ToArray();
        string[] expectedRuns = ["RS723", "RS724", "RS725", "RS726", "RS727", "RS728", "RS729", "RS730", "RS731", "RS732"];
        CollectionAssert.AreEqual(expectedRuns, entries.Select(e => Text(e, "runId")).ToArray());
        var counts = new Dictionary<string, int[]>(StringComparer.Ordinal)
        {
            ["RS723"] = [51, 17], ["RS724"] = [54, 21], ["RS725"] = [57, 26], ["RS726"] = [60, 31],
            ["RS727"] = [63, 35], ["RS728"] = [5], ["RS729"] = [47], ["RS730"] = [5], ["RS731"] = [61], ["RS732"] = [2, 3]
        };
        var passed = new Dictionary<string, string[][]>(StringComparer.Ordinal);
        foreach (var entry in entries)
        {
            var id = Text(entry, "runId");
            var attempt = id == "RS729" ? 2 : 1;
            var expectedReport = ".aura/workflow/reports/" + id + "/attempt-" + attempt.ToString("D3") + ".json";
            var expectedProof = ".workflow/runs/" + id + "/preparation-proof.json";
            Assert.AreEqual(expectedReport, Text(entry, "report"), id);
            Assert.AreEqual(expectedProof, Text(entry, "preparationProof"), id);
            using var receipt = Read(root, expectedReport);
            using var proof = Read(root, expectedProof);
            var report = receipt.RootElement;
            Assert.AreEqual(id, Text(report, "runId"));
            Assert.AreEqual(attempt, report.GetProperty("attempt").GetInt32());
            Assert.AreEqual(attempt, entry.GetProperty("attempt").GetInt32());
            Assert.AreEqual("succeeded", Text(report, "outcome"));
            Assert.AreEqual("0.1.82", Text(report.GetProperty("executor"), "toolVersion"));
            Assert.AreEqual(0, report.GetProperty("boundaryViolations").GetArrayLength());
            Assert.AreEqual(4, proof.RootElement.GetProperty("rehearsedValidationCount").GetInt32());
            Assert.AreEqual(4, entry.GetProperty("structuralChecks").GetInt32());
            var history = report.GetProperty("priorInvocationFailures");
            Assert.AreEqual(attempt - 1, history.GetProperty("count").GetInt32());
            Assert.AreEqual(attempt == 1, history.GetProperty("firstPassSucceeded").GetBoolean());
            Assert.AreEqual(attempt == 1, entry.GetProperty("firstPassSucceeded").GetBoolean());
            Assert.AreEqual(attempt - 1, entry.GetProperty("priorInvocationFailureCount").GetInt32());
            if (id == "RS729")
            {
                Assert.IsTrue(report.GetProperty("correctionMode").GetBoolean());
                Assert.AreEqual(1, report.GetProperty("correctionSourceAttempt").GetInt32());
                var failure = history.GetProperty("failures").EnumerateArray().Single();
                Assert.AreEqual(1, failure.GetProperty("attempt").GetInt32());
                Assert.AreEqual("failed", Text(failure, "outcome"));
                Assert.IsTrue(failure.GetProperty("attemptAllocated").GetBoolean());
                Assert.IsTrue(Text(failure, "evidencePublicationReference").StartsWith("refs/heads/workflow/evidence/rs729/", StringComparison.Ordinal));
            }
            var measured = report.GetProperty("validations").EnumerateArray().ToArray();
            var advertised = entry.GetProperty("focused").EnumerateArray().ToArray();
            Assert.AreEqual(counts[id].Length, measured.Length, id);
            Assert.AreEqual(measured.Length, advertised.Length, id);
            var linesByValidation = new string[measured.Length][];
            for (int i = 0; i < measured.Length; i++)
            {
                int count = counts[id][i];
                Assert.AreEqual(Text(measured[i], "Id"), Text(advertised[i], "id"), id);
                Assert.AreEqual(0, measured[i].GetProperty("ExitCode").GetInt32(), id);
                Assert.AreEqual(0, advertised[i].GetProperty("exitCode").GetInt32(), id);
                Assert.AreEqual(count, advertised[i].GetProperty("total").GetInt32(), id);
                Assert.AreEqual(count, advertised[i].GetProperty("passed").GetInt32(), id);
                var lines = Text(measured[i], "StandardOutput").Split('\n').Select(x => x.Trim()).ToArray();
                Assert.IsTrue(lines.Contains("Total tests: " + count), id);
                Assert.IsTrue(lines.Contains("Passed: " + count), id);
                Assert.IsTrue(lines.Contains("Test Run Successful."), id);
                linesByValidation[i] = lines;
            }
            passed.Add(id, linesByValidation);
        }
        var rows = ledger.RootElement.GetProperty("referenceCoverage").GetProperty("rows").EnumerateArray().ToArray();
        Assert.AreEqual(105, rows.Length);
        int additional = 0;
        foreach (var row in rows)
        {
            RequirePassed(Text(row, "evidenceRun"), row.GetProperty("validationIndex").GetInt32(), Text(row, "method"), Text(row, "id"));
            if (row.TryGetProperty("additionalEvidence", out var extra))
            {
                additional++;
                RequirePassed(Text(extra, "runId"), extra.GetProperty("validationIndex").GetInt32(), Text(extra, "method"), Text(row, "id"));
            }
        }
        Assert.AreEqual(6, additional);
        RequirePassed("RS732", 0, "AllTwentyTwoExactKindsMatchFrozenDimensionsAndExplicitAdmission", "kind roster");
        Assert.IsTrue(passed["RS732"][1].Any(x => x == "MATH-RS732-REFUSALS|frozen=27|nominalOrTagged=5|actualLaw=22|PASS"));
        Console.WriteLine("MATH-RS737-RECEIPTS|greenRuns=10|attributedRows=105|extraBridges=6|rs729FirstPass=false|PASS");

        void RequirePassed(string run, int index, string method, string id)
        {
            Assert.IsTrue(passed[run][index].Any(x => x.StartsWith("Passed " + method + " [", StringComparison.Ordinal)), id);
        }
    }

    [TestMethod]
    public void ScopedGitPinsAndHistoricalDiscoveryRosterRemainExact()
    {
        var root = FindRepository();
        using var ledger = Read(root, LedgerPath);
        var doc = ledger.RootElement;
        var pins = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var entry in doc.GetProperty("entries").EnumerateArray()) Pin(Text(entry, "source"), Text(entry, "sourceGitBlob"));
        foreach (var entry in doc.GetProperty("internalSource").EnumerateArray()) Pin(Text(entry, "path"), Text(entry, "sourceGitBlob"));
        var delta = doc.GetProperty("testSourceDelta");
        foreach (var entry in delta.GetProperty("added").EnumerateArray().Concat(delta.GetProperty("modified").EnumerateArray())
            .Append(delta.GetProperty("compilerProbe")))
            Pin(Text(entry, "path"), Text(entry, "sourceGitBlob"));
        foreach (var law in doc.GetProperty("laws").EnumerateArray()) Pin(Text(law, "source"), Text(law, "sourceGitBlob"));
        foreach (var entry in doc.GetProperty("referenceOracles").EnumerateArray()) Pin(Text(entry, "path"), Text(entry, "sourceGitBlob"));
        var coverage = doc.GetProperty("referenceCoverage");
        Pin(Text(coverage, "sourceLedger"), Text(coverage, "sourceLedgerGitBlob"));
        foreach (var receipt in doc.GetProperty("greenFocusedReceipts").EnumerateArray().Append(doc.GetProperty("compilerReceipt")))
        {
            Pin(Text(receipt, "report"), Text(receipt, "reportGitBlob"));
            Pin(Text(receipt, "preparationProof"), Text(receipt, "preparationProofGitBlob"));
        }
        foreach (var entry in doc.GetProperty("retainedDiscovery").EnumerateArray()) Pin(Text(entry, "path"), Text(entry, "gitBlobSha"));
        Assert.AreEqual(79, pins.Count);

        // RS734 records the exact historical GREEN tree. Later additive slices legitimately
        // reconcile live roster tests; check every historical pin at its declared source commit,
        // not against mutable HEAD. The current Discovery identities remain independently pinned.
        var historicalCommit = Text(doc, "sourceResultCommit");
        Assert.AreEqual("7518f31058e7e0f52123469c5579decdfdda1169", historicalCommit);
        var tree = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var line in Git(root, "ls-tree", "-r", historicalCommit).Split('\n', StringSplitOptions.RemoveEmptyEntries))
        {
            var tab = line.IndexOf('\t');
            if (tab < 0) continue;
            var fields = line[..tab].Split(' ');
            if (fields.Length == 3 && fields[1] == "blob")
                tree.Add(line[(tab + 1)..].TrimEnd('\r'), fields[2]);
        }
        foreach (var (path, sha) in pins)
        {
            Assert.IsTrue(tree.TryGetValue(path, out var actual), path);
            Assert.AreEqual(sha, actual, path);
        }
        foreach (var entry in doc.GetProperty("retainedDiscovery").EnumerateArray())
        {
            var path = Text(entry, "path");
            var actual = Git(root, "rev-parse", "HEAD:" + path).Trim();
            Assert.AreEqual(Text(entry, "gitBlobSha"), actual, path);
        }
        using var manifest = Read(root, "docs/discovery/qualification/m8-discovery-manifest.json");
        using var bundled = Read(root, ".agents/skills/dw-tools-math/references/manifest.json");
        Assert.IsTrue(JsonNode.DeepEquals(Node(manifest.RootElement), Node(bundled.RootElement)));
        string[] expectedIds = ["math.quantity.exact-pipeline.evaluate", "math.replay.try-evaluate",
            "math.ir.canonical.encode", "math.ir.hash.semantic"];
        var capabilities = manifest.RootElement.GetProperty("capabilities").EnumerateArray().ToArray();
        CollectionAssert.AreEqual(expectedIds, capabilities.Select(c => Text(c, "capabilityId")).ToArray());
        CollectionAssert.AreEqual(expectedIds, doc.GetProperty("admittedCapabilityIds").EnumerateArray().Select(c => c.GetString()!).ToArray());
        Assert.IsTrue(capabilities.All(c => Text(c, "exposure") == "AgentCallable"));
        Assert.AreEqual(0, manifest.RootElement.GetProperty("brokerCandidateIds").GetArrayLength());
        Assert.AreEqual(0, doc.GetProperty("addedAgentCallable").GetInt32());
        Assert.AreEqual(0, doc.GetProperty("addedBrokerReady").GetInt32());
        Assert.IsFalse(doc.GetProperty("completeApiAccounting").GetBoolean());
        Assert.IsFalse(doc.GetProperty("publication").GetBoolean());
        Assert.IsTrue(doc.GetProperty("laws").EnumerateArray().All(l => Text(l, "exposure") == "Documented" &&
            !l.GetProperty("registryAdmission").GetBoolean()));
        Console.WriteLine("MATH-RS737-GIT-DISCOVERY|pins=79|historicalTree=true|currentDiscoveryPins=3|agentCallable=4|brokerReady=0|documentedLaws=28|PASS");

        void Pin(string path, string sha)
        {
            if (pins.TryGetValue(path, out var existing)) Assert.AreEqual(existing, sha, path);
            else pins.Add(path, sha);
        }
    }

    private static string EvidenceRun(string model) => model switch
    {
        "heat-capacity" or "sensible-heat" or "calorimetry" or "first-law-balance" or "temperature-conversion" => "RS723",
        "reversible-isothermal-entropy" => "RS724",
        "wave-speed" or "medium-index" => "RS725",
        "thin-lens" => "RS726",
        "acoustic-power-area" => "RS727",
        "snell" => "RS729",
        "sound-level" => "RS731",
        _ => throw new InvalidDataException("Unclassified reference model: " + model)
    };
    private static string Key(string corpus, string category, string model, string id, string run) =>
        string.Join("|", corpus, category, model, id, run);
    private static string RowIdentity(JsonElement row) => string.Join("|", Text(row, "corpus"), Text(row, "category"), Text(row, "model"), Text(row, "id"));
    private static string Text(JsonElement node, string key) => node.GetProperty(key).GetString()!;
    private static JsonNode Node(JsonElement node) => JsonNode.Parse(node.GetRawText())!;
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
            if (File.Exists(Path.Combine(directory.FullName, "global.json")) && File.Exists(Path.Combine(directory.FullName, LedgerPath)))
                return directory.FullName;
            directory = directory.Parent;
        }
        throw new InvalidOperationException("The retained C04 final disposition is required.");
    }
}
