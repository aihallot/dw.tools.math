#:property PublishAot=false
using System.Diagnostics;
using System.Text;
using System.Text.Json.Nodes;

const string baseline = "ce7ce87d658ecec3937d1facf77d508e28b2db9f";
static void Need(bool condition, string detail)
{
    if (!condition) throw new InvalidDataException("MATH-RS1061: " + detail);
}
static JsonObject Pinned(string commit, string path)
{
    using var process = new Process { StartInfo = new ProcessStartInfo
    {
        FileName = "git", WorkingDirectory = Directory.GetCurrentDirectory(), UseShellExecute = false,
        RedirectStandardOutput = true, RedirectStandardError = true, StandardOutputEncoding = Encoding.UTF8
    }};
    process.StartInfo.ArgumentList.Add("show");
    process.StartInfo.ArgumentList.Add(commit + ":" + path);
    Need(process.Start(), "pinned source read");
    var stdout = process.StandardOutput.ReadToEndAsync();
    var stderr = process.StandardError.ReadToEndAsync();
    if (!process.WaitForExit(30000)) { process.Kill(entireProcessTree: true); throw new TimeoutException("Pinned source read timed out."); }
    Need(process.ExitCode == 0, "pinned source unavailable: " + stderr.GetAwaiter().GetResult());
    return JsonNode.Parse(stdout.GetAwaiter().GetResult())!.AsObject();
}

// Retain the exact historical M13 tree oracle; extend only the current
// stationarity boundary by the independently delivered RS1060 fixture.
static void VerifySourceDelta(string currentPin)
{
    string Git(params string[] args)
    {
        using var p=new Process{StartInfo=new ProcessStartInfo("git"){UseShellExecute=false,RedirectStandardOutput=true,RedirectStandardError=true}};
        foreach(var a in args)p.StartInfo.ArgumentList.Add(a);
        if(!p.Start())throw new InvalidOperationException("Git unavailable.");
        var o=p.StandardOutput.ReadToEndAsync();var e=p.StandardError.ReadToEndAsync();
        if(!p.WaitForExit(30000)){p.Kill(true);throw new TimeoutException("Git timeout.");}
        var output=o.GetAwaiter().GetResult();var error=e.GetAwaiter().GetResult();
        if(p.ExitCode!=0)throw new InvalidDataException("Git "+string.Join(" ",args)+" exited "+p.ExitCode+": "+output+" "+error);
        return output;
    }
    string[] scopes=["src","tests/projects","tools","samples","global.json","Directory.Build.props","Directory.Build.targets","Directory.Packages.props","NuGet.config","dw.tools.math.slnx"];
    Dictionary<string,string> Tree(string pin)
    {
        var result=new Dictionary<string,string>(StringComparer.Ordinal);
        foreach(var line in Git(["ls-tree","-r",pin,"--",..scopes]).Split('\n',StringSplitOptions.RemoveEmptyEntries))
        {
            var parts=line.TrimEnd('\r').Split('\t',2);
            var meta=parts[0].Split(' ');
            if(meta[1]!="blob")throw new InvalidDataException("Unexpected tree entry.");
            result.Add(parts[1],meta[2]);
        }
        return result;
    }
    var before=Tree("92a1cd3f6ad56449b1d55db4b2eb4e20c8cada3c");var after=Tree("d89b8109235812316b81bb8417754d612d7a73c7");
    var rows=new JsonArray();
    foreach(var path in before.Keys.Union(after.Keys,StringComparer.Ordinal).Order(StringComparer.Ordinal))
    {
        before.TryGetValue(path,out var a);after.TryGetValue(path,out var b);
        if(a!=b)rows.Add(new JsonObject{["path"]=path,["before"]=a,["after"]=b});
    }
    var expected=JsonNode.Parse(File.ReadAllText("docs/discovery/qualification/m13-source-delta-rs1042.json"))!;
    if(before.Count!=430||after.Count!=874||rows.Count!=458||!JsonNode.DeepEquals(rows,expected["rows"]))throw new InvalidDataException("Pinned source delta differs.");
    const string extension = "tests/projects/dw.tools.math.numerics.tests/M18SparseStorageRedTests.cs";
    const string extensionBlob = "71f4682e83b099b1ac37e21394803008d7b8700b";
    var current = Tree(currentPin);
    Need(current.Count == 875, "current source count");
    foreach (var item in after)
        Need(current.TryGetValue(item.Key, out var actual) && actual == item.Value,
            "historical source changed or removed: " + item.Key);
    Need(!after.ContainsKey(extension) && current.TryGetValue(extension, out var blob) &&
        blob == extensionBlob, "exact RS1060 source extension");
    Git(["diff","--exit-code",currentPin,"--",..scopes]);
    Console.WriteLine("MATH-RS1042-SOURCE-DELTA|before=430|after=874|added=444|modified=14|removed=0|PASS");
    Console.WriteLine("MATH-RS1061-SOURCE-CONTINUITY|historical=874|authorizedAdded=1|current=875|otherDelta=0|PASS");
}
if (args is ["--verify-source"])
{
    VerifySourceDelta(baseline);
    return;
}
Need(args is ["--check"], "expected --check or --verify-source");
const string backlogPath = "docs/planning/backlog.json";
const string planPath = ".aura/workflow/plan/project.json";
var expectedBacklog = Pinned(baseline, backlogPath);
var expectedPlan = Pinned(baseline, planPath);
var actualBacklog = JsonNode.Parse(File.ReadAllText(backlogPath))!.AsObject();
var actualPlan = JsonNode.Parse(File.ReadAllText(planPath))!.AsObject();
Need((string?)expectedBacklog["plan_version"] == "0.1.727", "baseline version");
var chunk = expectedBacklog["chunks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C03")!;
var task = chunk["tasks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C03-T1")!;
var red = task["subtasks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C03-T1-R")!;
var phase = expectedPlan["milestones"]!.AsArray().Single(x => (string?)x?["id"] == "M18")!["workPackages"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01")!["phases"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C03")!;
var nativeTask = phase["tasks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C03-T1")!;
var nativeRed = nativeTask["subtasks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C03-T1-R")!;
Need(new[] { chunk, task, red }.All(x => (string?)x["status"] == "in_progress"), "baseline product states");
Need(new[] { phase, nativeTask, nativeRed }.All(x => (string?)x["state"] == "in-progress"), "baseline native states");
Need(red["evidence"]!.AsArray().Count == 0, "baseline RED evidence");
red["status"] = "done";
nativeRed["state"] = "done";
foreach (var path in new[] { "tests/projects/dw.tools.math.numerics.tests/M18SparseStorageRedTests.cs", "docs/planning/decisions/m18-sparse-storage-red-references-rs1060.md", ".aura/workflow/reports/RS1060/attempt-001.json", ".workflow/runs/RS1060/preparation-proof.json", "docs/planning/decisions/m18-sparse-storage-red-closure-rs1061.md", "docs/planning/ValidateM18SparseStorageRedClosure.cs" }) red["evidence"]!.AsArray().Add((JsonNode?)JsonValue.Create(path));
expectedBacklog["plan_version"] = "0.1.728";
foreach (var path in new[] { "docs/planning/decisions/m18-sparse-storage-red-closure-rs1061.md", "docs/planning/ValidateM18SparseStorageRedClosure.cs", ".aura/workflow/reports/RS1060/attempt-001.json", ".workflow/runs/RS1060/preparation-proof.json" }) chunk["files"]!.AsArray().Add((JsonNode?)JsonValue.Create(path));
foreach (var path in new[] { "docs/planning/decisions/m18-sparse-storage-red-closure-rs1061.md", "docs/planning/ValidateM18SparseStorageRedClosure.cs", ".aura/workflow/reports/RS1060/attempt-001.json", ".workflow/runs/RS1060/preparation-proof.json" }) chunk["evidence"]!.AsArray().Add((JsonNode?)JsonValue.Create(path));
chunk["readiness"] = "RS1061 closes only C03/T1/R against durable RS1060 evidence; GREEN stays not-ready pending bounded traversal and measured candidate allocation/work disposition. VERIFY and all other deferred scope remain not-ready.";
chunk["refinement"] = "Preserve RS1056 prerequisites, explicit C02 integrated gate and all HOLDs. Retain the original C03 deliverables and acceptance unchanged. T1 is the only selected candidate; T2-T5 need separate named justified slices and retained M3 gates. No downstream demand, interval API, provider or wider capacity admission. RS1059 binds the exact future M18SparseStorageRedTests fixture, independent RS1058 witnesses and retained M3W01C02Tests command; no implementation or compiled new capability asserted. RS1060 stages independent literal, exhaustive, boundary, refusal and ownership RED witnesses and a compiled-signature absence observation; no implementation or GREEN admission. RS1061 closes RED on the observed 25/25 focused tests, including eight RED witnesses and four absent candidate signatures. Proposed bounded row/column traversal and the separate local measurement protocol are binding before GREEN readiness; no measured candidate costs or production implementation asserted.";
Need(JsonNode.DeepEquals(expectedBacklog, actualBacklog), "unexpected product delta or lost requirement");
Need(JsonNode.DeepEquals(expectedPlan, actualPlan), "unexpected native delta or changed HOLD");
var report = Pinned(baseline, ".aura/workflow/reports/RS1060/attempt-001.json");
Need((string?)report["outcome"] == "succeeded" && (int?)report["attempt"] == 1 && report["boundaryViolations"]!.AsArray().Count == 0, "prior durable RED outcome");
var validation = report["validations"]!.AsArray().Single(x => (string?)x?["Id"] == "math-rs1060-sparse-storage-red-and-retained-m3")!;
Need((int?)validation["ExitCode"] == 0, "prior focused exit code");
var output = (string?)validation["StandardOutput"] ?? "";
Need(output.Contains("Total tests: 25", StringComparison.Ordinal) && output.Contains("Passed: 25", StringComparison.Ordinal), "prior focused counts");
foreach (var name in new[] { "CompiledSparseMatrixLacksAllFourCandidateOperations", "LiteralRectangularCsrAndCscWitnessesMatchIndependentDenseAndRetainedCoordinates", "EmptyAndLeadingTrailingSegmentsHaveFrozenOffsets", "SingletonAndMaximumSkinnyShapesHaveIndependentIndexFormula", "FiniteExtremeBitsAndNegativeSubnormalAreExact", "ExhaustiveSmallOccupanciesMatchIndependentOffsetsAndRetainedCoordinateOracle", "BothDirectionsHaveFrozenRefusalClassesForMalformedAndOverBudgetInputs", "OwnershipAndReplayWitnessesKeepReferenceAndRetainedCoordinatesSeparate" })
    Need(output.Contains("Passed " + name + " [", StringComparison.Ordinal), "missing RED witness " + name);
Console.WriteLine("MATH-RS1061-RED-CLOSURE|done=1|priorTests=25|otherDelta=0|PASS");
