using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;

var p = PayloadContext.Create();
p.Require.JsonValueEquals(".aura/workflow/reports/RS1053/attempt-001.json", "/outcome", JsonValue.Create("succeeded"));
p.Require.JsonValueEquals(".aura/workflow/reports/RS1053/attempt-001.json", "/boundaryViolations", new JsonArray());
p.Require.JsonValueEquals(".workflow/runs/RS1053/preparation-proof.json", "/payloadCompiled", JsonValue.Create(true));
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json", "/plan_version", JsonValue.Create("0.1.720"), JsonValue.Create("0.1.721"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m18-interval-frontier-rs1054.md"));
p.Json.EditObject("docs/planning/backlog.json", root =>
{
    var c01 = root["chunks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C01")!;
    var c02 = root["chunks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C02")!;
    var task = c02["tasks"]!.AsArray().Single(x => (string?)x?["id"] == "M18-W01-C02-T1")!;
    if ((string?)c01["status"] != "done" || (string?)c02["status"] != "planned" ||
        (string?)task["status"] != "planned" || task["subtasks"]!.AsArray().Count != 3 ||
        task["subtasks"]!.AsArray().Any(n => (string?)n?["status"] != "planned"))
        throw new InvalidOperationException("Unexpected interval frontier state.");
    const string readiness = "Deferred at RS1054: no distinct named finite consuming need established in inspected authority; retain M7 owner gates. C02 and RED/GREEN/Verify remain planned; no API/provider admission.";
    const string refinement = "RS1054 reviews exact rational budgets, binary64 nearest-rounding/absolute error and distinct interval semantics. Conditional finite endpoint conversion is a candidate only; require named need, independent operation acceptance and separate owner disposition.";
    string[] evidence = ["docs/planning/decisions/m18-interval-frontier-rs1054.md", ".aura/workflow/reports/RS1053/attempt-001.json", ".workflow/runs/RS1053/preparation-proof.json"];
    var target = (string?)root["plan_version"] == "0.1.721";
    if (target)
    {
        if ((string?)c02["readiness"] != readiness || (string?)c02["refinement"] != refinement ||
            !c02["files"]!.AsArray().Select(x => x!.GetValue<string>()).SequenceEqual(evidence, StringComparer.Ordinal) ||
            !c02["evidence"]!.AsArray().Select(x => x!.GetValue<string>()).SequenceEqual(evidence, StringComparer.Ordinal))
            throw new InvalidOperationException("Unexpected interval refinement target.");
    }
    else
    {
        if (c02["files"]!.AsArray().Count != 0 || c02["evidence"]!.AsArray().Count != 0)
            throw new InvalidOperationException("Unexpected prior interval evidence.");
        c02["files"] = p.Json.StringArray(evidence);
        c02["evidence"] = p.Json.StringArray(evidence);
        c02["readiness"] = readiness;
        c02["refinement"] = refinement;
        root["plan_version"] = "0.1.721";
    }
});
foreach (var id in new[] { "M17", "M17-W02", "M13", "M14", "M15", "M16" }) p.ProjectPlan.RequireNodeState(id, "blocked");
foreach (var id in new[] { "M17-W02-C01", "M17-W02-C02", "M14-W02-C03", "M18-W01-C01", "M18-W01-C01-T1", "M18-W01-C01-T1-A", "M18-W01-C01-T1-B", "M18-W01-C01-T1-C" }) p.ProjectPlan.RequireNodeState(id, "done");
foreach (var id in new[] { "M17-W02-C03", "M14-W02-C04", "M13-W02-C05", "M18-W01-C02", "M18-W01-C02-T1", "M18-W01-C02-T1-R", "M18-W01-C02-T1-G", "M18-W01-C02-T1-V", "M18-W01-C03" }) p.ProjectPlan.RequireNodeState(id, "not-ready");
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
