using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p = PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS465",1,"test: qualify legacy financial API naming baseline","0.1.82",0,0,0,true);
p.ProjectPlan.RequireNodeState("M10","done");
p.ProjectPlan.RequireNodeState("M11","done");
p.ProjectPlan.RequireNodeState("M12-W01-C02","done");
p.ProjectPlan.RequireNodeState("M12-W01-C03","in-progress");
p.ProjectPlan.RequireNodeState("M12-W01-C03-T1","in-progress");
p.ProjectPlan.RequireNodeState("M12-W01-C03-T1-R","done");
p.ProjectPlan.RequireNodeState("M12-W01-C03-T1-G","in-progress");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.228"),JsonValue.Create("0.1.229"));
p.Require.JsonValueEquals("docs/workflow/manifest.json","/guidanceVersion",JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("src/projects/dw.tools.math.scientific/BoundedFinancialMath64.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("tests/projects/dw.tools.math.scientific.tests/BoundedFinancialMath64AliasTests.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ProbeM12FinancialAliases.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m12-financial-aliases-rs466.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/m12-financial-naming-evidence-rs465.json"));
p.Json.EditObject("docs/planning/backlog.json",doc =>
{
    var chunk=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W01-C03")!;
    var task=chunk["tasks"]!.AsArray().Single()!;
    var green=task["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W01-C03-T1-G")!;
    if((string?)chunk["status"]!="in_progress" || (string?)task["status"]!="in_progress" ||
        (string?)green["status"]!="in_progress" || green["evidence"]!.AsArray().Count!=0) throw new InvalidOperationException("RS466 lifecycle.");
    var paths=chunk["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    var commands=chunk["commands"]!.AsArray().Select(x=>(string)x!).ToArray();
    var additions=new[]{"src/projects/dw.tools.math.scientific/BoundedFinancialMath64.cs","tests/projects/dw.tools.math.scientific.tests/BoundedFinancialMath64AliasTests.cs","docs/engineering/ProbeM12FinancialAliases.cs","docs/planning/decisions/m12-financial-aliases-rs466.md","docs/engineering/m12-financial-naming-evidence-rs465.json"};
    const string command="dotnet run --file docs/engineering/ProbeM12FinancialAliases.cs -- --check";
    const string readiness="GREEN in progress; RS465 historical financial API naming baseline reconciled. RS466 targets additive developer-facing financial aliases and scoped legacy compatibility; further alias review, admitted Discovery consistency and operational documentation remain pending; no publication.";
    const string refinement="RS465 first-pass qualified two historical entry types, four methods, ten constants and twelve outcome controls. RS466 adds two forwarding entry types and four methods, with isolated audited build, retained Scientific public member comparison and 160 focused tests.";
    if((string?)doc["plan_version"]=="0.1.229")
    {
        if(additions.Any(path=>paths.Count(x=>x==path)!=1) || commands.Count(x=>x==command)!=1 ||
            (string?)chunk["readiness"]!=readiness || (string?)chunk["refinement"]!=refinement) throw new InvalidOperationException("RS466 target mismatch.");
    }
    else
    {
        if((string?)doc["plan_version"]!="0.1.228" || additions.Any(path=>paths.Contains(path,StringComparer.Ordinal)) || commands.Contains(command,StringComparer.Ordinal))
            throw new InvalidOperationException("RS466 baseline mismatch.");
        chunk["files"]=p.Json.StringArray(paths.Concat(additions).ToArray());
        chunk["commands"]=p.Json.StringArray(commands.Append(command).ToArray());
        chunk["readiness"]=readiness;
        chunk["refinement"]=refinement;
        doc["plan_version"]="0.1.229";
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
