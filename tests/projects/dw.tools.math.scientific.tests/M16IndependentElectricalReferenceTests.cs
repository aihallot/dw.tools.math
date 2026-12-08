using System.Text.Json;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

[TestClass]
public sealed class M16IndependentElectricalReferenceTests
{
    private const string LedgerPath = "docs/discovery/qualification/m16-electrical-api-disposition-rs713.json";
    private const string InitialPath = "docs/planning/evidence/m16-electrical-reference-oracles-rs702.json";
    private const string RemainingPath = "docs/planning/evidence/m16-critical-overdamped-rlc-oracles-rs710.json";

    [TestMethod]
    public void BothFrozenCorporaHaveExactlyOneCorrectAttributionForEachReferenceRow()
    {
        var root = FindRepository();
        using var ledger = Read(root, LedgerPath);
        using var initial = Read(root, InitialPath);
        using var remaining = Read(root, RemainingPath);
        var expected = new List<string>();
        var first = initial.RootElement;
        var last = remaining.RootElement;
        foreach (var relation in first.GetProperty("relations").EnumerateArray())
        {
            var model = Text(relation, "id");
            AddRows(expected, relation.GetProperty("rows"), "RS702", "exact-tuple", model, EvidenceRun(model));
        }
        foreach (var section in new[] { "seriesParallel", "dissipation", "storedEnergy", "induction" })
        {
            var group = first.GetProperty(section);
            var model = Text(group, "id");
            AddRows(expected, group.GetProperty("rows"), "RS702", "additional-exact", model, EvidenceRun(model));
        }
        var ac = first.GetProperty("impedance");
        AddRows(expected, ac.GetProperty("rows"), "RS702", "ac", Text(ac, "id"), "RS707");
        foreach (var model in new[] { "rc", "rlc" })
            AddRows(expected, first.GetProperty("responses").GetProperty(model), "RS702", "finite", model, "RS709");
        foreach (var row in first.GetProperty("expectedRefusals").EnumerateArray())
        {
            var model = Text(row, "model");
            expected.Add(Key("RS702", "refusal", Text(row, "id"), model, EvidenceRun(model)));
        }
        foreach (var model in new[] { "critical", "overdamped" })
            AddRows(expected, last.GetProperty(model), "RS710", "finite", model, "RS711");
        foreach (var row in last.GetProperty("expectedRefusals").EnumerateArray())
            expected.Add(Key("RS710", "refusal", Text(row, "id"), Text(row, "model"), "RS711"));

        var coverage = ledger.RootElement.GetProperty("referenceCoverage");
        var actual = coverage.GetProperty("rows").EnumerateArray().Select(row =>
            Key(Text(row, "corpus"), Text(row, "category"), Text(row, "id"),
                Text(row, "model"), Text(row, "evidenceRun"))).ToArray();
        Assert.AreEqual(94, expected.Count);
        Assert.AreEqual(expected.Count, expected.Distinct(StringComparer.Ordinal).Count());
        Assert.AreEqual(expected.Count, actual.Length);
        Assert.AreEqual(actual.Length, actual.Distinct(StringComparer.Ordinal).Count());
        CollectionAssert.AreEquivalent(expected.ToArray(), actual);
        var counts = coverage.GetProperty("counts");
        Assert.AreEqual(26, Count(expected, "RS702", "exact-tuple"));
        Assert.AreEqual(13, Count(expected, "RS702", "additional-exact"));
        Assert.AreEqual(4, Count(expected, "RS702", "ac"));
        Assert.AreEqual(5, Count(expected, "RS702", "finite"));
        Assert.AreEqual(25, Count(expected, "RS702", "refusal"));
        Assert.AreEqual(13, Count(expected, "RS710", "finite"));
        Assert.AreEqual(8, Count(expected, "RS710", "refusal"));
        foreach (var item in new (string Name, string Corpus, string Category)[]
        {
            ("exactTuples", "RS702", "exact-tuple"), ("additionalExact", "RS702", "additional-exact"),
            ("ac", "RS702", "ac"), ("initialFinite", "RS702", "finite"),
            ("initialRefusals", "RS702", "refusal"), ("additionalFinite", "RS710", "finite"),
            ("additionalRefusals", "RS710", "refusal")
        })
            Assert.AreEqual(Count(expected, item.Corpus, item.Category), counts.GetProperty(item.Name).GetInt32(), item.Name);
        Console.WriteLine("MATH-RS716-REFERENCE-ATTRIBUTION|rs702=73|rs710=21|rows=94|bijection=true|PASS");
    }

    [TestMethod]
    public void GreenReceiptsPreserveMeasuredCountsAndCorrectedFirstPassFailure()
    {
        var root = FindRepository();
        using var ledger = Read(root, LedgerPath);
        var entries = ledger.RootElement.GetProperty("greenFocusedReceipts").EnumerateArray().ToArray();
        string[] expectedRuns = ["RS704", "RS705", "RS706", "RS707", "RS708", "RS709", "RS710", "RS711"];
        CollectionAssert.AreEqual(expectedRuns, entries.Select(e => Text(e, "runId")).ToArray());
        var counts = new Dictionary<string, int[]>(StringComparer.Ordinal)
        {
            ["RS704"] = [49, 23], ["RS705"] = [53, 32], ["RS706"] = [57, 40],
            ["RS707"] = [62, 46], ["RS708"] = [5], ["RS709"] = [63, 62],
            ["RS710"] = [5], ["RS711"] = [78, 62]
        };
        foreach (var entry in entries)
        {
            var id = Text(entry, "runId");
            var attempt = id == "RS709" ? 2 : 1;
            var expectedReport = ".aura/workflow/reports/" + id + "/attempt-" + attempt.ToString("D3") + ".json";
            var expectedProof = ".workflow/runs/" + id + "/preparation-proof.json";
            Assert.AreEqual(expectedReport, Text(entry, "report"));
            Assert.AreEqual(expectedProof, Text(entry, "preparationProof"));
            Assert.AreEqual(attempt, entry.GetProperty("attempt").GetInt32());
            using var receipt = Read(root, expectedReport);
            using var proof = Read(root, expectedProof);
            var report = receipt.RootElement;
            Assert.AreEqual(id, Text(report, "runId"));
            Assert.AreEqual(attempt, report.GetProperty("attempt").GetInt32());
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
            if (id == "RS709")
            {
                var failure = history.GetProperty("failures").EnumerateArray().Single();
                Assert.AreEqual(1, failure.GetProperty("attempt").GetInt32());
                Assert.AreEqual("failed", Text(failure, "outcome"));
                Assert.IsTrue(failure.GetProperty("attemptAllocated").GetBoolean());
                Assert.IsTrue(Text(failure, "evidencePublicationReference").StartsWith("refs/heads/workflow/evidence/rs709/", StringComparison.Ordinal));
            }
            var measured = report.GetProperty("validations").EnumerateArray().ToArray();
            var advertised = entry.GetProperty("focused").EnumerateArray().ToArray();
            Assert.AreEqual(counts[id].Length, measured.Length, id);
            Assert.AreEqual(measured.Length, advertised.Length, id);
            for (int i = 0; i < measured.Length; i++)
            {
                var count = counts[id][i];
                Assert.AreEqual(Text(measured[i], "Id"), Text(advertised[i], "id"), id);
                Assert.AreEqual(0, measured[i].GetProperty("ExitCode").GetInt32(), id);
                Assert.AreEqual(0, advertised[i].GetProperty("exitCode").GetInt32(), id);
                Assert.AreEqual(count, advertised[i].GetProperty("total").GetInt32(), id);
                Assert.AreEqual(count, advertised[i].GetProperty("passed").GetInt32(), id);
                var lines = Text(measured[i], "StandardOutput").Split('\n').Select(x => x.Trim()).ToHashSet(StringComparer.Ordinal);
                Assert.IsTrue(lines.Contains("Total tests: " + count), id);
                Assert.IsTrue(lines.Contains("Passed: " + count), id);
                Assert.IsTrue(lines.Contains("Test Run Successful."), id);
            }
        }
        Console.WriteLine("MATH-RS716-RETAINED-RECEIPTS|greenRuns=8|rs709FirstPass=false|finalCore=62|finalScientific=78|PASS");
    }

    private static string EvidenceRun(string model) => model switch
    {
        "ohm" or "signed-power" or "constant-energy-transfer" or "resistor-pair" or "resistive-dissipation" => "RS704",
        "transported-charge" or "capacitor-charge" or "inductor-linkage" or "rc-time-constant" or
            "passive-inductor-voltage" or "stored-energy" => "RS705",
        "electric-force" or "uniform-potential-drop" or "uniform-electric-flux" or
            "uniform-magnetic-flux" or "average-induced-emf" => "RS706",
        "series-rlc-impedance" => "RS707",
        "bounded-transients" => "RS709",
        _ => throw new InvalidDataException("Unclassified reference model: " + model)
    };

    private static string Key(string corpus, string category, string id, string model, string run) =>
        string.Join("|", corpus, category, id, model, run);

    private static void AddRows(List<string> rows, JsonElement group, string corpus, string category, string model, string run)
    {
        foreach (var row in group.EnumerateArray())
            rows.Add(Key(corpus, category, Text(row, "id"), model, run));
    }

    private static int Count(IEnumerable<string> rows, string corpus, string category) =>
        rows.Count(x => x.StartsWith(corpus + "|" + category + "|", StringComparison.Ordinal));

    private static string Text(JsonElement node, string key) => node.GetProperty(key).GetString()!;
    private static JsonDocument Read(string root, string path) => JsonDocument.Parse(File.ReadAllText(Path.Combine(root, path)));

    private static string FindRepository()
    {
        DirectoryInfo? directory = new(AppContext.BaseDirectory);
        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "global.json")) &&
                File.Exists(Path.Combine(directory.FullName, LedgerPath)))
                return directory.FullName;
            directory = directory.Parent;
        }
        throw new InvalidOperationException("The retained electrical references are required.");
    }
}
