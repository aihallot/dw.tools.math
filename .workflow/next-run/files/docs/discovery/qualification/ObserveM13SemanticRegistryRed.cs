#:property PublishAot=false
using System.Diagnostics;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

// Test-only observation of the unchanged historical M8 generator.
// No Math provider, assembly discovery, registry implementation or permission.
const string Baseline = "f6b11acf5dd83438b3580356d3c766fceedab5c7";
const string Generator = "docs/discovery/qualification/GenerateM8DiscoveryManifest.cs";
const string Bindings = "docs/discovery/qualification/m8-selected-clr-bindings.json";
const string Candidates = "docs/discovery/agent-surface-candidates.json";
const string Manifest = "docs/discovery/qualification/m8-discovery-manifest.json";
const string Fixture = "docs/discovery/qualification/m13-semantic-registry-red-fixtures-rs611.json";
const string PriorReport = ".aura/workflow/reports/RS610/attempt-001.json";
const string PriorRequest = ".workflow/runs/RS610/preparation-request.json";
const string PriorProof = ".workflow/runs/RS610/preparation-proof.json";

static void Need(bool condition, string message)
{
    if (!condition) throw new InvalidDataException("MATH-RS611: " + message);
}
static JsonObject Read(string path) => JsonNode.Parse(File.ReadAllText(path))!.AsObject();
static string S(JsonNode node, string key) => node[key]?.GetValue<string>() ?? throw new InvalidDataException("Missing " + key);
static JsonNode[] Rows(JsonNode node, string key) => node[key]!.AsArray().Select(x => x!).ToArray();
static string Norm(string text) => text.Replace("\r\n", "\n", StringComparison.Ordinal);

static (int Code, string Out, string Err) Run(string directory, string executable, int timeout, params string[] arguments)
{
    using var process = new Process
    {
        StartInfo = new ProcessStartInfo
        {
            FileName = executable, WorkingDirectory = directory, UseShellExecute = false,
            RedirectStandardOutput = true, RedirectStandardError = true,
            StandardOutputEncoding = System.Text.Encoding.UTF8,
            StandardErrorEncoding = System.Text.Encoding.UTF8
        }
    };
    foreach (var argument in arguments) process.StartInfo.ArgumentList.Add(argument);
    Need(process.Start(), "Could not start " + executable);
    var stdout = process.StandardOutput.ReadToEndAsync();
    var stderr = process.StandardError.ReadToEndAsync();
    if (!process.WaitForExit(timeout))
    {
        process.Kill(entireProcessTree: true);
        throw new TimeoutException("Timed out: " + executable);
    }
    return (process.ExitCode, stdout.GetAwaiter().GetResult(), stderr.GetAwaiter().GetResult());
}
static string Git(string root, params string[] args)
{
    var result = Run(root, "git", 30000, args);
    Need(result.Code == 0, "Pinned Git object unavailable: " + result.Err);
    return result.Out;
}
static JsonNode? Child(JsonNode parent, string segment) => parent switch
{
    JsonObject obj => obj[segment],
    JsonArray array => array[int.Parse(segment, CultureInfo.InvariantCulture)],
    _ => throw new InvalidDataException("Invalid fixture pointer parent.")
};
static string[] Segments(string pointer)
{
    Need(pointer.StartsWith("/", StringComparison.Ordinal) && pointer.Length > 1, "Absolute fixture pointer required.");
    var segments = pointer[1..].Split('/');
    Need(segments.All(x => x.Length != 0 && !x.Contains('~')), "Unsupported fixture pointer segment.");
    return segments;
}
static JsonNode? ValueAt(JsonNode root, string pointer)
{
    JsonNode? node = root;
    foreach (var segment in Segments(pointer))
        node = Child(node ?? throw new InvalidDataException("Missing fixture pointer."), segment);
    return node;
}
static void Apply(JsonObject bindings, JsonObject candidates, JsonNode edit)
{
    var root = S(edit, "target") switch
    {
        "bindings" => bindings,
        "candidates" => candidates,
        _ => throw new InvalidDataException("Invalid fixture input.")
    };
    var path = S(edit, "path");
    Need(edit.AsObject().ContainsKey("value"), "Fixture edit value absent.");
    var value = edit["value"]?.DeepClone();
    switch (S(edit, "op"))
    {
        case "append":
            (ValueAt(root, path) as JsonArray ?? throw new InvalidDataException("Append target is not an array.")).Add(value);
            break;
        case "set":
            var segments = Segments(path);
            JsonNode parent = root;
            foreach (var segment in segments[..^1])
                parent = Child(parent, segment) ?? throw new InvalidDataException("Missing fixture edit parent.");
            if (parent is JsonObject obj) obj[segments[^1]] = value;
            else if (parent is JsonArray array) array[int.Parse(segments[^1], CultureInfo.InvariantCulture)] = value;
            else throw new InvalidDataException("Invalid fixture edit target.");
            break;
        default: throw new InvalidDataException("Unsupported fixture edit.");
    }
}
static void WriteJson(string path, JsonNode node)
{
    Directory.CreateDirectory(Path.GetDirectoryName(path)!);
    File.WriteAllText(path, node.ToJsonString(new JsonSerializerOptions { WriteIndented = true }) + "\n");
}

Need(args is ["--check"] or ["--observe"], "Expected --check or --observe.");
var root = Directory.GetCurrentDirectory();
foreach (var path in new[] { Generator, Bindings, Candidates, Manifest, PriorReport, PriorRequest, PriorProof,
    "docs/planning/decisions/m13-semantic-registry-red-activation-rs610.md",
    "docs/discovery/qualification/m13-discovery-authority-observation-rs586.json",
    "docs/engineering/m13-metadata-green-qualified-rs607.json",
    "src/projects/dw.tools.math.composition/MathCapabilityCatalog.cs",
    "src/projects/dw.tools.math.composition/OperationContracts.cs" })
    Need(Norm(Git(root, "show", Baseline + ":" + path)) == Norm(File.ReadAllText(path)), "Pinned authority drift: " + path);

var report = Read(PriorReport);
Need(S(report, "runId") == "RS610" && S(report, "outcome") == "succeeded" &&
    (int?)report["attempt"] == 1 && S(report["executor"]!, "toolVersion") == "0.1.82" &&
    (int?)report["priorInvocationFailures"]!["count"] == 0 &&
    (bool?)report["priorInvocationFailures"]!["firstPassSucceeded"] == true &&
    Rows(report, "boundaryViolations").Length == 0 && Rows(report, "validations").Length == 0,
    "Exact RED activation receipt.");
var declared = Rows(Read(PriorRequest), "validations").Select(x => new JsonObject
{
    ["id"] = x["id"]!.DeepClone(), ["classification"] = x["classification"]!.DeepClone(), ["packs"] = x["packs"]!.DeepClone()
}).ToArray();
var rehearsed = Rows(report["preparationValidationEvidence"]!, "validations");
var observed = Rows(report["contribution"]!["observed"]!, "validations");
var proof = Read(PriorProof);
Need(declared.Length == 11 && declared.All(x => S(x, "classification") == "structural") &&
    rehearsed.Length == 11 && observed.Length == 11 &&
    rehearsed.Zip(declared).All(x => JsonNode.DeepEquals(x.First, x.Second)) &&
    observed.Zip(declared).All(x => JsonNode.DeepEquals(x.First, x.Second)) &&
    (bool?)proof["payloadCompiled"] == true && (int?)proof["rehearsedValidationCount"] == 11,
    "Exact RED activation structural proof.");
var moves = Rows(report["progress"]!, "transitions");
Need(moves.Length == 3 && new[] { "M13-W01-C03", "M13-W01-C03-T1", "M13-W01-C03-T1-R" }.All(id =>
    moves.Count(x => S(x, "id") == id && S(x, "beforeState") == "ready" && S(x, "afterState") == "in-progress" &&
        (bool?)x["completed"] == false) == 1), "RED activation transitions.");

var originalBindings = Read(Bindings);
var originalCandidates = Read(Candidates);
var frozen = Read(Manifest);
var frozenBytes = File.ReadAllBytes(Manifest);
var originalGenerator = File.ReadAllBytes(Generator);
var sourceCases = Read(Fixture);
Need((int?)sourceCases["schemaVersion"] == 1 && S(sourceCases, "kind") == "math-semantic-registry-red-legacy-observation" &&
    S(sourceCases, "sourceCommit") == Baseline, "Fixture identity.");
foreach (var path in Rows(sourceCases, "missingPaths").Select(x => x.GetValue<string>()))
{
    Need(path.StartsWith("docs/discovery/qualification/__rs611_missing_", StringComparison.Ordinal) &&
        !path.Contains("..", StringComparison.Ordinal) && !File.Exists(path) && !Directory.Exists(path), "Missing reference control is not absent: " + path);
}
var cases = Rows(sourceCases, "cases");
Need(cases.Length == 18 && cases.Select(x => S(x, "id")).Distinct(StringComparer.Ordinal).Count() == 18 &&
    cases.Count(x => (bool?)x["legacyAccept"] == true) == 10 &&
    cases.Count(x => (bool?)x["gap"] == true) == 9 &&
    S(cases[0], "id") == "baseline", "Exact fixture roster.");

foreach (var scenario in cases)
{
    var id = S(scenario, "id");
    Need(Regex.IsMatch(id, "^[a-z0-9-]+$", RegexOptions.CultureInvariant), "Invalid fixture id.");
    var accepts = scenario["legacyAccept"]!.GetValue<bool>();
    var gap = scenario["gap"]!.GetValue<bool>();
    var expected = S(scenario, "registryExpected");
    Need(expected is "retain-historical-only" or "refuse" or "unresolved", "Invalid registry expectation.");
    Need(accepts ? gap == (expected != "retain-historical-only") : !gap && expected == "refuse", "Inconsistent expected observation.");
    var edits = Rows(scenario, "edits");
    Need(id == "baseline" ? edits.Length == 0 && !gap : edits.Length > 0, "Invalid fixture mutation.");
    var bindings = originalBindings.DeepClone().AsObject();
    var candidates = originalCandidates.DeepClone().AsObject();
    foreach (var edit in edits) Apply(bindings, candidates, edit);
    if (accepts)
    {
        var projection = scenario["projection"]!;
        var kind = S(projection, "kind");
        Need(kind is "frozen" or "value", "Invalid projection expectation.");
        if (kind == "value")
        {
            Need(projection.AsObject().ContainsKey("value"), "Expected projection value absent.");
            _ = ValueAt(frozen, S(projection, "path"));
        }
    }
    else _ = S(scenario, "diagnostic");
}

Need(Rows(frozen, "capabilities").Length == 4 && Rows(frozen, "brokerCandidateIds").Length == 0 &&
    Rows(frozen, "capabilities").All(x => S(x["execution"]!, "authorization") == "runtime-only"),
    "Frozen admission boundary.");
if (args[0] == "--check")
{
    Console.WriteLine("MATH-RS611-FIXTURE-CHECK|cases=18|legacyAcceptExpected=10|legacyRejectExpected=8|acceptedGapExpected=9|registryImplemented=false|PASS");
    return;
}

// One disposable workspace; generator bytes never change. The relative input/output
// paths intentionally match the original generator. The real manifest is not written.
var workspace = Path.GetFullPath(Path.Combine(root, "build", "artifacts", "m13-rs611-semantic-red-" + Guid.NewGuid().ToString("N")));
Directory.CreateDirectory(workspace);
var generatorFile = Path.Combine(workspace, "generator.cs");
File.WriteAllBytes(generatorFile, originalGenerator);
var generatedFile = Path.Combine(workspace, Manifest);
int accepted = 0, rejected = 0, gaps = 0;
foreach (var scenario in cases)
{
    var id = S(scenario, "id");
    var bindings = originalBindings.DeepClone().AsObject();
    var candidates = originalCandidates.DeepClone().AsObject();
    foreach (var edit in Rows(scenario, "edits")) Apply(bindings, candidates, edit);
    WriteJson(Path.Combine(workspace, Bindings), bindings);
    WriteJson(Path.Combine(workspace, Candidates), candidates);
    File.Delete(generatedFile);
    var caseDirectory = Path.Combine(workspace, "cases", id);
    Directory.CreateDirectory(caseDirectory);
    WriteJson(Path.Combine(caseDirectory, "bindings.json"), bindings);
    WriteJson(Path.Combine(caseDirectory, "candidates.json"), candidates);
    var result = Run(workspace, "dotnet", 90000, "run", "--file", generatorFile, "--", "--write");
    File.WriteAllText(Path.Combine(caseDirectory, "stdout.txt"), result.Out);
    File.WriteAllText(Path.Combine(caseDirectory, "stderr.txt"), result.Err);
    var expectedAccept = scenario["legacyAccept"]!.GetValue<bool>();
    var gap = scenario["gap"]!.GetValue<bool>();
    string detail;
    if (expectedAccept)
    {
        Need(result.Code == 0 && File.Exists(generatedFile) &&
            result.Out.Contains("MATH-RS186-MANIFEST|schema=2|capabilities=4|brokerReady=0|mode=--write", StringComparison.Ordinal),
            id + " unexpectedly refused: " + result.Err);
        var generated = Read(generatedFile);
        var rows = Rows(generated, "capabilities");
        var historic = Rows(frozen, "capabilities");
        Need(rows.Length == 4 && Rows(generated, "brokerCandidateIds").Length == 0 &&
            rows.Zip(historic).All(x => S(x.First, "capabilityId") == S(x.Second, "capabilityId") &&
                JsonNode.DeepEquals(x.First["binding"], x.Second["binding"]) &&
                S(x.First, "exposure") == "AgentCallable" && S(x.First["execution"]!, "authorization") == "runtime-only"),
            id + " changed historical IDs, fingerprints or permission boundary.");
        var projection = scenario["projection"]!;
        if (S(projection, "kind") == "frozen")
        {
            Need(JsonNode.DeepEquals(generated, frozen), id + " unexpectedly changed frozen projection.");
            detail = "projection=unchanged";
        }
        else
        {
            var value = ValueAt(generated, S(projection, "path"));
            Need(JsonNode.DeepEquals(value, projection["value"]), id + " unexpected projected value.");
            detail = "projection=" + (value?.ToJsonString() ?? "null");
        }
        File.Copy(generatedFile, Path.Combine(caseDirectory, "generated.json"));
        accepted++;
        if (gap) gaps++;
    }
    else
    {
        var diagnostic = S(scenario, "diagnostic");
        var processText = result.Err + "\n" + result.Out;
        Need(result.Code != 0 && !File.Exists(generatedFile) && processText.Contains(diagnostic, StringComparison.Ordinal) &&
            !result.Out.Contains("MATH-RS186-MANIFEST|", StringComparison.Ordinal),
            id + " did not produce the expected refusal: " + processText);
        if (scenario["detail"] is JsonValue extra)
            Need(processText.Contains(extra.GetValue<string>(), StringComparison.Ordinal), id + " refusal detail differs.");
        detail = "diagnostic=" + diagnostic;
        rejected++;
    }
    Console.WriteLine("MATH-RS611-DESCRIPTOR-CASE|id=" + id + "|legacy=" + (expectedAccept ? "accepted" : "rejected") +
        "|registryExpected=" + S(scenario, "registryExpected") + "|gap=" + (gap ? "true" : "false") + "|" + detail + "|PASS");
}
Need(accepted == 10 && rejected == 8 && gaps == 9 &&
    File.ReadAllBytes(Manifest).SequenceEqual(frozenBytes) &&
    File.ReadAllBytes(Generator).SequenceEqual(originalGenerator) &&
    File.ReadAllBytes(generatorFile).SequenceEqual(originalGenerator), "Final exact observation and frozen source boundary.");
Console.WriteLine("MATH-RS611-RED-OBSERVATION|cases=18|legacyAccepted=10|legacyRejected=8|acceptedGaps=9|historicalBindings=4|brokerReady=0|registryImplemented=false|semanticUseAuthorized=false|runtimeAdmission=false|publication=false|PASS");
