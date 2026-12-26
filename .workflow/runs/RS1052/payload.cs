using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;

var p = PayloadContext.Create();
p.Require.JsonValueEquals(".aura/workflow/reports/RS1051/attempt-001.json", "/outcome", JsonValue.Create("succeeded"));
p.Require.JsonValueEquals(".aura/workflow/reports/RS1051/attempt-001.json", "/boundaryViolations", new JsonArray());
p.Require.JsonValueEquals(".workflow/runs/RS1051/preparation-proof.json", "/payloadCompiled", JsonValue.Create(true));
p.Require.JsonValueEquals(".workflow/runs/RS1051/preparation-proof.json", "/rehearsedValidationCount", JsonValue.Create(5));
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json", "/plan_version", JsonValue.Create("0.1.718"), JsonValue.Create("0.1.719"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m18-precision-decision-rs1052.md"));
var activate = false;
p.Json.EditObject("docs/planning/backlog.json", root =>
{
    var chunk = root["chunks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C01")!;
    var task = chunk["tasks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C01-T1")!;
    var question = task["subtasks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C01-T1-A")!;
    var observation = task["subtasks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C01-T1-B")!;
    var decision = task["subtasks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C01-T1-C")!;
    var target = (string?)root["plan_version"] == "0.1.719";
    activate = !target;
    if ((string?)chunk["status"] != "in_progress" || (string?)task["status"] != "in_progress" ||
        (string?)question["status"] != "done" || (string?)observation["status"] != "done" ||
        (string?)decision["status"] != (target ? "done" : "ready"))
        throw new InvalidOperationException("Unexpected precision research state.");
    chunk["files"] = p.Json.StringArray(chunk["files"]!.AsArray().Select(x => x!.GetValue<string>())
        .Concat(new[] { "docs/planning/decisions/m18-precision-decision-rs1052.md", ".aura/workflow/reports/RS1051/attempt-001.json", ".workflow/runs/RS1051/preparation-proof.json" })
        .Distinct(StringComparer.Ordinal).ToArray());
    chunk["readiness"] = "Decision recorded: retain current exact and binary64 contracts, defer new provider and precision API; C01 task and phase completion review separate; C02 remains planned.";
    decision["status"] = "done";
    decision["evidence"] = p.Json.StringArray(new[] { "docs/planning/decisions/m18-precision-decision-rs1052.md", ".aura/workflow/reports/RS1051/attempt-001.json", ".workflow/runs/RS1051/preparation-proof.json" });
    root["plan_version"] = "0.1.719";
});
foreach (var id in new[] { "M17", "M17-W02", "M13", "M14", "M15", "M16" }) p.ProjectPlan.RequireNodeState(id, "blocked");
foreach (var id in new[] { "M17-W02-C01", "M17-W02-C02", "M14-W02-C03", "M18-W01-C01-T1-A", "M18-W01-C01-T1-B" }) p.ProjectPlan.RequireNodeState(id, "done");
foreach (var id in new[] { "M17-W02-C03", "M14-W02-C04", "M13-W02-C05", "M18-W01-C02", "M18-W01-C02-T1", "M18-W01-C02-T1-R", "M18-W01-C02-T1-G", "M18-W01-C02-T1-V" }) p.ProjectPlan.RequireNodeState(id, "not-ready");
foreach (var id in new[] { "M18", "M18-W01", "M18-W01-C01", "M18-W01-C01-T1" }) p.ProjectPlan.RequireNodeState(id, "in-progress");
if (activate) p.ProjectPlan.TransitionNode("M18-W01-C01-T1-C", "ready", "in-progress");
else p.ProjectPlan.RequireNodeState("M18-W01-C01-T1-C", "done");
p.ProjectPlan.ConvergeNodeToDone("M18-W01-C01-T1-C");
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
