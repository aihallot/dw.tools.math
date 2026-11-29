using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p = PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS456", 2, "fix: enforce exact rational multiplication bit budgets", "0.1.82", 1, 0, 1, false, expectedCorrectionMode: true, expectedCorrectionSourceAttempt: 1);
p.ProjectPlan.RequireNodeState("M10", "done");
p.ProjectPlan.RequireNodeState("M11", "done");
p.ProjectPlan.RequireNodeState("M12-W01-C02", "done");
p.ProjectPlan.RequireNodeState("M12-W01-C03", "in-progress");
p.ProjectPlan.RequireNodeState("M12-W01-C03-T1", "in-progress");
p.ProjectPlan.RequireNodeState("M12-W01-C03-T1-R", "done");
p.ProjectPlan.RequireNodeState("M12-W01-C03-T1-G", "in-progress");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json", "/plan_version", JsonValue.Create("0.1.219"), JsonValue.Create("0.1.220"));
p.Require.JsonValueEquals("docs/workflow/manifest.json", "/guidanceVersion", JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ProbeM12AddBudgetBoundary.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/m12-multiply-budget-evidence-rs456.json"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m12-add-budget-observation-rs457.md"));
p.Json.EditObject("docs/planning/backlog.json", doc =>
{
    var c457=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W01-C03")!;
    var task457=c457["tasks"]!.AsArray().Single()!;
    var red457=task457["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W01-C03-T1-R")!;
    var green457=task457["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W01-C03-T1-G")!;
    bool target457=(string?)doc["plan_version"]=="0.1.220";
    if(!target457 && (string?)doc["plan_version"]!="0.1.219") throw new InvalidOperationException("RS457 canonical version.");
    if((string?)c457["status"]!="in_progress" || (string?)task457["status"]!="in_progress" ||
        (string?)red457["status"]!="done" || !red457["evidence"]!.AsArray().Select(x=>(string)x!).SequenceEqual(new[]{".aura/workflow/reports/RS455/attempt-001.json"},StringComparer.Ordinal) ||
        (string?)green457["status"]!=(target457?"in_progress":"ready") || green457["evidence"]!.AsArray().Count!=0)
        throw new InvalidOperationException("RS457 lifecycle reconciliation.");
    green457["status"]="in_progress";
    var prior457=c457["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    var additions457=new[]{"docs/planning/decisions/m12-add-budget-observation-rs457.md","docs/engineering/m12-multiply-budget-evidence-rs456.json","docs/engineering/ProbeM12AddBudgetBoundary.cs"};
    var commands457=c457["commands"]!.AsArray().Select(x=>(string)x!).ToArray();
    if(target457)
    {
        if(additions457.Any(x=>prior457.Count(y=>y==x)!=1) || commands457.Count(x=>x=="dotnet run --file docs/engineering/ProbeM12AddBudgetBoundary.cs -- --check")!=1 ||
            (string?)c457["refinement"]!="RS456 attempt 002 qualified the multiplication repair with twelve tests, 7776 independent comparisons and exactly two current pinned input changes; the original allocated validation failure is preserved. RS457 reconciles GREEN activation and independently observes the separate Add raw denominator boundary on the exact retained corrected Quantities binary. Do not repair Add before its actual observation." || (string?)c457["readiness"]!="GREEN in progress; corrected multiplication evidence delivered and reconciled. RS457 targets read-only Add denominator-boundary observation, including preserved conservative sum refusal. Remaining exact/approximate, replay/API, aliases and documentation obligations are pending; no publication.")
            throw new InvalidOperationException("RS457 canonical target.");
    }
    else
    {
        if(additions457.Any(x=>prior457.Contains(x,StringComparer.Ordinal)) || commands457.Contains("dotnet run --file docs/engineering/ProbeM12AddBudgetBoundary.cs -- --check",StringComparer.Ordinal))
            throw new InvalidOperationException("RS457 unexpected preexisting material.");
        c457["files"]=p.Json.StringArray(prior457.Concat(additions457).ToArray());
        c457["commands"]=p.Json.StringArray(commands457.Append("dotnet run --file docs/engineering/ProbeM12AddBudgetBoundary.cs -- --check").ToArray());
        c457["refinement"]="RS456 attempt 002 qualified the multiplication repair with twelve tests, 7776 independent comparisons and exactly two current pinned input changes; the original allocated validation failure is preserved. RS457 reconciles GREEN activation and independently observes the separate Add raw denominator boundary on the exact retained corrected Quantities binary. Do not repair Add before its actual observation.";
        c457["readiness"]="GREEN in progress; corrected multiplication evidence delivered and reconciled. RS457 targets read-only Add denominator-boundary observation, including preserved conservative sum refusal. Remaining exact/approximate, replay/API, aliases and documentation obligations are pending; no publication.";
        doc["plan_version"]="0.1.220";
    }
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
return p.Complete();
