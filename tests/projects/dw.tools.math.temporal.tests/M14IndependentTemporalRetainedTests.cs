using System.Diagnostics;
using System.Numerics;
using System.Text.Json;
using System.Text.Json.Nodes;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Temporal.Tests;

[TestClass]
public sealed class M14IndependentTemporalRetainedTests
{
    private const string DispositionPath = "docs/discovery/qualification/m14-temporal-api-disposition-rs807.json";
    private const string ManifestPath = "docs/discovery/qualification/m8-discovery-manifest.json";
    private const string BundlePath = ".agents/skills/dw-tools-math/references/manifest.json";
    private const string BindingsPath = "docs/discovery/qualification/m8-selected-clr-bindings.json";
    private const string Baseline = "1f8f549ce1c83174610b843316372cf32b4c7345";
    private static readonly string[] Ids = ["math.quantity.exact-pipeline.evaluate", "math.replay.try-evaluate",
        "math.ir.canonical.encode", "math.ir.hash.semantic"];
    private static readonly Dictionary<string, string> Pins = new(StringComparer.Ordinal)
    {
        ["docs/discovery/qualification/m14-temporal-api-disposition-rs807.json"] = "739e04868ec1df42263971fac289fcdcff5745c4",
        ["docs/discovery/qualification/m8-discovery-manifest.json"] = "065d492925b67b327b28f9a8dc22620351b46bfb",
        ["docs/discovery/qualification/m8-selected-clr-bindings.json"] = "37d3010858063d3b236f46ca48f5ec84dbe203f7",
        [".agents/skills/dw-tools-math/references/manifest.json"] = "c4a1b2b55a7f67c644efd314ff76c1ab24a8d717",
        ["docs/planning/evidence/m14-temporal-core-oracles-rs796.json"] = "b1c32454fb2d5ce43692c0162cd067d3c21b64ab",
        ["docs/planning/evidence/m14-temporal-core-limits-rs797.json"] = "15264d56dc2b7d0f5470b89d1fe9091df410d008",
        ["docs/planning/evidence/m14-temporal-green-coverage-rs807.json"] = "f024409a094b9e05a2b0895e21e33a84b7591727",
        [".aura/workflow/reports/RS808/attempt-001.json"] = "31df9e3efd9200dd45887124cfdf1da794a5e5f7",
        [".workflow/runs/RS808/preparation-proof.json"] = "0245a209d0084c694fb05ab4351f42ff31804d5c",
        [".aura/workflow/reports/RS809/attempt-001.json"] = "6c2859962da9e1f6f8cd73d52ae50bb464a85ed1",
        [".workflow/runs/RS809/preparation-proof.json"] = "bdd456799740a066baa299e4bf883ed4fca2bf76",
    };

    private static void Scalar(ExactRational actual, BigInteger n, BigInteger d)
    {
        Assert.AreEqual(n, actual.Numerator);
        Assert.AreEqual(d, actual.Denominator);
    }

    private static void Row(string id, Action check)
    {
        check();
        Console.WriteLine($"MATH-RS810-SUBSTRATE|id={id}|PASS");
    }

    [TestMethod]
    public void IndependentlyReplaySixRetainedSubstrateRows()
    {
        var limit = BigInteger.One << 2048;
        var edge = limit - BigInteger.One;
        Row("B01", () => Scalar(ExactRationalBudget.Add(new ExactRational(1, 3), new ExactRational(1, 6), 4096), 1, 2));
        Row("B02", () => Scalar(ExactRationalBudget.Multiply(new ExactRational(1, 3), new ExactRational(-1, 1), 4096), -1, 3));
        Row("B03", () => Assert.ThrowsExactly<ArithmeticException>(() =>
            ExactRationalBudget.Add(new ExactRational(BigInteger.One << 4096, BigInteger.One), ExactRational.Zero, 4096)));
        Row("B04", () => Assert.ThrowsExactly<ArithmeticException>(() =>
            ExactRationalBudget.Add(new ExactRational(edge, edge - 2), new ExactRational(edge, edge - 4), 4096)));
        Row("B05", () =>
        {
            var result = ExactRationalBudget.Add(new ExactRational(edge, BigInteger.One), ExactRational.One, 4096);
            Scalar(result, limit, BigInteger.One);
            Assert.AreEqual(2049L, result.Numerator.GetBitLength());
            Assert.ThrowsExactly<ArithmeticException>(() => new SignedElapsedDuration(result));
            Assert.ThrowsExactly<ArithmeticException>(() => new SignedElapsedDuration(new ExactRational(edge, BigInteger.One)).Add(new SignedElapsedDuration(ExactRational.One)));
        });
        Row("B06", () => Assert.IsTrue(new ExactRational(1, 3).CompareTo(new ExactRational(1, 2)) < 0));
    }

    [TestMethod]
    public void DurableRuntimeAndCompilerRowsRemainDisjointAndCompleteWithSubstrate()
    {
        var root = FindRepository();
        using var ledger = Read(root, "docs/planning/evidence/m14-temporal-green-coverage-rs807.json");
        using var original = Read(root, "docs/planning/evidence/m14-temporal-core-oracles-rs796.json");
        using var supplemental = Read(root, "docs/planning/evidence/m14-temporal-core-limits-rs797.json");
        using var runtime = Read(root, ".aura/workflow/reports/RS808/attempt-001.json");
        using var compiler = Read(root, ".aura/workflow/reports/RS809/attempt-001.json");
        using var runtimeProof = Read(root, ".workflow/runs/RS808/preparation-proof.json");
        using var compilerProof = Read(root, ".workflow/runs/RS809/preparation-proof.json");
        string[] frozen = original.RootElement.GetProperty("rows").EnumerateArray().Concat(supplemental.RootElement.GetProperty("rows").EnumerateArray()).Select(e => Text(e, "id")).ToArray();
        var rows = ledger.RootElement.GetProperty("rows").EnumerateArray().ToArray();
        Assert.AreEqual(71, frozen.Length);
        Assert.AreEqual(71, frozen.Distinct(StringComparer.Ordinal).Count());
        CollectionAssert.AreEqual(frozen, rows.Select(e => Text(e, "id")).ToArray());
        var runtimeLines = SuccessfulOutput(runtime.RootElement, "RS808", 1, 0, "math-rs808-independent-temporal-runtime-references");
        var apiLines = SuccessfulOutput(compiler.RootElement, "RS809", 2, 0, "math-rs809-independent-temporal-compiled-members");
        var compilerLines = SuccessfulOutput(compiler.RootElement, "RS809", 2, 1, "math-rs809-retained-actual-temporal-compiler-refusals");
        foreach (var proof in new[] { runtimeProof.RootElement, compilerProof.RootElement })
        {
            Assert.IsTrue(proof.GetProperty("payloadCompiled").GetBoolean());
            Assert.AreEqual(4, proof.GetProperty("rehearsedValidationCount").GetInt32());
        }
        var runtimeIds = rows.Where(e => Text(e, "mode") is not ("compiled-refusal" or "retained-substrate")).Select(e => Text(e, "id")).ToArray();
        Assert.AreEqual(61, runtimeIds.Length);
        CollectionAssert.AreEquivalent(runtimeIds.Select(id => "MATH-RS808-ORACLE|id=" + id + "|PASS").ToArray(),
            runtimeLines.Where(x => x.StartsWith("MATH-RS808-ORACLE|", StringComparison.Ordinal)).ToArray());
        CollectionAssert.AreEquivalent(new[] { "I07", "C05", "C08", "L07" },
            rows.Where(e => Text(e, "mode") == "compiled-refusal").Select(e => Text(e, "id")).ToArray());
        foreach (var marker in new[]
        {
            "local-civil-to-instant|diagnostics=CS0029", "calendar-month-to-elapsed|diagnostics=CS0029",
            "age-without-leap-policy|diagnostics=CS7036", "civil-day-to-elapsed|diagnostics=CS0029"
        })
            Assert.IsTrue(compilerLines.Contains("MATH-RS806-CASE|id=" + marker + "|PASS", StringComparer.Ordinal), marker);
        Assert.IsTrue(compilerLines.Any(x => x.StartsWith("MATH-RS806-TEMPORAL-COMPILER|positive=12|compileNegatives=37|actualAssemblies=3|sourceLocks=3|consumerLock=1|sourceUnchanged=true|", StringComparison.Ordinal) && x.EndsWith("|PASS", StringComparison.Ordinal)));
        Assert.AreEqual(14, apiLines.Count(x => x.StartsWith("MATH-RS809-API|", StringComparison.Ordinal) && x.EndsWith("|PASS", StringComparison.Ordinal)));
        Assert.IsTrue(apiLines.Contains("MATH-RS809-DISPOSITION|types=14|documentedOnly=true|PASS", StringComparer.Ordinal));
        CollectionAssert.AreEquivalent(new[] { "B01", "B02", "B03", "B04", "B05", "B06" },
            rows.Where(e => Text(e, "mode") == "retained-substrate").Select(e => Text(e, "id")).ToArray());
        Console.WriteLine("MATH-RS810-RECEIPTS|runtimeRows=61|compilerRows=4|substrateRoster=6|total=71|apiTypes=14|attestationOnly=true|PASS");
    }

    [TestMethod]
    public void ReadOnlyDiscoveryParityAndHistoricalPinsArePreserved()
    {
        var root = FindRepository();
        foreach (var (path, sha) in Pins)
            Assert.AreEqual(sha, Git(root, "rev-parse", "HEAD:" + path).Trim(), path);
        Assert.AreEqual("", Git(root, ["diff", "--exit-code", "HEAD", "--", .. Pins.Keys]).Trim());
        foreach (var path in new[] { ManifestPath, BundlePath, BindingsPath })
            Assert.AreEqual(Pins[path], Git(root, "rev-parse", Baseline + ":" + path).Trim(), path);
        using var manifest = Read(root, ManifestPath);
        using var selected = Read(root, BindingsPath);
        using var disposition = Read(root, DispositionPath);
        Assert.IsTrue(JsonNode.DeepEquals(JsonNode.Parse(File.ReadAllText(Path.Combine(root, ManifestPath))),
            JsonNode.Parse(File.ReadAllText(Path.Combine(root, BundlePath)))));
        var capabilities = manifest.RootElement.GetProperty("capabilities").EnumerateArray().ToArray();
        var bindings = selected.RootElement.GetProperty("bindings").EnumerateArray().ToArray();
        CollectionAssert.AreEqual(Ids, capabilities.Select(e => Text(e, "capabilityId")).ToArray());
        CollectionAssert.AreEqual(Ids, bindings.Select(e => Text(e, "capabilityId")).ToArray());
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
        var doc = disposition.RootElement;
        var entries = doc.GetProperty("entries").EnumerateArray().ToArray();
        Assert.AreEqual(14, entries.Length);
        foreach (var entry in entries)
        {
            Assert.AreEqual("Documented", Text(entry, "exposure"));
            Assert.IsFalse(entry.GetProperty("agentCallable").GetBoolean());
            Assert.IsFalse(entry.GetProperty("brokerReady").GetBoolean());
            var path = Text(entry, "source");
            var sha = Text(entry, "sourceGitBlob");
            Assert.AreEqual(sha, Git(root, "rev-parse", Text(doc, "sourceResultCommit") + ":" + path).Trim(), path);
            // Preserve historical source pins; require the exact delivered additive C01 source.
            if (path == "src/projects/dw.tools.math.temporal/GregorianCalendarOperations.cs")
            {
                Assert.AreEqual("da40b17c731e09dbc358bbeeeaef51772e140349", sha, path);
                Assert.AreEqual("0a022d3b365a000b590def29c4471e0d11d7ad4b", Git(root, "rev-parse", "HEAD:" + path).Trim(), path);
                Assert.AreEqual("", Git(root, "diff", "--exit-code", "HEAD", "--", path).Trim());
            }
            else
            {
                Assert.AreEqual(sha, Git(root, "rev-parse", "HEAD:" + path).Trim(), path);
            }
        }
        Assert.AreEqual(0, doc.GetProperty("addedAgentCallable").GetArrayLength());
        Assert.AreEqual(0, doc.GetProperty("addedBrokerReady").GetArrayLength());
        Assert.IsFalse(doc.GetProperty("completeApiAccounting").GetBoolean());
        Assert.IsFalse(doc.GetProperty("publication").GetBoolean());
        Console.WriteLine("MATH-RS810-DISCOVERY|documented=14|admitted=4|brokerReady=0|historicalPins=3|noAdmission=true|PASS");
    }

    private const string RepresentationDispositionPath = "docs/discovery/qualification/m14-temporal-representation-api-disposition-rs831.json";
    private static readonly Dictionary<string, string> RepresentationPins = new(StringComparer.Ordinal)
    {
        ["docs/planning/evidence/m14-temporal-representation-oracles.json"] = "421af7f75c73d38875b5171dbac426abee1b1019",
        ["docs/planning/evidence/m14-representation-green-coverage-rs831.json"] = "9c63bf85658c8456878d3975c3cf616595526728",
        ["docs/discovery/qualification/m14-temporal-representation-api-disposition-rs831.json"] = "0f42d5afc22b932bc63aa32137f613a23b4c8c43",
        [".aura/workflow/reports/RS832/attempt-001.json"] = "201ef07fd7967fda12601fede7e801add360aae0",
        [".workflow/runs/RS832/preparation-proof.json"] = "1db9d6370576b11d1d9c1723b84b3ac72320ea26",
        [".aura/workflow/reports/RS833/attempt-001.json"] = "52bd3220a662b90088e898f2ad8857d8453caf33",
        [".workflow/runs/RS833/preparation-proof.json"] = "6cfe5e55eee2d7c8b0284f44a16a2575c4184736",
        ["src/projects/dw.quantities/ExactRationalBudget.cs"] = "8cf5af610b4bc17ad2491de2d17a47085f4cbbb1",
        ["src/projects/dw.quantities/ExactDecimalFormatter.cs"] = "c059fecef9dc088d3fed0f3c4c17c65d16172b3a",
    };

    [TestMethod]
    public void RepresentationRuntimeAndActualCompilerReceiptsCoverExactlyTheFrozenCorpus()
    {
        var root = FindRepository();
        using var frozen = Read(root, "docs/planning/evidence/m14-temporal-representation-oracles.json");
        using var coverage = Read(root, "docs/planning/evidence/m14-representation-green-coverage-rs831.json");
        using var runtime = Read(root, ".aura/workflow/reports/RS832/attempt-001.json");
        using var compiler = Read(root, ".aura/workflow/reports/RS833/attempt-001.json");
        using var runtimeProof = Read(root, ".workflow/runs/RS832/preparation-proof.json");
        using var compilerProof = Read(root, ".workflow/runs/RS833/preparation-proof.json");
        var ids = frozen.RootElement.GetProperty("rows").EnumerateArray().Select(e => Text(e, "id")).ToArray();
        var rows = coverage.RootElement.GetProperty("rows").EnumerateArray().ToArray();
        Assert.AreEqual(76, ids.Length);
        Assert.AreEqual(76, ids.Distinct(StringComparer.Ordinal).Count());
        CollectionAssert.AreEqual(ids, rows.Select(e => Text(e, "id")).ToArray());
        var runtimeIds = rows.Where(e => Text(e, "mode") == "executed-runtime-reference").Select(e => Text(e, "id")).ToArray();
        var compilerIds = rows.Where(e => Text(e, "mode") is "actual-compiler-contract" or "actual-compiler-separation-deferred-C04").Select(e => Text(e, "id")).ToArray();
        Assert.AreEqual(66, runtimeIds.Length);
        CollectionAssert.AreEquivalent(new[] { "U09", "Q08", "K09", "O06", "E09", "E10", "J06", "N05", "N06", "X04" }, compilerIds);
        Assert.AreEqual(0, runtimeIds.Intersect(compilerIds, StringComparer.Ordinal).Count());
        CollectionAssert.AreEquivalent(ids, runtimeIds.Concat(compilerIds).ToArray());
        Assert.AreEqual("X04", Text(rows.Single(e => Text(e, "mode") == "actual-compiler-separation-deferred-C04"), "id"));

        var runtimeLines = SuccessfulOutput(runtime.RootElement, "RS832", 1, 0, "math-rs832-independent-representation-runtime-references");
        var apiLines = SuccessfulOutput(compiler.RootElement, "RS833", 2, 0, "math-rs833-independent-temporal-and-numeric-compiled-members");
        var compilerLines = SuccessfulOutput(compiler.RootElement, "RS833", 2, 1, "math-rs833-retained-actual-representation-compiler-contracts");
        Assert.IsTrue(runtimeProof.RootElement.GetProperty("payloadCompiled").GetBoolean());
        Assert.AreEqual(4, runtimeProof.RootElement.GetProperty("rehearsedValidationCount").GetInt32());
        Assert.IsTrue(compilerProof.RootElement.GetProperty("payloadCompiled").GetBoolean());
        Assert.AreEqual(5, compilerProof.RootElement.GetProperty("rehearsedValidationCount").GetInt32());
        CollectionAssert.AreEquivalent(runtimeIds.Select(id => "MATH-RS832-ORACLE|id=" + id + "|PASS").ToArray(),
            runtimeLines.Where(x => x.StartsWith("MATH-RS832-ORACLE|", StringComparison.Ordinal)).ToArray());
        CollectionAssert.AreEquivalent(compilerIds.Select(id => id == "X04"
            ? "MATH-RS830-ORACLE|id=X04|disposition=deferred-C04|separation=PASS"
            : "MATH-RS830-ORACLE|id=" + id + "|PASS").ToArray(),
            compilerLines.Where(x => x.StartsWith("MATH-RS830-ORACLE|", StringComparison.Ordinal)).ToArray());
        Assert.IsTrue(compilerLines.Any(x => x.StartsWith("MATH-RS830-BOUNDARY-GREEN-COMPILER|positive=51|compileNegatives=57|actualAssemblies=3|sourceLocks=3|consumerLock=1|sourceUnchanged=true|", StringComparison.Ordinal)
            && x.EndsWith("|PASS", StringComparison.Ordinal)));

        using var disposition = Read(root, RepresentationDispositionPath);
        var temporalNames = disposition.RootElement.GetProperty("entries").EnumerateArray()
            .Select(e => Text(e, "type").Split('.').Last()).ToArray();
        Assert.AreEqual(24, temporalNames.Length);
        var numericNames = new[] { "ExactRationalBudget", "ExactDecimalFormatter", "ExactInt64ScaleResult", "ExactInt64ScaleStatus", "DecimalRoundingMode" };
        var apiNames = apiLines.Where(x => x.StartsWith("MATH-RS833-API|type=", StringComparison.Ordinal) && x.EndsWith("|PASS", StringComparison.Ordinal))
            .Select(x => x.Split('|')[1]["type=".Length..]).ToArray();
        CollectionAssert.AreEquivalent(temporalNames.Concat(numericNames).ToArray(), apiNames);
        Assert.IsTrue(apiLines.Contains("MATH-RS833-NUMERIC-DELTA|addedPublicMembers=1|retainedTypes=5|internalHelper=true|PASS", StringComparer.Ordinal));
        Assert.IsTrue(apiLines.Contains("MATH-RS833-DISPOSITION|retainedTemporal=14|addedTemporal=10|totalTemporal=24|addedNumericMembers=1|documentedOnly=true|PASS", StringComparer.Ordinal));
        Console.WriteLine("MATH-RS834-RECEIPTS|runtimeRows=66|compilerRows=10|total=76|temporalTypes=24|numericTypes=5|attestationOnly=true|PASS");
    }

    [TestMethod]
    public void RepresentationDocumentedDispositionAndPinnedSourcesPreserveAdmission()
    {
        var root = FindRepository();
        foreach (var (path, sha) in RepresentationPins)
            Assert.AreEqual(sha, Git(root, "rev-parse", "HEAD:" + path).Trim(), path);
        Assert.AreEqual("", Git(root, ["diff", "--exit-code", "HEAD", "--", .. RepresentationPins.Keys]).Trim());
        using var disposition = Read(root, RepresentationDispositionPath);
        var doc = disposition.RootElement;
        var entries = doc.GetProperty("entries").EnumerateArray().ToArray();
        Assert.AreEqual(24, entries.Length);
        Assert.AreEqual(24, entries.Select(e => Text(e, "type")).Distinct(StringComparer.Ordinal).Count());
        foreach (var entry in entries)
        {
            Assert.AreEqual("dw.tools.math.temporal", Text(entry, "assembly"));
            Assert.AreEqual("Documented", Text(entry, "exposure"));
            Assert.IsFalse(entry.GetProperty("agentCallable").GetBoolean());
            Assert.IsFalse(entry.GetProperty("brokerReady").GetBoolean());
            var path = Text(entry, "source");
            var sha = Text(entry, "sourceGitBlob");
            Assert.AreEqual(sha, Git(root, "rev-parse", Text(doc, "sourceResultCommit") + ":" + path).Trim(), path);
            // Preserve historical source pins; require the exact delivered additive C01 source.
            if (path == "src/projects/dw.tools.math.temporal/GregorianCalendarOperations.cs")
            {
                Assert.AreEqual("da40b17c731e09dbc358bbeeeaef51772e140349", sha, path);
                Assert.AreEqual("0a022d3b365a000b590def29c4471e0d11d7ad4b", Git(root, "rev-parse", "HEAD:" + path).Trim(), path);
                Assert.AreEqual("", Git(root, "diff", "--exit-code", "HEAD", "--", path).Trim());
            }
            else
            {
                Assert.AreEqual(sha, Git(root, "rev-parse", "HEAD:" + path).Trim(), path);
            }
        }
        var numeric = doc.GetProperty("substrateEntries").EnumerateArray().ToArray();
        Assert.AreEqual(1, numeric.Length);
        var member = numeric.Single();
        Assert.AreEqual("dw.quantities.ExactRationalBudget", Text(member, "type"));
        Assert.AreEqual("dw.quantities", Text(member, "assembly"));
        Assert.AreEqual("public static System.Numerics.BigInteger RoundToInteger(ExactRational value, DecimalRoundingMode rounding, int maxBits)", Text(member, "member"));
        Assert.AreEqual("Documented", Text(member, "exposure"));
        Assert.IsFalse(member.GetProperty("agentCallable").GetBoolean());
        Assert.IsFalse(member.GetProperty("brokerReady").GetBoolean());
        Assert.AreEqual(0, doc.GetProperty("addedAgentCallable").GetArrayLength());
        Assert.AreEqual(0, doc.GetProperty("addedBrokerReady").GetArrayLength());
        Assert.IsFalse(doc.GetProperty("completeApiAccounting").GetBoolean());
        Assert.IsFalse(doc.GetProperty("publication").GetBoolean());
        Console.WriteLine("MATH-RS834-DISCOVERY|documentedTemporal=24|documentedNumericMembers=1|noAdmission=true|PASS");
    }

    [TestMethod]
    public void CalendarRecurrenceDeltaPinsSourcesAndPreservesHistoricalAdmission()
    {
        var root = FindRepository();
        using var disposition = Read(root, "docs/discovery/qualification/m14-calendar-recurrence-api-disposition-rs882.json");
        var doc = disposition.RootElement;
        Assert.AreEqual("157fc72ab2f31f6ef52542bbd980feffc07310ec", Text(doc, "sourceResultCommit"));
        Assert.AreEqual("docs/discovery/qualification/m14-temporal-representation-api-disposition-rs831.json", Text(doc, "retainedAuthority"));
        var entries = doc.GetProperty("entries").EnumerateArray().ToArray();
        Assert.AreEqual(10, entries.Length);
        Assert.AreEqual(10, entries.Select(e => Text(e, "type")).Distinct(StringComparer.Ordinal).Count());
        foreach (var entry in entries)
        {
            var path = Text(entry, "source");
            var sha = Text(entry, "sourceGitBlob");
            Assert.AreEqual(sha, Git(root, "rev-parse", "157fc72ab2f31f6ef52542bbd980feffc07310ec:" + path).Trim(), path);
            Assert.AreEqual(sha, Git(root, "rev-parse", "HEAD:" + path).Trim(), path);
            Assert.AreEqual("", Git(root, "diff", "--exit-code", "HEAD", "--", path).Trim());
            Assert.AreEqual("Documented", Text(entry, "exposure"));
            Assert.IsFalse(entry.GetProperty("agentCallable").GetBoolean());
            Assert.IsFalse(entry.GetProperty("brokerReady").GetBoolean());
        }
        Assert.AreEqual(0, doc.GetProperty("addedAgentCallable").GetArrayLength());
        Assert.AreEqual(0, doc.GetProperty("addedBrokerReady").GetArrayLength());
        Assert.IsFalse(doc.GetProperty("publication").GetBoolean());
        using var manifest = Read(root, ManifestPath);
        using var bindings = Read(root, BindingsPath);
        Assert.AreEqual(0, manifest.RootElement.GetProperty("brokerCandidateIds").GetArrayLength());
        Assert.AreEqual(0, bindings.RootElement.GetProperty("brokerReadyCount").GetInt32());
        Console.WriteLine("MATH-RS882-SOURCE-PINS|entries=10|noAdmission=true|PASS");
    }

    private static string[] SuccessfulOutput(JsonElement report, string run, int count, int index, string validationId)
    {
        Assert.AreEqual(run, Text(report, "runId"));
        Assert.AreEqual("succeeded", Text(report, "outcome"));
        Assert.AreEqual(1, report.GetProperty("attempt").GetInt32());
        Assert.AreEqual("0.1.82", Text(report.GetProperty("executor"), "toolVersion"));
        Assert.AreEqual(0, report.GetProperty("boundaryViolations").GetArrayLength());
        Assert.IsTrue(report.GetProperty("priorInvocationFailures").GetProperty("firstPassSucceeded").GetBoolean());
        Assert.AreEqual(0, report.GetProperty("priorInvocationFailures").GetProperty("count").GetInt32());
        var validations = report.GetProperty("validations");
        Assert.AreEqual(count, validations.GetArrayLength());
        var validation = validations[index];
        Assert.AreEqual(validationId, Text(validation, "Id"));
        Assert.AreEqual(0, validation.GetProperty("ExitCode").GetInt32());
        return Text(validation, "StandardOutput").Split('\n').Select(x => x.Trim()).ToArray();
    }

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
            throw new TimeoutException("Read-only Git inspection timed out.");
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
                File.Exists(Path.Combine(directory.FullName, DispositionPath))) return directory.FullName;
            directory = directory.Parent;
        }
        throw new InvalidOperationException("The retained temporal disposition is required.");
    }
}
