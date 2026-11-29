using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS501",1,"chore: close measured kernels RED and ready GREEN","0.1.82",0,0,0,true);
p.ProjectPlan.RequireNodeState("M12-W02-C02","in-progress");
p.ProjectPlan.RequireNodeState("M12-W02-C02-T1","in-progress");
p.ProjectPlan.RequireNodeState("M12-W02-C02-T1-R","done");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.260"),JsonValue.Create("0.1.261"));
p.Require.JsonValueEquals("docs/workflow/manifest.json","/guidanceVersion",JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ProbeM12KernelExperiment.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/fixtures/M12QuantileSelectionCorpus.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m12-quantile-selection-experiment-rs502.md"));
p.Json.EditObject("docs/planning/backlog.json",doc =>
{
    var chunk=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W02-C02")!;
    var task=chunk["tasks"]!.AsArray().Single()!;
    var red=task["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W02-C02-T1-R")!;
    var green=task["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W02-C02-T1-G")!;
    string[] additions=["docs/planning/decisions/m12-quantile-selection-experiment-rs502.md","docs/engineering/ProbeM12KernelExperiment.cs","docs/engineering/fixtures/M12QuantileSelectionCorpus.cs"];
    const string receipt=".aura/workflow/reports/RS501/attempt-001.json";
    const string command="dotnet run --file docs/engineering/ProbeM12KernelExperiment.cs -- --check-quantile-selection";
    const string readiness="RED done; GREEN in progress. RS502 targets the isolated finite quantile selection experiment using the existing full-sort control and verified kernel input graph. No production delta is admitted.";
    const string refinement="Preserve existing finite validation, exact overloads, interpolation and signed-zero semantics. Compare bounded three-way selection with small-sample/mixed-zero and exhausted-work sort fallbacks against the existing sort on nine workloads; require 1540 independent oracle cases per build, 378 paired samples and predeclared eligibility. Independently verify before integration or rejection.";
    var target=(string?)doc["plan_version"]=="0.1.261";
    if(!target && (string?)doc["plan_version"]!="0.1.260")throw new InvalidOperationException("RS502 version.");
    var files=chunk["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    var commands=chunk["commands"]!.AsArray().Select(x=>(string)x!).ToArray();
    var evidence=red["evidence"]!.AsArray();
    if((string?)red["status"]!=(target?"done":"in_progress") ||
        (target?evidence.Count!=1 || (string?)evidence[0]!=receipt:evidence.Count!=0) ||
        (string?)green["status"]!=(target?"in_progress":"planned") || green["evidence"]!.AsArray().Count!=0)
        throw new InvalidOperationException("RS502 lifecycle.");
    if(!target)
    {
        if(additions.Any(x=>files.Contains(x,StringComparer.Ordinal)) || commands.Contains(command,StringComparer.Ordinal))
            throw new InvalidOperationException("RS502 baseline references.");
        red["status"]="done";
        red["evidence"]=p.Json.StringArray(new[]{receipt});
        green["status"]="in_progress";
        chunk["files"]=p.Json.StringArray(files.Concat(additions).ToArray());
        chunk["commands"]=p.Json.StringArray(commands.Append(command).ToArray());
        chunk["readiness"]=readiness;
        chunk["refinement"]=refinement;
        doc["plan_version"]="0.1.261";
    }
    else if(additions.Any(x=>files.Count(y=>y==x)!=1) || commands.Count(x=>x==command)!=1 ||
        (string?)chunk["readiness"]!=readiness || (string?)chunk["refinement"]!=refinement)
        throw new InvalidOperationException("RS502 target mismatch.");
});
using(var process=new Process{StartInfo=new ProcessStartInfo
{
    FileName="dotnet",WorkingDirectory=p.RepositoryRoot,UseShellExecute=false,
    RedirectStandardOutput=true,RedirectStandardError=true
}})
{
    foreach(var arg in new[]{"run","--file","docs/planning/ValidatePlan.cs","--","--write"}) process.StartInfo.ArgumentList.Add(arg);
    if(!process.Start()) throw new InvalidOperationException("Renderer unavailable.");
    var stdout=process.StandardOutput.ReadToEndAsync();
    var stderr=process.StandardError.ReadToEndAsync();
    if(!process.WaitForExit(240000)){process.Kill(entireProcessTree:true);throw new TimeoutException("Renderer timed out.");}
    var output=stdout.GetAwaiter().GetResult()+"\n"+stderr.GetAwaiter().GetResult();
    Console.WriteLine(output);
    if(process.ExitCode!=0) throw new InvalidOperationException("Renderer failed: "+output);
}
p.ProjectPlan.TransitionNode("M12-W02-C02-T1-G","ready","in-progress");
return p.Complete();
