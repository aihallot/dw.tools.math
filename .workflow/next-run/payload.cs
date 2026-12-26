using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;

var p = PayloadContext.Create();
p.Require.JsonValueEquals(".aura/workflow/reports/RS1052/attempt-001.json", "/outcome", JsonValue.Create("succeeded"));
p.Require.JsonValueEquals(".aura/workflow/reports/RS1052/attempt-001.json", "/boundaryViolations", new JsonArray());
p.Require.JsonValueEquals(".workflow/runs/RS1052/preparation-proof.json", "/payloadCompiled", JsonValue.Create(true));
p.Require.JsonValueEquals(".workflow/runs/RS1052/preparation-proof.json", "/rehearsedValidationCount", JsonValue.Create(5));
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json", "/plan_version", JsonValue.Create("0.1.719"), JsonValue.Create("0.1.720"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m18-precision-closure-rs1053.md"));
p.Json.EditObject("docs/planning/backlog.json", root =>
{
    var chunk = root["chunks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C01")!;
    var task = chunk["tasks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C01-T1")!;
    var successor = root["chunks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C02")!;
    var target = (string?)root["plan_version"] == "0.1.720";
    if (task["subtasks"]!.AsArray().Count != 3 || task["subtasks"]!.AsArray().Any(n => (string?)n?["status"] != "done") ||
        new[] { chunk, task }.Any(n => (string?)n["status"] != (target ? "done" : "in_progress")) ||
        (string?)successor["status"] != "planned")
        throw new InvalidOperationException("Unexpected precision closure state.");
    if (!target)
    {
        var evidence = chunk["files"]!.AsArray().Select(x => x!.GetValue<string>())
            .Concat(new[] { "docs/planning/decisions/m18-precision-closure-rs1053.md", ".aura/workflow/reports/RS1052/attempt-001.json", ".workflow/runs/RS1052/preparation-proof.json" })
            .Distinct(StringComparer.Ordinal).ToArray();
        foreach (var node in new[] { chunk, task })
        {
            node["status"] = "done";
            node["evidence"] = p.Json.StringArray(evidence);
        }
        chunk["files"] = p.Json.StringArray(evidence);
        chunk["readiness"] = "Bounded precision research closed by documented retention and provider deferral; C02 refinement and readiness separate.";
        root["plan_version"] = "0.1.720";
    }
});
foreach (var id in new[] { "M17", "M17-W02", "M13", "M14", "M15", "M16" }) p.ProjectPlan.RequireNodeState(id, "blocked");
foreach (var id in new[] { "M17-W02-C01", "M17-W02-C02", "M14-W02-C03", "M18-W01-C01-T1-A", "M18-W01-C01-T1-B", "M18-W01-C01-T1-C" }) p.ProjectPlan.RequireNodeState(id, "done");
foreach (var id in new[] { "M17-W02-C03", "M14-W02-C04", "M13-W02-C05", "M18-W01-C02", "M18-W01-C02-T1", "M18-W01-C02-T1-R", "M18-W01-C02-T1-G", "M18-W01-C02-T1-V" }) p.ProjectPlan.RequireNodeState(id, "not-ready");
foreach (var id in new[] { "M18", "M18-W01" }) p.ProjectPlan.RequireNodeState(id, "in-progress");
foreach (var id in new[] { "M18-W01-C01-T1", "M18-W01-C01" }) p.ProjectPlan.ConvergeNodeToDone(id);
foreach (var id in new[] { "M18-W01-C01-T1", "M18-W01-C01" }) p.ProjectPlan.RequireNodeState(id, "done");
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
