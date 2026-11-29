using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p = PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS461",1,"test: qualify streaming moments operation-specific error budgets","0.1.82",0,0,0,true);
p.ProjectPlan.RequireNodeState("M10","done");
p.ProjectPlan.RequireNodeState("M11","done");
p.ProjectPlan.RequireNodeState("M12-W01-C02","done");
p.ProjectPlan.RequireNodeState("M12-W01-C03","in-progress");
p.ProjectPlan.RequireNodeState("M12-W01-C03-T1","in-progress");
p.ProjectPlan.RequireNodeState("M12-W01-C03-T1-R","done");
p.ProjectPlan.RequireNodeState("M12-W01-C03-T1-G","in-progress");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.224"),JsonValue.Create("0.1.225"));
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
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m12-binary64-conversion-budget-rs462.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/m12-streaming-budget-evidence-rs461.json"));
p.Json.EditObject("docs/planning/backlog.json",doc =>
{
    var chunk=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W01-C03")!;
    var task=chunk["tasks"]!.AsArray().Single()!;
    var green=task["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W01-C03-T1-G")!;
    if((string?)chunk["status"]!="in_progress" || (string?)task["status"]!="in_progress" ||
        (string?)green["status"]!="in_progress" || green["evidence"]!.AsArray().Count!=0) throw new InvalidOperationException("RS462 lifecycle.");
    var paths=chunk["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    var additions=new[]{"docs/planning/decisions/m12-binary64-conversion-budget-rs462.md","docs/engineering/m12-streaming-budget-evidence-rs461.json"};
    var commands=chunk["commands"]!.AsArray().Select(x=>(string)x!).ToArray();
    const string command="dotnet run --file docs/engineering/ProbeM12QuantitiesCompatibility.cs -- --check-binary64-conversion";
    const string readiness="GREEN in progress; RS461 streaming moments error budgets reconciled. RS462 targets scalar rational-to-binary64 rounding, exact error reports, typed refusal and atomic explicit matrix conversion. Other approximate families, aliases, Discovery and operational documentation remain pending; no publication.";
    const string refinement="RS461 first-pass qualified nine dyadic sequences, 27 exact error comparisons, nine checkpoint comparisons and eight refusal controls. RS462 reuses pinned Numerics and IR with repaired Quantities and compares expected IEEE bits, neighboring dyadic errors and matrix loss reports.";
    if((string?)doc["plan_version"]=="0.1.225")
    {
        if(additions.Any(x=>paths.Count(y=>y==x)!=1) || commands.Count(x=>x==command)!=1 ||
            (string?)chunk["readiness"]!=readiness || (string?)chunk["refinement"]!=refinement)
            throw new InvalidOperationException("RS462 target mismatch.");
    }
    else
    {
        if((string?)doc["plan_version"]!="0.1.224" || additions.Any(x=>paths.Contains(x,StringComparer.Ordinal)) ||
            commands.Contains(command,StringComparer.Ordinal)) throw new InvalidOperationException("RS462 baseline mismatch.");
        chunk["files"]=p.Json.StringArray(paths.Concat(additions).ToArray());
        chunk["commands"]=p.Json.StringArray(commands.Append(command).ToArray());
        chunk["readiness"]=readiness;
        chunk["refinement"]=refinement;
        doc["plan_version"]="0.1.225";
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
