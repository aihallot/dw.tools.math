using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Nodes;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

[TestClass]
public sealed class M16IndependentChemicalQuantitiesReferenceTests
{
    private const string LedgerPath = "docs/discovery/qualification/m16-chemical-quantities-api-disposition-rs749.json";
    private const string Original = "docs/planning/evidence/m16-chemical-quantities-reference-oracles-rs742.json";
    private const string Contract = "docs/planning/evidence/m16-finite-ph-contract-oracles-rs746.json";

    [TestMethod]
    public void EightKindIdentitiesAndThirtySevenPositiveRowsReconcileWithoutPromotion()
    {
        var root = FindRepository();
        using var ledger = Read(root, LedgerPath);
        using var original = Read(root, Original);
        using var contract = Read(root, Contract);
        var coverage = ledger.RootElement.GetProperty("referenceCoverage");
        var frozenKinds = original.RootElement.GetProperty("kinds").EnumerateArray().ToDictionary(x => Text(x, "id"), StringComparer.Ordinal);
        var kinds = coverage.GetProperty("kindRows").EnumerateArray().ToArray();
        Assert.AreEqual(8, frozenKinds.Count);
        Assert.AreEqual(8, kinds.Length);
        CollectionAssert.AreEquivalent(frozenKinds.Keys.ToArray(), kinds.Select(k => Text(k, "id")).ToArray());

        var one = ExactRational.One;
        var nominal = new Dictionary<string, (Type Type, Quantity Quantity, string Disposition)>(StringComparer.Ordinal)
        {
            ["mass"] = (typeof(Mass), new Mass(one).ToQuantity(), "reused-exact-nominal"),
            ["volume"] = (typeof(Volume), new Volume(one).ToQuantity(), "reused-exact-nominal"),
            ["amount-of-substance"] = (typeof(AmountOfSubstance), new AmountOfSubstance(one).ToQuantity(), "additive-exact-nominal"),
            ["molar-mass"] = (typeof(MolarMass), new MolarMass(one).ToQuantity(), "additive-exact-nominal"),
            ["amount-concentration"] = (typeof(AmountConcentration), new AmountConcentration(one).ToQuantity(), "additive-exact-nominal"),
            ["hydrogen-ion-activity"] = (typeof(HydrogenIonActivity), new HydrogenIonActivity(one).ToQuantity(), "additive-exact-nominal"),
            ["dimensionless-scalar"] = (typeof(DimensionlessScalar), new DimensionlessScalar(one).ToQuantity(), "reused-semantic-contrast")
        };
        foreach (var kind in kinds)
        {
            var id = Text(kind, "id");
            var frozen = frozenKinds[id];
            Assert.AreEqual(Text(frozen, "unit"), Text(kind, "unit"), id);
            Assert.IsTrue(JsonNode.DeepEquals(Node(frozen.GetProperty("dimension")), Node(kind.GetProperty("dimension"))), id);
            var d = frozen.GetProperty("dimension").EnumerateArray().Select(x => x.GetInt32()).ToArray();
            Assert.AreEqual(8, d.Length, id);
            var dimension = new DimensionVector(d[0], d[1], d[2], d[3], d[4], d[5], d[6], d[7]);
            if (id == "ph")
            {
                Assert.AreEqual(DimensionVector.Scalar, dimension);
                Assert.AreEqual(typeof(FinitePhResult64).FullName, Text(kind, "type"));
                Assert.AreEqual("finite-approximate-not-exact-nominal", Text(kind, "disposition"));
                Assert.IsNull(typeof(FinitePhResult64).GetProperty("BaseValue"));
                Assert.IsNull(typeof(FinitePhResult64).GetMethod("ToQuantity"));
            }
            else
            {
                var expected = nominal[id];
                Assert.AreEqual(expected.Type.FullName, Text(kind, "type"), id);
                Assert.AreEqual(expected.Disposition, Text(kind, "disposition"), id);
                Assert.AreEqual(dimension, expected.Quantity.Dimension, id);
            }
        }
        Assert.AreEqual(nominal["hydrogen-ion-activity"].Quantity, nominal["dimensionless-scalar"].Quantity);
        Assert.ThrowsExactly<ArgumentException>(() => HydrogenIonActivity.FromQuantity(
            nominal["dimensionless-scalar"].Quantity, "scalar", "verify"));
        Assert.ThrowsExactly<ArgumentException>(() => DimensionlessScalar.FromQuantity(
            nominal["hydrogen-ion-activity"].Quantity, "hydrogen-ion-activity", "verify"));

        var expectedRows = new List<string>();
        var o = original.RootElement;
        var c = contract.RootElement;
        Add(o.GetProperty("units"), "RS742", "unit");
        foreach (var family in o.GetProperty("relations").EnumerateArray())
            Add(family.GetProperty("rows"), "RS742", Text(family, "id"));
        Add(o.GetProperty("dilution").GetProperty("rows"), "RS742", "dilution");
        Add(o.GetProperty("ph").GetProperty("activityRows"), "RS742", "ph-activity");
        Add(o.GetProperty("ph").GetProperty("idealConcentrationRows"), "RS742", "ph-ideal-proxy");
        Add(c.GetProperty("activityRows"), "RS746", "ph-activity");
        Add(c.GetProperty("idealRows"), "RS746", "ph-ideal-proxy");
        var rows = coverage.GetProperty("rows").EnumerateArray().ToArray();
        Assert.AreEqual(37, expectedRows.Count);
        Assert.AreEqual(37, expectedRows.Distinct(StringComparer.Ordinal).Count());
        Assert.AreEqual(37, rows.Length);
        CollectionAssert.AreEquivalent(expectedRows.ToArray(), rows.Select(r => Key(Text(r, "corpus"), Text(r, "category"), Text(r, "id"))).ToArray());
        var counts = coverage.GetProperty("counts");
        foreach (var (name, count) in new (string, int)[]
        {
            ("kinds",8), ("positiveRows",37), ("existingCatalogueRows",4), ("exactTypedRows",12),
            ("finitePhRows",21), ("originalPositiveRows",25), ("additionalPositiveRows",12),
            ("originalRefusals",18), ("adjacentRangeRefusals",4)
        })
            Assert.AreEqual(count, counts.GetProperty(name).GetInt32(), name);
        Assert.AreEqual(4, rows.Count(r => Text(r, "category") == "unit"));
        Assert.AreEqual(12, rows.Count(r => Text(r, "category") is "mass-amount" or "amount-volume" or "dilution"));
        Assert.AreEqual(21, rows.Count(r => Text(r, "category") is "ph-activity" or "ph-ideal-proxy"));
        Console.WriteLine("MATH-RS752-REFERENCE-INVENTORY|kinds=8|nominal=7|finiteKind=1|positiveRows=37|catalogue=4|exact=12|finite=21|PASS");

        void Add(JsonElement group, string corpus, string category)
        {
            foreach (var row in group.EnumerateArray())
                expectedRows.Add(Key(corpus, category, Text(row, "id")));
        }
    }

    [TestMethod]
    public void EveryAttributedPositiveAndBoundaryMethodHasRetainedMeasuredEvidence()
    {
        var root = FindRepository();
        using var ledger = Read(root, LedgerPath);
        var doc = ledger.RootElement;
        var entries = doc.GetProperty("greenFocusedReceipts").EnumerateArray().ToArray();
        string[] expectedRuns = ["RS744", "RS745", "RS746", "RS747"];
        CollectionAssert.AreEqual(expectedRuns, entries.Select(e => Text(e, "runId")).ToArray());
        var counts = new Dictionary<string, int[]>(StringComparer.Ordinal)
        {
            ["RS742"] = [35, 7], ["RS744"] = [57, 30], ["RS745"] = [60, 35],
            ["RS746"] = [7], ["RS747"] = [63, 47], ["RS750"] = [5], ["RS751"] = [6]
        };
        var measured = new Dictionary<string, string[]>(StringComparer.Ordinal);
        foreach (var (run, expected) in counts)
            measured.Add(run, ReadSuccessfulTests(root, run, expected));
        foreach (var entry in entries)
        {
            var id = Text(entry, "runId");
            Assert.AreEqual(".aura/workflow/reports/" + id + "/attempt-001.json", Text(entry, "report"), id);
            Assert.AreEqual(".workflow/runs/" + id + "/preparation-proof.json", Text(entry, "preparationProof"), id);
            Assert.AreEqual(1, entry.GetProperty("attempt").GetInt32(), id);
            Assert.IsTrue(entry.GetProperty("firstPassSucceeded").GetBoolean(), id);
            Assert.AreEqual(0, entry.GetProperty("priorInvocationFailureCount").GetInt32(), id);
            Assert.AreEqual(4, entry.GetProperty("structuralChecks").GetInt32(), id);
            using var report = Read(root, Text(entry, "report"));
            var actual = report.RootElement.GetProperty("validations").EnumerateArray().ToArray();
            var advertised = entry.GetProperty("focused").EnumerateArray().ToArray();
            Assert.AreEqual(actual.Length, advertised.Length, id);
            for (int i = 0; i < actual.Length; i++)
            {
                Assert.AreEqual(Text(actual[i], "Id"), Text(advertised[i], "id"), id);
                Assert.AreEqual(counts[id][i], advertised[i].GetProperty("total").GetInt32(), id);
                Assert.AreEqual(counts[id][i], advertised[i].GetProperty("passed").GetInt32(), id);
                Assert.AreEqual(0, advertised[i].GetProperty("exitCode").GetInt32(), id);
            }
        }

        // Preserve the actual corrected RED attempt; never turn its first-pass failure into success.
        using var red = Read(root, ".aura/workflow/reports/RS741/attempt-002.json");
        var r = red.RootElement;
        Assert.AreEqual("RS741", Text(r, "runId"));
        Assert.AreEqual(2, r.GetProperty("attempt").GetInt32());
        Assert.AreEqual("succeeded", Text(r, "outcome"));
        Assert.IsTrue(r.GetProperty("correctionMode").GetBoolean());
        Assert.AreEqual(1, r.GetProperty("priorInvocationFailures").GetProperty("count").GetInt32());
        Assert.IsFalse(r.GetProperty("priorInvocationFailures").GetProperty("firstPassSucceeded").GetBoolean());
        Assert.AreEqual(0, r.GetProperty("boundaryViolations").GetArrayLength());

        var coverage = doc.GetProperty("referenceCoverage");
        var rows = coverage.GetProperty("rows").EnumerateArray().ToArray();
        foreach (var row in rows)
        {
            var id = Text(row, "id");
            var e = row.GetProperty("evidence");
            var category = Text(row, "category");
            var expected = category switch
            {
                "unit" => ("RS742", "M16ChemicalQuantitiesReferenceRedTests", "ObserveFourFrozenUnitRowsAgainstExistingCatalogues"),
                "mass-amount" => ("RS744", "M16ExactMolarRelationsGreenTests", "FourFrozenMassAmountRowsExerciseTheActualThreeDirections"),
                "amount-volume" => ("RS745", "M16ExactSolutionRelationsGreenTests", "FourFrozenAmountVolumeRowsExerciseAllUniqueDirections"),
                "dilution" => ("RS745", "M16ExactSolutionRelationsGreenTests", "FourFrozenDilutionRowsConserveAmountWithSuppliedVolumes"),
                "ph-activity" => ("RS747", "M16FinitePhGreenTests", "AllThirteenFrozenDirectRowsExerciseTheActualActivityPath"),
                "ph-ideal-proxy" => ("RS747", "M16FinitePhGreenTests", "AllEightFrozenProxyRowsExerciseTheActualIdealConcentrationPath"),
                _ => throw new InvalidDataException("Unknown category " + category)
            };
            Assert.AreEqual(expected.Item1, Text(e, "runId"), id);
            Assert.AreEqual(expected.Item2, Text(e, "testClass"), id);
            Assert.AreEqual(expected.Item3, Text(e, "method"), id);
            RequirePassed(e, id);
        }
        foreach (var kind in coverage.GetProperty("kindRows").EnumerateArray())
        {
            RequirePassed(kind.GetProperty("evidence"), Text(kind, "id"));
            RequirePassed(kind.GetProperty("frozenDimensionEvidence"), Text(kind, "id"));
        }
        foreach (var refusal in coverage.GetProperty("refusalRows").EnumerateArray())
            RequirePassed(refusal.GetProperty("evidence"), Text(refusal, "id"));
        foreach (var boundary in coverage.GetProperty("additionalMeasuredBoundaries").EnumerateArray())
            RequirePassed(boundary.GetProperty("evidence"), Text(boundary, "id"));
        Console.WriteLine("MATH-RS752-RECEIPTS|greenRuns=4|positiveRows=37|kinds=8|refusals=22|verifyRuns=2|rs741FirstPass=false|PASS");

        void RequirePassed(JsonElement e, string id)
        {
            var method = Text(e, "method");
            var run = Text(e, "runId");
            var retained = Text(e, "retainedInRun");
            Assert.AreEqual("RS747", retained, id);
            Assert.IsTrue(measured[run].Any(x => x.StartsWith("Passed " + method + " [", StringComparison.Ordinal)), id);
            Assert.IsTrue(measured[retained].Any(x => x.StartsWith("Passed " + method + " [", StringComparison.Ordinal)), id);
        }
    }

    [TestMethod]
    public void EveryFrozenRefusalIdentityHasAnIndependentRuntimeMarker()
    {
        var root = FindRepository();
        using var ledger = Read(root, LedgerPath);
        using var original = Read(root, Original);
        using var contract = Read(root, Contract);
        var expected = original.RootElement.GetProperty("expectedRefusals").EnumerateArray()
            .Select(r => Key("RS742", Text(r, "model"), Text(r, "id")))
            .Concat(contract.RootElement.GetProperty("rangeRefusals").EnumerateArray()
                .Select(r => Key("RS746", Text(r, "model"), Text(r, "id")))).ToArray();
        var rows = ledger.RootElement.GetProperty("referenceCoverage").GetProperty("refusalRows").EnumerateArray().ToArray();
        Assert.AreEqual(22, expected.Length);
        Assert.AreEqual(22, expected.Distinct(StringComparer.Ordinal).Count());
        Assert.AreEqual(22, rows.Length);
        CollectionAssert.AreEquivalent(expected, rows.Select(r => Key(Text(r, "corpus"), Text(r, "model"), Text(r, "id"))).ToArray());
        var lines = ReadSuccessfulTests(root, "RS751", [6]);
        var markers = lines.Where(x => x.StartsWith("MATH-RS751-ORIGINAL-REFUSAL|", StringComparison.Ordinal) ||
            x.StartsWith("MATH-RS751-ADJACENT-REFUSAL|", StringComparison.Ordinal)).ToArray();
        var expectedMarkers = rows.Select(r => "MATH-RS751-" + (Text(r, "corpus") == "RS742" ? "ORIGINAL" : "ADJACENT") +
            "-REFUSAL|id=" + Text(r, "id") + "|PASS").ToArray();
        CollectionAssert.AreEquivalent(expectedMarkers, markers);
        Assert.AreEqual(18, markers.Count(x => x.StartsWith("MATH-RS751-ORIGINAL-", StringComparison.Ordinal)));
        Assert.AreEqual(4, markers.Count(x => x.StartsWith("MATH-RS751-ADJACENT-", StringComparison.Ordinal)));
        Assert.IsTrue(lines.Contains("MATH-RS751-EXACT-REFUSALS|contracts=13|literalShrinkingPair=1/1000,1/2000|declarationsExplicit=true|PASS"));
        Assert.IsTrue(lines.Contains("MATH-RS751-BOUNDARIES|adjacent=4|resource=true|primitiveAndDerivedConversion=true|cancelledNonpartial=true|PASS"));
        var shrinking = rows.Single(r => Text(r, "id") == "dilution-shrinking-volume");
        Assert.AreEqual("actual-equivalent-domain-witness", Text(shrinking, "disposition"));
        // The original ledger remains immutable; the independent literal replay is new evidence,
        // not an edit that retroactively changes the original GREEN witness.
        Console.WriteLine("MATH-RS752-REFUSAL-RECONCILIATION|original=18|adjacent=4|literalShrinkingPair=true|immutableGreen=true|PASS");
    }

    [TestMethod]
    public void HistoricalGitPinsAndReadOnlyDiscoveryArePreserved()
    {
        var root = FindRepository();
        using var ledger = Read(root, LedgerPath);
        using var original = Read(root, Original);
        using var contract = Read(root, Contract);
        var doc = ledger.RootElement;
        var pins = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var entry in doc.GetProperty("entries").EnumerateArray()) Pin(Text(entry, "source"), Text(entry, "sourceGitBlob"));
        foreach (var entry in doc.GetProperty("internalSource").EnumerateArray()) Pin(Text(entry, "path"), Text(entry, "sourceGitBlob"));
        var delta = doc.GetProperty("testSourceDelta");
        foreach (var entry in delta.GetProperty("added").EnumerateArray().Concat(delta.GetProperty("modified").EnumerateArray()))
            Pin(Text(entry, "path"), Text(entry, "sourceGitBlob"));
        foreach (var law in doc.GetProperty("laws").EnumerateArray()) Pin(Text(law, "source"), Text(law, "sourceGitBlob"));
        foreach (var entry in doc.GetProperty("referenceOracles").EnumerateArray()) Pin(Text(entry, "path"), Text(entry, "sourceGitBlob"));
        foreach (var receipt in doc.GetProperty("greenFocusedReceipts").EnumerateArray().Append(doc.GetProperty("compilerReceipt")))
        {
            Pin(Text(receipt, "report"), Text(receipt, "reportGitBlob"));
            Pin(Text(receipt, "preparationProof"), Text(receipt, "preparationProofGitBlob"));
        }
        foreach (var entry in doc.GetProperty("retainedDiscovery").EnumerateArray()) Pin(Text(entry, "path"), Text(entry, "gitBlobSha"));
        Assert.AreEqual(43, pins.Count);
        Assert.AreEqual("97c4906590b57da0fb790b2ce06f1cf99170de4d", Text(doc, "sourceResultCommit"));
        Assert.AreEqual("dc6ff4acdd60bd7b3739dc0259b2c3613a526954", Text(doc, "preGreenResultCommit"));
        CheckTree(Text(doc, "sourceResultCommit"), pins);

        var originalPins = original.RootElement.GetProperty("sourceInventory").GetProperty("entries").EnumerateArray().ToDictionary(
            e => Text(e, "path"), e => Text(e, "gitBlobSha"), StringComparer.Ordinal);
        var contractPins = contract.RootElement.GetProperty("sourcePins").EnumerateArray().ToDictionary(
            e => Text(e, "path"), e => Text(e, "blobSha"), StringComparer.Ordinal);
        Assert.AreEqual(17, originalPins.Count);
        Assert.AreEqual(7, contractPins.Count);
        Assert.AreEqual("1d5864e5febcf593e5503c86203971fac3bae842", Text(original.RootElement, "sourceResultCommit"));
        Assert.AreEqual("c552c071cfe54d7ada125e24b230d7c8aad615f7", Text(contract.RootElement, "sourceResultCommit"));
        CheckTree(Text(original.RootElement, "sourceResultCommit"), originalPins);
        CheckTree(Text(contract.RootElement, "sourceResultCommit"), contractPins);

        var discovery = doc.GetProperty("retainedDiscovery").EnumerateArray().ToArray();
        Assert.AreEqual(3, discovery.Length);
        foreach (var entry in discovery)
        {
            var path = Text(entry, "path");
            var actual = Git(root, "rev-parse", "HEAD:" + path).Trim();
            Assert.AreEqual(Text(entry, "gitBlobSha"), actual, path);
            Assert.AreEqual(Text(entry, "gitBlobSha"), Git(root, "rev-parse", Text(entry, "baselineCommit") + ":" + path).Trim(), path);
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
        Console.WriteLine("MATH-RS752-GIT-DISCOVERY|ledgerPins=43|originalPins=17|contractPins=7|currentDiscoveryPins=3|agentCallable=4|brokerReady=0|documentedLaws=9|PASS");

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

    private static string Key(string corpus, string category, string id) => string.Join("|", corpus, category, id);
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
        throw new InvalidOperationException("The retained C01 chemical disposition is required.");
    }
}
