using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p = PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS450", 2, "test: qualify M12 focused line and branch coverage", "0.1.82", 1, 0, 1, false, expectedCorrectionMode: true, expectedCorrectionSourceAttempt: 1);
p.ProjectPlan.RequireNodeState("M10", "done");
p.ProjectPlan.RequireNodeState("M11", "done");
p.ProjectPlan.RequireNodeState("M12-W01-C01-T1-A", "done");
p.ProjectPlan.RequireNodeState("M12-W01-C01-T1-B", "done");
p.ProjectPlan.RequireNodeState("M12-W01-C01-T1-C", "done");
p.ProjectPlan.RequireNodeState("M12-W01-C01-T1", "done");
p.ProjectPlan.RequireNodeState("M12-W01-C01", "done");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json", "/plan_version", JsonValue.Create("0.1.213"), JsonValue.Create("0.1.214"));
p.Require.JsonValueEquals("docs/workflow/manifest.json", "/guidanceVersion", JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/m12-benchmark-coverage-evidence-rs450.json"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m12-benchmark-green-closure-rs451.md"));
p.Json.EditObject("docs/planning/backlog.json", doc =>
{
    var lab451=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W01-C02")!;
    var task451=lab451["tasks"]!.AsArray().Single()!;
    var green451=task451["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W01-C02-T1-G")!;
    var verification451=task451["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W01-C02-T1-V")!;
    if((string?)green451["status"]!="in_progress" || (string?)verification451["status"]!="planned" ||
        green451["evidence"]!.AsArray().Count!=0 || verification451["evidence"]!.AsArray().Count!=0)
        throw new InvalidOperationException("RS451 canonical GREEN boundary.");
    var prior451=lab451["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    var additions451=new[]{"docs/planning/decisions/m12-benchmark-green-closure-rs451.md","docs/engineering/m12-benchmark-coverage-evidence-rs450.json"}.Where(x=>!prior451.Contains(x,StringComparer.Ordinal));
    lab451["files"]=p.Json.StringArray(prior451.Concat(additions451).ToArray());
    lab451["refinement"]="RS449 qualified the bounded 63-sample timing/allocation and startup/memory baseline; RS450 attempt 002 qualified the 35 targeted tests, two actual line/branch coverage reports and exact measurement rehash. RS451 consolidates their durable evidence and targets native GREEN closure and Verification readiness. Independent retained-artifact, compatibility and boundary checks remain pending.";
    lab451["readiness"]="GREEN evidence delivered by RS449 and corrected RS450. RS451 targets native GREEN completion and Verification readiness; canonical lifecycle reconciliation awaits its durable receipt. No full-solution coverage, performance improvement or complete API claim.";
    doc["plan_version"]="0.1.214";
});
using (var process = new Process { StartInfo = new ProcessStartInfo
{
    FileName = "dotnet", WorkingDirectory = p.RepositoryRoot, UseShellExecute = false,
    RedirectStandardOutput = true, RedirectStandardError = true
}})
{
    foreach (var arg in new[] { "run", "--file", "docs/planning/ValidatePlan.cs", "--", "--write" }) process.StartInfo.ArgumentList.Add(arg);
    if (!process.Start()) throw new InvalidOperationException("Renderer unavailable.");
    var stdout = process.StandardOutput.ReadToEndAsync();
    var stderr = process.StandardError.ReadToEndAsync();
    if (!process.WaitForExit(240000)) { process.Kill(entireProcessTree: true); throw new TimeoutException("Renderer timed out."); }
    var output = stdout.GetAwaiter().GetResult() + "\n" + stderr.GetAwaiter().GetResult();
    Console.WriteLine(output);
    if (process.ExitCode != 0) throw new InvalidOperationException("Renderer failed: " + output);
}
p.ProjectPlan.RequireNodeState("M12-W01-C02-T1-R", "done");
p.ProjectPlan.ConvergeNodeToDone("M12-W01-C02-T1-G");
p.ProjectPlan.TransitionNode("M12-W01-C02-T1-V", "not-ready", "ready");
return p.Complete();
