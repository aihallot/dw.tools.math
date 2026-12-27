#:property PublishAot=false
using System.Diagnostics;
using System.Text;
using System.Text.Json.Nodes;

const string baseline = "9f722cc5d07999a43046fc150ba9148e968a6b9f";
static void Need(bool condition, string detail)
{
    if (!condition) throw new InvalidDataException("MATH-RS1056: " + detail);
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
static JsonArray Strings(string[] values)
{
    var result = new JsonArray();
    foreach (var value in values) result.Add((JsonNode?)JsonValue.Create(value));
    return result;
}
static JsonNode Chunk(JsonObject root, string id) => root["chunks"]!.AsArray().Single(x => (string?)x?["id"] == id)!;
static JsonNode Phase(JsonObject root, string id) => root["milestones"]!.AsArray().Single(x => (string?)x?["id"] == "M18")!["workPackages"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01")!["phases"]!.AsArray().Single(x => (string?)x?["id"] == id)!;
Need(args is ["--check"], "expected --check");
const string backlogPath = "docs/planning/backlog.json";
const string planPath = ".aura/workflow/plan/project.json";
var expectedBacklog = Pinned(baseline, backlogPath);
var expectedPlan = Pinned(baseline, planPath);
var currentBacklog = JsonNode.Parse(File.ReadAllText(backlogPath))!.AsObject();
var currentPlan = JsonNode.Parse(File.ReadAllText(planPath))!.AsObject();
Need((string?)expectedBacklog["plan_version"] == "0.1.722", "baseline version");
expectedBacklog["plan_version"] = "0.1.723";
var c0 = Chunk(expectedBacklog, "M18-W01-C03");
var n0 = Phase(expectedPlan, "M18-W01-C03");
Need(JsonNode.DeepEquals(c0["depends_on"], Strings(new[] { "M18-W01-C02" })) && JsonNode.DeepEquals(n0["dependsOn"], Strings(new[] { "M18-W01-C02" })), "baseline M18-W01-C03 edge");
Need((string?)c0["status"] == "planned" && (string?)n0["state"] == "not-ready", "baseline M18-W01-C03 lifecycle");
c0["depends_on"] = Strings(new[] { "M18-W01-C01", "M3-W01-C02", "M3-W01-C03" });
n0["dependsOn"] = Strings(new[] { "M18-W01-C01", "M3-W01-C02", "M3-W01-C03" });
c0["readiness"] = "RS1056 reconciles C03 prerequisites to completed C01 and M3 matrix/factorization contracts. C03 and its leaves remain planned/not-ready until a named bounded slice and independent acceptance are established.";
c0["refinement"] = "Owner-approved option A, RS1055 scientific disposition implemented as two dependency-list changes. C02 stays deferred; any enclosure-specific work requires C02 acceptance, and the integrated C05 gate explicitly requires C02. No new API/provider, readiness or acceptance reduction.";
c0["files"] = Strings(new[] { "docs/planning/decisions/m18-linear-algebra-dependency-review-rs1055.md", "docs/planning/decisions/m18-interval-frontier-rs1054.md", ".aura/workflow/reports/RS1054/attempt-001.json", ".workflow/runs/RS1054/preparation-proof.json", "docs/planning/decisions/m18-linear-algebra-dependency-reconciliation-rs1056.md", "docs/planning/ValidateM18LinearAlgebraDependencyReconciliation.cs", ".aura/workflow/reports/RS1055/attempt-001.json", ".workflow/runs/RS1055/preparation-proof.json" });
c0["evidence"] = Strings(new[] { "docs/planning/decisions/m18-linear-algebra-dependency-review-rs1055.md", "docs/planning/decisions/m18-interval-frontier-rs1054.md", ".aura/workflow/reports/RS1054/attempt-001.json", ".workflow/runs/RS1054/preparation-proof.json", "docs/planning/decisions/m18-linear-algebra-dependency-reconciliation-rs1056.md", "docs/planning/ValidateM18LinearAlgebraDependencyReconciliation.cs", ".aura/workflow/reports/RS1055/attempt-001.json", ".workflow/runs/RS1055/preparation-proof.json" });
var c1 = Chunk(expectedBacklog, "M18-W01-C05");
var n1 = Phase(expectedPlan, "M18-W01-C05");
Need(JsonNode.DeepEquals(c1["depends_on"], Strings(new[] { "M18-W01-C04", "M15-W01-C04", "M17-W02-C03", "M13-W02-C05" })) && JsonNode.DeepEquals(n1["dependsOn"], Strings(new[] { "M18-W01-C04", "M15-W01-C04", "M17-W02-C03", "M13-W02-C05" })), "baseline M18-W01-C05 edge");
Need((string?)c1["status"] == "planned" && (string?)n1["state"] == "not-ready", "baseline M18-W01-C05 lifecycle");
c1["depends_on"] = Strings(new[] { "M18-W01-C04", "M15-W01-C04", "M17-W02-C03", "M13-W02-C05", "M18-W01-C02" });
n1["dependsOn"] = Strings(new[] { "M18-W01-C04", "M15-W01-C04", "M17-W02-C03", "M13-W02-C05", "M18-W01-C02" });
c1["readiness"] = "RS1056 adds C02 explicitly to the integrated gate, retaining C04 and all existing cross-milestone prerequisites. C05 and its leaves remain planned/not-ready; interval containment and precision/refusal acceptance are unchanged.";
c1["files"] = Strings(new[] { "docs/planning/decisions/m18-linear-algebra-dependency-reconciliation-rs1056.md", "docs/planning/ValidateM18LinearAlgebraDependencyReconciliation.cs", ".aura/workflow/reports/RS1055/attempt-001.json", ".workflow/runs/RS1055/preparation-proof.json" });
c1["evidence"] = Strings(new[] { "docs/planning/decisions/m18-linear-algebra-dependency-reconciliation-rs1056.md", "docs/planning/ValidateM18LinearAlgebraDependencyReconciliation.cs", ".aura/workflow/reports/RS1055/attempt-001.json", ".workflow/runs/RS1055/preparation-proof.json" });
Need(JsonNode.DeepEquals(expectedPlan, currentPlan), "native graph differs beyond two approved edits");
Need(JsonNode.DeepEquals(expectedBacklog, currentBacklog), "canonical roadmap differs beyond approved edits and traceability");
Console.WriteLine("MATH-RS1056-DEPENDENCIES|product=2|native=2|stateChanges=0|otherDelta=0|PASS");
