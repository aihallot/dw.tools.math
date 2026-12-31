#:property PublishAot=false
using System.Globalization;
using System.Text.Json.Nodes;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
static void Need(bool condition, string detail)
{
    if (!condition) throw new InvalidDataException("MATH-RS1076: " + detail);
}
Need(args is ["--check"], "expected --check");
foreach (var path in new[] { "docs/planning/decisions/m18-frobenius-cost-disposition-rs1076.md", "docs/planning/ValidateM18FrobeniusCostDisposition.cs" })
    Need(File.ReadAllBytes(Path.Combine(".workflow", "runs", "RS1076", "staged", path)).AsSpan().SequenceEqual(File.ReadAllBytes(path)), "staged mirror mismatch: " + path);

static JsonObject Report(string id) =>
    JsonNode.Parse(File.ReadAllText($".aura/workflow/reports/{id}/attempt-001.json"))!.AsObject();
static JsonNode Validation(JsonObject report, string id) =>
    report["validations"]!.AsArray().Single(x => (string?)x?["Id"] == id)!;
static string Output(JsonObject report, string id)
{
    var v = Validation(report, id);
    Need((int?)v["ExitCode"] == 0, "validation exit " + id);
    return (string)v["StandardOutput"]!;
}
static string[] Rows(string output, string prefix) => output.Split('\n').Select(x => x.Trim())
    .Where(x => x.StartsWith(prefix, StringComparison.Ordinal)).ToArray();
static string[] Names(string output) => Rows(output, "Passed ").Where(x => x.Contains(" [", StringComparison.Ordinal))
    .Select(x => x[7..x.IndexOf(" [", StringComparison.Ordinal)]).Order(StringComparer.Ordinal).ToArray();

var report = Report("RS1075");
Need((string?)report["runId"] == "RS1075" && (int?)report["attempt"] == 1 &&
    (string?)report["outcome"] == "succeeded" && (string?)report["executor"]!["toolVersion"] == "0.1.85" &&
    (bool?)report["correctionMode"] == false && (int?)report["priorInvocationFailures"]!["count"] == 0 &&
    (bool?)report["priorInvocationFailures"]!["firstPassSucceeded"] == true &&
    report["boundaryViolations"]!.AsArray().Count == 0 &&
    report["progress"]!["transitions"]!.AsArray().Count == 0, "exact predecessor outcome");
var output = Output(report, "math-rs1075-independent-production-and-retained-m3");
var prior = Output(Report("RS1074"), "math-rs1074-independent-production-and-retained-m3");
Need(output.Contains("Total tests: 62", StringComparison.Ordinal) && output.Contains("Passed: 62", StringComparison.Ordinal) &&
    prior.Contains("Total tests: 59", StringComparison.Ordinal) && prior.Contains("Passed: 59", StringComparison.Ordinal), "focused counts");
string[] additions = ["ObserveBothRepresentationsAtBoundedShapes", "CandidateMatchesFrozenSmallMasksAndFormats", "CandidateOverflowAndOwnershipReplay"];
Need(Names(prior).Length == 59 && Names(output).Length == 62 &&
    Names(output).SequenceEqual(Names(prior).Concat(additions).Order(StringComparer.Ordinal)), "exact test identities");
Need(Rows(prior, "M18-SPARSE-").Length == 166 && Rows(output, "M18-SPARSE-").SequenceEqual(Rows(prior, "M18-SPARSE-")), "retained observation rows");
string[] red = ["M18-FROBENIUS-RED-ABSENCE|types=2|absent=2|PASS", "M18-FROBENIUS-RED-REFERENCE|masks=64|shapes=128|PASS"];
Need(Rows(output, "M18-FROBENIUS-RED-").SequenceEqual(red) && Rows(prior, "M18-FROBENIUS-RED-").SequenceEqual(red), "retained RED markers");

var expected = new List<string>
{
    "M18-FROBENIUS-CANDIDATE-RUNTIME|.NET 11.0.1|version=11.0.1|tfm=.NETCoreApp,Version=v8.0|arch=X64|samples=5|warmups=3"
};
var cases = new List<(string Name, int Dense, int Sparse)>
{
    ("literal", 6, 3), ("large-pair", 2, 2), ("small-pair", 2, 2), ("mixed", 2, 2),
    ("subnormal-pair", 2, 2), ("signed-zero", 2, 0), ("positive-max", 1, 1),
    ("negative-max", 1, 1), ("positive-min", 1, 1), ("negative-min", 1, 1)
};
foreach (var shape in new[] { "1x4096", "4096x1", "64x64" })
{
    cases.Add((shape + "-empty", 4096, 0));
    cases.Add((shape + "-last", 4096, 1));
    cases.Add((shape + "-full", 4096, 4096));
}
int maxVisits = 0, maxRatios = 0, samples = 0;
foreach (var (name, dense, sparse) in cases)
{
    foreach (var (kind, n) in new[] { ("dense", dense), ("sparse", sparse) })
    {
        int sum = sparse == 0 ? 0 : n, scalar = sparse == 0 ? 0 : 1;
        Need(n <= 4096 && n >= 0, "stored count");
        expected.Add($"M18-FROBENIUS-CANDIDATE-ALLOC|{name}|{kind}|samples=0,0,0,0,0|min=0|max=0");
        expected.Add($"M18-FROBENIUS-CANDIDATE-WORK|{name}|{kind}|stored={n}|scale={n}|sum={sum}|ratios={sum}|sqrt={scalar}|product={scalar}|auxiliary=0");
        samples += 5;
        maxVisits = Math.Max(maxVisits, n + sum);
        maxRatios = Math.Max(maxRatios, sum);
    }
}
expected.Add("M18-FROBENIUS-CANDIDATE-OBSERVATION|cases=19|directions=38|samples=190|workRows=38|PASS");
expected.Add("M18-FROBENIUS-CANDIDATE-REFERENCE|masks=64|shapes=128|PASS");
expected.Add("M18-FROBENIUS-CANDIDATE-REFUSAL|overflow=2|ownership=2|PASS");
var actual = Rows(output, "M18-FROBENIUS-CANDIDATE-");
Need(cases.Count == 19 && samples == 190 && expected.Count == 80 && actual.SequenceEqual(expected), "exact candidate observations");
Need(maxVisits == 8192 && maxRatios == 4096, "bounded maxima");
Need(Output(report, "math-rs1075-source-continuity").Contains("MATH-RS1075-SOURCE-CONTINUITY|historical=874|retainedExtensions=5|baseline=879|added=1|current=880|otherDelta=0|PASS", StringComparison.Ordinal), "durable source continuity");
Console.WriteLine("MATH-RS1076-FROBENIUS-COST-DISPOSITION|cases=19|directions=38|samples=190|maxBytes=0|workRows=38|visits=8192|ratios=4096|PASS");
Console.WriteLine("MATH-RS1076-FROBENIUS-AUTHORITY|tests=62|retainedRows=166|independentShapes=128|overflow=2|ownership=2|greenReady=0|capacityWidened=0|PASS");
