using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p = PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS455", 1, "chore: close M12 compatibility RED and ready budget repair", "0.1.82", 0, 0, 0, true);
p.ProjectPlan.RequireNodeState("M10", "done");
p.ProjectPlan.RequireNodeState("M11", "done");
p.ProjectPlan.RequireNodeState("M12-W01-C01", "done");
p.ProjectPlan.RequireNodeState("M12-W01-C02", "done");
p.ProjectPlan.RequireNodeState("M12-W01-C03", "in-progress");
p.ProjectPlan.RequireNodeState("M12-W01-C03-T1", "in-progress");
p.ProjectPlan.RequireNodeState("M12-W01-C03-T1-R", "done");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json", "/plan_version", JsonValue.Create("0.1.218"), JsonValue.Create("0.1.219"));
p.Require.JsonValueEquals("docs/workflow/manifest.json", "/guidanceVersion", JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ProbeM12MultiplyBudgetGreen.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m12-multiply-budget-green-rs456.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("src/projects/dw.quantities/ExactRationalBudget.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("tests/projects/dw.quantities.tests/M1W01C01BudgetTests.cs"));
p.Json.EditObject("docs/planning/backlog.json", doc =>
{
    var c456=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W01-C03")!;
    var task456=c456["tasks"]!.AsArray().Single()!;
    var red456=task456["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W01-C03-T1-R")!;
    var green456=task456["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W01-C03-T1-G")!;
    const string receipt456=".aura/workflow/reports/RS455/attempt-001.json";
    bool target456=(string?)doc["plan_version"]=="0.1.219";
    if(!target456 && (string?)doc["plan_version"]!="0.1.218") throw new InvalidOperationException("RS456 canonical version.");
    if((string?)c456["status"]!="in_progress" || (string?)task456["status"]!="in_progress" ||
        (string?)red456["status"]!=(target456?"done":"in_progress") ||
        !red456["evidence"]!.AsArray().Select(x=>(string)x!).SequenceEqual(target456?new[]{receipt456}:Array.Empty<string>(),StringComparer.Ordinal) ||
        (string?)green456["status"]!=(target456?"ready":"planned") || green456["evidence"]!.AsArray().Count!=0)
        throw new InvalidOperationException("RS456 lifecycle reconciliation.");
    red456["status"]="done";
    red456["evidence"]=p.Json.StringArray(receipt456);
    green456["status"]="ready";
    var prior456=c456["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    var additions456=new[]{"docs/planning/decisions/m12-multiply-budget-green-rs456.md","docs/engineering/ProbeM12MultiplyBudgetGreen.cs","src/projects/dw.quantities/ExactRationalBudget.cs","tests/projects/dw.quantities.tests/M1W01C01BudgetTests.cs"};
    var commands456=c456["commands"]!.AsArray().Select(x=>(string)x!).ToArray();
    if(target456)
    {
        if(additions456.Any(x=>prior456.Count(y=>y==x)!=1) || commands456.Count(x=>x=="dotnet run --file docs/engineering/ProbeM12MultiplyBudgetGreen.cs -- --check")!=1 ||
            (string?)c456["refinement"]!="RS455 durable RED closure reconciled. RS456 activates GREEN and targets a minimal exact Multiply repair: check both actual raw products after the existing preflight and before normalization. Extend the existing budget suite with independent magnitude/reduction comparisons and preserve typed Int64 controls; explicitly distinguish the two current source changes from immutable historical inputs." || (string?)c456["readiness"]!="RED done, GREEN ready reconciled from RS455. RS456 targets native GREEN activation and focused multiplication repair qualification; remaining checked operations, approximate/replay/API and documentation obligations are pending. No budget widening or package publication.")
            throw new InvalidOperationException("RS456 canonical target.");
    }
    else
    {
        if(additions456.Any(x=>prior456.Contains(x,StringComparer.Ordinal)) || commands456.Contains("dotnet run --file docs/engineering/ProbeM12MultiplyBudgetGreen.cs -- --check",StringComparer.Ordinal))
            throw new InvalidOperationException("RS456 unexpected preexisting material.");
        c456["files"]=p.Json.StringArray(prior456.Concat(additions456).ToArray());
        c456["commands"]=p.Json.StringArray(commands456.Append("dotnet run --file docs/engineering/ProbeM12MultiplyBudgetGreen.cs -- --check").ToArray());
        c456["refinement"]="RS455 durable RED closure reconciled. RS456 activates GREEN and targets a minimal exact Multiply repair: check both actual raw products after the existing preflight and before normalization. Extend the existing budget suite with independent magnitude/reduction comparisons and preserve typed Int64 controls; explicitly distinguish the two current source changes from immutable historical inputs.";
        c456["readiness"]="RED done, GREEN ready reconciled from RS455. RS456 targets native GREEN activation and focused multiplication repair qualification; remaining checked operations, approximate/replay/API and documentation obligations are pending. No budget widening or package publication.";
        doc["plan_version"]="0.1.219";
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
p.ProjectPlan.TransitionNode("M12-W01-C03-T1-G", "ready", "in-progress");
return p.Complete();
