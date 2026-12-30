#:property PublishAot=false
using System.Diagnostics;
using System.Text;
using System.Text.Json.Nodes;

const string baseline = "1dcde3b03dce699b860b6bbd1258e4c8701ea0c4";
static void Need(bool condition, string detail)
{
    if (!condition) throw new InvalidDataException("MATH-RS1064: " + detail);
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
Need(args is ["--check"], "expected --check");
const string backlogPath = "docs/planning/backlog.json";
const string planPath = ".aura/workflow/plan/project.json";
var expectedBacklog = Pinned(baseline, backlogPath);
var expectedPlan = Pinned(baseline, planPath);
var actualBacklog = JsonNode.Parse(File.ReadAllText(backlogPath))!.AsObject();
var actualPlan = JsonNode.Parse(File.ReadAllText(planPath))!.AsObject();
Need((string?)expectedBacklog["plan_version"] == "0.1.728", "baseline version");
var chunk = expectedBacklog["chunks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C03")!;
var task = chunk["tasks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C03-T1")!;
var green = task["subtasks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C03-T1-G")!;
var phase = expectedPlan["milestones"]!.AsArray().Single(x => (string?)x?["id"] == "M18")!["workPackages"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01")!["phases"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C03")!;
var nativeTask = phase["tasks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C03-T1")!;
var nativeGreen = nativeTask["subtasks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C03-T1-G")!;
Need((string?)green["status"] == "planned" && (string?)nativeGreen["state"] == "not-ready", "baseline GREEN");
Need((string?)task["status"] == "in_progress" && (string?)nativeTask["state"] == "in-progress" &&
    (string?)task["subtasks"]!.AsArray()[0]!["status"] == "done" && (string?)nativeTask["subtasks"]!.AsArray()[0]!["state"] == "done", "RED and ancestors");
nativeGreen["state"] = "ready";
expectedBacklog["plan_version"] = "0.1.729";
chunk["readiness"] = "RS1064 admits only C03/T1/G for bounded CSR/CSC production; RED remains done, C03 and T1 remain in progress. VERIFY, T2-T5, C02, C04 and C05 remain not-ready.";
chunk["refinement"] = "Preserve RS1056 prerequisites, explicit C02 integrated gate and all HOLDs. Retain the original C03 deliverables and acceptance unchanged. T1 is the only selected candidate; T2-T5 need separate named justified slices and retained M3 gates. No downstream demand, interval API, provider or wider capacity admission. RS1059 binds the exact future M18SparseStorageRedTests fixture, independent RS1058 witnesses and retained M3W01C02Tests command; no implementation or compiled new capability asserted. RS1060 stages independent literal, exhaustive, boundary, refusal and ownership RED witnesses and a compiled-signature absence observation; no implementation or GREEN admission. RS1061 closes RED on the observed 25/25 focused tests, including eight RED witnesses and four absent candidate signatures. Proposed bounded row/column traversal and the separate local measurement protocol are binding before GREEN readiness; no measured candidate costs or production implementation asserted. RS1062 and RS1063 establish and dispose candidate-only costs; RS1064 binds the exact four production methods, the parameterized X64 allocation ceilings, phase traversal, independent witnesses and retained M3 gate. Actual production measurement and qualification remain required; no implementation or API/Discovery admission by this readiness run.";
foreach (var item in new string[] { "docs/planning/decisions/m18-sparse-storage-candidate-observation-rs1062.md", "tests/projects/dw.tools.math.numerics.tests/M18SparseStorageCandidateObservationTests.cs", "docs/planning/decisions/m18-sparse-storage-cost-disposition-rs1063.md", "docs/planning/ValidateM18SparseStorageCostDisposition.cs", ".aura/workflow/reports/RS1061/attempt-002.json", ".workflow/runs/RS1061/preparation-proof.json", ".aura/workflow/reports/RS1062/attempt-001.json", ".workflow/runs/RS1062/preparation-proof.json", ".aura/workflow/reports/RS1063/attempt-001.json", ".workflow/runs/RS1063/preparation-proof.json", "docs/planning/decisions/m18-sparse-storage-green-readiness-rs1064.md", "docs/planning/ValidateM18SparseStorageGreenReadiness.cs" }) chunk["files"]!.AsArray().Add((JsonNode?)JsonValue.Create(item));
foreach (var item in new string[] { "docs/planning/decisions/m18-sparse-storage-candidate-observation-rs1062.md", "tests/projects/dw.tools.math.numerics.tests/M18SparseStorageCandidateObservationTests.cs", "docs/planning/decisions/m18-sparse-storage-cost-disposition-rs1063.md", "docs/planning/ValidateM18SparseStorageCostDisposition.cs", ".aura/workflow/reports/RS1061/attempt-002.json", ".workflow/runs/RS1061/preparation-proof.json", ".aura/workflow/reports/RS1062/attempt-001.json", ".workflow/runs/RS1062/preparation-proof.json", ".aura/workflow/reports/RS1063/attempt-001.json", ".workflow/runs/RS1063/preparation-proof.json", "docs/planning/decisions/m18-sparse-storage-green-readiness-rs1064.md", "docs/planning/ValidateM18SparseStorageGreenReadiness.cs" }) chunk["evidence"]!.AsArray().Add((JsonNode?)JsonValue.Create(item));
foreach (var item in new string[] { "dotnet test tests/projects/dw.tools.math.numerics.tests/dw.tools.math.numerics.tests.csproj --configuration Release --filter \"FullyQualifiedName~M18SparseStorageRedTests|FullyQualifiedName~M3W01C02Tests|FullyQualifiedName~M18SparseStorageCandidateObservationTests\" --logger \"console;verbosity=detailed\" -p:RestoreLockedMode=true -p:NuGetAudit=true -p:NuGetAuditMode=all -p:NuGetAuditLevel=low -warnaserror" }) chunk["commands"]!.AsArray().Add((JsonNode?)JsonValue.Create(item));
green["status"] = "ready";
foreach (var item in new string[] { "docs/planning/decisions/m18-sparse-storage-candidate-observation-rs1062.md", "tests/projects/dw.tools.math.numerics.tests/M18SparseStorageCandidateObservationTests.cs", "docs/planning/decisions/m18-sparse-storage-cost-disposition-rs1063.md", "docs/planning/ValidateM18SparseStorageCostDisposition.cs", ".aura/workflow/reports/RS1061/attempt-002.json", ".workflow/runs/RS1061/preparation-proof.json", ".aura/workflow/reports/RS1062/attempt-001.json", ".workflow/runs/RS1062/preparation-proof.json", ".aura/workflow/reports/RS1063/attempt-001.json", ".workflow/runs/RS1063/preparation-proof.json", "docs/planning/decisions/m18-sparse-storage-green-readiness-rs1064.md", "docs/planning/ValidateM18SparseStorageGreenReadiness.cs" }) green["evidence"]!.AsArray().Add((JsonNode?)JsonValue.Create(item));
Need(JsonNode.DeepEquals(expectedBacklog, actualBacklog), "unexpected product delta or lost requirement");
Need(JsonNode.DeepEquals(expectedPlan, actualPlan), "unexpected native delta or changed HOLD");
var report = JsonNode.Parse(File.ReadAllText(".aura/workflow/reports/RS1063/attempt-001.json"))!;
Need((string?)report["outcome"] == "succeeded" && (int?)report["attempt"] == 1 &&
    (bool?)report["priorInvocationFailures"]!["firstPassSucceeded"] == true &&
    report["boundaryViolations"]!.AsArray().Count == 0 && report["progress"]!["transitions"]!.AsArray().Count == 0, "durable cost disposition");
var evidence = report["validations"]!.AsArray().Single(x => (string?)x?["Id"] == "math-rs1063-candidate-and-retained-m3")!;
var output = (string?)evidence["StandardOutput"] ?? "";
Need((int?)evidence["ExitCode"] == 0 && output.Contains("Total tests: 28", StringComparison.Ordinal) &&
    output.Split('\n').Count(x => x.TrimStart().StartsWith("M18-SPARSE-", StringComparison.Ordinal)) == 82 &&
    output.Contains("M18-SPARSE-OBSERVATION|cases=8|candidateDirections=32|retainedContext=16|samplesPerDirection=5|PASS", StringComparison.Ordinal), "cost replay rows");
Console.WriteLine("MATH-RS1064-GREEN-READINESS|ready=1|priorTests=28|observationRows=82|otherDelta=0|PASS");
