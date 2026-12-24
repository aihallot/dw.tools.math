using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;

var p = PayloadContext.Create();
p.Require.JsonValueEquals(".aura/workflow/reports/RS1047/attempt-001.json", "/outcome", JsonValue.Create("succeeded"));
p.Require.JsonValueEquals(".aura/workflow/reports/RS1047/attempt-001.json", "/boundaryViolations", new JsonArray());
p.Require.JsonValueEquals(".workflow/runs/RS1047/preparation-proof.json", "/payloadCompiled", JsonValue.Create(true));
p.Require.JsonValueEquals("docs/planning/backlog.json", "/plan_version", JsonValue.Create("0.1.714"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m18-question-rs1048.md"));
p.Json.EditObject("docs/planning/backlog.json", root =>
{
    var chunk = root["chunks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C01")!;
    if ((string?)chunk["status"] != "ready") throw new InvalidOperationException("M18-W01-C01 must remain ready before Question activation.");
    var task = chunk["tasks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C01-T1")!;
    if ((string?)task["status"] != "ready") throw new InvalidOperationException("M18 Question task must be ready.");
    var question = task["subtasks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C01-T1-A")!;
    if ((string?)question["status"] != "ready") throw new InvalidOperationException("M18 Question leaf must be ready.");
    if ((string?)root["plan_version"] != "0.1.714") throw new InvalidOperationException("Unexpected backlog version.");
    chunk["files"] = p.Json.StringArray(chunk["files"]!.AsArray().Select(x => x!.GetValue<string>())
        .Concat(new[] { "docs/planning/decisions/m18-question-rs1048.md", ".aura/workflow/reports/RS1047/attempt-001.json", ".workflow/runs/RS1047/preparation-proof.json" })
        .Distinct(StringComparer.Ordinal).ToArray());
    chunk["status"] = "in-progress";
    task["status"] = "in-progress";
    question["status"] = "done";
    question["evidence"] = p.Json.StringArray(new[] { "docs/planning/decisions/m18-question-rs1048.md" });
    root["plan_version"] = "0.1.715";
});
foreach (var id in new[] { "M17", "M17-W02", "M13", "M14", "M15", "M16" }) p.ProjectPlan.RequireNodeState(id, "blocked");
foreach (var id in new[] { "M17-W02-C01", "M17-W02-C02", "M14-W02-C03" }) p.ProjectPlan.RequireNodeState(id, "done");
foreach (var id in new[] { "M17-W02-C03", "M14-W02-C04", "M13-W02-C05" }) p.ProjectPlan.RequireNodeState(id, "not-ready");
p.ProjectPlan.RequireNodeState("M18", "ready");
p.ProjectPlan.RequireNodeState("M18-W01", "ready");
p.ProjectPlan.RequireNodeState("M18-W01-C01", "ready");
p.ProjectPlan.RequireNodeState("M18-W01-C01-T1", "ready");
p.ProjectPlan.RequireNodeState("M18-W01-C01-T1-A", "ready");
p.ProjectPlan.RequireNodeState("M18-W01-C01-T1-B", "not-ready");
p.ProjectPlan.TransitionNode("M18-W01-C01", "ready", "in-progress");
p.ProjectPlan.TransitionNode("M18-W01-C01-T1", "ready", "in-progress");
p.ProjectPlan.TransitionNode("M18-W01-C01-T1-A", "ready", "done");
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
