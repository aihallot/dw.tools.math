using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p = PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS468",1,"docs: qualify scoped alias Discovery boundary","0.1.82",0,0,0,true);
p.ProjectPlan.RequireNodeState("M10","done");
p.ProjectPlan.RequireNodeState("M11","done");
p.ProjectPlan.RequireNodeState("M12-W01-C02","done");
p.ProjectPlan.RequireNodeState("M12-W01-C03","in-progress");
p.ProjectPlan.RequireNodeState("M12-W01-C03-T1","in-progress");
p.ProjectPlan.RequireNodeState("M12-W01-C03-T1-R","done");
p.ProjectPlan.RequireNodeState("M12-W01-C03-T1-G","in-progress");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.231"),JsonValue.Create("0.1.232"));
p.Require.JsonValueEquals("docs/workflow/manifest.json","/guidanceVersion",JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/distribution/current-local-consumption.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/dotnet-authoring-checklist.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m12-current-operational-documentation-rs469.md"));
p.Json.EditObject("docs/planning/backlog.json",doc =>
{
    var chunk=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W01-C03")!;
    var task=chunk["tasks"]!.AsArray().Single()!;
    var green=task["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W01-C03-T1-G")!;
    if((string?)chunk["status"]!="in_progress" || (string?)task["status"]!="in_progress" ||
        (string?)green["status"]!="in_progress" || green["evidence"]!.AsArray().Count!=0) throw new InvalidOperationException("RS469 lifecycle.");
    var paths=chunk["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    var additions=new[]{"docs/distribution/current-local-consumption.md","docs/engineering/dotnet-authoring-checklist.md","docs/planning/decisions/m12-current-operational-documentation-rs469.md"};
    const string readiness="GREEN in progress; RS468 scoped alias Discovery classification and unchanged admitted boundary qualified. RS469 targets current .NET 11 operational documentation; independent C03 verification remains pending; no publication.";
    const string refinement="RS468 first-pass qualified six Documented forwarding methods and the four unchanged admitted Discovery capabilities with 15 structural checks. RS469 corrects three current operational documents while retaining historical .NET 10 evidence, distinguishes audited current restores and the ordinary DWF loop, and checks the live SDK and project policy.";
    if((string?)doc["plan_version"]=="0.1.232")
    {
        if(additions.Any(path=>paths.Count(x=>x==path)!=1) || (string?)chunk["readiness"]!=readiness ||
            (string?)chunk["refinement"]!=refinement) throw new InvalidOperationException("RS469 target mismatch.");
    }
    else
    {
        if((string?)doc["plan_version"]!="0.1.231" || additions.Any(path=>paths.Contains(path,StringComparer.Ordinal)))
            throw new InvalidOperationException("RS469 baseline mismatch.");
        chunk["files"]=p.Json.StringArray(paths.Concat(additions).ToArray());
        chunk["readiness"]=readiness;
        chunk["refinement"]=refinement;
        doc["plan_version"]="0.1.232";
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
