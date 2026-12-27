using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;

var p = PayloadContext.Create();
p.Require.JsonValueEquals(".aura/workflow/reports/RS1055/attempt-001.json", "/outcome", JsonValue.Create("succeeded"));
p.Require.JsonValueEquals(".aura/workflow/reports/RS1055/attempt-001.json", "/boundaryViolations", new JsonArray());
p.Require.JsonValueEquals(".workflow/runs/RS1055/preparation-proof.json", "/payloadCompiled", JsonValue.Create(true));
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json", "/plan_version", JsonValue.Create("0.1.722"), JsonValue.Create("0.1.723"));

p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m18-linear-algebra-dependency-reconciliation-rs1056.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM18LinearAlgebraDependencyReconciliation.cs"));
p.Json.EditObject("docs/planning/backlog.json", root =>
{
    var target = (string?)root["plan_version"] == "0.1.723";
    var c0 = root["chunks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C03")!;
    if ((string?)c0["status"] != "planned" || !c0["depends_on"]!.AsArray().Select(x => x!.GetValue<string>()).SequenceEqual(target ? new[] { "M18-W01-C01", "M3-W01-C02", "M3-W01-C03" } : new[] { "M18-W01-C02" }, StringComparer.Ordinal))
        throw new InvalidOperationException("Unexpected product dependency state M18-W01-C03.");
    var c1 = root["chunks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C05")!;
    if ((string?)c1["status"] != "planned" || !c1["depends_on"]!.AsArray().Select(x => x!.GetValue<string>()).SequenceEqual(target ? new[] { "M18-W01-C04", "M15-W01-C04", "M17-W02-C03", "M13-W02-C05", "M18-W01-C02" } : new[] { "M18-W01-C04", "M15-W01-C04", "M17-W02-C03", "M13-W02-C05" }, StringComparer.Ordinal))
        throw new InvalidOperationException("Unexpected product dependency state M18-W01-C05.");
    if ((string?)c0["readiness"] != (target ? "RS1056 reconciles C03 prerequisites to completed C01 and M3 matrix/factorization contracts. C03 and its leaves remain planned/not-ready until a named bounded slice and independent acceptance are established." : "RS1055 dependency review: C03 remains planned and not-ready. Bounded finite-binary64 linear algebra does not require C02 interval arithmetic; a separate controlled native/product dependency reconciliation and exact slice readiness review are required.")) throw new InvalidOperationException("Unexpected M18-W01-C03 readiness.");
    if (!target) c0["readiness"] = "RS1056 reconciles C03 prerequisites to completed C01 and M3 matrix/factorization contracts. C03 and its leaves remain planned/not-ready until a named bounded slice and independent acceptance are established.";
    if ((string?)c0["refinement"] != (target ? "Owner-approved option A, RS1055 scientific disposition implemented as two dependency-list changes. C02 stays deferred; any enclosure-specific work requires C02 acceptance, and the integrated C05 gate explicitly requires C02. No new API/provider, readiness or acceptance reduction." : "Owner-approved option A: retain C02 deferral; propose C03 prerequisites C01 and qualified M3 matrix/factorization contracts, keeping C02 explicit at the integrated C05 gate and for any enclosure-specific operation. Preserve all accepted deliverables and M13-M17 HOLDs.")) throw new InvalidOperationException("Unexpected M18-W01-C03 refinement.");
    if (!target) c0["refinement"] = "Owner-approved option A, RS1055 scientific disposition implemented as two dependency-list changes. C02 stays deferred; any enclosure-specific work requires C02 acceptance, and the integrated C05 gate explicitly requires C02. No new API/provider, readiness or acceptance reduction.";
    if (!c0["files"]!.AsArray().Select(x => x!.GetValue<string>()).SequenceEqual(target ? new[] { "docs/planning/decisions/m18-linear-algebra-dependency-review-rs1055.md", "docs/planning/decisions/m18-interval-frontier-rs1054.md", ".aura/workflow/reports/RS1054/attempt-001.json", ".workflow/runs/RS1054/preparation-proof.json", "docs/planning/decisions/m18-linear-algebra-dependency-reconciliation-rs1056.md", "docs/planning/ValidateM18LinearAlgebraDependencyReconciliation.cs", ".aura/workflow/reports/RS1055/attempt-001.json", ".workflow/runs/RS1055/preparation-proof.json" } : new[] { "docs/planning/decisions/m18-linear-algebra-dependency-review-rs1055.md", "docs/planning/decisions/m18-interval-frontier-rs1054.md", ".aura/workflow/reports/RS1054/attempt-001.json", ".workflow/runs/RS1054/preparation-proof.json" }, StringComparer.Ordinal)) throw new InvalidOperationException("Unexpected M18-W01-C03 files.");
    if (!target) c0["files"] = p.Json.StringArray(new[] { "docs/planning/decisions/m18-linear-algebra-dependency-review-rs1055.md", "docs/planning/decisions/m18-interval-frontier-rs1054.md", ".aura/workflow/reports/RS1054/attempt-001.json", ".workflow/runs/RS1054/preparation-proof.json", "docs/planning/decisions/m18-linear-algebra-dependency-reconciliation-rs1056.md", "docs/planning/ValidateM18LinearAlgebraDependencyReconciliation.cs", ".aura/workflow/reports/RS1055/attempt-001.json", ".workflow/runs/RS1055/preparation-proof.json" });
    if (!c0["evidence"]!.AsArray().Select(x => x!.GetValue<string>()).SequenceEqual(target ? new[] { "docs/planning/decisions/m18-linear-algebra-dependency-review-rs1055.md", "docs/planning/decisions/m18-interval-frontier-rs1054.md", ".aura/workflow/reports/RS1054/attempt-001.json", ".workflow/runs/RS1054/preparation-proof.json", "docs/planning/decisions/m18-linear-algebra-dependency-reconciliation-rs1056.md", "docs/planning/ValidateM18LinearAlgebraDependencyReconciliation.cs", ".aura/workflow/reports/RS1055/attempt-001.json", ".workflow/runs/RS1055/preparation-proof.json" } : new[] { "docs/planning/decisions/m18-linear-algebra-dependency-review-rs1055.md", "docs/planning/decisions/m18-interval-frontier-rs1054.md", ".aura/workflow/reports/RS1054/attempt-001.json", ".workflow/runs/RS1054/preparation-proof.json" }, StringComparer.Ordinal)) throw new InvalidOperationException("Unexpected M18-W01-C03 evidence.");
    if (!target) c0["evidence"] = p.Json.StringArray(new[] { "docs/planning/decisions/m18-linear-algebra-dependency-review-rs1055.md", "docs/planning/decisions/m18-interval-frontier-rs1054.md", ".aura/workflow/reports/RS1054/attempt-001.json", ".workflow/runs/RS1054/preparation-proof.json", "docs/planning/decisions/m18-linear-algebra-dependency-reconciliation-rs1056.md", "docs/planning/ValidateM18LinearAlgebraDependencyReconciliation.cs", ".aura/workflow/reports/RS1055/attempt-001.json", ".workflow/runs/RS1055/preparation-proof.json" });
    if ((string?)c1["readiness"] != (target ? "RS1056 adds C02 explicitly to the integrated gate, retaining C04 and all existing cross-milestone prerequisites. C05 and its leaves remain planned/not-ready; interval containment and precision/refusal acceptance are unchanged." : "Planned only. Refine the exact existing API, source/test mutation paths, independent oracle, actual command, cost, failure behavior and any large-block split before readiness.")) throw new InvalidOperationException("Unexpected M18-W01-C05 readiness.");
    if (!target) c1["readiness"] = "RS1056 adds C02 explicitly to the integrated gate, retaining C04 and all existing cross-milestone prerequisites. C05 and its leaves remain planned/not-ready; interval containment and precision/refusal acceptance are unchanged.";
    if (!c1["files"]!.AsArray().Select(x => x!.GetValue<string>()).SequenceEqual(target ? new[] { "docs/planning/decisions/m18-linear-algebra-dependency-reconciliation-rs1056.md", "docs/planning/ValidateM18LinearAlgebraDependencyReconciliation.cs", ".aura/workflow/reports/RS1055/attempt-001.json", ".workflow/runs/RS1055/preparation-proof.json" } : Array.Empty<string>(), StringComparer.Ordinal)) throw new InvalidOperationException("Unexpected M18-W01-C05 files.");
    if (!target) c1["files"] = p.Json.StringArray(new[] { "docs/planning/decisions/m18-linear-algebra-dependency-reconciliation-rs1056.md", "docs/planning/ValidateM18LinearAlgebraDependencyReconciliation.cs", ".aura/workflow/reports/RS1055/attempt-001.json", ".workflow/runs/RS1055/preparation-proof.json" });
    if (!c1["evidence"]!.AsArray().Select(x => x!.GetValue<string>()).SequenceEqual(target ? new[] { "docs/planning/decisions/m18-linear-algebra-dependency-reconciliation-rs1056.md", "docs/planning/ValidateM18LinearAlgebraDependencyReconciliation.cs", ".aura/workflow/reports/RS1055/attempt-001.json", ".workflow/runs/RS1055/preparation-proof.json" } : Array.Empty<string>(), StringComparer.Ordinal)) throw new InvalidOperationException("Unexpected M18-W01-C05 evidence.");
    if (!target) c1["evidence"] = p.Json.StringArray(new[] { "docs/planning/decisions/m18-linear-algebra-dependency-reconciliation-rs1056.md", "docs/planning/ValidateM18LinearAlgebraDependencyReconciliation.cs", ".aura/workflow/reports/RS1055/attempt-001.json", ".workflow/runs/RS1055/preparation-proof.json" });
    if (!target)
    {
        c0["depends_on"] = p.Json.StringArray(new[] { "M18-W01-C01", "M3-W01-C02", "M3-W01-C03" });
        c1["depends_on"] = p.Json.StringArray(new[] { "M18-W01-C04", "M15-W01-C04", "M17-W02-C03", "M13-W02-C05", "M18-W01-C02" });
        root["plan_version"] = "0.1.723";
    }
});
p.Json.EditObject(".aura/workflow/plan/project.json", root =>
{
    var milestone = root["milestones"]!.AsArray().Single(x => (string?)x?["id"] == "M18")!;
    var wp = milestone["workPackages"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01")!;
    var phases = wp["phases"]!.AsArray();
    var n0 = phases.Single(x => (string?)x?["id"] == "M18-W01-C03")!;
    if ((string?)n0["state"] != "not-ready") throw new InvalidOperationException("Unexpected native M18-W01-C03 state.");
    var d0 = n0["dependsOn"]!.AsArray().Select(x => x!.GetValue<string>()).ToArray();
    var n1 = phases.Single(x => (string?)x?["id"] == "M18-W01-C05")!;
    if ((string?)n1["state"] != "not-ready") throw new InvalidOperationException("Unexpected native M18-W01-C05 state.");
    var d1 = n1["dependsOn"]!.AsArray().Select(x => x!.GetValue<string>()).ToArray();
    bool baseline = d0.SequenceEqual(new[] { "M18-W01-C02" }, StringComparer.Ordinal) && d1.SequenceEqual(new[] { "M18-W01-C04", "M15-W01-C04", "M17-W02-C03", "M13-W02-C05" }, StringComparer.Ordinal);
    bool target = d0.SequenceEqual(new[] { "M18-W01-C01", "M3-W01-C02", "M3-W01-C03" }, StringComparer.Ordinal) && d1.SequenceEqual(new[] { "M18-W01-C04", "M15-W01-C04", "M17-W02-C03", "M13-W02-C05", "M18-W01-C02" }, StringComparer.Ordinal);
    if (!baseline && !target) throw new InvalidOperationException("Unexpected native dependency pair.");
    if (baseline)
    {
        n0["dependsOn"] = p.Json.StringArray(new[] { "M18-W01-C01", "M3-W01-C02", "M3-W01-C03" });
        n1["dependsOn"] = p.Json.StringArray(new[] { "M18-W01-C04", "M15-W01-C04", "M17-W02-C03", "M13-W02-C05", "M18-W01-C02" });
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
