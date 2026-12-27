using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;

var p = PayloadContext.Create();
p.Require.JsonValueEquals(".aura/workflow/reports/RS1054/attempt-001.json", "/outcome", JsonValue.Create("succeeded"));
p.Require.JsonValueEquals(".aura/workflow/reports/RS1054/attempt-001.json", "/boundaryViolations", new JsonArray());
p.Require.JsonValueEquals(".workflow/runs/RS1054/preparation-proof.json", "/payloadCompiled", JsonValue.Create(true));
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json", "/plan_version", JsonValue.Create("0.1.721"), JsonValue.Create("0.1.722"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m18-linear-algebra-dependency-review-rs1055.md"));
p.Json.EditObject("docs/planning/backlog.json", root =>
{
    var c01 = root["chunks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C01")!;
    var c02 = root["chunks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C02")!;
    var c03 = root["chunks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C03")!;
    var task = c03["tasks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C03-T1")!;
    if ((string?)c01["status"] != "done" || (string?)c02["status"] != "planned" || (string?)c03["status"] != "planned" ||
        !c03["depends_on"]!.AsArray().Select(x => x!.GetValue<string>()).SequenceEqual(new[] { "M18-W01-C02" }, StringComparer.Ordinal) ||
        (string?)task["status"] != "planned" || task["subtasks"]!.AsArray().Count != 3 ||
        task["subtasks"]!.AsArray().Any(n => (string?)n?["status"] != "planned"))
        throw new InvalidOperationException("Unexpected linear algebra dependency state.");
    const string readiness = "RS1055 dependency review: C03 remains planned and not-ready. Bounded finite-binary64 linear algebra does not require C02 interval arithmetic; a separate controlled native/product dependency reconciliation and exact slice readiness review are required.";
    const string refinement = "Owner-approved option A: retain C02 deferral; propose C03 prerequisites C01 and qualified M3 matrix/factorization contracts, keeping C02 explicit at the integrated C05 gate and for any enclosure-specific operation. Preserve all accepted deliverables and M13-M17 HOLDs.";
    string[] evidence = ["docs/planning/decisions/m18-linear-algebra-dependency-review-rs1055.md", "docs/planning/decisions/m18-interval-frontier-rs1054.md", ".aura/workflow/reports/RS1054/attempt-001.json", ".workflow/runs/RS1054/preparation-proof.json"];
    var target = (string?)root["plan_version"] == "0.1.722";
    if (target)
    {
        if ((string?)c03["readiness"] != readiness || (string?)c03["refinement"] != refinement ||
            !c03["files"]!.AsArray().Select(x => x!.GetValue<string>()).SequenceEqual(evidence, StringComparer.Ordinal) ||
            !c03["evidence"]!.AsArray().Select(x => x!.GetValue<string>()).SequenceEqual(evidence, StringComparer.Ordinal))
            throw new InvalidOperationException("Unexpected linear algebra review target.");
    }
    else
    {
        if (c03["files"]!.AsArray().Count != 0 || c03["evidence"]!.AsArray().Count != 0 ||
            (string?)c03["readiness"] != "Planned only. Refine the exact existing API, source/test mutation paths, independent oracle, actual command, cost, failure behavior and any large-block split before readiness.")
            throw new InvalidOperationException("Unexpected prior linear algebra evidence.");
        c03["files"] = p.Json.StringArray(evidence);
        c03["evidence"] = p.Json.StringArray(evidence);
        c03["readiness"] = readiness;
        c03["refinement"] = refinement;
        root["plan_version"] = "0.1.722";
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
