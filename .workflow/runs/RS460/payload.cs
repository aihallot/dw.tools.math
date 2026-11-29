using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p = PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS459",1,"test: qualify bounded Quantities binary and exact replay compatibility","0.1.82",0,0,0,true);
p.ProjectPlan.RequireNodeState("M10","done");
p.ProjectPlan.RequireNodeState("M11","done");
p.ProjectPlan.RequireNodeState("M12-W01-C02","done");
p.ProjectPlan.RequireNodeState("M12-W01-C03","in-progress");
p.ProjectPlan.RequireNodeState("M12-W01-C03-T1","in-progress");
p.ProjectPlan.RequireNodeState("M12-W01-C03-T1-R","done");
p.ProjectPlan.RequireNodeState("M12-W01-C03-T1-G","in-progress");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.222"),JsonValue.Create("0.1.223"));
p.Require.JsonValueEquals("docs/workflow/manifest.json","/guidanceVersion",JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ProbeM12QuantitiesCompatibility.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m12-ir-replay-compatibility-rs460.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/m12-quantities-compatibility-evidence-rs459.json"));
p.Json.EditObject("docs/planning/backlog.json",doc =>
{
    var chunk=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W01-C03")!;
    var task=chunk["tasks"]!.AsArray().Single()!;
    var green=task["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W01-C03-T1-G")!;
    if((string?)chunk["status"]!="in_progress" || (string?)task["status"]!="in_progress" ||
        (string?)green["status"]!="in_progress" || green["evidence"]!.AsArray().Count!=0) throw new InvalidOperationException("RS460 lifecycle.");
    var paths=chunk["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    var additions=new[]{"docs/planning/decisions/m12-ir-replay-compatibility-rs460.md","docs/engineering/m12-quantities-compatibility-evidence-rs459.json"};
    var commands=chunk["commands"]!.AsArray().Select(x=>(string)x!).ToArray();
    const string command="dotnet run --file docs/engineering/ProbeM12QuantitiesCompatibility.cs -- --check-ir-replay";
    const string readiness="GREEN in progress; RS459 bounded Quantities signature and exact replay evidence reconciled. RS460 targets selected canonical IR and exact quantity replay golden fingerprints with historical and repaired Quantities dependencies. Approximate budgets, aliases, Discovery and operational documentation remain pending; no publication.";
    const string refinement="RS459 first-pass compared 19 types and 225 signatures with zero differences and eight independent exact controls. RS460 reuses the retained RS440 IR and Composition assemblies against the original and RS458 Quantities DLLs, verifying bounded canonical bytes and replay fingerprints without rebuild.";
    if((string?)doc["plan_version"]=="0.1.223")
    {
        if(additions.Any(x=>paths.Count(y=>y==x)!=1) || commands.Count(x=>x==command)!=1 ||
            (string?)chunk["readiness"]!=readiness || (string?)chunk["refinement"]!=refinement)
            throw new InvalidOperationException("RS460 target mismatch.");
    }
    else
    {
        if((string?)doc["plan_version"]!="0.1.222" || additions.Any(x=>paths.Contains(x,StringComparer.Ordinal)) ||
            commands.Contains(command,StringComparer.Ordinal)) throw new InvalidOperationException("RS460 baseline mismatch.");
        chunk["files"]=p.Json.StringArray(paths.Concat(additions).ToArray());
        chunk["commands"]=p.Json.StringArray(commands.Append(command).ToArray());
        chunk["readiness"]=readiness;
        chunk["refinement"]=refinement;
        doc["plan_version"]="0.1.223";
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
