using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS479",1,"chore: close measured rational hot-path RED","0.1.82",0,0,0,true);
p.ProjectPlan.RequireNodeState("M12-W02-C01-T1-R","done");
p.ProjectPlan.RequireNodeState("M12-W02-C01","in-progress");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.242"),JsonValue.Create("0.1.243"));
p.Require.JsonValueEquals("docs/workflow/manifest.json","/guidanceVersion",JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m12-cross-cancellation-experiment-rs480.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/fixtures/M12RationalCrossCancellationCorpus.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ProbeM12RationalCrossCancellation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Json.EditObject("docs/planning/backlog.json",doc =>
{
    var chunk=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W02-C01")!;
    var task=chunk["tasks"]!.AsArray().Single()!;
    var red=task["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W02-C01-T1-R")!;
    var green=task["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W02-C01-T1-G")!;
    const string receipt=".aura/workflow/reports/RS479/attempt-001.json";
    const string readiness="RS479 closed RED and readied GREEN; RS480 reconciles RED and activates GREEN for a bounded isolated cross-cancellation experiment. Candidate admission depends on measured material gain and ordinary-product non-regression. Production source remains unchanged.";
    const string refinement="Compare two isolated builds from the verified RS478 input roster, with only one candidate multiplication method delta, 440 extra exact multiplication cases per build and three alternating measurement pairs. Retain all eight workload observations and accept or reject the candidate using the declared paired rules.";
    const string command="dotnet run --file docs/engineering/ProbeM12RationalCrossCancellation.cs -- --check";
    string[] additions=["docs/planning/decisions/m12-cross-cancellation-experiment-rs480.md","docs/engineering/ProbeM12RationalCrossCancellation.cs","docs/engineering/fixtures/M12RationalCrossCancellationCorpus.cs"];
    var target=(string?)doc["plan_version"]=="0.1.243";
    if(!target && (string?)doc["plan_version"]!="0.1.242")throw new InvalidOperationException("RS480 version.");
    if((string?)red["status"]!=(target?"done":"in_progress") ||
        (target?red["evidence"]!.AsArray().Count!=1 || (string?)red["evidence"]![0]!=receipt:red["evidence"]!.AsArray().Count!=0) ||
        (string?)green["status"]!=(target?"in_progress":"planned") || green["evidence"]!.AsArray().Count!=0)
        throw new InvalidOperationException("RS480 lifecycle boundary.");
    var paths=chunk["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    var commands=chunk["commands"]!.AsArray().Select(x=>(string)x!).ToArray();
    if(!target)
    {
        if(additions.Any(x=>paths.Contains(x,StringComparer.Ordinal)) || commands.Contains(command,StringComparer.Ordinal))
            throw new InvalidOperationException("RS480 baseline paths.");
        red["status"]="done";
        red["evidence"]=p.Json.StringArray(new[]{receipt});
        green["status"]="in_progress";
        chunk["files"]=p.Json.StringArray(paths.Concat(additions).ToArray());
        chunk["commands"]=p.Json.StringArray(commands.Append(command).ToArray());
        chunk["readiness"]=readiness;
        chunk["refinement"]=refinement;
        doc["plan_version"]="0.1.243";
    }
    else if(additions.Any(x=>paths.Count(y=>y==x)!=1) || commands.Count(x=>x==command)!=1 ||
        (string?)chunk["readiness"]!=readiness || (string?)chunk["refinement"]!=refinement)
        throw new InvalidOperationException("RS480 canonical target mismatch.");
});
using (var process=new Process{StartInfo=new ProcessStartInfo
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
p.ProjectPlan.TransitionNode("M12-W02-C01-T1-G","ready","in-progress");
return p.Complete();
