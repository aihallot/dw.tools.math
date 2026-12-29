#:property PublishAot=false
using System.Diagnostics;
using System.Text;
using System.Text.Json.Nodes;

const string baseline = "cb8b563b27fcbb26c70c236e620a464c74a956f5";
static void Need(bool condition, string detail)
{
    if (!condition) throw new InvalidDataException("MATH-RS1059: " + detail);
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
Need((string?)expectedBacklog["plan_version"] == "0.1.725", "baseline version");
var chunk = expectedBacklog["chunks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C03")!;
var task = chunk["tasks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C03-T1")!;
var red = task["subtasks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C03-T1-R")!;
var phase = expectedPlan["milestones"]!.AsArray().Single(x => (string?)x?["id"] == "M18")!["workPackages"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01")!["phases"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C03")!;
var nativeTask = phase["tasks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C03-T1")!;
var nativeRed = nativeTask["subtasks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C03-T1-R")!;
foreach (var node in new[] { chunk, task, red })
{
    Need((string?)node["status"] == "planned", "baseline product state");
    node["status"] = "ready";
}
foreach (var node in new[] { phase, nativeTask, nativeRed })
{
    Need((string?)node["state"] == "not-ready", "baseline native state");
    node["state"] = "ready";
}
expectedBacklog["plan_version"] = "0.1.726";
foreach (var path in new[] { "src/projects/dw.tools.math.numerics/NumericalMatrices.cs", "src/projects/dw.tools.math.numerics/BoundedLinearAlgebra64.cs", "src/projects/dw.tools.math.numerics/dw.tools.math.numerics.csproj", "src/projects/dw.tools.math.numerics/packages.lock.json", "tests/projects/dw.tools.math.numerics.tests/M3W01C02Tests.cs", "tests/projects/dw.tools.math.numerics.tests/M3W01C03T2Tests.cs", "tests/projects/dw.tools.math.numerics.tests/dw.tools.math.numerics.tests.csproj", "tests/projects/dw.tools.math.numerics.tests/packages.lock.json", "docs/planning/decisions/m3-w01-c03-svd-scope.md", "global.json", "Directory.Packages.props", "docs/planning/decisions/m18-sparse-storage-red-readiness-rs1059.md", "docs/planning/ValidateM18SparseStorageRedReadiness.cs", ".aura/workflow/reports/RS1058/attempt-001.json", ".workflow/runs/RS1058/preparation-proof.json" }) chunk["files"]!.AsArray().Add((JsonNode?)JsonValue.Create(path));
foreach (var path in new[] { "docs/planning/decisions/m18-sparse-storage-red-readiness-rs1059.md", "docs/planning/ValidateM18SparseStorageRedReadiness.cs", ".aura/workflow/reports/RS1058/attempt-001.json", ".workflow/runs/RS1058/preparation-proof.json" }) chunk["evidence"]!.AsArray().Add((JsonNode?)JsonValue.Create(path));
Need(chunk["commands"]!.AsArray().Count == 0, "baseline command count");
foreach (var command in new[] { "dotnet run --file docs/planning/ValidatePlan.cs -- --check", "dotnet test tests/projects/dw.tools.math.numerics.tests/dw.tools.math.numerics.tests.csproj --configuration Release --filter FullyQualifiedName~M3W01C02Tests --logger \"console;verbosity=detailed\" -p:RestoreLockedMode=true -p:NuGetAudit=true -p:NuGetAuditMode=all -p:NuGetAuditLevel=low -warnaserror" }) chunk["commands"]!.AsArray().Add((JsonNode?)JsonValue.Create(command));
chunk["readiness"] = "RS1059 admits only C03/T1/R for bounded canonical CSR/CSC RED; C03 and T1 are ready ancestors, GREEN, VERIFY, T2-T5, C02, C04 and C05 remain not-ready.";
chunk["refinement"] = "Preserve RS1056 prerequisites, explicit C02 integrated gate and all HOLDs. Retain the original C03 deliverables and acceptance unchanged. T1 is the only selected candidate; T2-T5 need separate named justified slices and retained M3 gates. No downstream demand, interval API, provider or wider capacity admission. RS1059 binds the exact future M18SparseStorageRedTests fixture, independent RS1058 witnesses and retained M3W01C02Tests command; no implementation or compiled new capability asserted.";
Need(JsonNode.DeepEquals(expectedBacklog, actualBacklog), "unexpected product delta or lost requirement");
Need(JsonNode.DeepEquals(expectedPlan, actualPlan), "unexpected native delta or changed HOLD");
Console.WriteLine("MATH-RS1059-READINESS|ready=3|red=1|otherDelta=0|PASS");
