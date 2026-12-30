#:property PublishAot=false
using System.Diagnostics;
using System.Text;
using System.Text.Json.Nodes;

const string baseline = "d4c2d4b31298dd03bcb10877303eef23e7de7815";
static void Need(bool condition, string detail)
{
    if (!condition) throw new InvalidDataException("MATH-RS1065: " + detail);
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
    Need(current.Count == 876, "current source count");
    foreach (var item in after)
        Need(current.TryGetValue(item.Key, out var actual) && actual == item.Value,
            "historical source changed or removed: " + item.Key);
    Need(!after.ContainsKey(extension) && current.TryGetValue(extension, out var blob) &&
        blob == extensionBlob, "exact RS1060 source extension");
    const string candidate = "tests/projects/dw.tools.math.numerics.tests/M18SparseStorageCandidateObservationTests.cs";
    const string candidateBlob = "710278b15b0613c19b9f8ccca4826eee3853d739";
    Need(!after.ContainsKey(candidate) && current.TryGetValue(candidate, out var observed) &&
        observed == candidateBlob, "exact RS1062 source extension");
    const string production = "src/projects/dw.tools.math.numerics/NumericalMatrices.cs";
    const string greenFixture = "tests/projects/dw.tools.math.numerics.tests/M18SparseStorageGreenTests.cs";
    Need(current.ContainsKey(production) && !current.ContainsKey(greenFixture), "expected pinned source identities");
    var tracked = Git(["diff","--name-status","--no-renames",currentPin,"--",..scopes]).Split('\n',StringSplitOptions.RemoveEmptyEntries).Select(x=>x.TrimEnd('\r')).ToHashSet(StringComparer.Ordinal);
    var untracked = Git(["ls-files","--others","--exclude-standard","--",..scopes]).Split('\n',StringSplitOptions.RemoveEmptyEntries).Select(x=>x.TrimEnd('\r')).ToHashSet(StringComparer.Ordinal);
    Need(tracked.Remove("M\t"+production), "production delta is missing");
    if (tracked.Remove("A\t"+greenFixture))
        Need(untracked.Count == 0, "unexpected untracked source");
    else
        Need(untracked.Remove(greenFixture) && untracked.Count == 0, "missing or unexpected untracked source");
    Need(tracked.Count == 0, "unexpected tracked source delta");
    foreach (var path in new[] { production, greenFixture })
    {
        var staged = Path.Combine(".workflow","runs","RS1065","staged",path);
        Need(File.ReadAllBytes(staged).AsSpan().SequenceEqual(File.ReadAllBytes(path)), "staged source mismatch: "+path);
    }
    string Normalize(string value) => value.Replace("\r\n", "\n", StringComparison.Ordinal);
    var original = Normalize(Git(["show",currentPin+":"+production]));
    var implemented = Normalize(File.ReadAllText(production));
    const string anchor = "    public FiniteMatrix64 ToDense()";
    int originalAt = original.IndexOf(anchor, StringComparison.Ordinal);
    int implementedAt = implemented.IndexOf(anchor, StringComparison.Ordinal);
    Need(originalAt >= 0 && implementedAt > originalAt &&
        implemented[..originalAt] == original[..originalAt] &&
        implemented[implementedAt..] == original[originalAt..], "retained production code outside insertion changed");
    Console.WriteLine("MATH-RS1042-SOURCE-DELTA|before=430|after=874|added=444|modified=14|removed=0|PASS");
    Console.WriteLine("MATH-RS1065-SOURCE-CONTINUITY|historical=874|retainedExtensions=2|baseline=876|modified=1|added=1|current=877|otherDelta=0|PASS");
}

if (args is ["--verify-source"])
{
    VerifySourceDelta(baseline);
    return;
}
Need(args is ["--check"], "expected --check");
const string backlogPath = "docs/planning/backlog.json";
const string planPath = ".aura/workflow/plan/project.json";
var expectedBacklog = Pinned(baseline, backlogPath);
var expectedPlan = Pinned(baseline, planPath);
var actualBacklog = JsonNode.Parse(File.ReadAllText(backlogPath))!.AsObject();
var actualPlan = JsonNode.Parse(File.ReadAllText(planPath))!.AsObject();
Need((string?)expectedBacklog["plan_version"] == "0.1.729", "baseline version");
var chunk = expectedBacklog["chunks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C03")!;
var task = chunk["tasks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C03-T1")!;
var green = task["subtasks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C03-T1-G")!;
var phase = expectedPlan["milestones"]!.AsArray().Single(x => (string?)x?["id"] == "M18")!["workPackages"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01")!["phases"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C03")!;
var nativeTask = phase["tasks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C03-T1")!;
var nativeGreen = nativeTask["subtasks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C03-T1-G")!;
Need((string?)green["status"] == "ready" && (string?)nativeGreen["state"] == "ready", "baseline GREEN");
Need((string?)task["status"] == "in_progress" && (string?)nativeTask["state"] == "in-progress" &&
    (string?)task["subtasks"]!.AsArray()[0]!["status"] == "done" && (string?)nativeTask["subtasks"]!.AsArray()[0]!["state"] == "done", "RED and ancestors");
nativeGreen["state"] = "in-progress";
expectedBacklog["plan_version"] = "0.1.730";
chunk["readiness"] = "RS1065 activates only C03/T1/G and introduces the four bounded CSR/CSC production operations with direct local qualification. GREEN closure and VERIFY remain separate; RED stays done and all other scope stays deferred.";
chunk["refinement"] = "Preserve RS1056 prerequisites, explicit C02 integrated gate and all HOLDs. Retain the original C03 deliverables and acceptance unchanged. T1 is the only selected candidate; T2-T5 need separate named justified slices and retained M3 gates. No downstream demand, interval API, provider or wider capacity admission. RS1059 binds the exact future M18SparseStorageRedTests fixture, independent RS1058 witnesses and retained M3W01C02Tests command; no implementation or compiled new capability asserted. RS1060 stages independent literal, exhaustive, boundary, refusal and ownership RED witnesses and a compiled-signature absence observation; no implementation or GREEN admission. RS1061 closes RED on the observed 25/25 focused tests, including eight RED witnesses and four absent candidate signatures. Proposed bounded row/column traversal and the separate local measurement protocol are binding before GREEN readiness; no measured candidate costs or production implementation asserted. RS1062 and RS1063 establish and dispose candidate-only costs; RS1064 binds the exact four production methods, the parameterized X64 allocation ceilings, phase traversal, independent witnesses and retained M3 gate. Actual production measurement and qualification remain required; no implementation or API/Discovery admission by this readiness run. RS1065 stages only the four admitted production operations and a direct-call fixture with per-case allocation ceilings, measured phase visits, exact refusal and retained M3 checks; GREEN closure requires the durable result. No Discovery or provider admission.";
foreach (var item in new string[] { "tests/projects/dw.tools.math.numerics.tests/M18SparseStorageGreenTests.cs", "docs/planning/decisions/m18-sparse-storage-green-implementation-rs1065.md", "docs/planning/ValidateM18SparseStorageGreenImplementation.cs", ".aura/workflow/reports/RS1064/attempt-001.json", ".workflow/runs/RS1064/preparation-proof.json" }) chunk["files"]!.AsArray().Add((JsonNode?)JsonValue.Create(item));
foreach (var item in new string[] { "tests/projects/dw.tools.math.numerics.tests/M18SparseStorageGreenTests.cs", "docs/planning/decisions/m18-sparse-storage-green-implementation-rs1065.md", "docs/planning/ValidateM18SparseStorageGreenImplementation.cs", ".aura/workflow/reports/RS1064/attempt-001.json", ".workflow/runs/RS1064/preparation-proof.json" }) chunk["evidence"]!.AsArray().Add((JsonNode?)JsonValue.Create(item));
foreach (var item in new string[] { "dotnet test tests/projects/dw.tools.math.numerics.tests/dw.tools.math.numerics.tests.csproj --configuration Release --filter \"(FullyQualifiedName~M18SparseStorageRedTests&FullyQualifiedName!~CompiledSparseMatrixLacksAllFourCandidateOperations)|FullyQualifiedName~M18SparseStorageGreenTests|FullyQualifiedName~M18SparseStorageCandidateObservationTests|FullyQualifiedName~M3W01C02Tests\" --logger \"console;verbosity=detailed\" -p:RestoreLockedMode=true -p:NuGetAudit=true -p:NuGetAuditMode=all -p:NuGetAuditLevel=low -warnaserror" }) chunk["commands"]!.AsArray().Add((JsonNode?)JsonValue.Create(item));
green["status"] = "in_progress";
foreach (var item in new string[] { "tests/projects/dw.tools.math.numerics.tests/M18SparseStorageGreenTests.cs", "docs/planning/decisions/m18-sparse-storage-green-implementation-rs1065.md", "docs/planning/ValidateM18SparseStorageGreenImplementation.cs", ".aura/workflow/reports/RS1064/attempt-001.json", ".workflow/runs/RS1064/preparation-proof.json" }) green["evidence"]!.AsArray().Add((JsonNode?)JsonValue.Create(item));
Need(JsonNode.DeepEquals(expectedBacklog, actualBacklog), "unexpected product delta or lost requirement");
Need(JsonNode.DeepEquals(expectedPlan, actualPlan), "unexpected native delta or changed HOLD");
VerifySourceDelta(baseline);
Console.WriteLine("MATH-RS1065-GREEN-ACTIVATION|active=1|otherDelta=0|PASS");
