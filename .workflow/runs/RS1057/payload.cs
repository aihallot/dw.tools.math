using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;

var p = PayloadContext.Create();
p.Require.JsonValueEquals(".aura/workflow/reports/RS1056/attempt-001.json", "/outcome", JsonValue.Create("succeeded"));
p.Require.JsonValueEquals(".aura/workflow/reports/RS1056/attempt-001.json", "/boundaryViolations", new JsonArray());
p.Require.JsonValueEquals(".workflow/runs/RS1056/preparation-proof.json", "/payloadCompiled", JsonValue.Create(true));
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json", "/plan_version", JsonValue.Create("0.1.723"), JsonValue.Create("0.1.724"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m18-sparse-storage-frontier-rs1057.md"));
p.Json.EditObject("docs/planning/backlog.json", root =>
{
    var c03 = root["chunks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C03")!;
    var task = c03["tasks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C03-T1")!;
    if ((string?)c03["status"] != "planned" || (string?)task["status"] != "planned" ||
        task["subtasks"]!.AsArray().Count != 3 || task["subtasks"]!.AsArray().Any(n => (string?)n?["status"] != "planned") ||
        !c03["depends_on"]!.AsArray().Select(x => x!.GetValue<string>()).SequenceEqual(new[] { "M18-W01-C01", "M3-W01-C02", "M3-W01-C03" }, StringComparer.Ordinal))
        throw new InvalidOperationException("Unexpected bounded C03 state.");
    var target = (string?)root["plan_version"] == "0.1.724";
    const string readiness = "RS1057 selects the already accepted bounded CSR/CSC storage interchange candidate over existing SparseMatrix64; no separate downstream demand has been verified. C03 remains planned/not-ready pending bounded task decomposition and exact RED admission.";
    const string refinement = "Preserve RS1056 dependency reconciliation and M3 scope. First candidate: canonical zero-based CSR/CSC import/export using retained SparseMatrix64 coordinates and 4096-cell/entry caps, independent literal/negative/replay oracles, explicit copy and work bounds. Wider matrices, sparse solves, norms, spectral algorithms and all enclosure/provider work remain outside this slice; retain remaining C03 acceptance.";
    if ((string?)c03["readiness"] != (target ? readiness : "RS1056 reconciles C03 prerequisites to completed C01 and M3 matrix/factorization contracts. C03 and its leaves remain planned/not-ready until a named bounded slice and independent acceptance are established.") ||
        (string?)c03["refinement"] != (target ? refinement : "Owner-approved option A, RS1055 scientific disposition implemented as two dependency-list changes. C02 stays deferred; any enclosure-specific work requires C02 acceptance, and the integrated C05 gate explicitly requires C02. No new API/provider, readiness or acceptance reduction.") ||
        !c03["evidence"]!.AsArray().Select(x => x!.GetValue<string>()).SequenceEqual(target ? new[] { "docs/planning/decisions/m18-linear-algebra-dependency-review-rs1055.md", "docs/planning/decisions/m18-interval-frontier-rs1054.md", ".aura/workflow/reports/RS1054/attempt-001.json", ".workflow/runs/RS1054/preparation-proof.json", "docs/planning/decisions/m18-linear-algebra-dependency-reconciliation-rs1056.md", "docs/planning/ValidateM18LinearAlgebraDependencyReconciliation.cs", ".aura/workflow/reports/RS1055/attempt-001.json", ".workflow/runs/RS1055/preparation-proof.json", "docs/planning/decisions/m18-sparse-storage-frontier-rs1057.md", ".aura/workflow/reports/RS1056/attempt-001.json", ".workflow/runs/RS1056/preparation-proof.json" } : new[] { "docs/planning/decisions/m18-linear-algebra-dependency-review-rs1055.md", "docs/planning/decisions/m18-interval-frontier-rs1054.md", ".aura/workflow/reports/RS1054/attempt-001.json", ".workflow/runs/RS1054/preparation-proof.json", "docs/planning/decisions/m18-linear-algebra-dependency-reconciliation-rs1056.md", "docs/planning/ValidateM18LinearAlgebraDependencyReconciliation.cs", ".aura/workflow/reports/RS1055/attempt-001.json", ".workflow/runs/RS1055/preparation-proof.json" }, StringComparer.Ordinal) ||
        !c03["files"]!.AsArray().Select(x => x!.GetValue<string>()).SequenceEqual(target ? new[] { "docs/planning/decisions/m18-linear-algebra-dependency-review-rs1055.md", "docs/planning/decisions/m18-interval-frontier-rs1054.md", ".aura/workflow/reports/RS1054/attempt-001.json", ".workflow/runs/RS1054/preparation-proof.json", "docs/planning/decisions/m18-linear-algebra-dependency-reconciliation-rs1056.md", "docs/planning/ValidateM18LinearAlgebraDependencyReconciliation.cs", ".aura/workflow/reports/RS1055/attempt-001.json", ".workflow/runs/RS1055/preparation-proof.json", "docs/planning/decisions/m18-sparse-storage-frontier-rs1057.md", ".aura/workflow/reports/RS1056/attempt-001.json", ".workflow/runs/RS1056/preparation-proof.json" } : new[] { "docs/planning/decisions/m18-linear-algebra-dependency-review-rs1055.md", "docs/planning/decisions/m18-interval-frontier-rs1054.md", ".aura/workflow/reports/RS1054/attempt-001.json", ".workflow/runs/RS1054/preparation-proof.json", "docs/planning/decisions/m18-linear-algebra-dependency-reconciliation-rs1056.md", "docs/planning/ValidateM18LinearAlgebraDependencyReconciliation.cs", ".aura/workflow/reports/RS1055/attempt-001.json", ".workflow/runs/RS1055/preparation-proof.json" }, StringComparer.Ordinal))
        throw new InvalidOperationException("Unexpected sparse frontier baseline or target.");
    if (!target)
    {
        c03["readiness"] = readiness;
        c03["refinement"] = refinement;
        c03["evidence"] = p.Json.StringArray(new[] { "docs/planning/decisions/m18-linear-algebra-dependency-review-rs1055.md", "docs/planning/decisions/m18-interval-frontier-rs1054.md", ".aura/workflow/reports/RS1054/attempt-001.json", ".workflow/runs/RS1054/preparation-proof.json", "docs/planning/decisions/m18-linear-algebra-dependency-reconciliation-rs1056.md", "docs/planning/ValidateM18LinearAlgebraDependencyReconciliation.cs", ".aura/workflow/reports/RS1055/attempt-001.json", ".workflow/runs/RS1055/preparation-proof.json", "docs/planning/decisions/m18-sparse-storage-frontier-rs1057.md", ".aura/workflow/reports/RS1056/attempt-001.json", ".workflow/runs/RS1056/preparation-proof.json" });
        c03["files"] = p.Json.StringArray(new[] { "docs/planning/decisions/m18-linear-algebra-dependency-review-rs1055.md", "docs/planning/decisions/m18-interval-frontier-rs1054.md", ".aura/workflow/reports/RS1054/attempt-001.json", ".workflow/runs/RS1054/preparation-proof.json", "docs/planning/decisions/m18-linear-algebra-dependency-reconciliation-rs1056.md", "docs/planning/ValidateM18LinearAlgebraDependencyReconciliation.cs", ".aura/workflow/reports/RS1055/attempt-001.json", ".workflow/runs/RS1055/preparation-proof.json", "docs/planning/decisions/m18-sparse-storage-frontier-rs1057.md", ".aura/workflow/reports/RS1056/attempt-001.json", ".workflow/runs/RS1056/preparation-proof.json" });
        root["plan_version"] = "0.1.724";
    }
});
foreach (var id in new[] { "M17", "M17-W02", "M13", "M14", "M15", "M16" }) p.ProjectPlan.RequireNodeState(id, "blocked");
foreach (var id in new[] { "M17-W02-C01", "M17-W02-C02", "M14-W02-C03", "M18-W01-C01", "M18-W01-C01-T1", "M18-W01-C01-T1-A", "M18-W01-C01-T1-B", "M18-W01-C01-T1-C", "M3-W01-C02", "M3-W01-C03" }) p.ProjectPlan.RequireNodeState(id, "done");
foreach (var id in new[] { "M17-W02-C03", "M14-W02-C04", "M13-W02-C05", "M18-W01-C02", "M18-W01-C02-T1", "M18-W01-C02-T1-R", "M18-W01-C02-T1-G", "M18-W01-C02-T1-V", "M18-W01-C03", "M18-W01-C03-T1", "M18-W01-C03-T1-R", "M18-W01-C03-T1-G", "M18-W01-C03-T1-V", "M18-W01-C04", "M18-W01-C05" }) p.ProjectPlan.RequireNodeState(id, "not-ready");
foreach (var id in new[] { "M18", "M18-W01" }) p.ProjectPlan.RequireNodeState(id, "in-progress");
using (var renderer = new Process { StartInfo = new ProcessStartInfo { FileName = "dotnet", WorkingDirectory = p.RepositoryRoot, UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true } })
{
    foreach (var arg in new[] { "run", "--file", "docs/planning/ValidatePlan.cs", "--", "--write" }) renderer.StartInfo.ArgumentList.Add(arg);
    if (!renderer.Start()) throw new InvalidOperationException("Planning renderer unavailable.");
    var stdout = renderer.StandardOutput.ReadToEndAsync(); var stderr = renderer.StandardError.ReadToEndAsync();
    if (!renderer.WaitForExit(240000)) { renderer.Kill(entireProcessTree: true); throw new TimeoutException("Planning renderer timed out."); }
    var output = stdout.GetAwaiter().GetResult() + "\n" + stderr.GetAwaiter().GetResult();
    Console.WriteLine(output);
    if (renderer.ExitCode != 0) throw new InvalidOperationException("Planning renderer failed: " + output);
}
return p.Complete();
