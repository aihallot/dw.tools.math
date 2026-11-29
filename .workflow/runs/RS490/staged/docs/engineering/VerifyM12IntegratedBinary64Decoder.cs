#:property PublishAot=false
#:property NuGetAudit=false
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Nodes;
using System.Xml;
using System.Xml.Linq;

const string resultCommit = "4972ee2f64475deec2884b0dfa8b8bba8936e9f4";
const string receipt = ".aura/workflow/reports/RS489/attempt-001.json";
const string decoder = "src/projects/dw.quantities/ExactBinaryNumber.cs";
const string tests = "tests/projects/dw.quantities.tests/M12Binary64DecodeIntegrationTests.cs";
const string root = "build/artifacts/m12-decoder-integration-903b20459323";
const string sourceHash = "3833347cd7d2f246a122e1c764ebeb758ec00ce8a0743c4a6a5da343fb0281fe";
const string testHash = "deb1e1e330ec09a9fda31df6620ea60292d7401c3fa5cfdedfc0cc97f3c199d0";
const string quantitiesHash = "ebbf391ed1de551d95be0cb1bc79aa8b01712cce7a8d10dd52019f4353183094";
const string irHash = "51e138c0bd39a483a5ac7cf061a564042d637a47f465b53dc296cdd314fb96b4";
const string numericsHash = "f8c65b8b9a267d8f67b28094f965189e34b8496517e46e88762712ddd65de0af";
const string testDllHash = "f3e531a07f3222f20b969979600dd948592a0071e739ed1a265cce119710c45e";
const string trxHash = "33a1c20c903c6627049797c8fbca2eb5df6253799a30b1bd98908a5422a452d2";
const string oracleHash = "f40bb537178a4981106f32ee259a1f7a3bb83272b1c916aff901a307d03c9b06";

static void Need(bool ok, string message)
{
    if (!ok) throw new InvalidDataException("RS490: " + message);
}
static JsonNode Read(string path) => JsonNode.Parse(File.ReadAllText(path))!;
static string S(JsonNode node, string key) => node[key]!.GetValue<string>();
static string Hash(string path)
{
    using var stream = File.OpenRead(path);
    return Convert.ToHexStringLower(SHA256.HashData(stream));
}
static void Witness(string path, string digest) => Need(Hash(path) == digest, "Artifact identity: " + path);
static string Under(string root, string path)
{
    Need(!Path.IsPathRooted(path) && !path.Contains('\\') && !path.Contains(':') &&
        !path.Split('/').Any(x => x is "" or "." or ".."), "Unsafe roster path: " + path);
    return Path.Combine(root, path);
}
static string Built(string root, string project, string file) =>
    Path.Combine(root, "build", "artifacts", "bin", project, "Release", "net11.0", file);
static string GitShow(string commit, string path)
{
    var info = new ProcessStartInfo("git") { UseShellExecute = false, RedirectStandardOutput = true,
        RedirectStandardError = true, StandardOutputEncoding = Encoding.UTF8 };
    info.ArgumentList.Add("show");
    info.ArgumentList.Add(commit + ":" + path);
    using var process = Process.Start(info) ?? throw new InvalidOperationException("git unavailable");
    var output = process.StandardOutput.ReadToEndAsync();
    var error = process.StandardError.ReadToEndAsync();
    if (!process.WaitForExit(30000))
    {
        process.Kill(entireProcessTree: true);
        throw new TimeoutException("Git object read timed out.");
    }
    Need(process.ExitCode == 0, "Git object read failed: " + error.GetAwaiter().GetResult());
    return output.GetAwaiter().GetResult();
}

var report = Read(receipt);
Need(JsonNode.DeepEquals(report, JsonNode.Parse(GitShow(resultCommit, receipt))), "Immutable integration receipt.");
Need(S(report, "runId") == "RS489" && S(report, "outcome") == "succeeded" &&
    (int?)report["attempt"] == 1 && S(report["executor"]!, "toolVersion") == "0.1.82" &&
    (int?)report["priorInvocationFailures"]!["count"] == 0 &&
    (bool?)report["priorInvocationFailures"]!["firstPassSucceeded"] == true &&
    report["boundaryViolations"]!.AsArray().Count == 0 &&
    report["progress"]!["transitions"]!.AsArray().Count == 0, "Integration lineage.");
var validation = report["validations"]!.AsArray().Single(x =>
    S(x!, "Id") == "math-rs489-integrated-decoder-focused")!;
var marker = "MATH-RS489-INTEGRATED-DECODER|workspace=" + root +
    "|sourceSha256=" + sourceHash + "|candidateSourceSha256=" + sourceHash +
    "|testSourceSha256=" + testHash + "|quantitiesSha256=" + quantitiesHash +
    "|irSha256=" + irHash + "|numericsSha256=" + numericsHash +
    "|testDllSha256=" + testDllHash + "|trxSha256=" + trxHash + "|oracleSha256=" + oracleHash +
    "|historicalInputs=294|currentInputs=295|priorDeltas=2|decoderDelta=1|newTestFiles=1|focusedPassed=16|forwardMarkers=30|lockedRestore=true|audit=true|publication=false|PASS";
Need((int?)validation["ExitCode"] == 0 &&
    S(validation, "StandardOutput").Split('\n').Count(x => x.TrimEnd('\r') == marker) == 1,
    "Exact integrated validation marker.");

var pin = Read("docs/engineering/m12-pinned-assembly-evidence-rs440.json");
var prior = Read("docs/engineering/m12-add-budget-evidence-rs458.json");
var experiment = Read("docs/engineering/m12-binary64-decode-evidence-rs486.json");
var forward = Read("docs/engineering/m12-binary64-conversion-evidence-rs462.json");
var oldRoot = S(pin, "workspace");
var priorRoot = S(prior, "workspace");
var experimentRoot = S(experiment, "workspace");
Need(oldRoot == "build/artifacts/m12-rs440-f592afe88f61" &&
    priorRoot == "build/artifacts/m12-add-green-35cd48034ff9" &&
    experimentRoot == "build/artifacts/m12-binary64-decode-c3ea7bff5563" &&
    (bool?)experiment["eligible"] == true, "Historical workspace identity.");
var snapshot = Path.Combine(oldRoot, "source-snapshot.json");
Witness(snapshot, "6b12fb91c37494d9185ed2074e85ad0b6cf5ab19343de4870b277284d202f40e");
Witness(Path.Combine(experimentRoot, "comparison-report.json"),
    "22cedfef52c1329489f459592141955cfac760ef7de3a9aa07981e9b2e38b643");
var inputs = Read(snapshot)["inputs"]!.AsObject().ToDictionary(x => x.Key, x => x.Value!.GetValue<string>(), StringComparer.Ordinal);
var deltas = prior["sourceDeltas"]!.AsArray().ToDictionary(x => S(x!, "path"), x => x!, StringComparer.Ordinal);
Need(inputs.Count == 294 && inputs.ContainsKey(decoder) && !inputs.ContainsKey(tests) &&
    deltas.Keys.ToHashSet(StringComparer.Ordinal).SetEquals(new[] {
        "src/projects/dw.quantities/ExactRationalBudget.cs", "tests/projects/dw.quantities.tests/M1W01C01BudgetTests.cs" }) &&
    deltas.All(x => inputs[x.Key] == S(x.Value, "oldSha256")), "Exact historical roster and two budget deltas.");
foreach (var (path, original) in inputs)
{
    var previous = deltas.TryGetValue(path, out var delta) ? S(delta, "currentSha256") : original;
    var integrated = path == decoder ? sourceHash : previous;
    Witness(Under(oldRoot, path), original);
    Witness(Under(priorRoot, path), previous);
    Witness(Under(".", path), integrated);
    Witness(Under(root, path), integrated);
}
Witness(Under(experimentRoot + "/baseline", decoder), inputs[decoder]);
Witness(Under(experimentRoot + "/candidate", decoder), sourceHash);
Witness(tests, testHash);
Witness(Under(root, tests), testHash);
var currentInputs = inputs.Keys.Append(tests).ToHashSet(StringComparer.Ordinal);
foreach (var project in new[] { "src/projects/dw.quantities", "src/projects/dw.quantities.standard",
    "src/projects/dw.quantities.expression", "src/projects/dw.tools.math.ir",
    "src/projects/dw.tools.math.numerics", "tests/projects/dw.quantities.tests" })
{
    foreach (var workspace in new[] { ".", root })
    {
        var roster = Directory.EnumerateFiles(Under(workspace, project), "*", SearchOption.AllDirectories)
            .Where(x => x.EndsWith(".cs", StringComparison.Ordinal) || x.EndsWith(".csproj", StringComparison.Ordinal) ||
                Path.GetFileName(x) == "packages.lock.json")
            .Select(x => Path.GetRelativePath(workspace, x).Replace('\\', '/')).ToHashSet(StringComparer.Ordinal);
        Need(roster.SetEquals(currentInputs.Where(x => x.StartsWith(project + "/", StringComparison.Ordinal))),
            "Current input roster: " + workspace + "/" + project);
    }
}
Witness(Built(root, "dw.quantities", "dw.quantities.dll"), quantitiesHash);
Witness(Built(root, "dw.tools.math.ir", "dw.tools.math.ir.dll"), irHash);
Witness(Built(root, "dw.tools.math.numerics", "dw.tools.math.numerics.dll"), numericsHash);
Witness(Built(root, "dw.quantities.tests", "dw.quantities.tests.dll"), testDllHash);
Witness(Built(root, "dw.quantities.tests", "dw.quantities.dll"), quantitiesHash);
Witness(Built(root, "dw.tools.math.numerics", "dw.quantities.dll"), quantitiesHash);
Witness(Built(root, "dw.tools.math.numerics", "dw.tools.math.ir.dll"), irHash);

var trx = Path.Combine(root, "test-results", "focused.trx");
Witness(trx, trxHash);
using var reader = XmlReader.Create(trx, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit,
    XmlResolver = null, MaxCharactersInDocument = 16777216 });
var xml = XDocument.Load(reader);
var counters = xml.Descendants().Single(x => x.Name.LocalName == "Counters");
var results = xml.Descendants().Where(x => x.Name.LocalName == "UnitTestResult").ToArray();
var methods = xml.Descendants().Where(x => x.Name.LocalName == "UnitTest").ToDictionary(
    x => (string)x.Attribute("id")!, x => x.Elements().Single(e => e.Name.LocalName == "TestMethod"),
    StringComparer.OrdinalIgnoreCase);
var tested = results.Select(x => methods[(string)x.Attribute("testId")!]).ToArray();
Need((int?)counters.Attribute("total") == 16 && (int?)counters.Attribute("executed") == 16 &&
    (int?)counters.Attribute("passed") == 16 && (int?)counters.Attribute("failed") == 0 &&
    results.Length == 16 && results.All(x => (string?)x.Attribute("outcome") == "Passed") &&
    tested.Select(x => ((string)x.Attribute("className")!).Split('.').Last()).ToHashSet(StringComparer.Ordinal)
        .SetEquals(new[] { "M12Binary64DecodeIntegrationTests", "M1W01C01BoundaryTests", "M1W01C01BudgetTests" }) &&
    tested.Where(x => ((string)x.Attribute("className")!).EndsWith(".M12Binary64DecodeIntegrationTests", StringComparison.Ordinal))
        .Select(x => (string)x.Attribute("name")!).ToHashSet(StringComparer.Ordinal)
        .SetEquals(new[] { "SignedZerosRemainCanonical", "FiniteDyadicsAndBoundariesRemainExact", "NonfiniteInputsRemainTypedRefusals" }),
    "Independent focused TRX roster.");

var markers = forward["markers"]!.AsArray().Select(x => x!.GetValue<string>()).ToArray();
Need(markers.Length == 31 && markers[^1].StartsWith("MATH-RS462-BINARY64-BUDGET|", StringComparison.Ordinal),
    "Historical oracle marker count.");
Need(Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(string.Join("\n", markers[..^1])))) == oracleHash,
    "Independent exact forward oracle digest.");
Console.WriteLine("MATH-RS490-RETAINED-INTEGRATION|historicalInputs=294|currentInputs=295|priorDeltas=2|decoderDelta=1|newTestFiles=1|binaryCopies=7|focusedPassed=16|forwardMarkers=30|oracleSha256=" + oracleHash + "|rebuild=false|productionChanged=false|publication=false|PASS");
