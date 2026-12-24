using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p = PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS447", 2, "test: qualify M12 benchmark RED numerical oracles", "0.1.82", 1, 0, 1, false, expectedCorrectionMode: true, expectedCorrectionSourceAttempt: 1);
p.ProjectPlan.RequireNodeState("M10", "done");
p.ProjectPlan.RequireNodeState("M11", "done");
p.ProjectPlan.RequireNodeState("M12-W01-C01-T1-A", "done");
p.ProjectPlan.RequireNodeState("M12-W01-C01-T1-B", "done");
p.ProjectPlan.RequireNodeState("M12-W01-C01-T1-C", "done");
p.ProjectPlan.RequireNodeState("M12-W01-C01-T1", "done");
p.ProjectPlan.RequireNodeState("M12-W01-C01", "done");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json", "/plan_version", JsonValue.Create("0.1.210"), JsonValue.Create("0.1.211"));
p.Require.JsonValueEquals("docs/workflow/manifest.json", "/guidanceVersion", JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/m12-benchmark-red-evidence-rs447.json"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m12-benchmark-red-closure-rs448.md"));
p.Json.EditObject("docs/planning/backlog.json", doc =>
{
    var lab448=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W01-C02")!;
    var task448=lab448["tasks"]!.AsArray().Single()!;
    var red448=task448["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W01-C02-T1-R")!;
    bool target448=(string?)doc["plan_version"]=="0.1.211";
    foreach(var entry448 in new[]{lab448,task448,red448})
    {
        if((string?)entry448["status"]!=(target448?"in_progress":"ready") || entry448["evidence"]!.AsArray().Count!=0)
            throw new InvalidOperationException("RS448 activation reconciliation baseline.");
        entry448["status"]="in_progress";
    }
    var prior448=lab448["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    var additions448=new[]{"docs/planning/decisions/m12-benchmark-red-closure-rs448.md","docs/engineering/m12-benchmark-red-evidence-rs447.json"}.Where(x=>!prior448.Contains(x,StringComparer.Ordinal));
    lab448["files"]=p.Json.StringArray(prior448.Concat(additions448).ToArray());
    lab448["refinement"]="RS447 attempt 002 qualifies three independent numerical oracles, five negative controls and exact retained signed collector package identity via NuGet contentHash and locked audited restore. RS448 reconciles RED activation and targets RED closure and GREEN readiness. Actual measurements and line/branch coverage remain pending.";
    lab448["readiness"]="RS447 corrected durable oracle and collector intake evidence reconciled. RS448 targets native RED completion and GREEN readiness; canonical lifecycle reconciliation awaits the durable receipt. No benchmark or coverage qualification claimed.";
    doc["plan_version"]="0.1.211";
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
p.ProjectPlan.ConvergeNodeToDone("M12-W01-C02-T1-R");
p.ProjectPlan.TransitionNode("M12-W01-C02-T1-G", "not-ready", "ready");
return p.Complete();
