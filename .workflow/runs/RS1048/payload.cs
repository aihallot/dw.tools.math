using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;

var p = PayloadContext.Create();
p.Require.JsonValueEquals(".aura/workflow/reports/RS1047/attempt-001.json", "/outcome", JsonValue.Create("succeeded"));
p.Require.JsonValueEquals(".aura/workflow/reports/RS1047/attempt-001.json", "/boundaryViolations", new JsonArray());
p.Require.JsonValueEquals(".workflow/runs/RS1047/preparation-proof.json", "/payloadCompiled", JsonValue.Create(true));
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json", "/plan_version", JsonValue.Create("0.1.714"), JsonValue.Create("0.1.715"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m18-question-rs1048.md"));
var activateQuestion = false;
p.Json.EditObject("docs/planning/backlog.json", root =>
{
    var chunk = root["chunks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C01")!;
    var task = chunk["tasks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C01-T1")!;
    var question = task["subtasks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C01-T1-A")!;
    var release = root["releases"]!.AsArray().Single(x => (string?)x?["id"] == "M18")!;
    var package = root["work_packages"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01")!;
    var target = (string?)root["plan_version"] == "0.1.715";
    activateQuestion = !target;
    var expected = target ? "in_progress" : "ready";
    foreach (var node in new[] { release, package, chunk, task })
        if ((string?)node["status"] != expected) throw new InvalidOperationException("Unexpected status for " + (string?)node["id"]);
    if ((string?)question["status"] != (target ? "done" : "ready")) throw new InvalidOperationException("Unexpected Question state.");
    release["status"] = "in_progress";
    package["status"] = "in_progress";
    chunk["files"] = p.Json.StringArray(chunk["files"]!.AsArray().Select(x => x!.GetValue<string>())
        .Concat(new[] { "docs/planning/decisions/m18-question-rs1048.md", ".aura/workflow/reports/RS1047/attempt-001.json", ".workflow/runs/RS1047/preparation-proof.json" })
        .Distinct(StringComparer.Ordinal).ToArray());
    chunk["status"] = "in_progress";
    task["status"] = "in_progress";
    question["status"] = "done";
    chunk["readiness"] = "In progress: Question recorded; bounded Observation readiness remains separate.";
    question["evidence"] = p.Json.StringArray(new[] { "docs/planning/decisions/m18-question-rs1048.md" });
    root["plan_version"] = "0.1.715";
});
foreach (var id in new[] { "M17", "M17-W02", "M13", "M14", "M15", "M16" }) p.ProjectPlan.RequireNodeState(id, "blocked");
foreach (var id in new[] { "M17-W02-C01", "M17-W02-C02", "M14-W02-C03" }) p.ProjectPlan.RequireNodeState(id, "done");
foreach (var id in new[] { "M17-W02-C03", "M14-W02-C04", "M13-W02-C05" }) p.ProjectPlan.RequireNodeState(id, "not-ready");
p.ProjectPlan.RequireNodeState("M18-W01-C01-T1-B", "not-ready");
p.ProjectPlan.RequireNodeState("M18-W01-C01-T1-C", "not-ready");
p.ProjectPlan.TransitionNode("M18", "ready", "in-progress");
p.ProjectPlan.TransitionNode("M18-W01", "ready", "in-progress");
p.ProjectPlan.TransitionNode("M18-W01-C01", "ready", "in-progress");
p.ProjectPlan.TransitionNode("M18-W01-C01-T1", "ready", "in-progress");
// The lifecycle prohibits ready -> done; only the baseline activates the leaf.
// On target re-entry, the canonical backlog and native leaf must already agree.
if (activateQuestion)
    p.ProjectPlan.TransitionNode("M18-W01-C01-T1-A", "ready", "in-progress");
else
    p.ProjectPlan.RequireNodeState("M18-W01-C01-T1-A", "done");
p.ProjectPlan.ConvergeNodeToDone("M18-W01-C01-T1-A");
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
