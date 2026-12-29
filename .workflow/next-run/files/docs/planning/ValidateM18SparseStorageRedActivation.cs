#:property PublishAot=false
using System.Diagnostics;
using System.Text;
using System.Text.Json.Nodes;

const string baseline = "798371e5539db69142b0a62c0ee7c88eecda3fb9";
static void Need(bool condition, string detail)
{
    if (!condition) throw new InvalidDataException("MATH-RS1060: " + detail);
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
Need((string?)expectedBacklog["plan_version"] == "0.1.726", "baseline version");
var chunk = expectedBacklog["chunks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C03")!;
var task = chunk["tasks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C03-T1")!;
var red = task["subtasks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C03-T1-R")!;
var phase = expectedPlan["milestones"]!.AsArray().Single(x => (string?)x?["id"] == "M18")!["workPackages"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01")!["phases"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C03")!;
var nativeTask = phase["tasks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C03-T1")!;
var nativeRed = nativeTask["subtasks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C03-T1-R")!;
foreach (var node in new[] { chunk, task, red })
{
    Need((string?)node["status"] == "ready", "baseline product state");
    node["status"] = "in_progress";
}
foreach (var node in new[] { phase, nativeTask, nativeRed })
{
    Need((string?)node["state"] == "ready", "baseline native state");
    node["state"] = "in-progress";
}
expectedBacklog["plan_version"] = "0.1.727";
foreach (var path in new[] { "docs/planning/decisions/m18-sparse-storage-red-references-rs1060.md", "docs/planning/ValidateM18SparseStorageRedActivation.cs", "tests/projects/dw.tools.math.numerics.tests/M18SparseStorageRedTests.cs", ".aura/workflow/reports/RS1059/attempt-001.json", ".workflow/runs/RS1059/preparation-proof.json" }) chunk["files"]!.AsArray().Add((JsonNode?)JsonValue.Create(path));
foreach (var path in new[] { "docs/planning/decisions/m18-sparse-storage-red-references-rs1060.md", "docs/planning/ValidateM18SparseStorageRedActivation.cs", "tests/projects/dw.tools.math.numerics.tests/M18SparseStorageRedTests.cs", ".aura/workflow/reports/RS1059/attempt-001.json", ".workflow/runs/RS1059/preparation-proof.json" }) chunk["evidence"]!.AsArray().Add((JsonNode?)JsonValue.Create(path));
chunk["commands"]!.AsArray().Add((JsonNode?)JsonValue.Create("dotnet test tests/projects/dw.tools.math.numerics.tests/dw.tools.math.numerics.tests.csproj --configuration Release --filter \"FullyQualifiedName~M18SparseStorageRedTests|FullyQualifiedName~M3W01C02Tests\" --logger \"console;verbosity=detailed\" -p:RestoreLockedMode=true -p:NuGetAudit=true -p:NuGetAuditMode=all -p:NuGetAuditLevel=low -warnaserror"));
chunk["readiness"] = "RS1060 activates C03/T1/R only; compiled absence and independent frozen witnesses staged for local qualification. GREEN and VERIFY remain not-ready.";
chunk["refinement"] = "Preserve RS1056 prerequisites, explicit C02 integrated gate and all HOLDs. Retain the original C03 deliverables and acceptance unchanged. T1 is the only selected candidate; T2-T5 need separate named justified slices and retained M3 gates. No downstream demand, interval API, provider or wider capacity admission. RS1059 binds the exact future M18SparseStorageRedTests fixture, independent RS1058 witnesses and retained M3W01C02Tests command; no implementation or compiled new capability asserted. RS1060 stages independent literal, exhaustive, boundary, refusal and ownership RED witnesses and a compiled-signature absence observation; no implementation or GREEN admission.";
Need(JsonNode.DeepEquals(expectedBacklog, actualBacklog), "unexpected product delta or lost requirement");
Need(JsonNode.DeepEquals(expectedPlan, actualPlan), "unexpected native delta or changed HOLD");
Console.WriteLine("MATH-RS1060-RED|active=3|otherDelta=0|PASS");
