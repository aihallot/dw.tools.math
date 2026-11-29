using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p = PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS457", 1, "test: observe exact rational addition budget boundary", "0.1.82", 0, 0, 0, true);
p.ProjectPlan.RequireNodeState("M10", "done");
p.ProjectPlan.RequireNodeState("M11", "done");
p.ProjectPlan.RequireNodeState("M12-W01-C02", "done");
p.ProjectPlan.RequireNodeState("M12-W01-C03", "in-progress");
p.ProjectPlan.RequireNodeState("M12-W01-C03-T1", "in-progress");
p.ProjectPlan.RequireNodeState("M12-W01-C03-T1-R", "done");
p.ProjectPlan.RequireNodeState("M12-W01-C03-T1-G", "in-progress");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json", "/plan_version", JsonValue.Create("0.1.220"), JsonValue.Create("0.1.221"));
p.Require.JsonValueEquals("docs/workflow/manifest.json", "/guidanceVersion", JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ProbeM12AddBudgetGreen.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/m12-add-budget-evidence-rs457.json"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m12-add-budget-green-rs458.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("src/projects/dw.quantities/ExactRationalBudget.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("tests/projects/dw.quantities.tests/M1W01C01BudgetTests.cs"));
p.Json.EditObject("docs/planning/backlog.json", doc =>
{
    var c458=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W01-C03")!;
    var task458=c458["tasks"]!.AsArray().Single()!;
    var green458=task458["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W01-C03-T1-G")!;
    bool target458=(string?)doc["plan_version"]=="0.1.221";
    if(!target458 && (string?)doc["plan_version"]!="0.1.220") throw new InvalidOperationException("RS458 canonical version.");
    if((string?)c458["status"]!="in_progress" || (string?)task458["status"]!="in_progress" ||
        (string?)green458["status"]!="in_progress" || green458["evidence"]!.AsArray().Count!=0)
        throw new InvalidOperationException("RS458 lifecycle baseline.");
    var prior458=c458["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    var additions458=new[]{"docs/planning/decisions/m12-add-budget-green-rs458.md","docs/engineering/m12-add-budget-evidence-rs457.json","docs/engineering/ProbeM12AddBudgetGreen.cs"};
    var commands458=c458["commands"]!.AsArray().Select(x=>(string)x!).ToArray();
    if(target458)
    {
        if(additions458.Any(x=>prior458.Count(y=>y==x)!=1) || commands458.Count(x=>x=="dotnet run --file docs/engineering/ProbeM12AddBudgetGreen.cs -- --check")!=1 ||
            (string?)c458["refinement"]!="RS457 first-pass observation confirmed both Add raw denominator defects on the qualified RS456 binary. RS458 targets the minimum repair using the existing RequireWithin check before normalization, preserving the conservative sum policy, prior Multiply repair and typed Int64 controls. Historical and current input identities remain distinct." || (string?)c458["readiness"]!="GREEN in progress; Add denominator observation reconciled. RS458 targets focused repair qualification with 7776 new addition comparisons and all twelve previous focused tests. Remaining replay/API, approximate budgets, alias and documentation obligations await qualification; no publication.")
            throw new InvalidOperationException("RS458 canonical target.");
    }
    else
    {
        if(additions458.Any(x=>prior458.Contains(x,StringComparer.Ordinal)) || commands458.Contains("dotnet run --file docs/engineering/ProbeM12AddBudgetGreen.cs -- --check",StringComparer.Ordinal))
            throw new InvalidOperationException("RS458 unexpected preexisting material.");
        c458["files"]=p.Json.StringArray(prior458.Concat(additions458).ToArray());
        c458["commands"]=p.Json.StringArray(commands458.Append("dotnet run --file docs/engineering/ProbeM12AddBudgetGreen.cs -- --check").ToArray());
        c458["refinement"]="RS457 first-pass observation confirmed both Add raw denominator defects on the qualified RS456 binary. RS458 targets the minimum repair using the existing RequireWithin check before normalization, preserving the conservative sum policy, prior Multiply repair and typed Int64 controls. Historical and current input identities remain distinct.";
        c458["readiness"]="GREEN in progress; Add denominator observation reconciled. RS458 targets focused repair qualification with 7776 new addition comparisons and all twelve previous focused tests. Remaining replay/API, approximate budgets, alias and documentation obligations await qualification; no publication.";
        doc["plan_version"]="0.1.221";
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
